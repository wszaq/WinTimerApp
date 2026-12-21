using System;

namespace WindowsTimerApp;

internal enum TimerOutcome { None, Canceled, ShutdownRequested, ShutdownFailed }

/// <summary>
/// One shutdown countdown, from the chosen duration to the shutdown request.
/// Call <see cref="Refresh"/> regularly while <see cref="State"/> is Running.
/// </summary>
internal sealed class ShutdownTimer
{
    public const int MinMinutes = 1;
    public const int MaxMinutes = 1440;

    private readonly Action requestShutdown;
    private readonly TimerEngine engine;

    public ShutdownTimer(Action requestShutdown, TimeProvider? clock = null)
    {
        this.requestShutdown = requestShutdown;
        engine = new TimerEngine(Minutes * 60, clock);
    }

    /// <summary>Raised after each change that a view shows, including each refresh of a running countdown.</summary>
    public event Action? Changed;

    /// <summary>The last valid duration.</summary>
    public int Minutes { get; private set; } = 60;

    /// <summary>False while the entered duration is out of range. The timer cannot start then.</summary>
    public bool HasValidDuration { get; private set; } = true;

    public TimerOutcome Outcome { get; private set; }
    public string? Error { get; private set; }
    public TimerState State => engine.State;
    public TimeSpan Remaining => TimeSpan.FromSeconds(engine.RemainingSeconds);
    public bool CanCancel => State is TimerState.Running or TimerState.Paused;

    /// <summary>Chooses a duration. Null means that the input is not a number. Ignored during a countdown.</summary>
    public void SetMinutes(int? minutes)
    {
        if (CanCancel) return;
        HasValidDuration = minutes is >= MinMinutes and <= MaxMinutes;
        if (HasValidDuration)
        {
            Minutes = minutes!.Value;
            engine.Reset(Minutes * 60);
        }
        Report(TimerOutcome.None);
    }

    /// <summary>Starts, pauses or resumes the countdown.</summary>
    public void Toggle()
    {
        if (!HasValidDuration || Refresh()) return;
        if (State == TimerState.Running)
        {
            engine.Pause();
            // The deadline can pass between the refresh and the pause.
            if (Refresh()) return;
        }
        else
        {
            if (State == TimerState.Finished) engine.Reset(Minutes * 60);
            engine.Start();
        }
        Report(TimerOutcome.None);
    }

    /// <summary>Stops the countdown. Does nothing if no countdown is active, so a late call cannot hide a shutdown request.</summary>
    public void Cancel()
    {
        if (!CanCancel) return;
        engine.Reset(Minutes * 60);
        Report(TimerOutcome.Canceled);
    }

    /// <summary>Requests the shutdown once if the countdown is over. Returns true if this call did so.</summary>
    public bool Refresh()
    {
        if (!engine.Refresh())
        {
            if (State == TimerState.Running) Changed?.Invoke();
            return false;
        }

        string? error = null;
        try { requestShutdown(); }
        catch (Exception ex) { error = ex.Message; }
        Report(error == null ? TimerOutcome.ShutdownRequested : TimerOutcome.ShutdownFailed, error);
        return true;
    }

    private void Report(TimerOutcome outcome, string? error = null)
    {
        Outcome = outcome;
        Error = error;
        Changed?.Invoke();
    }
}
