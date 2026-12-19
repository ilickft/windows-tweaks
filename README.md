# windows-tweaks

Lightweight Windows 11 tweaks — starting with **`workspace`**, a Linux-style virtual desktop switcher inspired by **i3**, **Hyprland**, and **GNOME** that runs in the background at **0% idle CPU** and **~2–3 MB RAM**.

## Features (`workspace`)

- **Override `Win + 1..9` cleanly:** Replaces Windows' taskbar pinned-app shortcuts with direct workspace switching (and suppresses the Start Menu popup via `WH_KEYBOARD_LL` + `0xFF` masking).
- **Auto-create missing desktops:** Pressing `Win + 4` when you only have 1 desktop automatically creates desktops `2..4` and switches to `4`.
- **Native gallery-swipe slide animation:** Uses Windows 11's internal `SwitchDesktopWithAnimation` (`animate = true` by default) to slide left/right smoothly between desktops — or set `animate = false` for instant `i3`-style cuts.
- **Move windows across workspaces:** `Win + Shift + 1..9` moves the focused window and follows it (`movetoworkspace`); `Win + Alt + 1..9` moves it silently without switching (`movetoworkspacesilent`).
- **Scroll & cycle workspaces:** `Win + PageUp` / `Win + PageDown` or `Win + Mouse Wheel` scrolls through desktops with wrap-around. The mouse hook is only attached while `Win` is held down and removed immediately on release, adding **0% overhead** during normal mouse use.
- **Back-and-forth toggling:** `Win + `` ` `` jumps between your current and previous workspace (optional `auto_back_and_forth = true` in config).
- **Auto-prune trailing empty workspaces:** Removes trailing empty auto-created desktops when leaving them (`prune_empty = auto` / `true` / `false`).
- **Focus restoration:** Tracks the last focused window per workspace and hands focus to the desktop shell on empty workspaces so keystrokes don't leak to a hidden desktop.
- **Zero external dependencies:** Compiles locally from pure C# source ([scripts/workspace.cs](scripts/workspace.cs)) using the built-in Windows `.NET Framework` `csc.exe` compiler into a trayless Win32 `/target:winexe` binary.

---

## Installation

### 1. One-Line PowerShell Install (Recommended)

Open PowerShell and run:

```powershell
irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1 | iex
```

This installs to `%LOCALAPPDATA%\windows-tweaks`, compiles `apps\workspace.exe`, adds `workspace` to your user `PATH`, registers logon auto-start, and starts the background daemon immediately.

#### Install with Elevated Privileges (Works over Admin / UAC windows)

Windows blocks non-elevated keyboard hooks when an Administrator window (like Task Manager, Registry Editor, or an elevated terminal) is focused. To allow `Win + 1..9` over elevated apps:

```powershell
& ([scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1))) -Elevated
```

#### Custom Install Options

```powershell
$script = [scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1))

# Custom directory, skip auto-start registration
& $script -Dir "$HOME\tools\windows-tweaks" -NoStartup

# Overwrite an existing config\workspace.ini with repo defaults
& $script -ForceConfig
```

### 2. Local / Manual Install (`git clone`)

```powershell
git clone https://github.com/ilickft/windows-tweaks.git
cd windows-tweaks
.\install.ps1
```

Or run directly from the cloned folder without installing to `%LOCALAPPDATA%`:

```powershell
.\scripts\workspace.ps1 start
.\scripts\workspace.ps1 install   # Optional: enable auto-start at Windows login
```

---

## Shortcuts

| Shortcut | Action |
| :--- | :--- |
| `Win + 1..9` | Switch to workspace `1..9` (creates missing desktops automatically) |
| `Win + Shift + 1..9` | Move active window to workspace `1..9` and follow it |
| `Win + Alt + 1..9` | Move active window silently (stay on current workspace) |
| `Win + PageUp` / `Win + PageDown` | Switch to previous / next workspace |
| `Win + Mouse Wheel` | Scroll up/down through workspaces |
| `Win + `` ` `` | Toggle back and forth to previous workspace |

---

## CLI Commands

Once installed (open a new terminal if you just installed so `PATH` refreshes, or call `.\scripts\workspace.ps1` directly):

```powershell
workspace start               # Start background daemon
workspace start -Elevated     # Start elevated (works over Admin windows)
workspace stop                # Stop background daemon cleanly
workspace restart             # Stop, recompile if workspace.cs changed, and start
workspace status              # Show PID, RAM, CPU, and active Windows virtual desktop
workspace reload              # Reload config\workspace.ini without restarting
workspace build               # Compile apps\workspace.exe from scripts\workspace.cs
workspace install             # Register Windows logon auto-start and launch daemon
workspace install -Elevated   # Register elevated Scheduled Task at logon
workspace uninstall           # Remove logon auto-start and stop daemon
workspace switch <1-9>        # Switch to workspace N from CLI
workspace move <1-9>          # Move active window to workspace N from CLI
workspace config              # Print config\workspace.ini path and contents
workspace help                # Show command and shortcut summary
```

---

## Configuration (`config\workspace.ini`)

Edit `config\workspace.ini` (located at `%LOCALAPPDATA%\windows-tweaks\config\workspace.ini` when installed), then run `workspace reload` to apply changes immediately:

| Key | Default | Description |
| :--- | :--- | :--- |
| `animate` | `true` | `true` = Windows 11 gallery-style slide animation (`SwitchDesktopWithAnimation`); `false` = instant cut (`SwitchDesktop`). |
| `follow_on_move` | `true` | `true` = `Win + Shift + 1..9` moves window and switches with it; `false` = silent move. |
| `alt_silent_move` | `true` | `true` = `Win + Alt + 1..9` always moves the active window silently. |
| `auto_back_and_forth` | `false` | `true` = pressing `Win + N` while already on workspace `N` switches back to the previous workspace (`i3` style). |
| `backtick_toggle` | `true` | Enables `Win + `` ` `` to toggle between current and previous workspace. |
| `page_scroll` | `true` | Enables `Win + PageUp` / `Win + PageDown`. |
| `wheel_scroll` | `true` | Enables `Win + Mouse Wheel` (hook only installed while `Win` is held). |
| `wrap_around` | `true` | `true` = wrap from last workspace back to `1` and vice versa when stepping. |
| `prune_empty` | `auto` | `auto` = remove trailing empty auto-created desktops on leave; `true` = remove any trailing empty desktops; `false` = keep all desktops. |
| `focus_restore` | `true` | Focuses the last/top window on the target desktop, or the shell on an empty desktop. |
| `name_workspaces` | `false` | `true` = names newly created desktops `Workspace 1`..`Workspace 9`. |
| `max_workspaces` | `9` | Highest workspace index (`1..9`) controlled by shortcuts. |

---

## Uninstall

If installed via `install.ps1`:

```powershell
# Remote one-line uninstall
& ([scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1))) -Uninstall

# Or from a local clone / saved install.ps1:
.\install.ps1 -Uninstall
```

Or step-by-step from any PowerShell window:

```powershell
workspace uninstall
```

Then delete `%LOCALAPPDATA%\windows-tweaks` and remove `%LOCALAPPDATA%\windows-tweaks\bin` from your user `PATH` if desired.

---

## Requirements & Compatibility

- **OS:** Windows 11 (verified on Build `26300` / 26H2; supports Windows 11 `22621+` / 22H2 / 23H2 / 24H2 / 25H2 / 26H2 COM vtable layouts).
- **Runtime:** Built-in `.NET Framework 4.x` (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe`) — included with Windows, no downloads or SDKs required.
