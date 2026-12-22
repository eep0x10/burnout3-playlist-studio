namespace Burnout3.PlaylistStudio.App;

public enum PanelForeground { Game, Panel, StudioChild, Transient, OtherApplication }
public enum PanelVisibilityAction { None, Open, Close, Hide }

// One F8 edge source shared by open and close. Focus loss is independent of input.
public sealed class PanelVisibility
{
    public const int FocusLossToleranceMilliseconds = 500;
    private bool f8Held;
    private long? outsideSince;

    public void SuppressUntilRelease() { f8Held = true; outsideSince = null; }

    public PanelVisibilityAction Update(bool f8Down, bool visible, PanelForeground foreground, long milliseconds, bool modalBlocking = false)
    {
        bool pressed = f8Down && !f8Held;
        f8Held = f8Down;
        bool toggleContext = foreground is PanelForeground.Game or PanelForeground.Panel;
        if (pressed && toggleContext && !modalBlocking)
        {
            outsideSince = null;
            if (visible) return PanelVisibilityAction.Close;
            if (foreground == PanelForeground.Game) return PanelVisibilityAction.Open;
        }
        if (!visible || modalBlocking || foreground != PanelForeground.OtherApplication)
        {
            outsideSince = null;
            return PanelVisibilityAction.None;
        }
        outsideSince ??= milliseconds;
        if (milliseconds - outsideSince < FocusLossToleranceMilliseconds) return PanelVisibilityAction.None;
        outsideSince = null;
        return PanelVisibilityAction.Hide;
    }
}
