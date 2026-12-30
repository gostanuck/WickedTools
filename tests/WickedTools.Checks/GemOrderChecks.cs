using WickedTools.Core;

internal static class GemOrderChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var previous=L.CurrentLanguage;
        L.SelectLanguage("Russian");
        GemOption Stone(long id,string name,string effect,string text) =>
            new(new ItemRow(id,name,"","Resources","Gem","—",99,IsGem:true),100+id,text,
                $"enchantments/gems/stone/{effect}.asset");
        var mixed=new[]
        {
            Stone(1,"А","maxHealthIncreased.major","Здоровье +8%"),
            Stone(2,"Б","maxStaminaIncreased.great","Выносливость +12%"),
            Stone(3,"В","focusCostDecreased.minor","Расход концентрации снижается на 4%"),
            Stone(4,"Г","maxStaminaIncreased.minor","Выносливость +4%"),
            Stone(5,"Д","regenHealthInCombat.major","Восстановление здоровья в бою"),
            Stone(6,"Е","staminaRegenerationIncreased.minor","Восстановление выносливости"),
            Stone(7,"Ж","maxStaminaIncreased.major","Выносливость +8%"),
            Stone(8,"З","maxHealthIncreased.minor","Здоровье +4%"),
            Stone(9,"И","unknown","???")
        };
        var sorted=GemOption.Sort(mixed);
        check(sorted.Select(x=>x.Gem.Id).SequenceEqual(new long[]{4,7,2,6,8,1,5,3,9}),
            "Group gem bonuses by stat, keep tiers together and put unknown bonuses last");
        check(GemOption.Sort(mixed.Reverse()).SequenceEqual(sorted),"Stable order across catalog refreshes");
        check(sorted[0].Order.Label=="Выносливость" && sorted[4].Order.Label=="Здоровье" &&
            sorted[7].Order.Label=="Концентрация","Localized gem group captions");
        check(EffectOrder.From(null,"Расход выносливости при атаке снижается на 4%").Group==EffectGroup.Stamina &&
            EffectOrder.From(null,"Восстановление здоровья").Group==EffectGroup.Health &&
            EffectOrder.From(null,mixed[2].Bonus).Group==EffectGroup.Focus,"Russian fallback without asset paths");
        check(EffectOrder.From(null,"+4% к запасу здоровья").Effect==EffectOrder.From(null,"+10,5% к запасу здоровья").Effect,
            "Numeric values do not split an effect");
        check(EffectOrder.From("poiseDamageIncreased.major.asset","").Group==EffectGroup.Poise &&
            EffectOrder.From("elementalDamageTakenDecreased.minor.asset","").Group==EffectGroup.Defense,
            "Specific gem effects before generic damage");
        foreach (var language in Enum.GetValues<UiLanguage>())
        {
            L.SelectLanguage(language.ToString());
            check(EffectOrder.From("gems/fang/dodgeStaminaCostDecreased.major.asset","").Label==L.Stamina &&
                EffectOrder.From("gems/blackPearl/healingIncreased.minor.asset","").Label==L.Health,
                "Language-independent gem classification in "+language);
        }
        L.SelectLanguage(previous.ToString());
    }
}
