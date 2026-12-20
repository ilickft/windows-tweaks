# Workspace Tweak (`workspace`)

Linux-style virtual desktop switcher for Windows 11 inspired by **i3**, **Hyprland**, and **GNOME** (`0%` idle CPU, `~2–3 MB` working set).

## Shortcuts

| Shortcut | Action |
| :--- | :--- |
| `Win + 1..9` | Switch to workspace `1..9` (auto-creates missing desktops; if dragging a window, carries it with the cursor!) |
| `Win + Shift + 1..9` | Move active window to workspace `1..9` and follow |
| `Win + Alt + 1..9` | Move active window silently (stay on current workspace) |
| `Win + PageUp` / `Win + PageDown` | Previous / Next workspace |
| `Win + Mouse Wheel` | Scroll through workspaces (mouse hook only active while `Win` is held) |
| `Win + `` ` `` | Toggle back and forth to previous workspace |

## Commands

```powershell
workspace start               # Start background daemon
workspace start -Elevated     # Start elevated (works over Admin windows)
workspace stop                # Stop background daemon
workspace restart             # Rebuild if workspace.cs changed & restart
workspace status              # Show PID, CPU, RAM, and active virtual desktop
workspace reload              # Reload config\workspace.ini
workspace install             # Register Windows logon auto-start
workspace uninstall           # Remove logon auto-start & stop
workspace switch <1-9>        # Switch to workspace N via CLI
workspace move <1-9>          # Move active window via CLI
workspace config              # Print config\workspace.ini
```
