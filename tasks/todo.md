# Windows shutdown timer rebuild

2026-10-31

- [x] Inspect the timer and identify the Aurora and AuraFlow design references.
- [x] Rebuild the timer and its main window. Keep the Windows shutdown action safe to test.
- [x] Build the app and test the timer, cancellation, and window. Record the results.

## Review

The new timer window follows the AuraFlow layout. It uses the October Aurora palette, wordmark, and three bundled typefaces.
The old app passed five of six tests. The new release passed all 11 tests.
The tests cover the tray, shutdown command failure, and one shutdown request at expiry.

The self-contained x64 build passed. The visual check used the rendered window.
The packaged app started from a clean folder. The tester started and canceled a timer, then closed the app. The PC stayed on.

## Open items

none

## GitHub release v1.0.0

- [x] Check the release settings and build the Windows x64 executable.
- [x] Set up the README, wiki, and related documentation on GitHub.
- [x] Publish the executable as a release asset. Download it without authentication and compare its SHA-256 hash with the local file.

## Release review

GitHub lists v1.0.0 as the latest public release. It includes the Windows x64 executable and SHA256SUMS.txt. All 11 tests passed.

The tester downloaded the executable without signing in. Its SHA-256 hash matched the local file, the GitHub asset digest, and the published checksum.

SHA-256: 8af6f6c7b81cc242d30fd15b50a25024485696268df8ad0bcd34a7b347ad99c8

The README and two guides are public. All four wiki pages returned HTTP 200.

## Open items

none

# Shutdown timer module

2026-12-21

- [x] Move the countdown rules from the window into `ShutdownTimer`. The window and the tray use it directly.
- [x] Fix the false "Windows will stay on" message when **Cancel timer** is selected in a tray menu that was open at expiry.
- [x] Run the tests on Windows.

# Tray controls

2026-12-21

From the approved design in `docs/superpowers/specs/2026-07-25-windows-timer-app-design.md`.

- [x] Start, pause and resume the timer from the tray menu.
- [x] Start a preset duration from the tray menu.
- [ ] Try the tray menu on Windows by hand.

# GitHub release v1.1.0

2026-12-21

- [x] Set the version to 1.1.0 in the project and the installer script.
- [x] Build the Windows x64 executable on Windows. All 23 tests passed there.
- [x] Open the released executable on a Windows PC.
- [x] Publish the release and compare the public download with the published checksum.
