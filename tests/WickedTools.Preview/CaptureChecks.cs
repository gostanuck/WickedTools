// Link the production capture lifecycle against a fake owner. No native handles are used.
using WickedTools.GameIntegration;
using UnityEngine;
using Il2CppMoon.Forsaken;
using GameCore=Il2CppMoon.Forsaken.Core;

namespace UnityEngine
{
    static class Time { public static int frameCount; }
}
namespace Il2CppMoon.Forsaken
{
    static class Core { public static RevisedInput? Revised_Input; }
    enum InputActionCategory { Default, Gameplay, UI, Housing=7, Cinematics=11 }
    sealed class RevisedInput
    {
        public nint Pointer;
        public bool KeyboardAndMouseDisabled;
        public readonly HashSet<InputActionCategory> Enabled=new()
            {InputActionCategory.Default,InputActionCategory.Gameplay,InputActionCategory.UI,InputActionCategory.Cinematics};
        public void DisableGameplayKeyboardAndMouse(bool disable)=>KeyboardAndMouseDisabled=disable;
        public bool GetCategoryActiveState(int index)=>Enabled.Contains((InputActionCategory)index);
        public void SetCategoryActiveState(InputActionCategory category,bool active)
        {
            if(active) Enabled.Add(category); else Enabled.Remove(category);
        }
    }
}
namespace WickedTools.GameIntegration
{
    static class GameView
    {
        internal static bool InWorld=true;
        public static object? Ready()=>InWorld?new object():null;
        public static object Verified(object view)=>view;
    }
    static class CaptureChecks
    {
        public static void Run(Action<bool,string> check)
        {
            using var menu=new MenuInput();
            var first=GameCore.Revised_Input=new RevisedInput{Pointer=1};
            var initial=first.Enabled.ToArray();
            menu.Update(false,false);
            check(!first.KeyboardAndMouseDisabled && first.Enabled.SetEquals(initial),"closed pass through");
            menu.Update(true,false);
            check(first.KeyboardAndMouseDisabled && menu.Captured && !first.Enabled.Contains(InputActionCategory.Gameplay),"capture before first pad frame");
            first.Enabled.Add(InputActionCategory.Gameplay);
            menu.Update(true,true);
            check(first.Enabled.SetEquals(new[]{InputActionCategory.Cinematics}),"recapture gameplay after game enables movement");
            menu.Update(true,false);
            check(first.Enabled.SetEquals(new[]{InputActionCategory.Cinematics}) && first.KeyboardAndMouseDisabled,"disconnect keeps game blocked");
            Time.frameCount+=3;
            menu.Update(false,true);
            check(first.KeyboardAndMouseDisabled,"closing press consumed");
            menu.Update(false,false);
            check(!first.KeyboardAndMouseDisabled && first.Enabled.SetEquals(initial),"release on neutral");
            first.KeyboardAndMouseDisabled=true;
            menu.Update(true,false);
            var other=GameCore.Revised_Input=new RevisedInput{Pointer=2};
            menu.Update(true,false);
            check(first.KeyboardAndMouseDisabled && first.Enabled.SetEquals(initial),"restore owner only");
            Application.isFocused=false;
            menu.Update(true,true);
            check(!other.KeyboardAndMouseDisabled && other.Enabled.SetEquals(initial),"blur releases");
            Application.isFocused=true;
            GameView.InWorld=false;
            menu.Update(true,false);
            check(!other.KeyboardAndMouseDisabled && !other.Enabled.Contains(InputActionCategory.UI),"main menu");
            GameCore.Revised_Input=null;
            menu.Update(true,false);
            check(other.Enabled.SetEquals(initial),"owner lost");
            GameView.InWorld=true;
            GameCore.Revised_Input=other;
            menu.Update(true,false);
            menu.Dispose(); menu.Dispose();
            check(!other.KeyboardAndMouseDisabled && other.Enabled.SetEquals(initial),"idempotent cleanup");
        }
    }
}
