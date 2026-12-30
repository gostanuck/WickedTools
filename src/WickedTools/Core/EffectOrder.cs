using System.Text.RegularExpressions;

namespace WickedTools.Core;

internal enum EffectGroup
{
    Stamina, Health, Focus, Poise, Stagger, Defense, Damage, CritChance, CritDamage,
    AttackSpeed, MovementSpeed, Enchantments, Weight, Durability, Experience, Currency, Food, Other
}

internal readonly record struct EffectOrder(EffectGroup Group, string Effect, int Tier) : IComparable<EffectOrder>
{
    internal string Label => Group switch
    {
        EffectGroup.Stamina => L.Stamina,
        EffectGroup.Health => L.Health,
        EffectGroup.Focus => L.CurrentLanguage == UiLanguage.Russian ? "Концентрация" : L.Focus,
        EffectGroup.Poise => L.Poise,
        EffectGroup.Stagger => L.Stagger,
        EffectGroup.Defense => L.Defense,
        EffectGroup.Damage => L.Damage,
        EffectGroup.CritChance => L.CritChance,
        EffectGroup.CritDamage => L.CritDamage,
        EffectGroup.AttackSpeed => L.AttackSpeed,
        EffectGroup.MovementSpeed => L.MovementSpeed,
        EffectGroup.Enchantments => L.Enchantments,
        EffectGroup.Weight => L.Weight,
        EffectGroup.Durability => L.Durability,
        EffectGroup.Experience => L.Xp,
        EffectGroup.Currency => L.Currency,
        EffectGroup.Food => L.Food,
        _ => L.Other
    };

    public int CompareTo(EffectOrder other)
    {
        int group = Group.CompareTo(other.Group);
        if (group != 0) return group;
        int effect = StringComparer.OrdinalIgnoreCase.Compare(Effect,other.Effect);
        return effect != 0 ? effect : Tier.CompareTo(other.Tier);
    }

    // Only the part before the trigger names the affected stat. For example,
    // focusCostDecreasedAtLowHealth belongs with other focus cost reductions.
    private static readonly Regex Condition = new(@"(?:At|After|Against|When|While|If|ScalesWith|On|Per|For)(?=[A-Z])");

    internal static EffectOrder From(string? name, string description)
    {
        var parts = Path.GetFileName(name ?? "").Split('.');
        var effect = parts[0];
        var condition = Condition.Match(effect);
        var group = Classify(condition.Success && condition.Index>0 ? effect[..condition.Index] : effect);
        if (group == EffectGroup.Other)
        {
            group = Classify(description);
            effect = Regex.Replace(description, @"\d+([.,]\d+)?", "#");
        }
        int tier = parts.ElementAtOrDefault(1)?.ToLowerInvariant() switch
        {
            "minor" => 1, "major" => 2, "great" => 3, _ => 0
        };
        return new(group, effect, tier);
    }

    private static EffectGroup Classify(string text)
    {
        bool Has(string word) => text.Contains(word, StringComparison.OrdinalIgnoreCase);
        if (Has("stamina") || Has("вынослив") || Has(L.Stamina)) return EffectGroup.Stamina;
        if (Has("health") || Has("healing") || Has("lifesteal") || Has("здоров") ||
            Has("лечени") || Has("вампиризм") || Has(L.Health)) return EffectGroup.Health;
        if (Has("focus") || Has("концентрац") || Has("фокус") || Has(L.Focus)) return EffectGroup.Focus;
        if (Has("poise") || Has("устойчив") || Has("стойкост")) return EffectGroup.Poise;
        if (Has("stagger") || Has("ошеломлен")) return EffectGroup.Stagger;
        if (Has("criticalChance") || Has("шанс крит")) return EffectGroup.CritChance;
        if (Has("criticalDamage") || Has("критическ") || Has("крит. урон")) return EffectGroup.CritDamage;
        if (Has("attackSpeed") || Has("скорость атак")) return EffectGroup.AttackSpeed;
        if (Has("speed") || Has("скорость передвиж")) return EffectGroup.MovementSpeed;
        if (Has("armorPenetration") || Has("пробиван") || Has("execute")) return EffectGroup.Damage;
        if (Has("armor") || Has("resistance") || Has("barrier") || Has("damageTaken") ||
            Has("takeDamage") || Has("blockingDisabled") || Has("parryDisabled") || Has("входящ") || Has("получаемый урон") ||
            Has("брон") || Has("барьер") || Has("сопротивлен")) return EffectGroup.Defense;
        if (Has("enchantmentPower") || Has("силу зачарован")) return EffectGroup.Enchantments;
        if (Has("damage") || Has("buildup") || Has("potency") || Has("explosion") ||
            Has("thorns") || Has("урон") || Has("взрыв")) return EffectGroup.Damage;
        if (Has("weight") || Has("equipLoad") || Has("onlyHeavyRoll") ||
            Has("вес предмета") || Has("вес снаряжения")) return EffectGroup.Weight;
        if (Has("durability") || Has("repair") || Has("indestructible") || Has("прочност")) return EffectGroup.Durability;
        if (Has("experience") || Has("опыт")) return EffectGroup.Experience;
        if (Has("gold") || Has("copper")) return EffectGroup.Currency;
        if (Has("hunger") || Has("food") || Has("голод")) return EffectGroup.Food;
        return EffectGroup.Other;
    }
}
