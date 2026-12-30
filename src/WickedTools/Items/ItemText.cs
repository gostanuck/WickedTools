namespace WickedTools.Items;

internal sealed record ItemEffect(long Icon,string Text,bool Beneficial=true,int? Quality=null,bool Pending=false,
    bool FromTraitOrGem=false);

internal sealed record ItemText(string Description, string Flavour, int Value, int DropLevel,
    string Requirements,string BaseStats,string[] GemUses,ItemEffect[] FixedEffects,bool Loading=false);
