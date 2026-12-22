using System.Diagnostics;
using System.Runtime.InteropServices;
using Burnout3.PlaylistStudio.Core;

namespace Burnout3.PlaylistStudio.App;

// Normal companion window; no game hooks, injection, or input interception.
internal sealed class GamePanelForm : Form
{
    private readonly PanelPlaylistCombo selection = new() { Dock = DockStyle.Fill, Margin = Padding.Empty };
    private readonly TextBox status = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = PanelPalette.Canvas, ForeColor = PanelPalette.Ink, Font = new Font("Segoe UI", 15, FontStyle.Bold), Margin = Padding.Empty };
    private readonly ProgressBar progress = new() { Dock = DockStyle.Bottom, Height = 4, Visible = false };
    private readonly List<Button> actions = [];
    private readonly Button cancel;
    private readonly Button back;
    private readonly Button previousPlaylist;
    private readonly Button nextPlaylist;
    private readonly PanelStatusDot statusDot = new() { Dock = DockStyle.Left, Width = 30 };
    private readonly ToolTip panelTips = new();
    private bool filling;
    internal event Action<Guid>? Selected;
    internal event Action? ReturnToGame;
    internal bool HasOpenPopup => selection.DroppedDown;
    internal GamePanelForm(Action create, Action import, Action refresh, Action remove, Action use, Action cancelOperation)
    {
        SuspendLayout(); Text = "Playlist Studio · F8 / Esc para voltar";
        AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96, 96); Font = new Font("Segoe UI", 10);
        ClientSize = new Size(780, 574); MinimumSize = new Size(780, 574);
        StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.None;
        MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = false; KeyPreview = true;
        BackColor = PanelPalette.Canvas; ForeColor = PanelPalette.Ink;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), RowCount = 10, ColumnCount = 1, BackColor = PanelPalette.Canvas };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (int height in new[] { 66, 36, 98, 16, 72, 20, 56 }) layout.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        var header = new Panel { Dock = DockStyle.Fill, BackColor = PanelPalette.Canvas, Margin = Padding.Empty };
        var brand = new PanelHeader { Dock = DockStyle.Fill };
        var headerActions = new TableLayoutPanel { Dock = DockStyle.Right, Width = 124, ColumnCount = 2, RowCount = 1, BackColor = PanelPalette.Canvas, Padding = new Padding(6, 5, 0, 14) };
        headerActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64)); headerActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var f8 = new Label { Text = "F8", Font = new Font("Arial", 18, FontStyle.Bold | FontStyle.Italic), ForeColor = PanelPalette.Ink, TextAlign = ContentAlignment.MiddleCenter, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 12, 0) };
        var close = new PanelActionButton { Text = "×", Dock = DockStyle.Fill, Minimal = true, AccessibleName = "Fechar painel e voltar ao jogo", TabStop = false };
        close.Click += (_, _) => ReturnToGame?.Invoke(); headerActions.Controls.Add(f8, 0, 0); headerActions.Controls.Add(close, 1, 0);
        header.Controls.Add(brand); header.Controls.Add(headerActions); layout.Controls.Add(header, 0, 0);
        var selectedLabel = new Label { Text = "PLAYLIST SELECIONADA", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = PanelPalette.Muted, TextAlign = ContentAlignment.BottomLeft, Margin = new Padding(4, 0, 0, 6) };
        layout.Controls.Add(selectedLabel, 0, 1);
        var selector = new PanelOutline { Dock = DockStyle.Fill, Margin = Padding.Empty };
        previousPlaylist = new PanelActionButton { Text = "‹  LB", Dock = DockStyle.Left, Width = 125, Minimal = true, AccessibleName = "Playlist anterior; LB", TabStop = false };
        nextPlaylist = new PanelActionButton { Text = "RB  ›", Dock = DockStyle.Right, Width = 125, Minimal = true, AccessibleName = "Próxima playlist; RB", TabStop = false };
        previousPlaylist.Click += (_, _) => ChangePlaylist(-1); nextPlaylist.Click += (_, _) => ChangePlaylist(1);
        selector.Controls.Add(selection); selector.Controls.Add(previousPlaylist); selector.Controls.Add(nextPlaylist); layout.Controls.Add(selector, 0, 2);
        PanelActionButton ActionButton(string text, string glyph, Action action, bool destructive = false)
        {
            var button = new PanelActionButton { Text = text, Glyph = glyph, Destructive = destructive, Dock = DockStyle.Fill, AccessibleName = text };
            button.Click += (_, _) => action(); actions.Add(button); return button;
        }
        var createButton = ActionButton("Nova", "+", create); createButton.AccessibleName = "Nova playlist";
        var importButton = ActionButton("Importar", "import", import); importButton.AccessibleName = "Importar link ou MP3";
        var refreshButton = ActionButton("Atualizar", "refresh", refresh);
        var removeButton = ActionButton("Remover", "delete", remove, true); removeButton.AccessibleName = "Remover playlist";
        var applyButton = ActionButton("USAR NO JOGO", "X", use); applyButton.Primary = true; applyButton.AccessibleName = "Usar playlist no jogo; X";
        layout.Controls.Add(applyButton, 0, 4);
        var secondary = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = Padding.Empty, BackColor = PanelPalette.Canvas };
        for (int i = 0; i < 4; i++) { secondary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25)); actions[i].Margin = new Padding(i == 0 ? 0 : 6, 0, i == 3 ? 0 : 6, 0); secondary.Controls.Add(actions[i], i, 0); }
        layout.Controls.Add(secondary, 0, 6);
        var statusArea = new Panel { Dock = DockStyle.Fill, BackColor = PanelPalette.Canvas, Padding = new Padding(4, 18, 0, 5), Margin = Padding.Empty };
        cancel = new PanelActionButton { Text = "Cancelar", Dock = DockStyle.Right, Width = 122, Visible = false, AccessibleName = "Cancelar operação" }; cancel.Click += (_, _) => cancelOperation();
        statusArea.Controls.Add(status); statusArea.Controls.Add(statusDot); statusArea.Controls.Add(cancel); layout.Controls.Add(statusArea, 0, 7); layout.Controls.Add(progress, 0, 8);
        var footer = new Panel { Dock = DockStyle.Fill, BackColor = PanelPalette.Canvas, Margin = Padding.Empty };
        var legend = new PanelLegend { Dock = DockStyle.Fill };
        back = new PanelActionButton { Text = "Voltar  ·  Esc", Glyph = "B", Dock = DockStyle.Right, Width = 270, Minimal = true, AccessibleName = "Voltar ao jogo; B ou Escape", Margin = new Padding(0, 12, 0, 20) }; back.Click += (_, _) => ReturnToGame?.Invoke();
        var backArea = new Panel { Dock = DockStyle.Right, Width = 280, Padding = new Padding(6, 14, 0, 25), BackColor = PanelPalette.Canvas }; backArea.Controls.Add(back);
        footer.Controls.Add(legend); footer.Controls.Add(backArea); layout.Controls.Add(footer, 0, 9);
        Controls.Add(layout);
        selection.AccessibleName = "Playlist selecionada; LB e RB para trocar; Enter abre a lista";
        status.AccessibleName = "Status da operação";
        panelTips.SetToolTip(selection, "Clique para abrir a lista; LB/RB selecionam sem aplicar. X solicita a troca.");
        selection.SelectedIndexChanged += (_, _) => { if (!filling && selection.SelectedItem is Entry item) Selected?.Invoke(item.Id); };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape && !selection.DroppedDown) { e.SuppressKeyPress = true; ReturnToGame?.Invoke(); } };
        FormClosing += (_, e) => { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; ReturnToGame?.Invoke(); } };
        Shown += (_, _) => selection.Focus();
        ResumeLayout(true);
    }
    private void ChangePlaylist(int direction)
    {
        if (selection.Enabled && selection.Items.Count > 0)
            selection.SelectedIndex = PanelController.MoveIndex(selection.SelectedIndex, selection.Items.Count, direction);
    }
    protected override void Dispose(bool disposing) { if (disposing) panelTips.Dispose(); base.Dispose(disposing); }
    internal void HandlePadCommand(PanelCommand command)
    {
        if (command == PanelCommand.None) return;
        if (command == PanelCommand.Return) { ReturnToGame?.Invoke(); return; }
        if (command is PanelCommand.PreviousPlaylist or PanelCommand.NextPlaylist)
        {
            if (selection.Enabled && selection.Items.Count > 0)
                selection.SelectedIndex = PanelController.MoveIndex(selection.SelectedIndex, selection.Items.Count, command == PanelCommand.NextPlaylist ? 1 : -1);
            return;
        }
        if (command == PanelCommand.Apply) { if (actions[4].Enabled) actions[4].PerformClick(); return; }
        var targets = new Control[] { selection, actions[4] }.Concat(actions.Take(4)).Concat(new[] { cancel, back }).Where(c => c.Enabled && c.Visible).ToArray();
        int current = Array.FindIndex(targets, c => c.Focused);
        if (command is PanelCommand.NextControl or PanelCommand.PreviousControl)
        {
            int next = PanelController.MoveIndex(current, targets.Length, command == PanelCommand.NextControl ? 1 : -1);
            if (next >= 0) targets[next].Focus();
        }
        else if (command == PanelCommand.Confirm)
        {
            if (selection.Focused && actions[4].Enabled) actions[4].Focus();
            else if (current >= 0 && targets[current] is Button button) button.PerformClick();
        }
    }
    internal void UpdateState(IReadOnlyList<Playlist> playlists, Guid? selected, bool busy, string message, ProgressBarStyle style, int value)
    {
        var entries = playlists.Select(p => new Entry(p.Id, $"{p.Name} · {p.Tracks.Count} {(p.Tracks.Count == 1 ? "faixa" : "faixas")}")).ToArray();
        if (!selection.Items.Cast<Entry>().SequenceEqual(entries)) { filling = true; selection.Items.Clear(); selection.Items.AddRange(entries.Cast<object>().ToArray()); filling = false; }
        filling = true; int index = Array.FindIndex(entries, p => p.Id == selected); if (selection.SelectedIndex != index) selection.SelectedIndex = index; filling = false;
        selection.Enabled = !busy; for (int i = 0; i < actions.Count; i++) actions[i].Enabled = !busy && (i == 0 || selected.HasValue);
        cancel.Enabled = cancel.Visible = busy; progress.Visible = busy;
        previousPlaylist.Enabled = nextPlaylist.Enabled = selection.Enabled && entries.Length > 1;
        var playlist = playlists.FirstOrDefault(p => p.Id == selected);
        string title = playlist?.Name ?? "Nenhuma playlist";
        string detail = playlist is null ? "Crie uma playlist para começar" : $"{playlist.Tracks.Count} {(playlist.Tracks.Count == 1 ? "faixa" : "faixas")}";
        if (selection.PlaylistTitle != title || selection.TrackCount != detail) { selection.PlaylistTitle = title; selection.TrackCount = detail; selection.Invalidate(); }
        if (status.Text != message) { status.Text = message; status.AccessibleDescription = message; panelTips.SetToolTip(status, message); }
        statusDot.ForeColor = busy ? PanelPalette.Orange : message.Contains("falh", StringComparison.OrdinalIgnoreCase) || message.Contains("Não foi possível", StringComparison.OrdinalIgnoreCase) ? PanelPalette.Red : playlist is null ? PanelPalette.Muted : PanelPalette.Green;
        var nextStyle = busy ? style : ProgressBarStyle.Continuous; if (progress.Style != nextStyle) progress.Style = nextStyle; progress.Value = value;
    }
    private sealed record Entry(Guid Id, string Name) { public override string ToString() => Name; }
}

public sealed partial class StudioForm
{
    private GamePanelForm? gamePanel;
    private readonly System.Windows.Forms.Timer gamePanelTimer = new() { Interval = 40 };
    private readonly PanelVisibility panelVisibility = new();
    private readonly PanelController panelController = new();
    private readonly PanelXInput panelXInput = new();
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
        if (notificationClosing || updateHandoff) return;
        long now = Environment.TickCount64;
        bool visible = gamePanel is { Visible: true };
        var buttons = PanelPadButtons.None;
        if (!visible)
        {
            buttons = panelXInput.Read(now);
            if (!pressed && buttons == PanelPadButtons.None)
            {
                // Release bookkeeping needs no foreground process inspection while idle.
                panelVisibility.Update(false, false, PanelForeground.Transient, now);
                panelController.Update(buttons, now, true, false);
                return;
            }
        }
        IntPtr foreground = GetForegroundWindow();
        PanelForeground context = ClassifyPanelForeground(foreground);
        bool modal = ModalWindowOpen || (gamePanel is { IsHandleCreated: true } && !IsWindowEnabled(gamePanel.Handle));
        var visibility = panelVisibility.Update(pressed, visible, context, now, modal);
        if (visibility == PanelVisibilityAction.Close) { ReturnFromGamePanel(); return; }
        if (visibility == PanelVisibilityAction.Hide) { panelController.Suspend(); gamePanel?.Hide(); return; }
        if (gamePanel is { Visible: true })
        {
            if (context == PanelForeground.Panel && !modal)
                gamePanel.HandlePadCommand(panelController.Update(panelXInput.Read(now), now, false, true));
            else if (context == PanelForeground.Game && foreground == gamePanelReturnWindow && !modal)
            {
                // If Takedawn retained focus, B may dismiss the companion; ignore every other action.
                var commandInGame = panelController.Update(panelXInput.Read(now), now, false, true);
                if (commandInGame == PanelCommand.Return) ReturnFromGamePanel();
            }
            else panelController.Suspend();
            UpdateGamePanel(); return;
        }
        if (context != PanelForeground.Game || modal) { panelController.Suspend(); return; }
        var command = panelController.Update(buttons, now, true, false);
        if (visibility != PanelVisibilityAction.Open && command != PanelCommand.Open) return;
        // A foreground change during this tick must never activate over another application.
        if (!IsGameWindow(GetForegroundWindow())) { panelController.Suspend(); return; }
        panelController.Suspend();
        gamePanelReturnWindow = foreground; gamePanel ??= CreateGamePanel(); UpdateGamePanel();
        WindowState = FormWindowState.Minimized; gamePanel.TopMost=true; gamePanel.Show(); gamePanel.Activate();
    }
    private PanelForeground ClassifyPanelForeground(IntPtr foreground)
    {
        if (foreground == IntPtr.Zero) return PanelForeground.Transient;
        if (gamePanel is { IsHandleCreated: true } && foreground == gamePanel.Handle)
            return gamePanel.HasOpenPopup ? PanelForeground.StudioChild : PanelForeground.Panel;
        GetWindowThreadProcessId(foreground, out uint processId);
        if (processId == 0) return PanelForeground.Transient;
        // Includes native ComboLBox popups, MessageBox and nested WinForms/native dialogs.
        if (processId == (uint)Environment.ProcessId) return PanelForeground.StudioChild;
        return IsGameWindow(foreground) ? PanelForeground.Game : PanelForeground.OtherApplication;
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
        panelVisibility.SuppressUntilRelease(); panelController.Suspend(); gamePanel?.Hide();
        if (hadFocus && IsGameWindow(gamePanelReturnWindow)) SetForegroundWindow(gamePanelReturnWindow);
    }
    private async Task PublishForRunningGame(CancellationToken token)
    {
        if(service.CurrentRadioPlaylist(gameConfigurationPath)!=null)
        {
            SetStatus("Selecione uma playlist pronta e pressione X ou Usar no jogo. A troca ocorre na próxima faixa.");
            return;
        }
        string path = await service.PublishGameLibraryAsync(token);
        string folder = selectedPlaylist is Guid id ? service.GetGameFolderName(id) : "";
        SetStatus("Biblioteca publicada em " + path + ". Playlist: " + (string.IsNullOrEmpty(folder) ? "sem faixas prontas" : folder) + ". Selecione a playlist e pressione Usar no jogo ou X no controle para solicitar a troca.");
    }
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
    [DllImport("user32.dll")] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool SetForegroundWindow(IntPtr window);
}
