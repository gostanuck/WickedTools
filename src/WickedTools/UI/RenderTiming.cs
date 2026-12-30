using System.Collections;
using MelonLoader;
using UnityEngine;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    // Stable keys keep cursor movement and periodic inventory reads out of the log.
    private readonly record struct PageKey(Tab Tab, int Section, int Page, int Detail, int Side,
        string View, bool Loading);

    private PageKey? _lastPage;
    private long _frameStart, _openedAt, _deferredStart, _pageSequence;
    private WaitForEndOfFrame? _endOfFrame;
    private bool _timingUnavailable;

    internal void BeginUiFrame() => _frameStart = Stopwatch.GetTimestamp();

    partial void ResetPageTiming()
    {
        _lastPage = null;
        _deferredStart = 0;
        _openedAt = _frameStart;
        _pageSequence++;
    }

    private PageKey CurrentPage()
    {
        bool loading = !_data.CatalogReady;
        if (_review!=null) return new(_tab,0,_reviewPage,0,0,"Review",false);
        if (_picker is { } picker)
            return new(_tab,_section,picker.Page,0,0,"Effects",
                picker.Remaining.Count+picker.Unchecked.Count+picker.Retry.Count>0);
        return _tab switch
        {
            Tab.Settings => new(_tab,0,0,0,0,_controllerSettings ? "Controller" : "Keys",false),
            Tab.Rules => new(_tab,_ruleGroup,0,0,0,"Rules",false),
            Tab.Projects => new(_tab,(int)_builder,_materialPage,_buildingLevel,_projectPage,"Projects",loading),
            Tab.Hero when _heroPage==3 => new(_tab,3,_runePage,_slotPage,0,"Runes",loading),
            Tab.Hero => new(_tab,_heroPage,_heroPage==0 ? _scalingPage : 0,0,0,"Hero",_heroPage==4 && loading),
            Tab.Editor => new(_tab,_section,_editor.Page,_section==1 ? _affixPage : _section==0 ? _statPage : _section==4 ? _weaponRunePage : 0,
                _detailEffectPage,_editorTree ? "Categories" : "Items",_section is 2 or 4 && loading),
            _ => new(_tab,0,List.Page,0,0,List.Grid ? "Grid" : "List",_tab==Tab.Spawn && loading)
        };
    }

    private static double Milliseconds(long start,long end) => (end-start)*1000d/Stopwatch.Frequency;

    partial void ReportPage(bool deferred,long drawStart)
    {
        // Dialogs and links can request a different page after drawing the rows.
        // Attribute the following paint to the original input frame.
        if (deferred)
        {
            if (_deferredStart==0) _deferredStart=_frameStart;
            _dirty=true;
            return;
        }
        long start=_deferredStart!=0 ? _deferredStart : _frameStart;
        _deferredStart=0;
        var key=CurrentPage();
        if (_lastPage==key) return;
        _lastPage=key;
        long submitted=Stopwatch.GetTimestamp();
        long seq=++_pageSequence;
        string fields=FormattableString.Invariant(
            $"id={seq} tab={key.Tab} view={key.View} section={key.Section} page={key.Page+1} detail={key.Detail+1} side={key.Side+1} loading={key.Loading} drawMs={Milliseconds(drawStart,submitted):F2} submitMs={Milliseconds(start,submitted):F2}");
        if (!_timingUnavailable)
        {
            try
            {
                _endOfFrame ??= new WaitForEndOfFrame();
                MelonCoroutines.Start(MeasurePage(seq,start,fields,_endOfFrame));
                return;
            }
            catch (Exception error)
            {
                _timingUnavailable=true;
                MelonLogger.Warning($"module=ui timing=submitOnly error={error.Message}");
            }
        }
        MelonLogger.Msg($"module=ui event=pageSubmitted {fields} endFrameMs=unavailable");
    }

    private IEnumerator MeasurePage(long seq,long start,string fields,WaitForEndOfFrame end)
    {
        // Unity resumes this after cameras and GUI, before display presentation.
        yield return end;
        if (seq!=_pageSequence) yield break;
        long rendered=Stopwatch.GetTimestamp();
        bool visible=_ui.FullyVisible;
        MelonLogger.Msg(FormattableString.Invariant(
            $"module=ui event=pageRendered {fields} endFrameMs={Milliseconds(start,rendered):F2} sinceOpenMs={Milliseconds(_openedAt,rendered):F2} fullyVisible={visible}"));
        if (visible) yield break;
        // Opening animation changes CanvasGroup.alpha even on frames with no repaint.
        while (seq==_pageSequence && !_ui.FullyVisible) yield return end;
        if (seq==_pageSequence)
            MelonLogger.Msg(FormattableString.Invariant(
                $"module=ui event=pageVisible id={seq} visibleMs={Milliseconds(start,Stopwatch.GetTimestamp()):F2}"));
    }
}
