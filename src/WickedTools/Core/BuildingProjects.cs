namespace WickedTools.Core;

internal enum Builder { Danos, Seneschal }
internal readonly record struct MaterialCost(long Id, int Count);
// The Seneschal's project data uses an item as the price icon. Payment uses the hero's currency.
internal readonly record struct CrucibleBalance(int Amount,int Limit)
{
    internal const long GloamseedId=4009365583174331241L;
    internal bool Valid=>Limit>0 && Amount>=0 && Amount<=Limit;
    internal int Grantable(MaterialNeed need) =>
        Valid && need.Id==GloamseedId ? Math.Min(Math.Max(0,need.Remaining-Amount),Limit-Amount) : 0;
}
internal sealed record BuildingProject(Builder Builder, int Level, long Activity, string Name, MaterialCost[] Costs);
internal enum BuildingState { Open, Building, Complete }
internal readonly record struct MaterialNeed(long Id,int Required,int Contributed)
{
    internal int Remaining=>Required-Contributed;
    internal int Missing(long bag,int stored)=>(int)Math.Max(0,Remaining-Math.Max(0,bag)-stored);
}

internal sealed record ProjectProgress(BuildingProject Project,BuildingState State,MaterialNeed[] Materials)
{
    internal bool Funded=>Materials.All(m=>m.Remaining==0);
    // Owning enough materials is not the same as having delivered them.
    internal bool NeedsUpgrade=>State==BuildingState.Open && !Funded;

    internal static ProjectProgress Read(BuildingProject project,BuildingState state,
        IReadOnlyDictionary<long,int>? paid=null)
    {
        // A surplus on one project cannot fund a different project using the same material.
        var materials=project.Costs.GroupBy(c=>c.Id).Select(group=>
        {
            int required=group.Sum(c=>c.Count);
            int contributed=state==BuildingState.Open ? paid?.GetValueOrDefault(group.Key) ?? 0 : required;
            return new MaterialNeed(group.Key,required,Math.Clamp(contributed,0,required));
        }).ToArray();
        return new(project,state,materials);
    }
}

internal static class BuildingProjects
{
    internal static bool AllComplete(BuildingProject[] projects,ProjectProgress[]? progress,bool incomplete) =>
        !incomplete && projects.Length>0 && progress?.Length==projects.Length &&
        progress.All(p=>p.State==BuildingState.Complete) &&
        projects.Select(p=>p.Activity).SequenceEqual(progress.Select(p=>p.Project.Activity));

    internal static MaterialNeed[] Requirements(IEnumerable<ProjectProgress> projects) =>
        projects.DistinctBy(p=>p.Project.Activity).Where(p=>p.State==BuildingState.Open)
            .SelectMany(p=>p.Materials).GroupBy(m=>m.Id)
            .Select(g=>new MaterialNeed(g.Key,g.Sum(m=>m.Required),g.Sum(m=>m.Contributed))).ToArray();

    // Aggregate the projects first. Each bag stack and chest stack can only be spent once.
    internal static MaterialCost[] Shortfall(MaterialNeed[] materials,Func<long,long> owned,
        IReadOnlyDictionary<long,int> storage) =>
        materials.Select(m=>new MaterialCost(m.Id,m.Missing(owned(m.Id),storage[m.Id])))
            .Where(c=>c.Count>0).ToArray();

    internal static long SlotsNeeded(MaterialCost grant,int limit,Snapshot bag)
    {
        long space=bag.Items.Where(row=>row.Id==grant.Id && !row.Equipped && row.Count>0 && row.Limit==limit)
            .Sum(row=>Math.Max(0L,limit-(long)row.Count!.Value));
        return (Math.Max(0,grant.Count-space)+limit-1)/limit;
    }
}
