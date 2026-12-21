using Xunit;

namespace WindowsTimerApp.Tests;

public class ShutdownTimerTests
{
    private readonly MainWindowTests.Clock clock = new();
    private int shutdowns;

    private ShutdownTimer Timer() => new(() => shutdowns++, clock);

    [Fact]
    public void ExpiryRequestsShutdownOnce()
    {
        var timer = Timer();
        timer.SetMinutes(1);
        timer.Toggle();
        clock.Seconds = 59;
        Assert.False(timer.Refresh());
        clock.Seconds = 60;
        Assert.True(timer.Refresh());
        Assert.False(timer.Refresh());
        Assert.Equal(1, shutdowns);
        Assert.Equal(TimerOutcome.ShutdownRequested, timer.Outcome);
    }

    [Fact]
    public void CancelAfterExpiryKeepsTheShutdownOutcome()
    {
        // A tray menu that was opened before expiry can still send Cancel after it.
        var timer = Timer();
        timer.Toggle();
        clock.Seconds = 3600;
        timer.Refresh();
        timer.Cancel();
        Assert.Equal(TimerOutcome.ShutdownRequested, timer.Outcome);
        Assert.Equal(TimerState.Finished, timer.State);
    }

    [Fact]
    public void CancelBeforeTheNextRefreshPreventsShutdown()
    {
        var timer = Timer();
        timer.Toggle();
        clock.Seconds = 3600;
        timer.Cancel();
        Assert.False(timer.Refresh());
        Assert.Equal(0, shutdowns);
        Assert.Equal(TimerOutcome.Canceled, timer.Outcome);
        Assert.Equal(TimeSpan.FromHours(1), timer.Remaining);
    }

    [Fact]
    public void PauseAfterTheDeadlineRequestsShutdown()
    {
        var timer = Timer();
        timer.Toggle();
        clock.Seconds = 3600;
        timer.Toggle();
        Assert.Equal(1, shutdowns);
        Assert.Equal(TimerState.Finished, timer.State);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(1441)]
    public void InvalidDurationBlocksStartAndKeepsTheLastValidOne(int? minutes)
    {
        var timer = Timer();
        timer.SetMinutes(15);
        timer.SetMinutes(minutes);
        timer.Toggle();
        Assert.Equal(TimerState.Idle, timer.State);
        Assert.False(timer.HasValidDuration);
        Assert.Equal(15, timer.Minutes);
    }

    [Fact]
    public void DurationCannotChangeDuringACountdown()
    {
        var timer = Timer();
        timer.Toggle();
        timer.SetMinutes(5);
        timer.Toggle();
        timer.SetMinutes(null);
        Assert.Equal(TimerState.Paused, timer.State);
        Assert.Equal(60, timer.Minutes);
        Assert.True(timer.HasValidDuration);
    }

    [Fact]
    public void FailedShutdownReportsTheErrorAndCanRestart()
    {
        var timer = new ShutdownTimer(() => throw new InvalidOperationException("Access denied"), clock);
        timer.Toggle();
        clock.Seconds = 3600;
        Assert.True(timer.Refresh());
        Assert.Equal(TimerOutcome.ShutdownFailed, timer.Outcome);
        Assert.Equal("Access denied", timer.Error);
        timer.Toggle();
        Assert.Equal(TimerState.Running, timer.State);
        Assert.Equal(TimerOutcome.None, timer.Outcome);
        Assert.Null(timer.Error);
        Assert.Equal(TimeSpan.FromHours(1), timer.Remaining);
    }
}
