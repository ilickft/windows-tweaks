# Windows Tweaks Manager (`manager`)

Lightweight Windows 11 Mica dashboard to manage **Workspace**, **Shortcuts**, **COSMIC Launcher**, and **Animeta** from one place.

## Features
- **One-Click On / Off Toggles**: Start or stop each tweak individually, or toggle all with **Enable All** / **Disable All**.
- **Open Settings Right There**: Launch **Workspace Settings** (built-in `workspace.ini` editor + live reload), **Shortcuts Settings** (`shortcuts-ui.exe`), **COSMIC Launcher Settings** (`launcher.exe --settings`), or **Animeta Settings** (`animeta.exe --gui`).
- **One-Time Admin Elevation**: If a tweak uses an elevated/Admin setting, Manager prompts UAC once when you toggle it and keeps Admin permission unlocked for remaining toggles while open.
- **Zero Background Overhead**: Closing the Manager window immediately shuts down the UI and any session Admin broker completely.
- **Oshi no Ko Custom Renders**: Features transparent official-art renders of Ai Hoshino, Aqua Hoshino, Akane Kurokawa, and MEM-cho across the app icons and UIs.

```powershell
manager                     # Build if needed & open Tweaks Manager
manager workspace-settings  # Open Workspace settings GUI
manager status              # Print active tweak count
```
