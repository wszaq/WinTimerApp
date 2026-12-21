using System;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;

namespace WindowsTimerApp;

internal sealed class TrayController : IDisposable
{
    private readonly ShutdownTimer timer;
    private readonly NotifyIcon icon;
    private readonly Icon? appIcon;
    private TimerState shownState;

    internal ContextMenuStrip Menu { get; } = new();
    internal ToolStripMenuItem Toggle { get; } = new();
    internal ToolStripMenuItem StartFor { get; } = new("Start for");
    internal ToolStripMenuItem Cancel { get; } = new("Cancel timer");

    public TrayController(MainWindow window, ShutdownTimer timer)
    {
        this.timer = timer;
        Toggle.Click += (_, _) => IfStillShown(timer.Toggle);
        foreach (var (minutes, label) in new[] { (15, "15 min"), (30, "30 min"), (60, "1 hour"), (120, "2 hours") })
            StartFor.DropDownItems.Add(label, null, (_, _) => IfStillShown(() =>
            {
                timer.SetMinutes(minutes);
                timer.Toggle();
            }));
        Cancel.Click += (_, _) => timer.Cancel();

        Menu.Items.Add("Open timer", null, (_, _) => window.RestoreWindow());
        Menu.Items.AddRange(new ToolStripItem[] { Toggle, StartFor, Cancel });
        Menu.Items.Add("Exit", null, (_, _) => window.Close());
        Menu.Opening += (_, _) => UpdateMenu();
        UpdateMenu();

        appIcon = Icon.ExtractAssociatedIcon(Environment.ProcessPath!);
        icon = new NotifyIcon { Icon = appIcon ?? SystemIcons.Application, Text = "Shutdown timer", ContextMenuStrip = Menu, Visible = true };
        icon.DoubleClick += (_, _) => window.RestoreWindow();
        window.StateChanged += (_, _) => { if (window.WindowState == WindowState.Minimized) window.Hide(); };
        window.DisplayChanged += text => icon.Text = text;
    }

    internal void UpdateMenu()
    {
        shownState = timer.State;
        Toggle.Text = shownState switch
        {
            TimerState.Running => "Pause timer",
            TimerState.Paused => "Resume timer",
            _ => "Start shutdown timer"
        };
        Toggle.Enabled = timer.HasValidDuration;
        StartFor.Enabled = !timer.CanCancel;
        Cancel.Enabled = timer.CanCancel;
    }

    // The countdown can end while the menu is open. A late "Pause timer" must not start a new countdown.
    private void IfStillShown(Action action)
    {
        if (timer.State == shownState) action();
    }

    public void Dispose()
    {
        icon.Dispose();
        Menu.Dispose();
        appIcon?.Dispose();
    }
}
