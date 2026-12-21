# Architecture

[Program.cs](../Program.cs) creates the shutdown timer, the WPF window, and the system tray icon. It supplies the timer with a shutdown action that runs the system copy of `shutdown.exe /s /t 0`.

[ShutdownTimer.cs](../ShutdownTimer.cs) holds the rules of one countdown: the valid durations, when it can start, pause, resume, or cancel, and what happened at the end. It requests the shutdown once, when a refresh first detects expiration, and records an error if the request fails. Tests can supply a simulated clock and a substitute shutdown action. The window and the tray both use this module, so neither keeps its own copy of the state.

[TimerEngine.cs](../TimerEngine.cs) measures elapsed time with `TimeProvider` for the shutdown timer. The engine keeps the remaining duration in memory. Pause preserves partial seconds. Resume starts a new elapsed-time interval. Reset cancels the countdown.

[MainWindow.xaml.cs](../MainWindow.xaml.cs) shows the shutdown timer and refreshes it with a WPF dispatcher timer while the countdown runs. If the shutdown request fails, the window opens and displays the error.

[TrayController.cs](../TrayController.cs) owns the Windows Forms notification icon. Minimizing hides the window. Closing the window stops the timer and exits the app.

[GLOSSARY.md](../GLOSSARY.md) defines the terms.
