using System;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace WindowsTimerApp;

public partial class MainWindow : Window
{
    private readonly ShutdownTimer timer;
    private readonly DispatcherTimer pulse = new() { Interval = TimeSpan.FromMilliseconds(200) };

    internal event Action<string>? DisplayChanged;

    internal MainWindow(ShutdownTimer timer)
    {
        this.timer = timer;
        InitializeComponent();
        Minutes.Text = timer.Minutes.ToString(CultureInfo.CurrentCulture);
        pulse.Tick += (_, _) => timer.Refresh();
        timer.Changed += TimerChanged;
        Closed += (_, _) => timer.Cancel();
        Render();
    }

    private void TimerChanged()
    {
        pulse.IsEnabled = timer.State == TimerState.Running;
        if (timer.Outcome == TimerOutcome.ShutdownFailed) RestoreWindow();
        // The tray can choose a duration too.
        if (timer.HasValidDuration && EnteredMinutes != timer.Minutes) SetMinutes(timer.Minutes);
        Render();
    }

    private int? EnteredMinutes =>
        int.TryParse(Minutes.Text, NumberStyles.None, CultureInfo.CurrentCulture, out int value) ? value : null;

    private void MinutesChanged(object sender, TextChangedEventArgs e) => timer.SetMinutes(EnteredMinutes);

    private void PresetClick(object sender, RoutedEventArgs e) =>
        SetMinutes(int.Parse((string)((Button)sender).Tag, CultureInfo.InvariantCulture));

    private void MinusClick(object sender, RoutedEventArgs e) => SetMinutes(Math.Max(ShutdownTimer.MinMinutes, timer.Minutes - 1));
    private void PlusClick(object sender, RoutedEventArgs e) => SetMinutes(Math.Min(ShutdownTimer.MaxMinutes, timer.Minutes + 1));

    private void SetMinutes(int value) => Minutes.Text = value.ToString(CultureInfo.CurrentCulture);

    private void PrimaryClick(object sender, RoutedEventArgs e) => timer.Toggle();
    private void CancelClick(object sender, RoutedEventArgs e) => timer.Cancel();

    internal void RestoreWindow()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void Render()
    {
        var state = timer.State;
        var remaining = timer.Remaining;
        bool validDuration = timer.HasValidDuration;
        string time = $"{(int)remaining.TotalHours:00}:{remaining.Minutes:00}:{remaining.Seconds:00}";
        Countdown.Text = validDuration ? time : "--:--:--";
        Status.Text = state switch
        {
            TimerState.Running => "Running",
            TimerState.Paused => "Paused",
            TimerState.Finished => "Ended",
            _ => "Ready"
        };
        Detail.Text = !validDuration ? $"Enter {ShutdownTimer.MinMinutes} to {ShutdownTimer.MaxMinutes} minutes." : timer.Outcome switch
        {
            TimerOutcome.Canceled => "Timer canceled. Windows will stay on.",
            TimerOutcome.ShutdownRequested => "Shutdown requested.",
            TimerOutcome.ShutdownFailed => $"Shutdown failed. {timer.Error}",
            _ => state switch
            {
                TimerState.Running => $"Windows will shut down at {DateTime.Now.Add(remaining):t}.",
                TimerState.Paused => "Resume the timer to set a new shutdown time.",
                _ => "Windows will shut down when the timer ends."
            }
        };
        Primary.Content = state switch
        {
            TimerState.Running => "Pause timer",
            TimerState.Paused => "Resume timer",
            _ => "Start shutdown timer"
        };
        Primary.IsEnabled = validDuration;
        DurationControls.IsEnabled = !timer.CanCancel;
        CancelTimer.Visibility = timer.CanCancel ? Visibility.Visible : Visibility.Collapsed;
        Progress.Value = validDuration ? 100d * remaining.TotalSeconds / (timer.Minutes * 60) : 0;
        foreach (var preset in Presets.Children.OfType<Button>())
        {
            if (validDuration && preset.Tag.ToString() == timer.Minutes.ToString(CultureInfo.InvariantCulture))
                preset.SetResourceReference(Control.BorderBrushProperty, "Signal");
            else
                preset.ClearValue(Control.BorderBrushProperty);
        }
        DisplayChanged?.Invoke($"Shutdown timer · {Status.Text} · {time}");
    }
}
