using UnityEngine;
using WickedTools.Core;
using WickedTools.Inventory;
using WickedTools.Items;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private Builder _builder;
    private int _buildingLevel, _levelPage, _projectPage, _materialPage;
    private long? _projectActivity;
    private readonly Dictionary<long,ItemRow> _materials=new();

    private void ResetProjects()
    {
        _builder=_data.Projects.FirstOrDefault()?.Builder ?? Builder.Danos;
        _levelPage=0;
        SelectBuildingLevel(0);
        _materials.Clear();
        var ids=_data.Projects.SelectMany(p=>p.Costs).Select(c=>c.Id).ToHashSet();
        foreach (var row in _data.Catalog)
            if (ids.Contains(row.Id)) _materials[row.Id]=row;
    }

    private void SelectBuildingLevel(int level)
    {
        _buildingLevel=level;
        _projectActivity=null;
        _projectPage=_materialPage=0;
    }

    private void ScrollProjects(float x,int sign)
    {
        if (x<245) _levelPage+=sign;
        else if (x>1024) _projectPage+=sign;
        else _materialPage+=sign;
    }

    private void BuildingPager(ref int page,int count,int size,int x,int width,int y)
    {
        int pages=(count-1)/size+1;
        page=Math.Clamp(page,0,pages-1);
        if (pages<=1) return;
        var pager=new Pager(x+width-96,x+width-44,y,44,38);
        page=ReadPage(pager,page,pages);
        Label(x,y,width-103,$"{L.Page}  {page+1} / {pages}",Muted,14,38);
        PaintPager(pager,page,pages);
    }

    private void DrawProjects()
    {
        if (_data.Projects.Length==0 || _data.ProjectsIncomplete)
        {
            if (!_data.CatalogReady) Label(28,151,1100,_data.Status,Muted,17,45);
            else WarningLabel(28,151,1100,_data.ProjectsIncomplete ? L.ItemCheckFailed : L.NoProjects,Accent,17,45);
            return;
        }
        if (_data.ProjectStatus is not { } progress)
        {
            WarningLabel(28,151,1100,_data.Target==null ? L.SpawnSolo : L.ProgressUnavailable,Accent,17,45);
            return;
        }
        // Keep the full snapshot for realm completion. Only outstanding stages belong in the selectors.
        var pending=progress.Where(p=>p.NeedsUpgrade).ToArray();
        if (pending.Length==0)
        {
            _levelPage=0;
            SelectBuildingLevel(0);
            string title=progress.Any(p=>p.State==BuildingState.Building) ? L.UnderConstruction : L.Construction;
            Label(270,365,820,title,Safe,22,58,true);
            Label(270,424,820,L.FullyFunded,Muted,16,44,true);
            return;
        }
        // Do not apply a click meant for a vanished project to the newly selected group.
        if (_buildingLevel!=0 && !pending.Any(p=>p.Project.Builder==_builder && p.Project.Level==_buildingLevel &&
            (_projectActivity==null || p.Project.Activity==_projectActivity)))
        {
            if (_ui.Clicked || _command==PadKey.Accept) _activated=true;
            SelectBuildingLevel(_buildingLevel);
        }
        var builders=pending.Select(p=>p.Project.Builder).Distinct().ToArray();
        if (!builders.Contains(_builder))
        {
            _builder=builders[0];
            _levelPage=0;
            SelectBuildingLevel(0);
        }
        if (_wheel!=0 && _ui.Mouse.y>=BodyTop && _ui.Mouse.y<804)
            ScrollProjects(_ui.Mouse.x,_wheel>0 ? -1 : 1);
        Fill(245,BodyTop,1,BodyHeight,Border);
        Fill(1024,BodyTop,1,BodyHeight,Border);
        Label(20,145,208,L.Construction,Paper,21,40,serif:true);
        int y=200;
        foreach (var source in builders)
        {
            if (Button(18,y,208,44,L.BuilderName(source),_builder==source) && _builder!=source)
            {
                _builder=source;
                _levelPage=0;
                SelectBuildingLevel(0);
            }
            y+=52;
        }
        int[] levels=pending.Where(p=>p.Project.Builder==_builder).Select(p=>p.Project.Level).Distinct().OrderBy(n=>n).ToArray();
        if (!levels.Contains(_buildingLevel))
        {
            int next=Array.FindIndex(levels,n=>n>_buildingLevel);
            if (next<0) next=0;
            _levelPage=next/7;
            SelectBuildingLevel(levels[next]);
        }
        Fill(18,320,208,1,Border);
        BuildingPager(ref _levelPage,levels.Length,7,18,208,744);
        y=342;
        foreach (int level in levels.Skip(_levelPage*7).Take(7))
        {
            if (Button(18,y,208,44,$"{L.Level}  {level}",_buildingLevel==level))
                SelectBuildingLevel(level);
            y+=53;
        }

        var group=pending.Where(p=>p.Project.Builder==_builder && p.Project.Level==_buildingLevel).ToArray();
        Label(1048,145,287,$"{L.Projects}   ·   {group.Length}",Paper,21,40,serif:true);
        if (Button(1048,200,287,44,L.AllProjects,_projectActivity==null))
            SelectBuildingLevel(_buildingLevel);
        BuildingPager(ref _projectPage,group.Length,7,1048,287,594);
        y=253;
        foreach (var status in group.Skip(_projectPage*7).Take(7))
        {
            var project=status.Project;
            if (Button(1048,y,287,42,project.Name,_projectActivity==project.Activity))
            {
                _projectActivity=project.Activity;
                _materialPage=0;
            }
            y+=48;
        }

        var selected=group.FirstOrDefault(p=>p.Project.Activity==_projectActivity);
        var scope=selected==null ? group : new[]{selected};
        var costs=BuildingProjects.Requirements(scope);
        Label(270,142,730,$"{L.Level} {_buildingLevel}   ·   {selected?.Project.Name ?? L.AllProjects}",Paper,23,48,serif:true);
        if (_builder==Builder.Seneschal)
        {
            DrawSeneschal(scope,costs);
            return;
        }
        var storage=_data.ProjectStorage;
        Label(282,200,268,L.Materials,Muted,15,34);
        Label(550,200,80,L.Needed,Muted,14,34,true);
        Label(630,200,81,L.Contributed,Muted,14,34,true);
        Label(711,200,84,L.InBag,Muted,14,34,true);
        Label(795,200,94,L.InStorage,Muted,14,34,true);
        Label(889,200,110,L.Shortage,Muted,14,34,true);
        BuildingPager(ref _materialPage,costs.Length,8,270,729,741);
        y=240;
        foreach (var cost in costs.Skip(_materialPage*8).Take(8))
        {
            var row=_materials.GetValueOrDefault(cost.Id);
            long owned=_spawn.Owned(cost.Id);
            int? stored=storage?[cost.Id];
            int? gap=stored.HasValue ? cost.Missing(owned,stored.Value) : null;
            bool hot=row!=null && Hot(new Rect(270,y,729,49),row.Name,Role.Info);
            Fill(270,y,729,49,hot ? Hover : Surface);
            if (row!=null)
            {
                Icon(row,282,y+6,37);
                if (hot) _detailHover=row;
            }
            Label(331,y,215,row?.Name ?? L.ItemUnavailable,Ink,16,49);
            Label(550,y,80,cost.Required.ToString(),Paper,17,49,true);
            Label(630,y,81,cost.Contributed.ToString(),cost.Remaining==0 ? Safe : Ink,16,49,true);
            Label(711,y,84,owned.ToString(),Ink,16,49,true);
            Label(795,y,94,stored?.ToString() ?? "—",Ink,16,49,true);
            Label(889,y,110,gap==0 ? "✓" : gap?.ToString() ?? "—",gap==0 ? Safe : Accent,17,49,true);
            y+=54;
        }
        if (storage==null)
        {
            WarningLabel(270,679,729,L.StorageUnavailable,Accent,15,56);
            return;
        }
        var requested=BuildingProjects.Shortfall(costs,_spawn.Owned,storage);
        long missing=requested.Sum(c=>(long)c.Count);
        Label(270,679,729,L.BuildingNote,Muted,15,56);
        string? problem=_data.Target==null ? L.SpawnSolo :
            requested.Any(c=>!_materials.ContainsKey(c.Id)) ? L.ItemUnavailable :
            ItemSpawner.Disabled ? L.SpawnDisabled : !Writable && !StackQueue.Busy ? L.WriteUnavailable : null;
        if (problem!=null) WarningLabel(1048,649,287,problem,Accent,14,68);
        else if (missing==0)
            Label(1048,649,287,L.EnoughMaterials,Safe,16,68,true);
        else Label(1048,649,287,$"{L.Shortage}   ·   {missing}",Paper,17,68,true);
        if (Button(1048,726,287,54,$"{L.OnlyMissing}  ×{missing}",false,Writable && problem==null && missing>0,true)
            && _data.Target is { } owner)
        {
            _undo=null;
            StackQueue.SupplyProjects(owner,scope.Select(p=>p.Project).ToArray(),requested);
        }
    }

    private void DrawSeneschal(ProjectProgress[] scope,MaterialNeed[] costs)
    {
        if (costs.Length!=1 || costs[0].Id!=CrucibleBalance.GloamseedId)
        {
            WarningLabel(270,240,729,L.ItemUnavailable,Accent,16,56);
            return;
        }
        if (_data.SeneschalBalance is not { Valid:true } balance)
        {
            WarningLabel(270,240,729,L.CharacterUnavailable,Accent,16,56);
            return;
        }
        var cost=costs[0];
        int missing=Math.Max(0,cost.Remaining-balance.Amount);
        int grant=balance.Grantable(cost);
        Label(282,200,268,L.Currency,Muted,15,34);
        Label(550,200,90,L.Needed,Muted,14,34,true);
        Label(640,200,100,L.Contributed,Muted,14,34,true);
        Label(740,200,149,$"{L.Balance} / {L.Limit}",Muted,14,34,true);
        Label(889,200,110,L.Shortage,Muted,14,34,true);
        Fill(270,240,729,49,Surface);
        var row=_materials.GetValueOrDefault(cost.Id);
        if (row!=null) Icon(row,282,246,37);
        Label(331,240,215,row?.Name ?? L.Currency,Ink,16,49);
        Label(550,240,90,cost.Required.ToString(),Paper,17,49,true);
        Label(640,240,100,cost.Contributed.ToString(),Ink,16,49,true);
        Label(740,240,149,$"{balance.Amount} / {balance.Limit}",Ink,16,49,true);
        Label(889,240,110,missing==0 ? "✓" : missing.ToString(),missing==0 ? Safe : Accent,17,49,true);
        Label(270,679,729,L.SeneschalNote,Muted,15,56);
        if (missing==0)
            Label(1048,649,287,L.EnoughMaterials,Safe,16,68,true);
        else if (grant==0)
            WarningLabel(1048,649,287,L.BalanceLimit,Accent,14,68);
        else if (!Writable && !StackQueue.Busy)
            WarningLabel(1048,649,287,L.WriteUnavailable,Accent,14,68);
        else Label(1048,649,287,$"{L.Shortage}   ·   {missing}",Paper,17,68,true);
        if (Button(1048,726,287,54,$"{L.CreditBalance}  ×{grant}",false,Writable && grant>0,true)
            && _data.Target is { } owner)
        {
            _undo=null;
            StackQueue.SupplyProjects(owner,scope.Select(p=>p.Project).ToArray(),new[]{new MaterialCost(cost.Id,grant)});
        }
    }
}
