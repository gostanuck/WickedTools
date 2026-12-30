using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;
using WickedTools.Inventory;

namespace WickedTools.GameIntegration;

internal static class ProjectReader
{
    private static bool _reported;
    private static bool _storageReported;

    internal static ProjectProgress[]? Current(LocalTarget? owner,BuildingProject[] projects)
    {
        if (owner==null || projects.Length==0 || GameView.Ready() is not { } view ||
            GameView.Verified(view) is not { } frame || !StackQueue.TryHero(frame,owner.Value,out _)) return null;
        return ReadProgress(frame,projects);
    }

    internal static Dictionary<long,int>? CurrentStorage(LocalTarget? owner,ProjectProgress[] progress)
    {
        if (owner==null || GameView.Ready() is not { } view || GameView.Verified(view) is not { } frame)
            return null;
        return ReadStorage(frame,owner.Value,BuildingProjects.Requirements(
            progress.Where(p=>p.Project.Builder==Builder.Danos && p.NeedsUpgrade)));
    }

    // Use the game's player storage scope. The inventory snapshot already includes the bag.
    internal static Dictionary<long,int>? ReadStorage(Frame frame,LocalTarget owner,MaterialNeed[] materials)
    {
        try
        {
            if (!StackQueue.TryHero(frame,owner,out var hero)) return null;
            var counts=new Dictionary<long,int>(materials.Length);
            foreach (var material in materials)
            {
                var item=new AssetRefHeroItemData { Id=new AssetGuid { Value=material.Id } };
                int stored=InventoryAPI.GetItemMatchingCountOnlyPlayerStorage(frame,hero,item);
                if (stored<0) throw new InvalidOperationException("Invalid player storage count");
                counts.Add(material.Id,stored);
            }
            _storageReported=false;
            return counts;
        }
        catch (Exception error)
        {
            if (!_storageReported) MelonLogger.Warning($"module=projects storage={error}");
            _storageReported=true;
            return null;
        }
    }

    // Read only the verified frame. Neither the realm nor its IL2CPP lists survive this call.
    internal static ProjectProgress[]? ReadProgress(Frame frame,BuildingProject[] projects)
    {
        try
        {
            if (!frame.IsVerified) return null;
            var entries=GameSaveData.Get(frame)?.RealmContents?.BuilderProjectsProgress?.ProjectsInProgress
                ?? throw new InvalidOperationException("Realm project data unavailable");
            var byActivity=new Dictionary<long,RealmBuilderProjectsProgressData.ProjectItemsProgress>();
            for (int i=0;i<entries.Count;i++)
            {
                var entry=entries[i];
                if (entry==null || !entry.UpgradeActivityData.Id.IsValid ||
                    !byActivity.TryAdd(entry.UpgradeActivityData.Id.Value,entry))
                    throw new InvalidOperationException("Invalid project progress entry");
            }
            var result=new ProjectProgress[projects.Length];
            for (int i=0;i<projects.Length;i++)
            {
                var project=projects[i];
                var activity=new AssetRefActivityData { Id=new AssetGuid { Value=project.Activity } };
                var status=ActivityAPI.GetStateForActivity(frame,activity);
                byActivity.TryGetValue(project.Activity,out var entry);
                var state=status is ActivityStatus.Completed or ActivityStatus.Finalized ? BuildingState.Complete :
                    entry!=null && entry.ConstructionCompletionTime.Ticks>0 ? BuildingState.Building : BuildingState.Open;
                Dictionary<long,int>? paid=null;
                if (state==BuildingState.Open && entry!=null)
                {
                    var items=entry.ItemsProgress ?? throw new InvalidOperationException("Missing project materials");
                    paid=new();
                    for (int j=0;j<items.Count;j++)
                    {
                        var item=items[j];
                        // ContributedAmount is the total. Contributions is its per-player breakdown.
                        if (item==null || !item.Item.Id.IsValid || item.ContributedAmount<0 ||
                            !paid.TryAdd(item.Item.Id.Value,item.ContributedAmount))
                            throw new InvalidOperationException("Invalid material contribution");
                    }
                }
                result[i]=ProjectProgress.Read(project,state,paid);
            }
            _reported=false;
            return result;
        }
        catch (Exception error)
        {
            if (!_reported) MelonLogger.Warning($"module=projects progress={error}");
            _reported=true;
            return null;
        }
    }
}
