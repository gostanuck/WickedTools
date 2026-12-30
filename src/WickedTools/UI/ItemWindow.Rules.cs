using Il2CppPhoton.Deterministic;
using WickedTools.Core;
using WickedTools.GameIntegration;

namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    private int _ruleGroup;
    private static string RuleName(int index) => index switch
    {
        0 => L.Xp, 1 => L.Harvest, 2 => L.Crafting, 3 => L.Health, 4 => L.Stamina, _ => L.Wear
    };
    private static string EffectName(Effect effect) => effect switch
    {
        Effect.Experience => L.Xp, Effect.Resources => L.Harvest, Effect.Crafting => L.Ingredients,
        Effect.Damage => L.IncomingDamage, Effect.Healing => L.Healing, Effect.Cost => L.StaminaCost,
        Effect.Recovery => L.Recovery, Effect.Wear => L.Wear, _ => effect.ToString()
    };
    private static readonly int[] PercentPresets = { 100,75,50,25,0 };
    private static readonly int[] GainPresets = { 100,200,300,500,1000 };
    private static readonly int[] RegenPresets = { 0,100,200,300,500 };

    private static string RateText(Effect effect,int rate) => effect is Effect.Experience or Effect.Resources
        or Effect.Healing or Effect.Recovery ? $"×{rate/100d:0.##}" : $"{rate}%";

    private void Setting(int y,Effect effect,int value,int min,int max,int step,int[] options,Action<int> set)
    {
        bool present=Gameplay.Available(effect);
        Box(270,y,727,148,Surface,Border);
        Label(291,y+12,336,EffectName(effect),Ink,18,42);
        if (Repeat(741,y+15,43,37,"−",present && value>min)) set(value-step);
        Label(785,y+14,141,RateText(effect,value),Paper,21,39,true);
        if (Repeat(927,y+15,43,37,"+",present && value<max)) set(value+step);
        for (int i=0;i<options.Length;i++)
        {
            int option=options[i];
            if (Button(291+i*138,y+63,126,36,RateText(effect,option),option==value,present)) set(option);
        }
        if (!present) WarningLabel(292,y+109,680,L.DisableGroup,Accent,14);
        else Label(292,y+109,680,!Gameplay.Enabled(_data.Target) || !_prefs.Applied.Needs(effect)
            ? L.Inactive : EventText(effect),Muted,14);
    }

    private string EventText(Effect effect)
    {
        static string Fp(long raw) => new FP { RawValue=raw }.AsDouble.ToString("0.###");
        var e=Gameplay.Events(_data.Target);
        if (effect==Effect.Experience) return e.XpCount==0 ? L.WaitingReward :
            $"{L.Rewards}   {e.XpCount}      {L.LastReward}   {Fp(e.XpBefore)} → {Fp(e.XpAfter)} {L.XpUnit}";
        if (effect==Effect.Wear) return e.WearCount==0 ? L.WaitingWear :
            $"{L.Events}   {e.WearCount}     {L.Total}   {e.WearBefore} → {e.WearAfter}     #{e.LastItem.Index}   {e.LastLoss} → {e.LastApplied}";
        var s=Gameplay.Sample(_data.Target,effect);
        if (s.Calls==0) return effect==Effect.Resources ? L.WaitingBonus : L.WaitingCalculation;
        return effect switch
        {
            Effect.Resources => $"{L.BonusCount}   {s.Calls}     {L.LastHarvest}   {s.Before} → {s.After}",
            Effect.Crafting => $"{L.RecipeCount}   {s.Calls}     {L.IngredientsTotal}   {s.Before} → {s.After}",
            _ => $"{L.Calculations}   {s.Calls}     {L.Last}   {Fp(s.Before)} → {Fp(s.After)}"
        };
    }

    private void Override(int y,string title,string type,int value,Action<int> set)
    {
        int applied=Gameplay.Enabled(_data.Target) ? _prefs.Applied.Multiplier(type) : 1;
        Label(291,y,230,title,Ink,15,37);
        Label(520,y,96,$"×{applied} → ×{_rules.Multiplier(type)}",Muted,14,37,true);
        if (Button(620,y,102,35,L.Global,value==0)) set(0);
        int current=value==0 ? _rules.Harvest : value;
        if (Repeat(741,y,43,35,"−",current>1)) set(current-1);
        Label(785,y,141,$"×{(value==0 ? _rules.Harvest : value)}",value==0 ? Muted : Paper,18,35,true);
        if (Repeat(927,y,43,35,"+",current<10)) set(current+1);
    }

    private void DrawRules()
    {
        Fill(245,BodyTop,1,BodyHeight,Border);
        Fill(1024,BodyTop,1,BodyHeight,Border);
        bool active=Gameplay.Enabled(_data.Target);
        var applied=_prefs.Applied;
        Label(20,151,207,L.RulesTitle,Muted,14);
        if (Button(18,196,208,45,_rules.Master ? $"{L.Global}  ·  {L.On}" : $"{L.Global}  ·  {L.Off}",_rules.Master))
            _rules=_rules with { Master=!_rules.Master };
        var enabled=new[] { _rules.Experience,_rules.Resources,_rules.Crafting,_rules.Health,_rules.Stamina,_rules.Wear };
        static UnityEngine.Rect Area(int i)=>new(18,267+i*54,208,45);
        if (_ui.Clicked || _command==PadKey.Accept)
            for (int i=0;i<enabled.Length;i++)
                if (PressedBeforePaint(Area(i),RuleName(i))) _ruleGroup=i;
        for (int i=0;i<enabled.Length;i++)
        {
            int y=267+i*54;
            PaintPageButton(Area(i),RuleName(i),i==_ruleGroup);
            if (enabled[i]) Fill(207,y+20,6,6,_rules.Master ? Safe : Muted);
        }
        Label(20,615,208,active ? L.RulesApplied : L.RulesInactive,active ? Safe : Muted,15,44);
        WarningLabel(20,667,206,L.Reapply,Muted,15,108);
        Label(271,154,487,RuleName(_ruleGroup),Paper,27,47,false,true);
        bool on=enabled[_ruleGroup];
        if (Button(821,157,176,42,on ? L.Enabled : L.Disabled,on))
            _rules=_ruleGroup switch
            {
                0=>_rules with { Experience=!on }, 1=>_rules with { Resources=!on },
                2=>_rules with { Crafting=!on }, 3=>_rules with { Health=!on },
                4=>_rules with { Stamina=!on }, _=>_rules with { Wear=!on }
            };
        string detail;
        switch (_ruleGroup)
        {
            case 0:
                Setting(226,Effect.Experience,(int)(_rules.Xp*100),0,1000,25,GainPresets,v=>_rules=_rules with { Xp=v/100d });
                detail=L.ExperienceHint;
                break;
            case 1:
                Setting(226,Effect.Resources,_rules.Harvest*100,100,1000,100,GainPresets,v=>_rules=_rules with { Harvest=v/100 });
                Override(397,L.Materials,"Resources",_rules.Materials,v=>_rules=_rules with { Materials=v });
                Override(448,L.Ingredients,"Ingredients",_rules.Ingredients,v=>_rules=_rules with { Ingredients=v });
                Override(499,L.HighQuality,"HighQualityResources",_rules.Rare,v=>_rules=_rules with { Rare=v });
                detail=L.HarvestHint;
                break;
            case 2:
                Setting(226,Effect.Crafting,_rules.Price,5,100,5,new[] {100,75,50,25,5},v=>_rules=_rules with { Price=v });
                Label(291,397,674,$"{L.Example}     7 → {_rules.Reagent(7)}",Accent,17,45);
                detail=L.CraftingHint;
                break;
            case 3:
                Setting(226,Effect.Damage,_rules.Damage,0,200,5,PercentPresets,v=>_rules=_rules with { Damage=v });
                Setting(392,Effect.Healing,_rules.Healing,0,500,25,RegenPresets,v=>_rules=_rules with { Healing=v });
                detail=L.DamageHint;
                break;
            case 4:
                Setting(226,Effect.Cost,_rules.Cost,0,100,5,PercentPresets,v=>_rules=_rules with { Cost=v });
                Setting(392,Effect.Recovery,_rules.Recovery,0,500,25,RegenPresets,v=>_rules=_rules with { Recovery=v });
                detail=L.StaminaHint;
                break;
            default:
                Setting(226,Effect.Wear,_rules.WearPercent,0,100,5,PercentPresets,v=>_rules=_rules with { WearPercent=v });
                detail=L.WearHint;
                break;
        }
        Fill(270,571,727,1,Border);
        Label(272,589,722,L.Scope,Accent,13);
        Label(272,621,719,detail,Ink,16,91);
        Label(272,724,719,L.CountersHint,Muted,14,54);
        Label(1047,154,289,$"{L.Now}     →     {L.AfterApply}",Muted,13);
        var before=active ? applied : new Rules();
        foreach (var effect in Enum.GetValues<Effect>())
        {
            int y=200+(int)effect*35;
            Label(1047,y,148,EffectName(effect),Muted,14);
            Label(1194,y,151,$"{RateText(effect,before.Rate(effect))}  →  {RateText(effect,_rules.Rate(effect))}",
                before.Rate(effect)==_rules.Rate(effect) ? Ink : Accent,14,28,true);
        }
        if (_data.Target==null) WarningLabel(1047,487,287,L.SoloRequired,Muted,14,55);
        else if (!_rules.Master) WarningLabel(1047,487,287,L.MasterOff,Muted,14,55);
        else if (!Enum.GetValues<Effect>().Any(_rules.Needs)) Label(1047,487,287,L.Neutral,Muted,14,55);
        else WarningLabel(1047,487,287,L.CheckRules,Muted,14,55);
        if (active && Button(1047,544,287,41,L.DisableNow))
        {
            Gameplay.Clear();
            Notify(L.RulesOff, NoticeKind.Success);
        }
        if (Button(1047,601,287,41,L.Defaults)) _rules=new();
        if (Button(1047,663,287,48,L.ApplySettings,false,Writable && _rules.Valid,true))
        {
            if (Gameplay.Apply(_data.Target,_rules))
            {
                Notify(_rules.Master ? L.SettingsApplied : L.DisabledRules, NoticeKind.Success);
                Save(_prefs with { Settings=_rules });
            }
            else Fail(L.RuleFailure);
        }
        if (Button(1047,726,287,41,L.DiscardChanges)) _rules=applied;
    }
}
