using System.Runtime.InteropServices;

namespace Burnout3.PlaylistStudio.App;

[Flags]
public enum PanelPadButtons : ushort
{
    None = 0, Up = 1, Down = 2, Left = 4, Right = 8, Back = 0x20,
    LeftShoulder = 0x100, RightShoulder = 0x200, A = 0x1000, B = 0x2000, X = 0x4000, Y = 0x8000
}
public enum PanelCommand { None, Open, PreviousControl, NextControl, Confirm, Return, PreviousPlaylist, NextPlaylist, Apply }

// Pure input state machine; held buttons never retrigger after returning or changing focus.
public sealed class PanelController
{
    private PanelPadButtons previous;
    private long? comboStarted;
    private bool waitForRelease;
    public void Suspend() { previous = PanelPadButtons.None; comboStarted = null; waitForRelease = true; }
    public PanelCommand Update(PanelPadButtons buttons, long milliseconds, bool gameFocused, bool panelFocused)
    {
        if (!gameFocused && !panelFocused) { Suspend(); return PanelCommand.None; }
        if (waitForRelease) { if (buttons == PanelPadButtons.None) waitForRelease = false; previous = buttons; return PanelCommand.None; }
        var pressed = buttons & ~previous; previous = buttons;
        var combo = PanelPadButtons.Back | PanelPadButtons.Y;
        if (gameFocused)
        {
            if ((buttons & combo) != combo) { comboStarted = null; return PanelCommand.None; }
            comboStarted ??= milliseconds;
            if (milliseconds - comboStarted < 600) return PanelCommand.None;
            Suspend(); return PanelCommand.Open;
        }
        comboStarted = null;
        if ((pressed & PanelPadButtons.B) != 0) { Suspend(); return PanelCommand.Return; }
        if ((pressed & PanelPadButtons.X) != 0) return PanelCommand.Apply;
        if ((pressed & PanelPadButtons.A) != 0) return PanelCommand.Confirm;
        if ((pressed & PanelPadButtons.LeftShoulder) != 0) return PanelCommand.PreviousPlaylist;
        if ((pressed & PanelPadButtons.RightShoulder) != 0) return PanelCommand.NextPlaylist;
        if ((pressed & (PanelPadButtons.Up | PanelPadButtons.Left)) != 0) return PanelCommand.PreviousControl;
        if ((pressed & (PanelPadButtons.Down | PanelPadButtons.Right)) != 0) return PanelCommand.NextControl;
        return PanelCommand.None;
    }
    public static int MoveIndex(int current, int count, int direction) => count <= 0 ? -1 : current < 0 ? (direction < 0 ? count - 1 : 0) : (Math.Min(current, count - 1) + direction + count) % count;
}

internal sealed class PanelXInput
{
    private bool unavailable;
    private bool legacy;
    private uint? activeController;
    private long nextDiscovery;
    internal PanelPadButtons Read(long milliseconds)
    {
        if (unavailable) return PanelPadButtons.None;
        try
        {
            if (activeController is uint index)
            {
                if (ReadState(index, out var state) == 0) return (PanelPadButtons)state.Gamepad.Buttons;
                activeController = null;
            }
            if (milliseconds < nextDiscovery) return PanelPadButtons.None;
            nextDiscovery = milliseconds + 2000;
            for (uint i = 0; i < 4; i++)
                if (ReadState(i, out var state) == 0) { activeController = i; return (PanelPadButtons)state.Gamepad.Buttons; }
        }
        catch (DllNotFoundException) { unavailable = true; }
        catch (EntryPointNotFoundException) { unavailable = true; }
        return PanelPadButtons.None;
    }
    private uint ReadState(uint index, out State state)
    {
        if (legacy) return LegacyGetState(index, out state);
        try { return GetState(index, out state); }
        catch (DllNotFoundException) { legacy = true; return LegacyGetState(index, out state); }
        catch (EntryPointNotFoundException) { legacy = true; return LegacyGetState(index, out state); }
    }
    [StructLayout(LayoutKind.Sequential)] private struct Gamepad { public ushort Buttons; public byte LeftTrigger, RightTrigger; public short LeftX, LeftY, RightX, RightY; }
    [StructLayout(LayoutKind.Sequential)] private struct State { public uint Packet; public Gamepad Gamepad; }
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")] private static extern uint GetState(uint index, out State state);
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [DllImport("xinput9_1_0.dll", EntryPoint = "XInputGetState")] private static extern uint LegacyGetState(uint index, out State state);
}
