using Burnout3.PlaylistStudio.App;

internal static class PanelTests
{
    public static void Run()
    {
        int checks = 0;
        void Check(bool condition, string name) { if (!condition) throw new Exception("Panel: " + name); checks++; }
        var pad = new PanelController();
        var combo = PanelPadButtons.Back | PanelPadButtons.Y;
        PanelCommand Game(PanelPadButtons buttons, long time) => pad.Update(buttons, time, true, false);
        PanelCommand Panel(PanelPadButtons buttons, long time) => pad.Update(buttons, time, false, true);
        Check(Game(combo, 0) == PanelCommand.None, "combo requires hold");
        Check(Game(combo, 599) == PanelCommand.None, "hold below threshold");
        Check(Game(combo, 600) == PanelCommand.Open, "opens at 600 ms");
        Check(Panel(combo, 700) == PanelCommand.None, "opening buttons do not activate panel");
        Check(Panel(combo, 1500) == PanelCommand.None, "no repeat while held");
        Panel(PanelPadButtons.None, 1600);
        Check(Panel(PanelPadButtons.Down, 1700) == PanelCommand.NextControl, "dpad next");
        Check(Panel(PanelPadButtons.Down, 1800) == PanelCommand.None, "dpad held once");
        Panel(PanelPadButtons.None, 1900);
        Check(Panel(PanelPadButtons.Up, 2000) == PanelCommand.PreviousControl, "dpad previous");
        Panel(PanelPadButtons.None, 2100);
        Check(Panel(PanelPadButtons.RightShoulder, 2200) == PanelCommand.NextPlaylist, "RB selects only");
        Panel(PanelPadButtons.None, 2300);
        Check(Panel(PanelPadButtons.LeftShoulder, 2400) == PanelCommand.PreviousPlaylist, "LB selects only");
        Panel(PanelPadButtons.None, 2500);
        Check(Panel(PanelPadButtons.A, 2600) == PanelCommand.Confirm, "A confirms");
        Panel(PanelPadButtons.None, 2700);
        Check(Panel(PanelPadButtons.X, 2800) == PanelCommand.Apply, "X requests application");
        Check(Panel(PanelPadButtons.X, 2900) == PanelCommand.None, "X held never reapplies");
        Panel(PanelPadButtons.None, 3000);
        Check(Panel(PanelPadButtons.B, 3100) == PanelCommand.Return, "B returns");
        Check(Game(combo, 4000) == PanelCommand.None && Game(combo, 5000) == PanelCommand.None, "return requires release before reopening");
        Game(PanelPadButtons.None, 5100);
        Game(combo, 5200); Game(PanelPadButtons.Back, 5500);
        Check(Game(combo, 5600) == PanelCommand.None && Game(combo, 6100) == PanelCommand.None, "interrupted hold resets timer");
        Check(Game(combo, 6200) == PanelCommand.Open, "new continuous hold opens");
        Check(pad.Update(PanelPadButtons.X, 6300, false, false) == PanelCommand.None, "other app ignores input");
        Check(Panel(PanelPadButtons.X, 6400) == PanelCommand.None, "held input after focus switch ignored");
        Panel(PanelPadButtons.None, 6500);
        Check(Panel(PanelPadButtons.X, 6600) == PanelCommand.Apply, "fresh input after neutral works");
        Check(PanelController.MoveIndex(0, 3, -1) == 2, "previous wraps");
        Check(PanelController.MoveIndex(2, 3, 1) == 0, "next wraps");
        Check(PanelController.MoveIndex(-1, 3, 1) == 0 && PanelController.MoveIndex(-1, 3, -1) == 2, "unfocused entry");
        Check(PanelController.MoveIndex(0, 0, 1) == -1, "empty navigation");
        Console.WriteLine($"{checks} panel controller checks passed (simulated; no game or device).");
    }
}
