using Il2CppPhoton.Deterministic;
using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private HeroStats? _baseline;
    private readonly int[] _delta = new int[8];
    private bool _spending, _heroConfirm, _includeFocus=true, _keepProgress=true;
    private int _heroPage;
    private int _attribute;
    private string _heroInput="";
    private long? _targetXp;

    private void ResetHero(bool keepUnlockedSlot=false)
    {
        if (_runeDraft is { Unlock:true } && !keepUnlockedSlot) _runeIndex=-1;
        if (_runeDraft!=null) _nextRunes=0;
        _previewSnapshot=null;
        _attributePreview=null;
        _scalingPage=0;
        Array.Clear(_delta);
        _baseline=null;
        _targetXp=null;
        _spending=_heroConfirm=false;
        _runeDraft=null;
        _heroInput="";
        if (_focus is Focus.HeroXp or Focus.HeroLevel or Focus.HeroStat) _focus=Focus.None;
    }

    private void FinishHeroInput()
    {
        if (_focus is Focus.HeroLevel or Focus.HeroXp && _baseline!=null && _targetXp==HeroEdits.Total(_baseline))
            ResetHero();
        if (_focus!=Focus.HeroStat) return;
        _focus=Focus.None;
        _dirty=true;
        if (_replace || !Writable || _data.Inventory.Hero is not { Details:{ Alive:true } } live ||
            !long.TryParse(_heroInput,out long number)) return;
        var h=_baseline??live;
        if (!h.SameBudget(live)) { Blocked(); return; }
        int value=HeroEdits.AttributeTarget(h,_delta,_attribute,number,HeroReader.ChangesAvailable);
        if (value!=number) Notify($"{L.LimitedValue} {value}.",NoticeKind.Warning);
        _delta[_attribute]=value-h.Attributes[_attribute];
        ReviewAllocation(h);
    }

    private void HeroKeys()
    {
        if (_focus is not (Focus.HeroXp or Focus.HeroLevel or Focus.HeroStat) || !Writable ||
            _data.Inventory.Hero is not { } live) return;
        foreach (char ch in Input.inputString)
        {
            if (ch is '\r' or '\n') { FinishHeroInput(); _focus=Focus.None; _dirty=true; break; }
            if ((ch<'0' || ch>'9') && ch!='\b') continue;
            if (_replace) { _heroInput=""; _replace=false; }
            if (ch=='\b') _heroInput=_heroInput.Length>0 ? _heroInput[..^1] : "";
            else if (_heroInput.Length<15) _heroInput+=ch;
            _dirty=true;
            if (_focus==Focus.HeroStat) continue;
            var h=_baseline??=live;
            _targetXp=null;
            if (long.TryParse(_heroInput,out long v))
            {
                if (_focus==Focus.HeroLevel)
                {
                    int target=(int)Math.Min(v,HeroEdits.Cap(h));
                    if (v!=target) _heroInput=target.ToString();
                    _targetXp=HeroEdits.ToLevel(h,target,_keepProgress);
                }
                if (_focus==Focus.HeroXp && v<=(long.MaxValue>>FP.Precision))
                    _targetXp=v<<FP.Precision;
            }
            _dirty=true;
            _heroConfirm=false;
        }
    }

    private readonly record struct HeroMessage(bool Valid, string Text, bool Warning = false);

    private void DrawHero()
    {
        if (_data.Inventory.Hero is not { Details:{ } details } live)
        {
            WarningLabel(330,398,700,L.EnterWorld,Muted,18,60);
            return;
        }
        var h=_baseline??live;
        bool current=h.SameBudget(live) && (_heroPage!=1 || HeroEdits.SameProgress(h,live));
        bool edit=Writable && current && details.Alive && !_heroConfirm;
        Fill(245,BodyTop,1,BodyHeight,Border);
        Fill(1024,BodyTop,1,BodyHeight,Border);
        Label(23,151,203,L.Character,Muted,14);
        Label(23,196,205,$"{L.Level}   {live.Level}",Paper,26,48,false,true);
        Label(23,252,204,$"{L.Xp}   {HeroReader.Display(live.Experience)}",Ink,16);
        Label(23,292,204,$"{L.FreePoints}   {live.Points}",Accent,16);
        Fill(23,345,193,1,Border);
        Label(23,368,205,L.CurrentValues,Muted,13);
        for (int i=0;i<live.Resources.Length;i++)
        {
            int y=408+i*64;
            Label(23,y,206,live.Resources[i],Ink,14,42);
            var pool=details.Pools[i];
            Fill(23,y+45,193,4,Border);
            if (pool.Max>0 && pool.Current>0) Fill(23,y+45,193*Math.Min(1,(float)pool.Current/pool.Max),4,i==0?Danger:i==1?Safe:Accent);
        }
        if (live.RemainingXp is { } remaining)
        {
            Label(23,629,204,$"{L.ToLevel} {live.Level+1}",Muted,14);
            Label(23,659,204,$"{HeroReader.Display(remaining)} {L.XpUnit}",Paper,20,37);
            Fill(23,709,193,5,Border);
            if (live.Experience>0) Fill(23,709,193*(float)live.Experience/live.Threshold,5,Accent);
            Label(23,728,204,$"{HeroReader.Display(live.Experience)} / {HeroReader.Display(live.Threshold)} {L.XpUnit}",Muted,14);
        }
        else if (live.Level==live.LevelCap) Label(23,629,204,L.MaxLevel,Accent,15,55);
        string[] tabs={ L.Attributes,L.LevelAndXp,L.Status,L.Runes,L.Upgrades };
        static Rect Area(int i)=>new(270+i*147,151,139,43);
        for (int i=0;i<tabs.Length;i++)
            if (PressedBeforePaint(Area(i),tabs[i]) && i!=_heroPage)
            {
                if (_baseline!=null) Blocked();
                else _heroPage=i;
            }
        for (int i=0;i<tabs.Length;i++) PaintPageButton(Area(i),tabs[i],_heroPage==i);
        if (_heroPage==4) { DrawUpgrades(edit); return; }
        if (_heroPage!=0) Label(1048,151,286,L.Preview,Muted,14,43);
        HeroMessage message;
        if (_heroPage==0)
        {
            message=Attributes(h,edit);
            DrawAttributePreview(h,current);
        }
        else if (_heroPage==1) message=Progression(h,edit && HeroReader.ChangesAvailable);
        else if (_heroPage==2) message=Restoration(live,edit && HeroReader.ChangesAvailable);
        else message=UtilityRunes(live,edit);
        if (!current) { _heroConfirm=false; message=new(false,L.CharacterChanged,Warning:true); }
        bool spending=_heroPage==0 && !HeroEdits.IsRedistribution(_delta);
        if (!spending && _heroPage!=3 && !HeroReader.ChangesAvailable) message=new(false,L.ChangesDisabled,Warning:true);
        Fill(1048,541,287,1,Border);
        var tint=message.Valid ? Ink : Accent;
        if (message.Warning) WarningLabel(1048,548,287,message.Text,tint,15,84);
        else Label(1048,548,287,message.Text,tint,15,84);
        bool canCommit=message.Valid && Writable && details.Alive && _baseline!=null;
        if (!canCommit) _heroConfirm=false;
        if (_heroConfirm)
        {
            WarningLabel(1048,637,287,L.Autosave,Accent,14,38);
            if (Button(1048,681,287,43,L.Confirm,false,canCommit,true))
            {
                var owner=_data.Target!.Value;
                if (_heroPage==3) StackQueue.InstallRune(_runeDraft!);
                else if (spending) StackQueue.Allocate(owner,h,_delta);
                else StackQueue.ChangeHero(new(owner,h,_heroPage==0 ? HeroAction.Redistribute :
                    _heroPage==1 ? HeroAction.Progress : HeroAction.Restore,_targetXp??0,_delta,_includeFocus));
                _spending=true;
                _heroConfirm=false;
            }
        }
        else
        {
            string action=_heroPage==3 ? RuneAction() : L.Apply;
            if (Button(1048,681,287,43,action,false,canCommit,true)) _heroConfirm=true;
        }
        if (Button(1048,736,287,43,L.Cancel,false,_baseline!=null && !StackQueue.Busy)) ResetHero();
    }

    private void ReviewAllocation(HeroStats h)
    {
        if (_delta.All(x=>x==0)) { ResetHero(); return; }
        _baseline=h;
        _heroConfirm=false;
    }

    private HeroMessage Attributes(HeroStats h,bool edit)
    {
        var d=h.Details!;
        bool respec=d.Minimum>=0 && d.Maximum>d.Minimum && HeroReader.ChangesAvailable;
        int left=h.Points-_delta.Sum();
        Label(273,210,710,$"{L.FreePoints}   {h.Points}     →     {left}        •        {L.Refunded}   {-_delta.Where(x=>x<0).Sum()}",Accent,16);
        for (int i=0;i<8;i++)
        {
            int x=272+i%2*369,y=262+i/2*104;
            int next=h.Attributes[i]+_delta[i];
            Box(x,y,351,91,Surface,Border);
            Label(x+15,y+4,321,L.AttributeName(i),Ink,17,29,true);
            int controls=y+36;
            bool typing=_focus==Focus.HeroStat && _attribute==i;
            if (Button(x+15,controls,209,44,typing ? _heroInput+"|" :
                _delta[i]==0 ? next.ToString() : $"{h.Attributes[i]}  →  {next}",typing || _delta[i]!=0,edit))
            {
                _attribute=i;
                _heroInput=next.ToString();
                _focus=Focus.HeroStat;
                _replace=true;
            }
            if (Repeat(x+236,controls,44,44,"−",edit && (_delta[i]>0 || respec && next>d.Minimum)))
            { _delta[i]--; ReviewAllocation(h); }
            if (Repeat(x+288,controls,44,44,"+",edit && left>0 && next<(d.Maximum>0 ? d.Maximum : int.MaxValue)))
            { _delta[i]++; ReviewAllocation(h); }
        }
        if (Button(272,696,351,42,L.ResetStats,false,edit && respec && h.Attributes.Any(v=>v>d.Minimum)))
        {
            for (int i=0;i<8;i++) _delta[i]=d.Minimum-h.Attributes[i];
            ReviewAllocation(h);
        }
        if (Button(641,696,351,42,L.RestoreOriginal,false,edit && _baseline!=null)) ResetHero();
        if (respec) Label(273,750,723,L.EditStatHint,Muted,14,43);
        else WarningLabel(273,750,723,L.OnlyFreePoints,Muted,14,43);
        if (_delta.All(x=>x==0)) return new(false,respec && h.Points==0 && h.Attributes.Any(v=>v>d.Minimum)
            ? L.TransferHint : L.SelectStat);
        bool valid=HeroEdits.IsRedistribution(_delta) ? HeroEdits.CanRedistribute(h,_delta) : h.CanSpend(_delta);
        if (!valid) return new(false,L.PointsRejected,Warning:true);
        return new(true,respec ? L.FreeRespec : L.OnlyFreePoints,Warning:!respec);
    }

    private HeroMessage Progression(HeroStats h,bool edit)
    {
        int cap=HeroEdits.Cap(h);
        if (HeroEdits.Total(h) is not { } total)
        {
            WarningLabel(272,248,713,L.UnknownThresholds,Accent,18);
            return new(false,L.XpUnavailable,Warning:true);
        }
        var d=h.Details!;
        long max=HeroEdits.MaxTarget(h,total);
        var target=_baseline==null ? total : _targetXp;
        var preview=target is long value ? HeroEdits.Preview(h,value) : null;
        int level=preview?.Level??h.Level;
        void StageXp(long? amount)
        {
            _baseline=h;
            _targetXp=amount;
            if (_targetXp==total) ResetHero();
        }
        void InputField(int x,int width,Focus focus,string label)
        {
            if (Button(x,282,width,49,_focus==focus ? _heroInput+"|" : label,_focus==focus,edit))
            { _focus=focus; _heroInput=""; _replace=true; }
        }
        Label(272,232,307,L.TargetLevel,Paper,18);
        Label(631,232,354,L.TotalXp,Paper,18);
        int lowerLevel=Math.Min(cap,level-1);
        bool canLower=edit && level>1;
        void StageLowerLevel() => StageXp(HeroEdits.ToLevel(h,lowerLevel,_keepProgress));
        if (Repeat(272,282,47,49,"−",canLower)) StageLowerLevel();
        InputField(329,178,Focus.HeroLevel,preview==null ? "—" : level.ToString());
        if (Repeat(517,282,47,49,"+",edit && level<cap)) StageXp(HeroEdits.ToLevel(h,level+1,_keepProgress));
        InputField(631,361,Focus.HeroXp,target.HasValue ? HeroReader.Display(target.Value) : "—");
        if (Button(272,352,216,40,L.LowerOneLevel,false,canLower && lowerLevel==level-1)) StageLowerLevel();
        if (Button(500,352,220,40,L.NextLevel,false,edit && level<cap)) StageXp(d.Curve[level]);
        bool keep=_keepProgress && h.Threshold>0;
        if (Button(732,352,260,40,keep ? $"✓  {L.KeepProgress}" : L.KeepProgress,keep,edit && h.Threshold>0))
        {
            _keepProgress=!_keepProgress;
            if (preview!=null && level!=h.Level) StageXp(HeroEdits.ToLevel(h,level,_keepProgress));
        }
        int[] add={-100,100,500,1000};
        for (int i=0;i<4;i++)
        {
            long change=(long)add[i]<<FP.Precision, start=preview?.Total??total;
            if (Button(272+i*183,419,171,45,$"{add[i]:+0;-0} {L.XpUnit}",false,edit &&
                change>=-start && change<=max-start)) StageXp(start+change);
        }
        if (Button(272,485,334,43,L.ResetLevelXp,false,edit && level<=cap && target!=d.Curve[level-1]))
            StageXp(d.Curve[level-1]);
        if (Button(631,485,361,43,L.ResetProgress,false,edit && target!=0)) StageXp(0);
        Label(272,541,720,$"{L.RangeFrom} 0 {L.To} {HeroReader.Display(max)} {L.LevelCap}   {cap}",Ink,16,43);
        Label(272,585,720,$"{L.PerLevel}   {d.PerLevel}     ·     {L.RestedXp}   {HeroReader.Display(d.Rested)}",Muted,15,42);
        int line=0;
        if (preview!=null)
            for (int i=0;i<preview.Attributes.Length;i++)
                if (preview.Attributes[i]!=h.Attributes[i])
                {
                    Label(272+line%2*365,641+line/2*38,353,
                        $"{L.AttributeName(i)}    {h.Attributes[i]} → {preview.Attributes[i]}",Accent,16,36);
                    line++;
                }
        if (line==0) Label(272,641,716,L.ProgressHint,Muted,16,102);
        if (preview==null) return new(false,target>=0 && target<d.Curve[h.Level-1] ? L.CannotLowerLevel : L.CheckProgress,Warning:true);
        Label(1048,218,285,$"{L.Level}    {h.Level} → {preview.Level}",Accent,18);
        Label(1048,269,285,L.TotalExperience,Muted);
        Label(1048,301,285,$"{HeroReader.Display(total)} → {HeroReader.Display(preview.Total)}",Ink,16,46);
        Label(1048,369,285,L.LevelXp,Muted);
        Label(1048,401,285,$"{HeroReader.Display(h.Experience)} → {HeroReader.Display(preview.InLevel)}",Ink,16);
        Label(1048,460,285,$"{L.FreePoints}    {h.Points} → {preview.Points}",Accent,16,55);
        return new(preview.Difference!=0,preview.Level<h.Level ? L.LowerLevelHint : L.XpHint,Warning:true);
    }

    private HeroMessage Restoration(HeroStats live,bool edit)
    {
        var d=live.Details!;
        Label(273,225,716,L.BaseAndFinal,Paper,21,42);
        for (int i=0;i<d.Computed.Length;i++)
            Label(273+i%2*364,291+i/2*61,353,d.Computed[i],Ink,15,52);
        Label(273,489,711,L.LiveStats,Muted,15,65);
        if (Button(273,579,344,43,_includeFocus ? $"✓  {L.IncludeFocus}" : L.IncludeFocus,_includeFocus,edit))
        { _includeFocus=!_includeFocus; ResetHero(); }
        bool available=HeroEdits.CanRestore(live,_includeFocus);
        if (Button(637,579,354,43,L.PrepareRestore,_baseline!=null,edit && available)) _baseline=live;
        if (d.Alive) Label(273,657,714,L.RestoreHint,Muted,16,70);
        else WarningLabel(273,657,714,L.RestoreHint,Muted,16,70);
        if (_baseline!=null)
            for (int i=0;i<Math.Min(d.Pools.Length,_includeFocus?3:2);i++)
            {
                var p=d.Pools[i];
                Label(1048,218+i*77,286,p.Name,Muted);
                Label(1048,249+i*77,286,$"{HeroReader.Display(p.Current)} → {HeroReader.Display(p.Max)}",Accent,17);
            }
        return new(_baseline!=null && available,available ? L.ConfirmRestore : L.AlreadyFull,Warning:!available);
    }
}
