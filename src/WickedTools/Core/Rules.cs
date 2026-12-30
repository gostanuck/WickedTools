namespace WickedTools.Core;

internal enum Effect { Experience, Resources, Crafting, Damage, Healing, Cost, Recovery, Wear }

internal record Rules(bool Master = false, bool Experience = false, double Xp = 1,
    bool Wear = false, int WearPercent = 100, bool Resources = false, int Harvest = 1,
    int Materials = 0, int Ingredients = 0, int Rare = 0, bool Crafting = false, int Price = 100,
    bool Health = false, int Damage = 100, int Healing = 100,
    bool Stamina = false, int Cost = 100, int Recovery = 100)
{
    private static bool Range(int value, int max, int step) => value >= 0 && value <= max && value % step == 0;
    internal bool Valid => Xp is >= 0 and <= 10 && Xp * 4 == Math.Truncate(Xp * 4) &&
        Range(WearPercent,100,5) && Harvest is >= 1 and <= 10 && Materials is >= 0 and <= 10 &&
        Ingredients is >= 0 and <= 10 && Rare is >= 0 and <= 10 && Price >= 5 && Range(Price,100,5) &&
        Range(Damage,200,5) && Range(Healing,500,25) && Range(Cost,100,5) && Range(Recovery,500,25);

    internal int Rate(Effect effect)
    {
        if (!Master || !Valid) return 100;
        return effect switch
        {
            Effect.Experience when Experience => (int)(Xp*100),
            Effect.Resources when Resources => Harvest*100,
            Effect.Crafting when Crafting => Price,
            Effect.Damage when Health => Damage,
            Effect.Healing when Health => Healing,
            Effect.Cost when Stamina => Cost,
            Effect.Recovery when Stamina => Recovery,
            Effect.Wear when Wear => WearPercent,
            _ => 100
        };
    }

    internal bool Needs(Effect effect) => Rate(effect) != 100 ||
        effect == Effect.Resources && Master && Valid && Resources && (Materials > 1 || Ingredients > 1 || Rare > 1);

    // Fixed point values are scaled in integer arithmetic. Preserve the original on overflow.
    internal long Scale(Effect effect, long raw)
    {
        if (raw <= 0) return raw;
        int percent = Rate(effect);
        if (percent == 100 || percent == 0) return percent == 0 ? 0 : raw;
        long part = (raw % 100 * percent + 50) / 100;
        return raw / 100 > (long.MaxValue-part)/percent ? raw : raw/100*percent+part;
    }

    internal long Gain(long raw) => Scale(Effect.Experience,raw);
    internal int Loss(int value) => (int)Scale(Effect.Wear,value);
    internal int Reagent(int count) => count < 1 ? count : (int)(((long)count*Rate(Effect.Crafting)+99)/100);

    internal int Multiplier(string type)
    {
        if (!Master || !Valid || !Resources) return 1;
        return type switch
        {
            "Resources" => Materials == 0 ? Harvest : Materials,
            "Ingredients" => Ingredients == 0 ? Harvest : Ingredients,
            "HighQualityResources" => Rare == 0 ? Harvest : Rare,
            "Seeds" or "Component" or "Alloy" or "EnchantmentResources" => Harvest,
            _ => 1
        };
    }

    internal int Bonus(string type, int added, int count, int limit) =>
        added <= 0 || added > count || limit <= count ? 0 :
        (int)Math.Min((long)added * (Multiplier(type)-1), limit-count);
}

internal readonly record struct Sample(long Calls, long Before, long After);

internal sealed class RuleSamples
{
    private readonly Sample[] _samples = new Sample[Enum.GetValues<Effect>().Length];
    internal void Record(Effect effect,long before,long after)
    {
        lock (_samples)
        {
            ref var sample = ref _samples[(int)effect];
            sample = new(sample.Calls+1,before,after);
        }
    }
    internal Sample Read(Effect effect)
    {
        lock (_samples) return _samples[(int)effect];
    }
}
