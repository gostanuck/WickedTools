namespace WickedTools.Core;

internal sealed record EffectText(string Text,bool Visible,string Name,bool Loading=false,string Keywords="",bool KeywordOnly=false,
    string AssetName="")
{
    internal static EffectText ForTrait(string assetName,string localizedName,string changes,bool visible,string keywords)
    {
        string title=EffectDescription.Usable(localizedName,assetName) ? localizedName : L.Trait;
        return new(changes.Length>0 ? changes : title,visible,title,Keywords:keywords,AssetName:assetName);
    }

    internal bool IsTrait => AssetName!="";
    internal string Summary => IsTrait && Text!=Name ? $"{Name}  ·  {Text}" : Text;
    internal bool Matches(string term) => Text.Contains(term,StringComparison.OrdinalIgnoreCase) ||
        Keywords.Contains(term,StringComparison.OrdinalIgnoreCase) || Name.Contains(term,StringComparison.OrdinalIgnoreCase) ||
        AssetName.Contains(term,StringComparison.OrdinalIgnoreCase);
    internal string Explanation => Loading ? L.LoadingDescription : Text!=Name ? Text :
        Keywords.Length>0 ? Keywords : L.NoDescription;
}
