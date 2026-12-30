using Il2Cpp;
using Il2CppQuantum;
using MelonLoader;
using WickedTools.Core;

namespace WickedTools.Items;

internal sealed class ProjectCatalog
{
    private readonly Dictionary<long,BuildingProject> _projects=new();
    private readonly Dictionary<long,long> _vendors=new();
    internal IEnumerable<BuildingProject> Projects=>_projects.Values;
    internal bool Incomplete { get; private set; }

    internal void Reset()
    {
        _projects.Clear();
        _vendors.Clear();
        Incomplete=false;
    }

    internal void Add(RuntimeAssetResolutionContext context,BuilderVendorProjectsData vendor)
    {
        try
        {
            if (!vendor.IsAvailable || !vendor.Guid.IsValid || vendor.Projects is not { } stages) return;
            var builder=vendor.Source switch
            {
                BuilderVendorProjectsData.ProjectSource.Danos=>Builder.Danos,
                BuilderVendorProjectsData.ProjectSource.Seneschal=>Builder.Seneschal,
                _=>throw new InvalidOperationException("Unknown project source")
            };
            for (int i=0;i<stages.Length;i++)
            {
                var stage=stages[i];
                if (stage?.RequiredItems is not { Length:>0 } required) continue;
                var activity=stage.VendorUpgradeActivity.Id;
                if (!activity.IsValid) throw new InvalidOperationException("Missing upgrade activity");
                var costs=new MaterialCost[required.Length];
                for (int j=0;j<costs.Length;j++)
                {
                    var reagent=required[j];
                    if (reagent==null || !reagent.RequiredItem.Id.IsValid || reagent.RequiredItemCount<=0)
                        throw new InvalidOperationException("Invalid building material");
                    costs[j]=new(reagent.RequiredItem.Id.Value,reagent.RequiredItemCount);
                }
                // Keep the original stage index, including any free stages earlier in the chain.
                string fallback=Path.GetFileNameWithoutExtension(vendor.Path) ?? vendor.Guid.Value.ToString();
                if (_projects.TryAdd(activity.Value,new(builder,i+1,activity.Value,fallback,costs)))
                    _vendors.Add(activity.Value,vendor.Guid.Value);
            }
            // Request the display asset during the scan. Read its localized names after the item pass.
            try { context.TryFindWrapperImpl(vendor.Guid,out _,true); }
            catch (Exception error) { MelonLogger.Warning($"module=projects wrapper={error.Message}"); }
        }
        catch (Exception error)
        {
            Incomplete=true;
            MelonLogger.Warning($"module=projects error={error}");
        }
    }

    internal BuildingProject[] Localized()
    {
        var context=Il2CppMoon.Forsaken.Core.AssetCtx?.TryCast<RuntimeAssetResolutionContext>();
        return Projects.Select(project=>project with { Name=Title(context,project) })
            .OrderBy(p=>p.Builder).ThenBy(p=>p.Level).ThenBy(p=>p.Name).ToArray();
    }

    private string Title(RuntimeAssetResolutionContext? context,BuildingProject project)
    {
        try
        {
            int index=project.Level-1;
            var guid=new AssetGuid { Value=_vendors[project.Activity] };
            if (context!=null && context.TryFindWrapperImpl(guid,out var asset,false) &&
                asset?.TryCast<BuilderVendorProjectsDataAsset>()?.ViewProjectData is { } views && index<views.Length)
            {
                var view=views[index];
                string name=BrowseLabels.Plain(view.LocalizedName?.Moon_Forsaken_ILocalizedMessage_GetLocalizedText(""),70);
                if (name.Length>0) return name;
                if (!string.IsNullOrWhiteSpace(view.Name)) return BrowseLabels.Plain(view.Name,70);
            }
        }
        catch (Exception error) { MelonLogger.Warning($"module=projects title={error.Message}"); }
        return project.Name;
    }
}
