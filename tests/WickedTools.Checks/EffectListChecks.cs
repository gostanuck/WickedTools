using WickedTools.Core;

internal static class EffectListChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var previous=L.CurrentLanguage;
        L.SelectLanguage("Russian");
        foreach (var kind in new[]{ItemChange.AddEffect,ItemChange.ReplaceEffect})
        {
            var list=new EffectList(kind);
            list.Add(701,new("Урон увеличивается при высоком уровне концентрации",true,"damageIncreasedAtHighFocus"));
            list.Add(702,new("Расход концентрации снижается при низком уровне здоровья",true,"focusCostDecreasedAtLowHealth"));
            list.Add(703,new("При блокировании восстанавливается выносливость",true,"gainStaminaOnBlock",Keywords:"поднятый щит"));
            list.Add(704,new("Восстановление здоровья при расходе концентрации",true,"gainHealthForFocusSpent"));
            list.Add(705,new("Получаемый урон снижается при полной выносливости",true,"damageTakenDecreasedAtFullStamina"));
            list.Add(706,new("Эффект без группы",true,"unknown"));
            var rows=list.Filter("");
            check(rows.Select(x=>x.Id).SequenceEqual(new long[]{703,704,702,705,701,706}),kind+" primary stat before condition");
            list.Cursor=2;
            list.Add(707,new("Снижение расхода выносливости",true,"attackStaminaCostDecreased"));
            rows=list.Filter("");
            check(list.Cursor==3 && rows[list.Cursor].Id==702,kind+" preserve focused ID when an earlier group loads");
            check(list.Filter("КОНЦЕНТРАЦИЯ").Single().Id==702 && list.Cursor==0,kind+" search by localized label");
            check(list.Filter("фокус").Single().Id==702,kind+" alternate focus label");
            check(list.Filter("Здоровье").Single().Id==704,kind+" inflected description via label");
            check(list.Filter("поднятый щит").Single().Id==703 && list.Filter("705").Single().Id==705 &&
                list.Filter("AtHighFocus").Single().Id==701,kind+" preserve keyword, ID and internal name search");
            check(list.Filter("нет такого эффекта").Length==0 && list.Filter("").Length==7,kind+" clear filter");
        }
        var traits=new EffectList(ItemChange.Trait);
        traits.Add(80,EffectText.ForTrait("first","Первый","Урон",true,""));
        traits.Add(12,EffectText.ForTrait("second","Второй","Запас здоровья",true,""));
        check(traits.Filter("").Select(x=>x.Id).SequenceEqual(new long[]{80,12}) &&
            traits.Filter("").All(x=>x.Order==null) && traits.Filter("second").Single().Id==12,
            "Keep trait order, layout and search");
        foreach (var lang in Enum.GetValues<UiLanguage>())
        {
            L.SelectLanguage(lang.ToString());
            check(EffectOrder.From("staminaCostDecreasedAtLowFocus","").Label==L.Stamina &&
                EffectOrder.From("maxHealthScalesWithMaxFocus","").Label==L.Health &&
                EffectOrder.From("criticalChanceIncreasedAtLowHealth","").Label==L.CritChance &&
                EffectOrder.From("gainBarrierOnKill","").Label==L.Defense &&
                EffectOrder.From("attackSpeedScalesWithDurability","").Label==L.AttackSpeed,
                "Localized enchantment groups in "+lang);
        }
        L.SelectLanguage(previous.ToString());
    }
}
