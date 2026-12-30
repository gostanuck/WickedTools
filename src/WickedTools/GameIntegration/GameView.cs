using Il2CppMoon.GameSession;
using Il2CppMoon.TheLoop;
using Il2CppQuantum;

namespace WickedTools.GameIntegration;

internal static class GameView
{
    internal static ViewFrame? Ready()
    {
        var view = ViewFrame.Active;
        return view != null && !view.IsDisposed && view.IsInitializationComplete ? view : null;
    }

    // Only use this reference synchronously in the current Unity update.
    internal static Frame? Verified(ViewFrame view)
    {
        if (view.ClientFlow.Item1.Stage != ClientFlowStage.InGame)
            return null;
        var frame = view.GetQtnVerified();
        return frame != null && frame.IsVerified ? frame : null;
    }
}
