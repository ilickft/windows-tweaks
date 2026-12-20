# windows-tweaks

A collection of lightweight, zero-bloat Windows 11 tweaks compiled natively from source using built-in `.NET Framework` `csc.exe` (`0%` idle CPU, `~2–3 MB` RAM per daemon, zero external runtimes).

## Included Tweaks

| Tweak | What it does | Guide |
| :--- | :--- | :--- |
| **`workspace`** | Linux-style (`i3` / `Hyprland` / `GNOME`) virtual workspaces: `Win + 1..9` switching, auto-creation, gallery slide animations, `Win + Shift + 1..9` window move, `Win + MouseWheel` scroll. | [tweaks/workspace/README.md](tweaks/workspace/README.md) |
| **`shortcuts`** | Windows 11 Settings-themed GUI (Mica, Dark/Light theme, Accent color) + background daemon to inspect, disable, remap **55 built-in Windows shortcuts** and add new custom shortcuts without touching unmodified defaults. | [tweaks/shortcuts/README.md](tweaks/shortcuts/README.md) |
| **`launcher`** | Pop!_OS COSMIC-style floating launcher replacing the `Win`-tap Start Menu at **0% idle CPU**: `Ctrl + 1..9` open & minimized window switching, app/math/command search, optional Left/Right widget panels (off by default), and Windows 11 Settings GUI. | [tweaks/launcher/README.md](tweaks/launcher/README.md) |

---

## Installation

### 1. Pre-built EXEs (GitHub Releases)

Download ready-to-run binaries directly from the **[Releases page](https://github.com/ilickft/windows-tweaks/releases/latest)** (see [CHANGELOG.md](CHANGELOG.md) for release notes):
- **`windows-tweaks-portable.zip`** — Complete portable bundle (`apps/`, `config/`, `scripts/`).
- **`shortcuts-ui.exe`** + **`shortcuts.exe`** — Drop into any folder and open `shortcuts-ui.exe` for the Windows 11 Settings GUI.
- **`launcher.exe`** — Standalone COSMIC-style Win-key launcher + Settings GUI.
- **`workspace.exe`** (+ optional `workspace.ini`) — Standalone virtual desktop switcher daemon.

### 2. One-Line Install (Installs `workspace`, `shortcuts`, and `launcher`)

```powershell
irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1 | iex
```

This installs into `%LOCALAPPDATA%\windows-tweaks`, compiles all binaries locally, adds `workspace`, `shortcuts`, and `launcher` to your user `PATH`, registers logon auto-start, and starts the background daemons.

#### Install a Specific Tweak or Custom Options

```powershell
$install = [scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1))

# Install only the shortcuts GUI + daemon and open the Settings window immediately
& $install -Tweak shortcuts -OpenGui

# Install only workspace
& $install -Tweak workspace

# Install only the COSMIC Start Menu launcher replacement
& $install -Tweak launcher

# Install with Administrator privileges (allows shortcuts over elevated apps like Task Manager)
& $install -Elevated

# Custom directory without logon auto-start
& $install -Dir "$HOME\tools\windows-tweaks" -NoStartup
```

### 3. Local / Manual Install (`git clone`)

```powershell
git clone https://github.com/ilickft/windows-tweaks.git
cd windows-tweaks
.\install.ps1
```

Or run any tweak directly from the cloned repository without installing to `%LOCALAPPDATA%`:

```powershell
.\tweaks\shortcuts\shortcuts.ps1       # Opens the Windows 11 Settings-style Shortcuts GUI
.\tweaks\workspace\workspace.ps1 start # Starts the workspace daemon
.\tweaks\launcher\launcher.ps1 start   # Starts the COSMIC Start Menu launcher daemon
```

---

## Quick Usage

> Open a new terminal window after installing so the updated user `PATH` is loaded (or call `%LOCALAPPDATA%\windows-tweaks\bin\shortcuts.cmd` directly).

### `shortcuts` — Windows 11 Shortcut Customizer

```powershell
shortcuts                 # Open the Windows 11 Settings-themed GUI
shortcuts status          # Show daemon status, CPU, RAM, and active hook count
shortcuts stop            # Stop background daemon
shortcuts start -Elevated # Start with Admin privileges
shortcuts uninstall       # Remove logon startup and stop daemon
```

**Important safety behavior:** All built-in Windows shortcuts start enabled as **Windows Default** and are **never intercepted** unless you explicitly disable, remap, or change their action in the GUI.

### `workspace` — Linux-Style Virtual Desktops

- `Win + 1..9` — Switch to workspace `1..9` (creates missing desktops automatically)
- `Win + Shift + 1..9` — Move active window to workspace `1..9` and follow
- `Win + Alt + 1..9` — Move active window silently
- `Win + PageUp` / `Win + PageDown` or `Win + MouseWheel` — Scroll through workspaces
- `Win + `` ` `` — Toggle back and forth to previous workspace

```powershell
workspace status          # Show PID, CPU, RAM, and active virtual desktop
workspace reload          # Reload config\workspace.ini after edits
workspace restart         # Stop, recompile if changed, and start
workspace uninstall       # Remove logon startup and stop daemon
```

See [tweaks/workspace/README.md](tweaks/workspace/README.md) for full configuration tables and command references.

### `launcher` — COSMIC-Style Start Menu Launcher

- **`Win` key tap & Taskbar Start Button** — Opens or closes the floating COSMIC Launcher (`Win + E`, `Win + 1..9`, and right-click `Win+X` continue to work normally; optional Admin mode makes it work even over elevated windows)
- **Horizontal Pinned Taskbar Bar** — Shows your pinned Windows 11 taskbar apps in a top horizontal strip above the search bar (enabled by default; toggleable in Settings)
- **`Ctrl + 1..9`** — Focus/restore result `#1..#9` (shows open & **minimized** windows first when the search bar is empty)
- **`=math` / `>cmd` / `?query`** — Inline calculator, PowerShell runner, or default-browser web search
- **Optional Left & Right Widgets** — Off by default (`None`); enable `Clock`, `SystemStats`, customizable `QuickActions`, `PinnedApps`, or `Note` on either side in `launcher settings`
- **Aero Crystal Glass & Dedicated GPU** — DWMBlurGlass-inspired `AeroGlass`, `GlassBlur`, `FrostedAcrylic`, `Mica`, `Solid`, and `Custom` presets with live Preview + optional High Performance GPU preference (`GpuPreference=2;`)

```powershell
launcher                  # Start background launcher daemon
launcher settings         # Open Windows 11 Settings-style configuration GUI
launcher toggle           # Toggle launcher overlay from CLI
launcher status           # Show PID, CPU, RAM, and widget configuration
launcher update           # Update launcher to newest GitHub version
launcher uninstall        # Remove logon startup and restore Windows Start Menu
```

See [tweaks/workspace/README.md](tweaks/workspace/README.md), [tweaks/shortcuts/README.md](tweaks/shortcuts/README.md), and [tweaks/launcher/README.md](tweaks/launcher/README.md) for full configuration tables and command references.

---

## Uninstall

```powershell
# Uninstall everything
& ([scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1))) -Uninstall

# Or uninstall a single tweak
workspace uninstall
shortcuts uninstall
launcher uninstall
```

---

## Update to Newest

Update everything or pick a specific tweak to update while preserving existing configs:

```powershell
# One-line update from anywhere (updates installed tweaks to newest)
irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1 | iex

# Installed CLI updater command (added to user PATH)
windows-tweaks                 # Update all / installed tweaks to newest
windows-tweaks launcher        # Update only launcher
windows-tweaks -Select         # Interactive CLI selection
windows-tweaks -Check          # Check newest version without modifying files

# Or update a single tweak directly
launcher update
shortcuts update
workspace update
```

---

## Requirements

- **OS:** Windows 11 (verified on Build `26300` / 26H2; supports Windows 11 `22621+` / 22H2 / 23H2 / 24H2 / 25H2 / 26H2).
- **Runtime:** Built-in `.NET Framework 4.x` (`csc.exe`, WPF) — included with Windows 11, no extra downloads needed.
