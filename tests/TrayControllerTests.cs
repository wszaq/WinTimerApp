using System.Windows.Forms;
using Xunit;

namespace WindowsTimerApp.Tests;

public class TrayControllerTests
{
    private static void WithTray(Action<TrayController, ShutdownTimer, MainWindow, MainWindowTests.Clock> run) => MainWindowTests.OnUiThread(() =>
    {
        var clock = new MainWindowTests.Clock();
        var timer = new ShutdownTimer(() => { }, clock);
        var window = new MainWindow(timer);
        using var tray = new TrayController(window, timer);
        run(tray, timer, window, clock);
        window.Close();
    });

    // Windows updates the menu when it opens.
    private static void OpenAndClick(TrayController tray, ToolStripItem item)
    {
        tray.UpdateMenu();
        item.PerformClick();
        tray.UpdateMenu();
    }

    [Fact]
    public void ToggleStartsPausesAndResumes() => WithTray((tray, timer, _, _) =>
    {
        Assert.Equal("Start shutdown timer", tray.Toggle.Text);
        OpenAndClick(tray, tray.Toggle);
        Assert.Equal(TimerState.Running, timer.State);
        Assert.Equal("Pause timer", tray.Toggle.Text);
        OpenAndClick(tray, tray.Toggle);
        Assert.Equal(TimerState.Paused, timer.State);
        Assert.Equal("Resume timer", tray.Toggle.Text);
        OpenAndClick(tray, tray.Toggle);
        Assert.Equal(TimerState.Running, timer.State);
    });

    [Fact]
    public void StartForSetsTheDurationInTheWindowToo() => WithTray((tray, timer, window, _) =>
    {
        window.Minutes.Text = "abc";
        tray.UpdateMenu();
        Assert.False(tray.Toggle.Enabled);
        OpenAndClick(tray, tray.StartFor.DropDownItems[1]);
        Assert.Equal(TimerState.Running, timer.State);
        Assert.Equal(30, timer.Minutes);
        Assert.Equal("30", window.Minutes.Text);
        Assert.Equal("00:30:00", window.Countdown.Text);
        Assert.False(tray.StartFor.Enabled);
    });

    [Fact]
    public void PauseInAMenuLeftOpenPastExpiryDoesNotStartANewCountdown() => WithTray((tray, timer, _, clock) =>
    {
        timer.Toggle();
        tray.UpdateMenu();
        clock.Seconds = 3600;
        timer.Refresh();
        tray.Toggle.PerformClick();
        Assert.Equal(TimerState.Finished, timer.State);
        Assert.Equal(TimerOutcome.ShutdownRequested, timer.Outcome);
    });
}
