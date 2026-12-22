using Burnout3.PlaylistStudio.App;

internal static class PanelVisibilityTests
{
    public static void Run()
    {
        int count = 0;
        void Check(bool condition, string name) { if (!condition) throw new Exception("Panel visibility: " + name); count++; }
        var state = new PanelVisibility();
        Check(state.Update(true, false, PanelForeground.Game, 0) == PanelVisibilityAction.Open, "F8 opens from game");
        for (int i = 1; i < 10; i++)
            Check(state.Update(true, true, i % 2 == 0 ? PanelForeground.Panel : PanelForeground.Game, i * 40) == PanelVisibilityAction.None, "hold does not close: " + i);
        Check(state.Update(false, true, PanelForeground.Game, 500) == PanelVisibilityAction.None, "release while game retains focus");
        Check(state.Update(true, true, PanelForeground.Game, 540) == PanelVisibilityAction.Close, "second press closes with game focus");
        state.SuppressUntilRelease();
        Check(state.Update(true, false, PanelForeground.Game, 580) == PanelVisibilityAction.None, "close hold cannot reopen");
        state.Update(false, false, PanelForeground.Game, 620);
        Check(state.Update(true, false, PanelForeground.Game, 660) == PanelVisibilityAction.Open, "fresh third press opens");
        state.Update(false, true, PanelForeground.Panel, 700);
        Check(state.Update(true, true, PanelForeground.Panel, 740) == PanelVisibilityAction.Close, "second press closes with panel focus");

        foreach (var context in new[] { PanelForeground.Game, PanelForeground.Panel, PanelForeground.StudioChild, PanelForeground.Transient })
        {
            var focus = new PanelVisibility();
            Check(focus.Update(false, true, context, 0) == PanelVisibilityAction.None && focus.Update(false, true, context, 5000) == PanelVisibilityAction.None, "does not auto-hide in " + context);
        }
        var altTab = new PanelVisibility();
        Check(altTab.Update(false, true, PanelForeground.OtherApplication, 100) == PanelVisibilityAction.None, "Alt-Tab starts tolerance");
        Check(altTab.Update(false, true, PanelForeground.OtherApplication, 599) == PanelVisibilityAction.None, "Alt-Tab below tolerance");
        Check(altTab.Update(false, true, PanelForeground.OtherApplication, 600) == PanelVisibilityAction.Hide, "Alt-Tab hides after tolerance without close request");
        var transient = new PanelVisibility();
        transient.Update(false, true, PanelForeground.OtherApplication, 0);
        transient.Update(false, true, PanelForeground.Transient, 450);
        Check(transient.Update(false, true, PanelForeground.OtherApplication, 600) == PanelVisibilityAction.None, "null focus resets outside timer");
        transient.Update(false, true, PanelForeground.Game, 900);
        Check(transient.Update(false, true, PanelForeground.OtherApplication, 1000) == PanelVisibilityAction.None, "game return resets outside timer");
        Check(transient.Update(false, true, PanelForeground.OtherApplication, 1500) == PanelVisibilityAction.Hide, "new real Alt-Tab expires");
        var outside = new PanelVisibility();
        Check(outside.Update(true, false, PanelForeground.OtherApplication, 0) == PanelVisibilityAction.None, "outside F8 cannot open");
        Check(outside.Update(true, false, PanelForeground.Game, 1000) == PanelVisibilityAction.None, "held F8 on focus change cannot open");
        outside.Update(false, false, PanelForeground.Game, 1100);
        Check(outside.Update(true, false, PanelForeground.Game, 1200) == PanelVisibilityAction.Open, "fresh F8 in game opens");
        var modal = new PanelVisibility();
        Check(modal.Update(true, true, PanelForeground.Panel, 0, true) == PanelVisibilityAction.None, "modal blocks F8 close");
        Check(modal.Update(true, true, PanelForeground.Panel, 1000) == PanelVisibilityAction.None, "held key after modal cannot close");
        Check(modal.Update(false, true, PanelForeground.OtherApplication, 1100, true) == PanelVisibilityAction.None && modal.Update(false, true, PanelForeground.OtherApplication, 5000, true) == PanelVisibilityAction.None, "modal prevents auto-hide even with external focus");
        modal.Update(false, true, PanelForeground.Panel, 1100);
        Check(modal.Update(true, true, PanelForeground.Panel, 1200) == PanelVisibilityAction.Close, "fresh press after modal closes");
        var child = new PanelVisibility();
        Check(child.Update(true, true, PanelForeground.StudioChild, 0) == PanelVisibilityAction.None, "popup and child do not toggle parent");
        Check(child.Update(true, true, PanelForeground.Panel, 1000) == PanelVisibilityAction.None, "popup key must release before parent toggle");
        var escape = new PanelVisibility();
        escape.SuppressUntilRelease();
        Check(escape.Update(true, false, PanelForeground.Game, 0) == PanelVisibilityAction.None, "Escape/B close suppresses held F8");
        escape.Update(false, false, PanelForeground.Game, 100);
        Check(escape.Update(true, false, PanelForeground.Game, 200) == PanelVisibilityAction.Open, "Escape/B allows fresh press");
        Console.WriteLine($"{count} panel visibility checks passed (simulated; no game).");
    }
}
