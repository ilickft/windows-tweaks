# Shortcuts Tweak (`shortcuts`)

A native Windows 11 Settings-themed GUI and ultra-lightweight background hook daemon (`0%` idle CPU, `~2–3 MB` RAM) to inspect, disable, remap, and create global keyboard shortcuts on Windows 11.

## Safety First: Zero Unwanted Overrides
At startup, all **55 built-in Windows shortcuts** (Explorer, Settings, Search, Snap Layouts, Virtual Desktops, Snipping Tool, Taskbar, etc.) are pre-populated in the UI as **Windows Default**.  
**Unmodified built-in shortcuts are never intercepted** — `shortcuts.exe` passes them natively to Windows (`CallNextHookEx`). A shortcut is only hooked when you explicitly **disable** it, **remap** it, **change its action**, or **add a new custom shortcut**.

## GUI Highlights
- **Native Windows 11 Theme:** Uses Windows 11 Mica backdrop (`DWMWA_SYSTEMBACKDROP_TYPE`), rounded window corners, Windows Light/Dark mode (`AppsUseLightTheme`), Windows Accent color, and `Segoe Fluent Icons`.
- **Live Shortcut Recorder:** Press `"Record shortcut"` and press any combo (even `Win + E`, `Win + Shift + S`, `Alt + Space`, `CapsLock`) — captured cleanly without triggering Windows or popping up the Start Menu.
- **Strict Conflict Protection:** Blocks adding, saving, re-enabling, or resetting a shortcut if its hotkey conflicts with any enabled built-in, custom, or active Workspace tweak shortcut, plus warns on protected system shortcuts (`Win + L`, `Alt + Tab`).
- **Instant Hot-Reload:** Saving changes immediately writes `config/shortcuts.json` and signals the background daemon with no restart needed.
- **Zero UI Overhead at Idle:** Closing the Settings window exits `shortcuts-ui.exe` completely; only the tiny `shortcuts.exe` daemon stays in the background.

## Supported Custom Actions
- **Built-in Windows Action** (rebind any Windows system shortcut to a new trigger key)
- **Launch App / File / URL** (with optional arguments, hidden window, or Run as Administrator)
- **Run PowerShell Command** (hidden or visible)
- **Send Key Combo (Remap)** (chords like `Win + Q` → `Alt + F4`, or 1:1 key swaps like `CapsLock` → `Esc`)
- **Window Control** (`CloseWindow`, `MinimizeWindow`, `ToggleMaximize`, `ToggleAlwaysOnTop`, `CenterWindow`)
- **System / Media** (`VolumeUp`, `VolumeDown`, `VolumeMute`, `MediaPlayPause`, `MediaNext`, `MediaPrev`, `LockPC`, `SleepDisplay`, `RestartExplorer`)

## Usage

```powershell
shortcuts                 # Open Windows 11 Settings GUI (and start daemon)
shortcuts start           # Start background daemon only
shortcuts start -Elevated # Start elevated (hooks work over Admin windows)
shortcuts status          # Show PID, RAM, CPU, and active override count
shortcuts stop            # Stop background daemon
shortcuts restart         # Rebuild if source changed and restart daemon
shortcuts install         # Enable Windows logon auto-start
shortcuts uninstall       # Remove auto-start and stop daemon
```
