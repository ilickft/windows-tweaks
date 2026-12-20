# Launcher Tweak (`launcher` — COSMIC Launcher for Windows 11)

Replaces the Windows Start Menu solo `Win`-key tap with a fast **Pop!_OS COSMIC-style** floating launcher, while leaving `Win + E`, `Win + R`, `Win + 1..9` (`workspace`), and all other `Win + <Key>` chords completely intact.

## Highlights

- **Replaces Start Menu (`Win` solo tap) at 0% idle CPU:** A dedicated `WH_KEYBOARD_LL` hook thread sleeps in `GetMessage()`, while the hidden WPF overlay runs zero background timers when closed.
- **Open & Minimized Windows (`Ctrl + 1..9`):** With an empty search bar, displays currently open windows — **including minimized windows** and windows on other Virtual Desktops — numbered `Ctrl+1` through `Ctrl+9`. Pressing `Ctrl+1..9` unminimizes, switches Virtual Desktop if needed, and focuses the window immediately.
- **Fast Unified Search:** Searches open windows, **Windows Settings pages** (e.g. `wifi`, `bluetooth`, `display`, `sound`, `dark mode`, `windows update`, `startup`, `device manager`), and all installed apps (`shell:AppsFolder` — Win32 + Microsoft Store/UWP), plus:
  - `=` or math expression (e.g. `= 128 * 16` or `2+2*5`) → inline calculator (`Enter` / `Ctrl+1` copies result)
  - `>` prefix (e.g. `> ipconfig`) → runs command in PowerShell
  - `?` prefix (e.g. `? cosmic desktop`) → opens web search in default browser
- **Optional Left / Right Widgets (Off by default):** Enable optional side panels independently in **Launcher Settings** (`None` by default):
  - `Clock` (time & date, updates only while launcher is open)
  - `SystemStats` (live CPU % and RAM usage, sampled only while open)
  - `QuickActions` (Lock PC, Turn Off Display, Task Manager, Windows Settings)
  - `PinnedApps` (customizable quick-launch buttons)
  - `Note` (editable persistent scratchpad saved to `launcher.json` across restarts)
- **Dynamic Windows 11 Glass Blur & Custom Transparency:** Defaults to pure DWM Glass Blur (`SetWindowCompositionAttribute`, configurable between `GlassBlur`, `FrostedAcrylic`, `Mica`, and `Solid`) with custom **Blur (`0–100%`)**, **Intensity (`0–100%`)**, and **Opacity (`10–100%`)** sliders in Settings, rounded corners, dynamic Windows Light/Dark mode (`AppsUseLightTheme`), and Windows Accent color.

## Shortcuts While Launcher Is Open

| Shortcut | Action |
| :--- | :--- |
| `Win` (tap) / `Esc` | Close launcher |
| `Ctrl + 1..9` | Activate / focus / launch result #1..#9 |
| `Up` / `Down` | Move selection |
| `Enter` | Activate selected window, app, calculator copy, or command |
| Gear icon (`⚙`) | Open COSMIC Launcher Settings GUI |

## Commands

```powershell
launcher                 # Start background daemon (if stopped) or show status
launcher settings        # Open Windows 11 themed Launcher Settings GUI
launcher toggle          # Toggle launcher overlay
launcher start           # Start background daemon
launcher start -Elevated # Start elevated (Win-key replacement works over Admin apps)
launcher stop            # Stop background daemon
launcher restart         # Rebuild if source changed and restart
launcher status          # Show PID, RAM, CPU, and active widget settings
launcher install [-Elevated] # Auto-start hidden at Windows logon (prompts to disable SearchHost & StartMenuExperienceHost as Admin)
launcher uninstall           # Remove auto-start, restore SearchHost & StartMenuExperienceHost if disabled (Admin), & stop
launcher disable-hosts       # Save ACLs, kill & rename SearchHost.exe / StartMenuExperienceHost.exe to .bak (Admin)
launcher enable-hosts        # Restore .exe files, original ACLs, and TrustedInstaller ownership (Admin)
```
