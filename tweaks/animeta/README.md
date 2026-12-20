# Animeta (`animeta`)

Lightweight, `0%` idle CPU Windows 11 window animation engine + friendly Windows 11 Settings GUI.

## Animations

| Event | Default Animation | How it behaves |
| :--- | :--- | :--- |
| **Window Open / Unminimize** | **Genie Open** (`SpringPop` also included) | Emerges along a smooth S-curve out of the app's taskbar button into its window position. |
| **Minimize** | **Genie Minimize** | Warps smoothly down into the exact taskbar icon position for that app. |
| **Close (app remains on taskbar)** | **Genie Close** | When the app is pinned or still has another open window, glides cleanly back into its taskbar slot. |
| **Close (app disappears from taskbar)** | **Kinetic Shred** (`Shatter` & `Vaporize` also included) | When closing an unpinned app's final window, quickly slices and shreds it right in place. |

## GUI & Commands

Non-technical users can simply double-click **`animeta.exe`** or run `animeta` to open the Windows 11 Settings GUI featuring:
- Interactive miniature **Live Preview Stage** + **Test on Screen** button
- One-click **Start / Stop Engine** and **Run at Windows startup** toggles
- Dropdowns for Open, Minimize, Taskbar Close, and Destroy animations + duration (`300–600ms` slider range, `400ms` default; custom `20–5000ms` preserved via CLI or JSON), curve, and slice sliders
- **Run as Administrator** option to animate elevated apps (Task Manager, Admin Terminal, etc.)
- **Disable Windows window shadows** while Animeta is active (enabled by default, toggleable in GUI; automatically restored on disable/stop/uninstall)
- Excluded apps list (includes Roblox, Unity/Unreal/GLFW/DXGI game classes by default) & unpainted launch-frame / fullscreen game skip
- **Emergency Panic Shortcut (`Ctrl + Alt + Shift + Backspace`)**: Immediately uncloaks/unhides all windows, restores native Windows animations & shadows (plus Windows Start/Search hosts if disabled), and stops all running `windows-tweaks` daemons.

```powershell
animeta                    # Start daemon (if needed) & open Settings GUI
animeta start [-Elevated]  # Start background animation engine
animeta stop               # Stop background engine & restore Windows animations/shadows
animeta restart            # Rebuild if changed & restart
animeta status             # Show PID, CPU, RAM, and active presets
animeta preview destroy    # Trigger a quick standalone overlay preview
animeta speed 400          # Set all animation durations (UI slider 300-600ms; CLI supports 20-5000ms custom or 'default')
animeta speed 220 open     # Set custom Open duration only (open|minimize|close|destroy|all)
animeta install [-Elevated]# Auto-start at Windows login
animeta uninstall          # Remove startup entry & stop
```
