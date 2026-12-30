#if WICKED_HERO_LAB
using Il2CppQuantum;
using MelonLoader;
using UnityEngine;
using Input=UnityEngine.Input;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;

namespace WickedTools.UI
{
    internal sealed partial class ItemWindow
    {
        private void CheckHeroLab()
        {
            if (!Application.isFocused || StackQueue.Busy) return;
            bool run=Input.GetKeyDown(KeyCode.F6);
            if (!run && !Input.GetKeyDown(KeyCode.F5)) return;
            if (!Writable || _data.Target is not { } owner || GameView.Ready() is not { } view ||
                GameView.Verified(view) is not { } f || !StackQueue.TryHero(f,owner,out var hero) ||
                _data.Inventory.Hero is not { Details:{ } d } h) return;
            bool fixture=HeroReader.IsLab(f,hero);
            MelonLogger.Msg($"lab=hero WtLab={fixture} level={h.Level} min={d.Minimum} max={d.Maximum} points={h.Points} values={string.Join(',',h.Attributes)}");
            if (!fixture || _baseline!=null || _data.Catalog.Length==0) return;
            Switch(Tab.Hero);
            _heroPage=3;
            _dirty=true;
            var (slots,i,items)=HeroRunes.Browse(owner,-1,_data.Catalog);
            MelonLogger.Msg($"lab=runes slots={string.Join(';',slots)} selected={i} choices={items.Length} catalog={_data.Catalog.Count(x=>x.Type=="UtilityRune")}");
            if (run) StackQueue.HeroLab(owner, i>=0 && items.Length>0 && slots[i].Id==0 ?
                new RuneEdit(owner,slots,i,items[0].Id) : null);
        }
    }
}

namespace WickedTools.GameIntegration
{
    internal static partial class HeroReader
    {
        internal static bool IsLab(Frame f,EntityRef hero) =>
            RuntimeCharacterDataAPI.TryGetContents(f,hero)?.CharacterName=="WtTest" &&
            GameSaveData.Get(f)?.RealmContents?.RealmName=="WtLab";

        internal static string TestHeroLab(Frame f,LocalTarget owner,RuneEdit? test,out bool success)
        {
            success=false;
            if (!StackQueue.TryHero(f,owner,out var hero) || !IsLab(f,hero) ||
                Read(f,hero,true) is not { Details:{Alive:true} d } h ||
                !ComponentReader.Read<AttributeComponent>(f,hero,out var original)) return "Wrong fixture";
            // The level-one fixture may have no points yet. Stage a single test point and
            // restore the exact original component before the simulation tick completes.
            try
            {
                int from=Array.FindIndex(h.Attributes,v=>v>d.Minimum);
                if (from<0)
                {
                    var seed=original;
                    seed.AddToBaseCache(AttributeType.Health,1);
                    if (seed.Health!=h.Attributes[0]+1) return "Invalid seed";
                    PublishAttributes(f,hero,seed);
                    from=0;
                }
                var before=Read(f,hero,true)!;
                int to=Array.FindIndex(before.Attributes,v=>v<d.Maximum);
                if (to==from) to=(to+1)%8;
                int[] delta=new int[8];
                delta[from]=-1;
                delta[to]=1;
                var answer=Apply(f,new(owner,before,HeroAction.Redistribute,Delta:delta),out _);
                var changed=Read(f,hero,true)!;
                bool moved=HeroEdits.Matches(before,delta,changed.Attributes,changed.Points);
                MelonLogger.Msg($"lab=transfer moved={moved} before={string.Join(',',before.Attributes)} after={string.Join(',',changed.Attributes)} result={answer}");
                if (moved)
                {
                    delta[from]=0;
                    delta[to]=-1;
                    var refund=Apply(f,new(owner,changed,HeroAction.Redistribute,Delta:delta),out _);
                    var after=Read(f,hero,true)!;
                    MelonLogger.Msg($"lab=refund exact={HeroEdits.Matches(changed,delta,after.Attributes,after.Points)} free={after.Points} result={refund}");
                }
            }
            finally
            {
                PublishAttributes(f,hero,original);
                if (Read(f,hero,true) is not { } restored || !h.SameBudget(restored))
                    throw new InvalidOperationException("Attribute restoration failed");
                MelonLogger.Msg("lab=attributes restored=True");
            }
            if (test==null || test.Before[test.Index].Id!=0 || !test.Matches(owner,HeroRunes.Read(f,hero))) return "No empty compatible slot";
            try
            {
                string result=HeroRunes.Apply(f,test,out success);
                MelonLogger.Msg($"lab=install verified={test.Confirmed(HeroRunes.Read(f,hero))} result={result}");
            }
            finally
            {
                if (RunesAPI.Utility.HasRune(f,hero,test.Index)) RunesAPI.Utility.ClearSlot(f,hero,test.Index);
                MelonLogger.Msg($"lab=runes restored={test.Before.SequenceEqual(HeroRunes.Read(f,hero))}");
            }
            return "WtLab";
        }
    }
}
#endif
