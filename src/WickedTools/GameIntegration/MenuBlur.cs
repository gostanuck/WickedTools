using HarmonyLib;
using MelonLoader;
using UnityEngine;
using UnityEngine.Rendering;
using MoonRenderPipelineView = Il2Cpp.MoonRenderPipelineView;

namespace WickedTools.GameIntegration;

internal static class MenuBlur
{
    internal static bool Visible { get; set; }
    private static bool _failed;
    private static int _half, _quarter;

    internal static void Install(HarmonyLib.Harmony harmony)
    {
        try
        {
            _half = Shader.PropertyToID("_WickedToolsBlurHalf");
            _quarter = Shader.PropertyToID("_WickedToolsBlurQuarter");
            harmony.Patch(AccessTools.DeclaredMethod(typeof(MoonRenderPipelineView), nameof(MoonRenderPipelineView.DrawUI), Type.EmptyTypes),
                prefix: new HarmonyMethod(typeof(MenuBlur), nameof(BeforeUI)));
        }
        catch (Exception error) { Disable(error); }
    }

    // Process the live game view before the overlay is drawn. No texture survives the pass.
    private static void BeforeUI(MoonRenderPipelineView __instance)
    {
        if (!Visible || _failed) return;
        try
        {
            if (!__instance.IsGameView) return;
            var scene = __instance.UIDestRT;
            if (scene == null) scene = __instance.SceneRenderTexture;
            if (scene == null) return;
            int w = scene.width, h = scene.height;
            if (w < 4 || h < 4) return;

            var commands = __instance.m_context.CurrentCommandBuffer();
            var source = new RenderTargetIdentifier(scene);
            var half = new RenderTargetIdentifier(_half);
            var quarter = new RenderTargetIdentifier(_quarter);
            var format = scene.format;
            commands.GetTemporaryRT(_half, w / 2, h / 2, 0, FilterMode.Bilinear, format);
            try
            {
                commands.GetTemporaryRT(_quarter, w / 4, h / 4, 0, FilterMode.Bilinear, format);
                try
                {
                    commands.Blit(source, half);
                    commands.Blit(half, quarter);
                    commands.Blit(quarter, half);
                    commands.Blit(half, source);
                }
                finally { commands.ReleaseTemporaryRT(_quarter); }
            }
            finally { commands.ReleaseTemporaryRT(_half); }
        }
        catch (Exception error) { Disable(error); }
    }

    private static void Disable(Exception error)
    {
        _failed = true;
        MelonLogger.Warning($"module=blur fallback=dim error={error.Message}");
    }
}
