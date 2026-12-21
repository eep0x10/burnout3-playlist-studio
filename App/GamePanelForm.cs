using System.Diagnostics;
using System.Runtime.InteropServices;
using Burnout3.PlaylistStudio.Core;

namespace Burnout3.PlaylistStudio.App;

// Normal companion window; no game hooks, injection, or input interception.
internal sealed class GamePanelForm : Form
{
    private readonly ComboBox selection = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox status = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Fill };
    private readonly List<Button> actions = [];
    private readonly Button cancel;
    private bool filling;
    internal event Action<Guid>? Selected;
    internal event Action? ReturnToGame;
    internal GamePanelForm(Action create, Action import, Action refresh, Action remove, Action use, Action cancelOperation)
    {
        SuspendLayout(); Text = "Playlist Studio · F8 / Esc para voltar";
        AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96, 96); Font = new Font("Segoe UI", 10);
        ClientSize = new Size(510, 380); MinimumSize = new Size(440, 410);
        StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false; KeyPreview = true;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), RowCount = 6, ColumnCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int height in new[] { 36, 38, 86 }) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.Controls.Add(StudioTheme.Caption("SUA MÚSICA NA PISTA", 15, true), 0, 0);
        layout.Controls.Add(selection, 0, 1);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
        void Add(string text, Action action) { var button = new StudioButton { Text = text, Size = new Size(145, 34), Margin = new Padding(0, 2, 6, 2) }; button.Click += (_, _) => action(); buttons.Controls.Add(button); actions.Add(button); }
        Add("Nova playlist", create); Add("Importar link / MP3", import); Add("Atualizar", refresh); Add("Remover playlist", remove); Add("Usar no jogo", use);
        layout.Controls.Add(buttons, 0, 2); layout.Controls.Add(status, 0, 3); layout.Controls.Add(progress, 0, 4);
        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill };
        cancel = new StudioButton { Text = "Cancelar operação", Size = new Size(160, 34) }; cancel.Click += (_, _) => cancelOperation(); footer.Controls.Add(cancel);
        var back = new StudioButton { Text = "Voltar ao jogo · Esc", Size = new Size(220, 34) }; back.Click += (_, _) => ReturnToGame?.Invoke(); footer.Controls.Add(back);
        layout.Controls.Add(footer, 0, 5); Controls.Add(layout); StudioTheme.Apply(this);
        selection.SelectedIndexChanged += (_, _) => { if (!filling && selection.SelectedItem is Entry item) Selected?.Invoke(item.Id); };
        KeyDown += (_, e) => { if (e.KeyCode is Keys.Escape or Keys.F8) { e.SuppressKeyPress = true; ReturnToGame?.Invoke(); } };
        FormClosing += (_, e) => { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; ReturnToGame?.Invoke(); } };
        Shown += (_, _) => StudioTheme.DarkTitle(this);
        ResumeLayout(true);
    }
    internal void UpdateState(IReadOnlyList<Playlist> playlists, Guid? selected, bool busy, string message, ProgressBarStyle style, int value)
    {
        var entries = playlists.Select(p => new Entry(p.Id, $"{p.Name} · {p.Tracks.Count} faixas")).ToArray();
        if (!selection.Items.Cast<Entry>().SequenceEqual(entries)) { filling = true; selection.Items.Clear(); selection.Items.AddRange(entries.Cast<object>().ToArray()); filling = false; }
        filling = true; int index = Array.FindIndex(entries, p => p.Id == selected); if (selection.SelectedIndex != index) selection.SelectedIndex = index; filling = false;
        selection.Enabled = !busy; for (int i = 0; i < actions.Count; i++) actions[i].Enabled = !busy && (i == 0 || selected.HasValue);
        cancel.Enabled = busy; if (status.Text != message) status.Text = message;
        var nextStyle = busy ? style : ProgressBarStyle.Continuous; if (progress.Style != nextStyle) progress.Style = nextStyle; progress.Value = value;
    }
    private sealed record Entry(Guid Id, string Name) { public override string ToString() => Name; }
}

public sealed partial class StudioForm
{
    private GamePanelForm? gamePanel;
    private readonly System.Windows.Forms.Timer gamePanelTimer = new() { Interval = 100 };
    private bool f8Held;
    private IntPtr gamePanelReturnWindow;
    private IWin32Window DialogOwner => gamePanel is { Visible: true } ? gamePanel : this;
    private void InitializeGamePanel() { gamePanelTimer.Tick += (_, _) => PollGamePanel(); gamePanelTimer.Start(); }
    private static bool IsGameWindow(IntPtr window)
    {
        if (window == IntPtr.Zero) return false;
        GetWindowThreadProcessId(window, out uint id);
        try { using var process = Process.GetProcessById((int)id); return process.ProcessName.Equals("Takedawn", StringComparison.OrdinalIgnoreCase); }
        catch (ArgumentException) { return false; }
        catch (InvalidOperationException) { return false; }
    }
    private static bool GameRunning()
    {
        var processes = Process.GetProcessesByName("Takedawn");
        try { return processes.Length > 0; } finally { foreach (var process in processes) process.Dispose(); }
    }
    private void PollGamePanel()
    {
        bool pressed = (GetAsyncKeyState((int)Keys.F8) & 0x8000) != 0;
        bool toggle = pressed && !f8Held; f8Held = pressed;
        if (notificationClosing || updateHandoff) return;
        IntPtr foreground = GetForegroundWindow();
        if (gamePanel is { Visible: true })
        {
            if (toggle && foreground == gamePanel.Handle) { ReturnFromGamePanel(); return; }
            if (foreground != gamePanel.Handle && IsWindowEnabled(gamePanel.Handle) && !gamePanel.OwnedForms.Any(f => f.Visible)) { gamePanel.Hide(); return; }
            UpdateGamePanel(); return;
        }
        if (!toggle || !IsGameWindow(foreground) || ModalWindowOpen) return;
        gamePanelReturnWindow = foreground; gamePanel ??= CreateGamePanel(); UpdateGamePanel();
        WindowState = FormWindowState.Minimized; gamePanel.Show(); gamePanel.Activate();
    }
    private GamePanelForm CreateGamePanel()
    {
        var panel = new GamePanelForm(async () => await CreatePlaylist(), async () => await Import(), async () => { if (selectedPlaylist is Guid id) await Run("Atualizando fonte e preparando playlist…", token => Synchronize(id, true, token)); }, async () => await DeletePlaylist(), async () => await ActivateSelected(), () => { operation?.Cancel(); SetStatus("Cancelamento solicitado. Aguardando a operação encerrar…"); });
        panel.Selected += id => { selectedPlaylist = id; selectedTrack = null; RefreshLibrary(); };
        panel.ReturnToGame += ReturnFromGamePanel; return panel;
    }
    private void UpdateGamePanel() => gamePanel?.UpdateState(library.Playlists, selectedPlaylist, busy, jobText.Text, progress.Style, progress.Value);
    private void ReturnFromGamePanel()
    {
        bool hadFocus = gamePanel is { Visible: true } && GetForegroundWindow() == gamePanel.Handle;
        f8Held = true; gamePanel?.Hide();
        if (hadFocus && IsGameWindow(gamePanelReturnWindow)) SetForegroundWindow(gamePanelReturnWindow);
    }
    private async Task PublishForRunningGame(CancellationToken token)
    {
        string path = await service.PublishGameLibraryAsync(token);
        string folder = selectedPlaylist is Guid id ? service.GetGameFolderName(id) : "";
        SetStatus("Biblioteca pronta em " + path + ". Playlist: " + (string.IsNullOrEmpty(folder) ? "sem faixas prontas" : folder) + ". No jogo: F1 > Audio > Custom music folder > pasta em uso > escolha a subpasta > Use this folder. Depois EA GAMES TRAX X/A. A música atual pode terminar antes da troca.");
    }
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool SetForegroundWindow(IntPtr window);
}
