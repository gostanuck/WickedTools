using UnityEngine;
using WickedTools.Core;
using WickedTools.GameIntegration;
using WickedTools.Inventory;
namespace WickedTools.UI;

internal sealed partial class ItemWindow
{
    internal static void SelfTest()
    {
        int count=0;
        void Check(bool value,string label)
        {
            if(!value)throw new Exception(label);
            count++;
        }
        var ringRolls=SelectItemEffects(
            new Items.ItemEffect[]{new(31,"Выносливость −5%",false),new(30,"Здоровье +5–10%")},
            new Items.ItemEffect[]{new(30,"Здоровье +8%"),new(31,L.NoBonus,Quality:60,Pending:true)});
        Check(ringRolls.Length==2 && ringRolls[0].Text=="Здоровье +8%" &&
            ringRolls[1] is { Text:"Выносливость −5%", Beneficial:false, Quality:60, Pending:false },
            "Match missing ring effects by ID while preserving known values and quality");
        var replaced=SelectItemEffects(new Items.ItemEffect[]{new(32,"old")},
            new Items.ItemEffect[]{new(35,"trait",FromTraitOrGem:true),new(36,"new")});
        Check(replaced.Select(e=>e.Icon).SequenceEqual(new long[]{36,35}),
            "Do not restore a replaced effect when displaying a modified unique item");
        var repeated=new Items.ItemEffect[]{new(32,"Урон +11%"),new(32,"Урон +14%")};
        Check(InstalledEffect(new EffectText("Урон +10–15%",true,"damage"),repeated,1,32).Text=="Урон +14%",
            "Match the quality of the selected slot when two enchantments have the same ID");
        foreach (var scene in new[]{"Spawn","Inventory","Editor"})
        {
            using var sample=new ItemWindow();
            sample.Scene(scene,100);
            var ring=sample._data.Catalog.Single(r=>r.Type=="Ring");
            var labels=sample.Canvas.Labels;
            labels.Clear();
            sample.Tooltip(ring);
            sample._hoverAt=0;
            sample.Tooltip(ring);
            string bonus=scene=="Spawn" ? "Здоровье +5–10%" : "Здоровье +8%";
            Check(labels.Count(s=>s.StartsWith("Здоровье +"))==1 && labels.Contains(bonus) &&
                labels.Count(s=>s=="Выносливость −5%")==1 && !labels.Contains(L.NoFixedEffects),
                scene+" shows each ring effect once with the correct range or roll");
            Check(labels.IndexOf(bonus)<labels.IndexOf("Предмет из тестового каталога."),scene+" ring effects before lore");
            labels.Clear();
            var empty=ring with {Id=9999};
            sample.Tooltip(empty);
            sample._hoverAt=0;
            sample.Tooltip(empty);
            Check(labels.Contains(L.NoFixedEffects),scene+" ring without fixed enchantments");
            void ShowTooltip(ItemRow item)
            {
                labels.Clear();
                sample.ForgetHover();
                sample.Tooltip(item);
                sample._hoverAt=0;
                sample.Tooltip(item);
            }
            sample.Canvas.DrawnIcons.Clear();
            ShowTooltip(ring with {SpawnRestriction=L.LockedItem});
            Check(labels.Contains(L.LockedItem)==(scene=="Spawn") &&
                sample.Canvas.DrawnIcons.Count(name=>name=="warning")==(scene=="Spawn" ? 1 : 0),
                scene+" restriction text and warning icon appear together in the catalog tooltip");
            sample.Canvas.DrawnIcons.Clear();
            ShowTooltip(ring with {SpawnRestriction=null});
            Check(!sample.Canvas.DrawnIcons.Contains("warning"),scene+" no warning on unrestricted tooltip");
            var weapon=ring with { Id=9001,Type="OneHandedWeapon",Rarity="Gold",Sheet=null };
            ShowTooltip(weapon);
            Check(labels.Count(s=>s.StartsWith("Урон +"))==1 &&
                labels.Contains(scene=="Spawn" ? "Урон +10–15%" : "Урон +13%") &&
                labels.Count(s=>s=="Скорость −3%")==1 && !labels.Contains(L.NoBonus),
                scene+" gold weapon with a missing drawback description");
            var armor=ring with { Id=9002,Type="BodyArmor",IsUnique=true,Rarity="Purple",Sheet=null };
            ShowTooltip(armor);
            Check(labels.Count(s=>s=="Броня +12%")==1 && labels.Contains("Камень +4%")==(scene!="Spawn"),
                scene+" non-gold unique armor retains fixed effects with a socketed gem");
            ShowTooltip(armor with {IsUnique=false,Instance=null});
            Check(!labels.Contains("Броня +12%") && !labels.Contains(L.NoFixedEffects),
                scene+" ordinary gear does not display unique defaults");
            if (scene=="Editor")
            {
                labels.Clear();
                sample.ResetGear();
                sample._section=1;
                sample.DrawEditor(weapon with {Instance=null});
                Check(labels.Contains("Урон +10–15%") && labels.Contains("Скорость −3%"),
                    "Saved unique weapon shows enchantments without a live editor sheet");
            }
        }
        foreach (var scene in new[]{"Editor-ring","Editor-ringEffects"})
        {
            using var sample=new ItemWindow();
            sample.Scene(scene,100);
            var labels=sample.Canvas.Labels;
            Check(labels.Contains(L.Overview) && labels.Contains(L.Enchantments) &&
                labels.Any(s=>s.Contains("Здоровье +8%")) && labels.Any(s=>s.Contains("Выносливость −5%")) &&
                !labels.Any(s=>s.Contains("Здоровье +5–10%")) && labels.Contains("Предмет из тестового каталога."),
                scene+" shows the selected ring without hovering");
            Check(labels.Any(s=>s.Contains(L.Quality) && s.Contains("60%"))==(scene=="Editor-ringEffects"),
                scene+" separates roll quality from bonus");
            Check(sample.Canvas.Overflow==0,scene+" text fits");
            var saved=sample.List.Selected! with {Instance=null};
            Check(sample.EffectDetails(saved).Effects[0].Text=="Здоровье +5–10%",scene+" definition fallback");
            Check(sample.EffectDetails(saved with {Id=9999}).Effects.Single().Text==L.NoFixedEffects,
                scene+" ring without enchantments");
        }
        using (var sample=new ItemWindow())
        {
            sample.Scene("Editor",100);
            var weapon=sample.List.Rows.Single(r=>r.Type=="TwoHandedWeapon");
            var labels=sample.Canvas.Labels;
            Check(labels.Contains(L.Overview) && labels.Any(s=>s.Contains("+20% к запасу здоровья")) &&
                labels.Contains(L.FullRepair),"ordinary weapon shows enchantment from sheet alongside repair");
            labels.Clear();
            sample._section=1;
            sample.DrawEditor(weapon);
            sample.Details(weapon);
            Check(labels.Contains("+20% к запасу здоровья") && labels.Any(s=>s.Contains("Предмет из тестового каталога.")) &&
                labels.Any(s=>s.Contains(L.Quality) && s.Contains("48%")),"editable weapon includes effect, description and quality");
            var armor=weapon with {Id=9010,Type="BodyArmor",Rarity="Purple",Sheet=null,Repair=null,
                Effects=new[]{"raw enchantment name"}};
            sample.ResetGear();
            foreach (int section in new[]{0,1})
            {
                labels.Clear();
                sample._section=section;
                sample.DrawEditor(armor);
                Check(labels.Any(s=>s.Contains("Урон огнём +7%")) && labels.Any(s=>s.Contains("Защита −4%")) &&
                    !labels.Contains("raw enchantment name") && labels.Contains("Предмет из тестового каталога."),
                    "ordinary cursed armor uses live descriptions on both tabs");
                Check(labels.Any(s=>s.Contains(L.Quality) && s.Contains("72%"))==(section==1),
                    "quality appears only in enchantment details");
            }
            labels.Clear();
            sample.DrawEditor(armor with {Id=9012,Effects=null});
            Check(!labels.Contains(L.Enchantments) && !labels.Contains(L.NoFixedEffects),
                "unenchanted read-only item keeps its original overview");
            var longText=new string('я',119)+"🌙"+new string('я',123);
            var chunks=EffectTextPages(new[]{longText},120);
            Check(chunks.All(p=>p.Length<=120 && !char.IsHighSurrogate(p[^1])) && string.Concat(chunks)==longText,
                "long sidebar text retains all characters across pages");
        }
        CaptureChecks.Run(Check);
        Check(System.Runtime.InteropServices.Marshal.SizeOf<XInputPad.State>()==16,"XInput state layout");
        Check(XInputPad.Decode(new(){Buttons=0x93c9,LT=101,RT=100,X=-32768,Y=16384,RX=8192,RY=-16384})==
            new PadFrame(PadType.Xbox,PadKey.Up|PadKey.Right|PadKey.L3|PadKey.R3|PadKey.PreviousTab|
                PadKey.NextTab|PadKey.Accept|PadKey.Next|PadKey.Decrease,-1,.5f,.25f,-.5f),"XInput sticks and buttons");
        Check(XInputPad.Decode(new(){Buttons=0x6036,RT=255}).Keys==
            (PadKey.Down|PadKey.Left|PadKey.Back|PadKey.Previous|PadKey.Increase),"XInput ignores start and select");
        var pad=new Controller();
        PadKey Read(long now,PadKey key=0,float x=0,float y=0,PadType type=PadType.Xbox)=>
            pad.Read(new(type,key,x,y),now,35,120);
        Check(Read(0,PadKey.Accept)==0,"ignore held on connect");
        Check(Read(1,x:.17f)==0,"drift");
        Check(Read(10,x:.9f,y:.5f)==PadKey.Right && Read(399,x:.9f)==0,"initial delay and dominant axis");
        Check(Read(400,x:.9f)==PadKey.Right && Read(519,x:.9f)==0 && Read(520,x:.9f)==PadKey.Right,"repeat");
        Check(Read(521,PadKey.Accept)==PadKey.Accept && Read(950,PadKey.Accept)==0,"accept edge only");
        Read(951);
        Check(Read(952,PadKey.Accept)==PadKey.Accept,"fast press");
        Read(953);
        Check(Read(954,PadKey.Accept|PadKey.Back)==PadKey.Back,"cancel priority");
        Check(Read(955,type:PadType.None)==0 && !pad.Held && Read(956,PadKey.NextTab)==0,"disconnect/reconnect");
        Read(957);
        var chord=PadKey.L3|PadKey.R3;
        Check(Read(960,chord)==0 && Read(1609,chord)==0 && Read(1610,chord)==PadKey.Open && Read(3000,chord)==0,"open once");
        Check(Preferences.Parse(new Preferences(Deadzone:1,RepeatMs:600).Export()) is {Deadzone:20,RepeatMs:300},"preference limits");
        Check(Preferences.Parse("{\"Scale\":75}") is {Scale:75,Controller:true,Hints:true,Deadzone:35,BlurBackground:true},"old settings");
        Check(!Preferences.Parse(new Preferences(BlurBackground:false).Export()).BlurBackground,"save blur preference");
        using var w=new ItemWindow();
        void Frame(PadKey key=0,PadType type=PadType.Xbox)
        {
            PadInput.Injected=new PadFrame(type,key); w.Tick();
        }
        void Tap(PadKey key){Frame(key); Frame();}
        void Go(Func<Target,bool> predicate)
        {
            Check(w._targets.Any(predicate),"control missing "+w._tab+" "+string.Join(",",w._targets.Select(t=>t.Name)));
            for(int i=0;i<=w._targets.Count;i++)
            {
                if(w._current is {} t && predicate(t))return;
                Tap(PadKey.Next);
            }
            throw new Exception("unreachable control");
        }
        void At(int x,int y)=>Go(t=>t.Area.x==x && t.Area.y==y);
        void Key(KeyCode k){Input.Down.Add(k);Frame();Frame();}
        Frame(); Frame();
        Check(w._current?.Role==Role.Item,"initial focus");
        Check(w.Canvas.DrawnIcons.Contains("logo") && w.Canvas.DrawnIcons.Contains("settings") &&
            w.Canvas.DrawnIcons.Contains("close") && w.Canvas.Labels.Contains(L.Settings) &&
            w._targets.Any(t=>t.Name==L.Settings && t.Area.y<TabsTop),
            "header has the brand, settings caption and action, and close icon");
        int paints=w.Canvas.Paints;
        Frame(); Frame();
        Check(w.Canvas.Paints==paints,"idle redraw");
        var origin=w._current!.Value;
        Input.Point=new(3,4);
        PadInput.Injected=XInputPad.Decode(new(){X=30000});
        w.Tick();
        Check(w._navigating && w._current?.X>origin.X && w._current?.Y==origin.Y,"stick wins over simultaneous cursor movement");
        Frame();
        Tap(PadKey.Down); Check(w._current?.Y>origin.Y,"down");
        Tap(PadKey.Left);Check(w._current?.X==origin.X,"left");
        Tap(PadKey.Up);Check(w._current==origin,"up");
        Tap(PadKey.Next);Tap(PadKey.Previous);Check(w._current==origin,"sequential");
        Tap(PadKey.ScrollDown);Check(w.List.Page==1,"page scroll");
        Tap(PadKey.ScrollUp);Check(w.List.Page==0,"page scroll back");
        At(228,200);
        var opener=w._current;
        Tap(PadKey.Accept);
        Check(w._popup!=null && w._targets.Count==0,"popup traps focus");
        Tap(PadKey.NextTab);Check(w._tab==Tab.Spawn,"no background tab");
        for(int i=0;i<11;i++)Tap(PadKey.Down);
        Check(w._popup is {Cursor:11,First:>0},"option auto-scroll");
        Tap(PadKey.Back);
        Check(w._popup==null && w.List.Type==null && w._current==opener,"cancel restores opener");
        Tap(PadKey.Accept);Tap(PadKey.Down);Tap(PadKey.Accept);
        Check(w.List.Type!=null && w._popup==null && w._current?.Area==opener?.Area,"accept dropdown");
        At(919,148);Tap(PadKey.Accept);
        Go(t=>t.Role==Role.Item && t.Name=="1005");Tap(PadKey.Accept);
        Go(t=>t.Name==L.AddToInventory);Tap(PadKey.Accept);
        Check(w._story!=null && w._targets.Count==2 && w._current?.Name==L.CancelAction,"safe story entry");
        Tap(PadKey.NextTab);Tap(PadKey.Back);
        Check(w._story==null && w._current?.Name==L.AddToInventory && !StackQueue.Busy,"cancel story");
        Tap(PadKey.Accept);Tap(PadKey.Right);Tap(PadKey.Accept);
        Check(StackQueue.Busy && w._story==null,"confirm story");
        Check(w.Canvas.Layout.Single(l=>l.Text==L.Awaiting).Area.y>=805 && w._shakeUntil==0,
            "waiting for confirmation stays in footer without motion");
        System.Threading.Thread.Sleep(370);Frame();
        Check(w._notice?.Text.Contains("принят")==true,"mock response");
        var successLabel=w.Canvas.Layout.Single(l=>l.Text==w._notice?.Text);
        Check(w._notice?.Kind==NoticeKind.Success && w._shakeUntil==0,"success leaves panel still");
        Check(w.Canvas.Layout.Single(l=>l.Text=="✓" && l.Area.y>=805).Tint.a==successLabel.Tint.a,
            "check mark and success text fade together");
        Check(successLabel.Area.y>=805 && successLabel.Tint.g>successLabel.Tint.r &&
            successLabel.Tint.g>successLabel.Tint.b && w.Canvas.Layout.Any(l=>l.Text=="✓" && l.Area.y>=805),
            "success appears once in green with a check mark in the footer");
        Check(w.Canvas.Layout.Any(l=>l.Right && l.Area.x+l.Area.width==RightEdge && l.Text.EndsWith(L.CloseMenu)),
            "close hint remains visible during success");
        StackQueue.Fail=true;
        StackQueue.Spawn(default,1,"1");
        System.Threading.Thread.Sleep(370);Frame();
        Check(w._notice?.Text.Contains("ошибка")==true,"mock failure");
        Check(w._notice?.Kind==NoticeKind.Failure && w.Canvas.Layout.Single(l=>l.Text==w._notice?.Text).Area.y>=805,
            "queued failure appears once in footer");
        Check(w.Canvas.Layout.Any(l=>l.Right && l.Area.x+l.Area.width==RightEdge && l.Text.EndsWith(L.CloseMenu)),
            "gamepad close hint remains right aligned during errors");
        long end=w._shakeUntil;
        Check(end>0 && w.ShakeOffset(end-230)>6 && w.ShakeOffset(end-190)<-5 &&
            w.ShakeOffset(end)==0,"panel shakes both ways and settles");
        Frame();
        Check(w._shakeUntil==end,"no repeated shake on redraw");
        w.UpdateNotice(w._notice!.Value.Until);
        Frame();
        Check(w._notice==null && w.Canvas.Labels.Any(s=>s.Contains(L.PadTabs)),"navigation returns after error");
        foreach (var (kind,duration) in new[] { (NoticeKind.Success,3000), (NoticeKind.Failure,5000) })
        {
            var timed=new Notice("test",kind,10000);
            Check(timed.Until==timed.Started+duration,"lifetime including fades "+kind);
            Check(timed.Opacity(timed.Started,false)==0 && timed.Opacity(timed.Started+80,false)==.5f &&
                timed.Opacity(timed.Started+160,false)==1,"fade in "+kind);
            Check(timed.Opacity(timed.Until-240,false)==1 && timed.Opacity(timed.Until-120,false)==.5f &&
                timed.Opacity(timed.Until,false)==0,"fade out "+kind);
            Check(timed.Opacity(timed.Started,true)==1 && timed.Opacity(timed.Until-1,true)==1 &&
                timed.Opacity(timed.Until,true)==0,"reduced motion keeps the same lifetime "+kind);
        }
        using (var feedback=new ItemWindow())
        {
            feedback._prefs=feedback._prefs with {ReducedMotion=false};
            feedback.Notify(L.SettingsApplied,NoticeKind.Success);
            long start=feedback._notice!.Value.Started;
            feedback._dirty=false;
            feedback.UpdateNotice(start+80);
            Check(feedback._dirty,"fade in requests a frame without input");
            feedback._drawnOpacity=1;
            feedback._dirty=false;
            feedback.UpdateNotice(start+1000);
            Check(!feedback._dirty,"fully visible notice needs no extra redraw");
            feedback.UpdateNotice(start+2880);
            Check(feedback._dirty,"fade out requests a frame without input");
            feedback.UpdateNotice(start+3000);
            Check(feedback.ActiveNotice==null,"success expires after three seconds");
            feedback.BindingFailed(L.SystemKey);
            long bindingStart=feedback._bindingError!.Value.Started;
            feedback.UpdateNotice(bindingStart+4999);
            Check(feedback.ActiveNotice?.Text==L.SystemKey,"binding error remains during fade out");
            feedback.UpdateNotice(bindingStart+5000);
            Check(feedback.ActiveNotice==null,"binding error expires after five seconds");
        }
        StackQueue.Fail=false;
        Tap(PadKey.NextTab);
        Check(w._tab==Tab.Editor && w._current?.Role==Role.Item,"next tab");
        At(520,263);Tap(PadKey.Accept);
        Go(t=>t.Role==Role.Slider);
        Tap(PadKey.Right);Check(w.SlotDraft(0)?.Percent==49,"slider single");
        Tap(PadKey.Increase);Check(w.SlotDraft(0)?.Percent==59,"slider fast");
        Tap(PadKey.Decrease);Tap(PadKey.Left);Check(w._draft==null,"slider reverse");
        At(797,315);Tap(PadKey.Accept);
        Check(w._picker!=null && w._targets.All(t=>t.Area.x>=354 && t.Area.x<1024),"effect scope");
        Tap(PadKey.Back);Check(w._picker==null && w._current?.Name==L.AddEffect,"picker restore");
        Tap(PadKey.NextTab);
        Check(w._targets.Count(t=>t.Area.y==298 && t.Area.height==44 &&
            (t.Area.x==287 || t.Area.x==508 || t.Area.x==560))==3,"aligned hero controls");
        At(560,298);Tap(PadKey.Accept);
        Check(w._delta[0]==1 && w.Canvas.Labels.Contains("120 → 125"),"hero health preview");
        At(560,610);Tap(PadKey.Accept);
        Check(w.Canvas.Labels.Contains("41 / 68 → 41 / 70") && w.Canvas.Labels.Any(s=>
            s.Contains("Тяжёлый") && s.Contains("Средний")),"hero load transition");
        At(560,402);Tap(PadKey.Accept);
        Check(w.Canvas.Labels.Contains("36 → 38") && w.Canvas.Labels.Any(s=>s.Contains("Сила 12 → 13")),
            "equipped weapon scaling");
        Tap(PadKey.ScrollDown);
        Check(w.Canvas.Labels.Contains("Щит дозорного"),"next scaling item");
        Tap(PadKey.ScrollUp);
        Check(w.Canvas.Labels.Contains("36 → 38"),"previous scaling item");
        At(508,402);Tap(PadKey.Accept);
        At(508,610);Tap(PadKey.Accept);
        Check(w.Canvas.Labels.Contains("41 / 68") && w.Canvas.Labels.Contains("36"),"undo weapon and load changes");
        Check(new LoadReading(105,100,LoadClass.Encumbered) is { Fill:1,Ratio:>1 } &&
            new LoadReading(0,100,LoadClass.Light).Fill==0,"clamp load bar only");
        At(1048,681);Tap(PadKey.Accept);
        Check(w._heroConfirm && w._current?.Name==L.Cancel && w._targets.Count==2,"hero confirmation");
        Tap(PadKey.Back);Check(!w._heroConfirm && w._delta[0]==1,"keep draft");
        Tap(PadKey.NextTab);
        At(18,196);Tap(PadKey.Accept);
        Check(w._rules.Master,"toggle");
        Tap(PadKey.PreviousTab);Check(w._tab==Tab.Hero,"previous tab");
        Tap(PadKey.NextTab);Tap(PadKey.NextTab);
        Go(t=>t.Name==L.Removal);Tap(PadKey.Accept);Go(t=>t.Role==Role.Mark);Tap(PadKey.Accept);
        Check(w._removals.Count==1,"mark independently");
        Go(t=>t.Name==L.Review);Tap(PadKey.Accept);
        Check(w._review!=null && w._targets.Count==2,"discard scope");
        Tap(PadKey.Back);Check(w._review==null && w._current?.Name==L.Review,"discard restore");
        Tap(PadKey.Back);Check(!w._data.InspectDiscard && w.Open,"discard exit");
        Tap(PadKey.NextTab);
        Check(w._tab==Tab.Projects && w.Canvas.Labels.Contains(L.Contributed) &&
            w.Canvas.Labels.Contains(L.InStorage) && w.Canvas.Labels.Contains($"{L.OnlyMissing}  ×2"),
            "contributions, bag and shared chest materials counted once");
        var stored=w._data.ProjectStorage;
        w._data.ProjectStorage=null; w._dirty=true; Frame();
        Check(w.Canvas.Labels.Contains(L.StorageUnavailable) && w._targets.All(t=>!t.Name.StartsWith(L.OnlyMissing)),
            "a failed storage read never authorizes a grant");
        w._data.ProjectStorage=stored; w._dirty=true; Frame();
        Check(w.Canvas.Labels.Contains($"{L.Projects}   ·   2") &&
            w._targets.All(t=>!t.Name.Contains("Мост") && !t.Name.Contains("Башня")),
            "hide completed and building projects before counting");
        Go(t=>t.Name=="Мастерская");Tap(PadKey.Accept);
        Check(w.Canvas.Labels.Contains(L.EnoughMaterials),"single project covered by bag and chest");
        void FinishStage(long activity)
        {
            w._data.CompletedStages.Add(activity);
            w._dirty=true;
            Frame();
        }
        FinishStage(12);
        Check(w._projectActivity==null && w._buildingLevel==1 && w._targets.All(t=>t.Name!="Мастерская") &&
            w.Canvas.Labels.Contains($"{L.Projects}   ·   1"),"removed selection returns to remaining projects");
        FinishStage(11);
        Check(w._buildingLevel==2 && w._targets.All(t=>t.Name!=$"{L.Level}  1") &&
            w.Canvas.Labels.Contains($"{L.OnlyMissing}  ×6"),"skip fully supplied level and retain stage number");
        FinishStage(13);
        Check(w._builder==Builder.Seneschal && w._targets.All(t=>t.Name!=L.BuilderName(Builder.Danos)),
            "hide empty builder and select remaining one");
        Check(w.Canvas.Labels.Contains(L.EnoughMaterials) && w.Canvas.Labels.Contains("20 / 99") &&
            w._targets.All(t=>!t.Name.StartsWith(L.CreditBalance)),"no credit for funded Seneschal costs");
        w._data.ProjectStorage=null; w._data.SeneschalBalance=new CrucibleBalance(7,99); w._dirty=true; Frame();
        Check(w.Canvas.Labels.Contains($"{L.CreditBalance}  ×13") && !w.Canvas.Labels.Contains(L.InStorage) &&
            !w.Canvas.Labels.Contains(L.InBag),"Seneschal uses currency without chest or inventory counts");
        w._data.SeneschalBalance=null; w._dirty=true; Frame();
        Check(w.Canvas.Labels.Contains(L.CharacterUnavailable) &&
            w._targets.All(t=>!t.Name.StartsWith(L.CreditBalance) && !t.Name.StartsWith(L.OnlyMissing)),
            "unavailable balance blocks both credit and physical item fallback");
        w._data.ProjectStorage=stored; w._data.SeneschalBalance=new CrucibleBalance(20,99);
        FinishStage(14);
        Check(w._tab==Tab.Projects && w.Canvas.Labels.Contains(L.UnderConstruction) &&
            w._targets.All(t=>t.Area.y<BodyTop),"wait for final construction without offering more grants");
        w._data.CompletedRealm=true; w._data.Refresh(); Frame();
        Check(w._tab==Tab.Inventory && w._targets.All(t=>t.Role!=Role.Tab || t.Name!=L.Construction),
            "last completion closes and hides the construction tab");
        w.Switch(Tab.Projects); Check(w._tab==Tab.Inventory,"hidden tab rejects shortcuts");
        Tap(PadKey.NextTab); Check(w._tab==Tab.Settings,"skip hidden tab forward");
        Tap(PadKey.PreviousTab); Check(w._tab==Tab.Inventory,"skip hidden tab backward");
        w._data.CompletedStages.Clear();
        w._data.CompletedRealm=false; w._data.Refresh(); Frame();
        Tap(PadKey.NextTab); Check(w._tab==Tab.Projects,"unfinished realm restores the construction tab");
        Tap(PadKey.NextTab);Check(w._tab==Tab.Settings,"settings");
        At(664,151);Tap(PadKey.Accept);
        Check(w._controllerSettings && w._targets.All(t=>t.Area.y!=226),"no self disable");
        At(924,374);Tap(PadKey.Accept);Check(w._prefs.Deadzone==40,"save deadzone");
        At(706,670);Tap(PadKey.Accept);Check(!w.BlurBackground,"disable blur");
        Tap(PadKey.Accept);Check(w.BlurBackground,"restore blur");
        Tap(PadKey.Back);Check(!w._controllerSettings && w._current?.Name==L.PadSettings,"settings back");
        At(256,263);Tap(PadKey.Accept);Tap(PadKey.Right);Tap(PadKey.Accept);
        Check(w._editedKeys.Menu=="F11" && w._keys.Menu=="F10","controller binding draft");
        Key(KeyCode.Tab);Check(w._device==PadType.None && w._navigating,"keyboard handoff");
        Input.Point=new(270,270);Frame();Check(!w._navigating,"mouse handoff");
        Tap(PadKey.NextTab);Check(w._device==PadType.Xbox && w._navigating,"pad handoff");
        var prior=w._current;
        Frame(type:PadType.None);Check(w._device==PadType.None && w._current==prior,"disconnect focus");
        Frame(PadKey.Accept);Check(!StackQueue.Busy && w._current==prior,"reconnect held");
        Frame();Tap(PadKey.Back);Check(!w.Open,"back closes");
        Key(KeyCode.F10);Check(w.Open,"keyboard reopen");
        w._targets.Clear();w._current=null;Frame(PadKey.Accept);Check(!StackQueue.Busy,"no targets");
        Frame();
        Input.Point=new(290,160);Input.Down.Add(KeyCode.LButton);Frame();Frame();
        Input.inputString="zzzz";Frame();Check(w.List.Rows.Length==0 && w._targets.All(t=>t.Role!=Role.Item),"search hides rows");
        Key(KeyCode.Escape);Check(w.Open && w._focus==Focus.None,"escape exits field");
        w.List.Reset();w._data.Target=null;w._dirty=true;Frame();
        Check(w._targets.All(t=>t.Name!=L.AddToInventory),"readonly");
        Check(w.Canvas.Layout.Single(l=>l.Text==L.ReadOnly).Area.y>=805,"read-only status in footer");
        Check(w._targets.All(t=>t.Area.x>=0 && t.Area.y>=0 && t.Area.x+t.Area.width<=1360 && t.Area.y+t.Area.height<=850),"bounds");
        PadInput.Injected=default(PadFrame);
        Overlay.Width=1280;Overlay.Height=720;
        using(var header=new ItemWindow())
        {
            header.Scene("Spawn",100);
            var gear=header._targets.Single(t=>t.Name==L.Settings);
            var close=header._targets.Single(t=>t.Name==L.CloseMenu);
            Check(!header.Canvas.Labels.Contains(L.Solo),"no single-player header label");
            var hint=header.Canvas.Layout.Single(l=>l.Text.EndsWith(L.CloseMenu) && l.Right);
            Check(hint.Area.x+hint.Area.width==close.Area.x+close.Area.width,"close hint aligns with close button");
            Check(gear.Role==Role.Action && gear.Y==close.Y && gear.Area.x+gear.Area.width<close.Area.x,
                "settings before close with a gap");
            var caption=header.Canvas.Layout.Single(l=>l.Area.y<TabsTop && l.Text==L.Settings);
            Check(header._targets.Count(t=>t.Role==Role.Tab)==6 && caption.Area.x>gear.Area.x+18 &&
                caption.Area.x+caption.Area.width<=gear.Area.x+gear.Area.width &&
                caption.Area.y+caption.Area.height/2==gear.Y,"settings caption beside gear inside button");
            Check(close.Area.width==close.Area.height && !header.Canvas.Layout.Any(l=>l.Area.y<TabsTop &&
                l.Area.x>=close.Area.x),"icon-only header close");
            void ClickFrame(Target target)
            {
                Input.Point=new(target.X,target.Y);
                Input.Down.Add(KeyCode.LButton);
                header.Tick();
            }
            void Click(Target target)
            {
                ClickFrame(target);
                header.Tick();
            }
            Click(gear with {Area=caption.Area});
            Check(header.Open && header._tab==Tab.Settings && header.Canvas.Labels.Contains(L.KeyBindings),
                "settings caption opens settings");
            foreach (bool showController in new[]{true,false})
            {
                var toggle=header._targets.Single(t=>t.Area.x==664 && t.Area.y==151);
                Input.Point=new(toggle.X,toggle.Y);
                Input.Down.Add(KeyCode.LButton);
                header.Tick();
                Check(header._controllerSettings==showController &&
                    header.Canvas.Layout.Any(l=>l.Area.y==148 && l.Text==(showController?L.PadSettings:L.KeyBindings)) &&
                    header.Canvas.Labels.Contains(L.PadDeadzone)==showController &&
                    header.Canvas.Labels.Contains(L.TabShortcuts)!=showController,
                    "Complete settings page on the switching frame");
                header.Tick();
            }
            foreach (var destination in new[]{Tab.Inventory,Tab.Spawn,Tab.Editor,Tab.Inventory})
            {
                ClickFrame(header._targets.Single(t=>t.Role==Role.Tab && t.Name==TabTitle(destination)));
                var activeTabs=header.Canvas.Layout.Where(l=>l.Area.y==TabsTop && l.Tint==Paper).ToArray();
                Check(header._tab==destination && activeTabs.Length==1 && activeTabs[0].Text==TabTitle(destination),
                    "Only the destination tab is active on the click frame "+destination);
                Check(header.Canvas.Layout.Single(l=>l.Area.y<TabsTop && l.Text==L.Settings).Tint==Ink,
                    "Settings highlight clears immediately");
                var browser=header.List;
                int pagerY=destination==Tab.Editor ? 698 : 746;
                int pages=browser.PageCount;
                foreach (int page in new[]{1,0})
                {
                    ClickFrame(header._targets.Single(t=>t.Area.y==pagerY && t.Name==(page==1 ? L.Next : L.Back)));
                    var expected=browser.Visible.ToArray();
                    Check(browser.Page==page && browser.Selected==expected[0] &&
                        header.Canvas.Layout.Any(l=>l.Area.y==276 && l.Text==BrowseLabels.Section(expected[0])) &&
                        header._targets.Where(t=>t.Role==Role.Item).Select(t=>t.Name).SequenceEqual(expected.Select(r=>r.Identifier)) &&
                        header.Canvas.Layout.Any(l=>l.Area.x==1044 && l.Area.y==268 && l.Text==expected[0].Name) &&
                        header.Canvas.Labels.Contains($"{L.Page}  {page+1} / {pages}"),
                        "List, page number and details agree on click frame "+destination+" "+page);
                }
            }
            Overlay.Width=3840; Overlay.Height=2160;
            header._prefs=header._prefs with { Scale=70 };
            header.Tick();
            foreach (var page in new[]{Tab.Hero,Tab.Rules,Tab.Editor,Tab.Inventory,Tab.Spawn,Tab.Rules})
            {
                ClickFrame(header._targets.Single(t=>t.Role==Role.Tab && t.Name==TabTitle(page)));
                Check(header._tab==page && !header.Canvas.Labels.Contains(L.PadDeadzone),
                    "Controller layout removed on tab change "+page);
                ClickFrame(header._targets.Single(t=>t.Name==L.Settings && t.Area.y<TabsTop));
                ClickFrame(header._targets.Single(t=>t.Area.x==664 && t.Area.y==151));
                var layout=header.Canvas.Layout;
                Check(layout.Single(l=>l.Text==L.PadDeadzone).Area==new Rect(42,374,495,46) &&
                    layout.Single(l=>l.Text==L.Controls).Area==new Rect(1048,153,287,37) &&
                    layout.Single(l=>l.Text=="70%" && l.Area.y==522).Area.x==765 &&
                    !layout.Any(l=>l.Text==L.TabShortcuts || l.Area.x==256 && l.Area.y==263),
                    "4K controller controls stay in their columns after "+page);
            }
            Overlay.Width=1280; Overlay.Height=720;
            Click(close);
            Check(!header.Open,"header close");
            Input.Point=new(-99,-99);
        }
        foreach(var scene in new[]{"Editor","Inventory","Inventory-list","Inventory-danger"})
        {
            using var sample=new ItemWindow();
            sample.Scene(scene,100);
            var labels=sample.Canvas.Labels;
            Check(labels.Count(s=>s.Contains('#') || s.Contains('№'))==1 &&
                labels.Any(s=>s.StartsWith("#10 ")),scene+" instance only in details");
            Check(labels.Contains("ID    1000"),scene+" definition ID retained");
            Check(sample.List.Rows[0].Matches("#10",null,null),scene+" searchable by instance");
            if(scene=="Inventory")
                Check(sample._targets.Any(t=>t.Area.x==1194 && t.Area.y==425 && t.Name==L.ItemEditor),"inventory still opens editor");
        }
        using(var editor=new ItemWindow())
        {
            void ClickGive()
            {
                Input.Point=new(1250,440);
                Input.Down.Add(KeyCode.LButton);
                editor.Tick();
                editor.Tick();
            }
            editor.Scene("Editor",100);
            Check(editor._targets.Any(t=>t.Area.x==1194 && t.Area.y==425 && t.Name=="Выдать"),"editor give label");
            var original=editor._data.Catalog[0];
            editor._data.Catalog[0]=original with {SpawnRestriction=L.LockedItem};
            ClickGive();
            Check(!StackQueue.Busy && editor._targets.All(t=>t.Name!=L.Give),"editor respects catalog restrictions");
            editor._data.Catalog[0]=original;
            editor._grant=new("7");
            editor._variant=2;
            ClickGive();
            Check(editor._tab==Tab.Editor && editor.List.Selected?.Id==1000 &&
                StackQueue.Busy && StackQueue.LastSpawn==(1000L,"1",1,null),"give selected blue gear once without leaving editor");
            Check(editor._targets.All(t=>t.Name!=L.Give),"no repeat while busy");
            System.Threading.Thread.Sleep(370);
            editor.Tick();
            editor.Choose(Array.FindIndex(editor.List.Rows,r=>r.Type=="Key"));
            editor._grant=new("7");
            ClickGive();
            Check(!StackQueue.Busy && editor._story is {Id:1005,Count:1},"editor key requires confirmation");
            Input.Point=new(750,575);
            Input.Down.Add(KeyCode.LButton);
            editor.Tick();
            Check(editor._story==null && StackQueue.Busy && StackQueue.LastSpawn.Approval is {Id:1005,Count:1},
                "editor key approved");
            System.Threading.Thread.Sleep(370);
            editor.Tick();
            editor._data.Target=null;
            ClickGive();
            Check(!StackQueue.Busy && editor._story==null && editor._tab==Tab.Editor,"readonly editor give blocked");
            Input.Point=new(-99,-99);
        }
        using (var upgrades=new ItemWindow())
        {
            upgrades.Scene("Hero-4",100);
            void ClickUpgrade(int x,int y)
            {
                Input.Point=new(x,y);
                Input.Down.Add(KeyCode.LButton);
                upgrades.Tick();
                upgrades.Tick();
            }
            Check(upgrades.Canvas.Labels.Contains(L.LearnAll) && upgrades.Canvas.Labels.Contains(L.Satiety) &&
                upgrades.Canvas.Labels.Contains(L.UtilityRunes),"Ichor rewards and recipes share the upgrade page");
            ClickUpgrade(720,305);
            Check(upgrades._bag==HeroUpgrade.Resources && !StackQueue.Busy,"Switching bags does not change capacity");
            ClickUpgrade(950,380);
            ClickUpgrade(890,380);
            Check(!StackQueue.Busy,"A maxed bag with 31 items cannot expand or shrink to 30");
            ClickUpgrade(900,305);
            ClickUpgrade(890,380);
            Check(!StackQueue.Busy,"Cannot remove a starting slot");
            ClickUpgrade(950,380);
            Check(StackQueue.Busy && StackQueue.LastUpgrade==(HeroUpgrade.Food,false) && !upgrades._heroConfirm,
                "One click expands the selected food bag");
            System.Threading.Thread.Sleep(370);
            upgrades.Tick();
            ClickUpgrade(340,305);
            ClickUpgrade(890,380);
            Check(StackQueue.Busy && StackQueue.LastUpgrade==(HeroUpgrade.Gear,true),"Remove only the selected gear upgrade");
            System.Threading.Thread.Sleep(370);
            upgrades.Tick();
            ClickUpgrade(1150,745);
            Check(StackQueue.Busy && !upgrades._heroConfirm,"Learn all needs one click");
            System.Threading.Thread.Sleep(370);
            upgrades.Tick();
            ClickUpgrade(1160,424);
            Check(upgrades._tab==Tab.Spawn && upgrades._spawn.Selected is {IsIchor:true},"Ichor catalog shortcut");
            var grant=upgrades._targets.Single(t=>t.Name==L.AddToInventory);
            ClickUpgrade((int)grant.X,(int)grant.Y);
            Check(upgrades._story is {Id:2000,Count:1} && !StackQueue.Busy,"Ichor still requires a quest grant confirmation");
            Input.Point=new(-99,-99);
        }
        using (var recipes=new ItemWindow())
        {
            recipes.Scene("Spawn-recipes",100);
            recipes.Choose(Array.FindIndex(recipes.List.Rows,x=>x.Id==2001));
            foreach (bool grid in new[]{true,false})
            {
                recipes.List.Grid=grid;
                recipes._dirty=true;
                recipes.Tick();
                Check(recipes.Canvas.Labels.Contains(L.Learned) && !recipes.Canvas.Labels.Contains(L.AddToInventory),
                    "Learned blueprint is labeled and cannot be granted in either layout");
            }
            recipes.RequestGrant(recipes.List.Selected!,1);
            Check(!StackQueue.Busy,"No duplicate blueprint request");
        }
        using (var progress=new ItemWindow())
        {
            progress.Scene("Hero-max",100);
            void ClickProgress(int x,int y)
            {
                Input.Point=new(x,y);
                Input.Down.Add(KeyCode.LButton);
                progress.Tick();
                progress.Tick();
            }
            var curve=progress._data.Inventory.Hero!.Details!.Curve;
            Check(progress.Canvas.Labels.Contains(L.LowerOneLevel) && progress.Canvas.Labels.Contains(L.ResetProgress) &&
                progress.Canvas.Labels.Contains(L.ResetLevelXp),
                "XP controls visible at cap");
            ClickProgress(610,370);
            Check(progress._baseline==null,"next level disabled at cap");
            ClickProgress(380,370);
            Check(progress._targetXp==curve[28] && progress.Canvas.Labels.Any(s=>s.Contains("30 → 29")) &&
                progress.Canvas.Labels.Contains(L.LowerLevelHint) && !StackQueue.Busy,
                "lower one level from cap previews the cost before writing");
            ClickProgress(1160,700);
            ClickProgress(380,370);
            Check(progress._heroConfirm && progress._targetXp==curve[28] && !StackQueue.Busy,
                "confirmation locks the selected level");
            ClickProgress(1160,755);
            Check(progress._baseline==null && progress._targetXp==null && progress._data.Inventory.Hero!.Level==30 &&
                !StackQueue.Busy,"cancel one-level decrease without changing the hero");
            ClickProgress(295,305);
            Check(progress._targetXp==curve[28],"minus from 30 to 29");
            ClickProgress(380,370);
            Check(progress._targetXp==curve[27],"lower one level acts on the draft");
            ClickProgress(610,370);
            Check(progress._targetXp==curve[28],"next level restores the previous draft");
            ClickProgress(610,370);
            Check(progress._baseline==null,"next level from a lower draft returns to 30");
            ClickProgress(320,440);
            Check(progress._targetXp==curve[29]-(100L<<16),"subtract XP at cap");
            ClickProgress(340,504);
            Check(progress._targetXp==curve[28],"reset XP without losing selected level");
            ClickProgress(400,303);
            Input.inputString="12\r";
            progress.Tick();
            Check(progress._targetXp==curve[11],"type lower level");
            ClickProgress(710,303);
            Input.inputString="99\r";
            progress.Tick();
            Check(progress._targetXp==(99L<<16),"type lower total XP");
            ClickProgress(740,504);
            Check(progress._targetXp==0 && progress.Canvas.Labels.Any(s=>s.Contains("31 → 10")) &&
                progress.Canvas.Overflow==0,"full reset previews attributes");
            ClickProgress(380,370);
            Check(progress._targetXp==0,"cannot lower below level one");
            ClickProgress(1160,700);
            Check(progress._heroConfirm && !StackQueue.Busy,"reset waits for confirmation");
            ClickProgress(1160,755);
            Check(progress._baseline==null && progress._data.Inventory.Hero!.Level==30 && !StackQueue.Busy,
                "cancel at cap leaves the character untouched");
            ClickProgress(330,170);
            Check(progress._heroPage==0 && progress.Canvas.Labels.Contains(L.TransferHint),
                "zero points still allow redistribution");
            ClickProgress(350,320);
            Input.inputString="22\r";
            progress.Tick();
            ClickProgress(720,320);
            Input.inputString="27\r";
            progress.Tick();
            Check(progress._delta.SequenceEqual(new[]{-9,9,0,0,0,0,0,0}) &&
                progress.Canvas.Labels.Contains(L.FreeRespec),"nine-point transfer has no fee");
            ClickProgress(1160,700);
            Check(progress._heroConfirm && !StackQueue.Busy,"zero-balance transfer can be confirmed");
            ClickProgress(1160,755);
            Check(progress._baseline==null && !StackQueue.Busy,"cancel transfer without changing the hero");
            Input.Point=new(-99,-99);
        }
        using (var runes=new ItemWindow())
        {
            runes.Scene("Hero-3",100);
            void ClickRune(int x,int y)
            {
                Input.Point=new(x,y);
                Input.Down.Add(KeyCode.LButton);
                runes.Tick();
                runes.Tick();
            }
            ClickRune(510,290);
            Check(runes._runeIndex==1 && runes._runeDraft==null && runes._detailHover?.Id==1014 &&
                runes.Canvas.Labels.Contains("ID   1014"),"equipped rune inspection");
            ClickRune(310,410);
            var selected=runes._runeDraft;
            Check(selected is { Index:1, Id:1018 } && runes.Canvas.Labels.Contains("ID   1018") &&
                runes.Canvas.Labels.Contains("Предмет из тестового каталога.") && runes.Canvas.Overflow==0,"rune details");
            Input.Point=new(740,410);
            runes.Tick();
            System.Threading.Thread.Sleep(235);
            runes.Tick();
            Check(runes._runeDraft==selected && runes.Canvas.Labels.Contains("ID   1018") &&
                runes.Canvas.Labels.Contains("ID    1019") && runes.Canvas.Labels.Any(x=>x.Contains(L.StackLimit)) &&
                runes.Canvas.Labels.Any(x=>x.Contains(L.RuneCost) && x.Contains($"{L.Stamina} 12")),
                "rune hover uses catalog tooltip and keeps chosen preview");
            foreach (var point in new[]{new Vector2(510,290),new Vector2(1150,219)})
            {
                Input.Point=point;
                runes.Tick();
                runes._hoverAt=1;
                runes.Tick();
                Check(runes._runeDraft==selected && runes.Canvas.Labels.Contains("ID    1014") &&
                    runes.Canvas.Labels.Any(x=>x.Contains(L.Equipped) && x.Contains("№2")) &&
                    runes.Canvas.Labels.Any(x=>x.Contains(L.RuneCost) && x.Contains("—")),
                    "hover slot or current rune without replacing the draft");
            }
            ClickRune(710,290);
            Check(runes._runeDraft is { Index:2, Unlock:true } && !StackQueue.Busy,"stage slot three");
            ClickRune(1160,756);
            Check(runes._runeDraft==null && !HeroRunes.Slots[2].Unlocked,"cancel slot unlock");
            ClickRune(880,290);
            ClickRune(1160,700);
            Check(runes._heroConfirm && runes._runeDraft is { Index:3, Unlock:true } && !StackQueue.Busy,
                "confirm selected slot four");
            ClickRune(1160,700);
            System.Threading.Thread.Sleep(370);
            runes.Tick();
            Check(runes._runeDraft==null && runes._runeIndex==3 && runes._slots[3].Editable &&
                !runes._slots[2].Unlocked && runes._runes.Length>0,"opened slot stays selected");
            ClickRune(310,410);
            Check(runes._runeDraft is { Index:3, Unlock:false, Id:1018 },"select rune for opened slot");
            HeroRunes.Slots[3]=default;
            Input.Point=new(-99,-99);
        }
        CheckRuneInstallation(Check);
        CheckWeaponRunes(Check);
        foreach(var lang in Enum.GetNames<UiLanguage>())
        {
            L.SelectLanguage(lang);
            using var sample=new ItemWindow();
            sample.Scene("Settings-pad",70);
            Check(sample.Canvas.Labels.Contains(L.PadSettings) && sample.Canvas.Overflow==0,"settings layout "+lang);
            sample._prefs=sample._prefs with { Hints=false, ReducedMotion=true };
            sample.Fail(L.BatchTooLarge);
            sample.Tick();
            Check(sample._shakeUntil==0 && sample.Canvas.Layout.Single(l=>l.Text==L.BatchTooLarge).Area.y>=805,
                "inventory error visible with motion and hints off "+lang);
            Check(sample.Canvas.Overflow==0,"inventory error layout "+lang);
            Check(sample._targets.All(t=>t.Area.width>0 && t.Area.height>0 && !string.IsNullOrWhiteSpace(t.Name)),"settings targets "+lang);
        }
        L.SelectLanguage("Russian");
        Console.WriteLine($"Passed {count} controller and UI checks");
    }
}
