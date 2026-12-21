# Changelog

All notable releases and changes to **windows-tweaks** are documented here.
Feature updates increment the minor version (`v1.X.0`), and pushes to `main` automatically increment the patch version (`v1.X.Y`) when `VERSION` matches an existing tag.

## v1.13.2 — Fix Flash & Early Unhide When Restoring/Launching Minimized Apps (`animeta`)

### Fixed
- **Zero-Flash Minimized Window Restore & Early-Unhide Race (`animeta`)**:
  - Prevented trailing `EVENT_OBJECT_SHOW` and secondary restore events (`ShowWindow(SW_RESTORE)` + `ShowWindow(SW_SHOW)` / `SetForegroundWindow` from single-instance apps or launchers) from calling `TempWindowHideGuard.Restore(hwnd)` while a restore/open animation is queued or active (`_openPipelineTicks` + `TempWindowHideGuard.IsAnimating` + `IsRecentlyAnimated`), eliminating animations playing over already-opened windows.
  - Added immediate restore detection on `EVENT_SYSTEM_FOREGROUND` (`_minimizedHwnds` check before `EVENT_SYSTEM_MINIMIZEEND` arrives) and prioritized `WM_APP_PREP_OPEN` ahead of background `WM_APP_PRECAPTURE` (`PrintWindow`) on `_captureThread`.
  - Pre-disabled DWM native transitions (`TransitionGuard.DisableForWindow`) on existing windows at startup and on `HandleMinimize` (`EVENT_SYSTEM_MINIMIZESTART`), and applied `TempWindowHideGuard.PreHideMinimized` (`LWA_ALPHA = 0` only while iconic with zero idle CPU timer overhead) so Frame 0 on restore never flashes before the Genie Open animation starts (restored automatically on `--stop`, config reload to `None`/disabled, or exit).

## v1.13.1 — Include Standalone `manager.exe` Asset in GitHub Releases

### Fixed
- Added `release-assets/manager.exe` and updated release download notes in `.github/workflows/release.yml` so standalone `manager.exe` is uploaded directly alongside `windows-tweaks-portable.zip`.

## v1.13.0 — Unified Tweaks Manager GUI, Workspace Settings & *Oshi no Ko* Windows 11 Theme

### Added
- **Unified Tweaks Manager (`manager.exe` / `manager.ps1`)**:
  - Windows 11 Mica dashboard listing **`workspace`**, **`shortcuts`**, **`launcher`**, and **`animeta`** with **one-click On/Off toggles** and quick **Enable All / Disable All** actions.
  - Direct **Open Settings** buttons on every card, including a new Windows 11 Mica **Workspace Settings** window (`workspace gui` / `manager --workspace-settings`) for configuring all `workspace.ini` options with live daemon reload.
  - **One-Time Admin Elevation Session**: When toggling a tweak that has an Admin setting configured (`runElevated`, elevated Scheduled Task, or elevated running process), Manager requests UAC approval once and keeps an isolated session helper (`--admin-agent`) alive via `Medium`-IL SACL named pipe so subsequent elevated toggles need no repeat UAC prompts, while non-admin tweaks remain standard user.
  - **Zero-Residue Exit**: Closing Manager completely shuts down the dashboard and terminates the elevated helper immediately via explicit shutdown + parent-PID watchdog (zero tray or background residue).
- **Transparent *Oshi no Ko* Artwork & App Icons Across All Apps**:
  - Embedded multi-resolution `.ico` Win32 icons (`/win32icon:`) and crisp alpha-transparent PNG renders (`/resource:OshiNoKo.*.png`, strictly excluding Kana Arima and Ruby Hoshino) across `manager.exe`, `WorkspaceSettingsWindow`, `shortcuts.exe` / `shortcuts-ui.exe`, `launcher.exe`, and `animeta.exe`:
    - **Ai Hoshino (chibi)** -> Tweaks Manager header (`ai-chibi.png`, `manager.ico`)
    - **Aqua Hoshino** -> Workspace & Workspace Settings (`aqua.png`, `workspace.ico`)
    - **Akane Kurokawa** -> Shortcuts (`akane.png`, `shortcuts.ico`)
    - **MEM-cho** -> COSMIC Launcher & Launcher Settings (`memcho.png`, `launcher.ico`)
    - **Ai Hoshino** -> Animeta (`ai.png`, `animeta.ico`)
- **Installer, Updater, Uninstaller & CI Release Packaging**:
  - Wired `manager` and `assets\anime\*` into `install.ps1`, `update.ps1`, `uninstall.ps1`, and `.github\workflows\release.yml` (adds standalone `manager.exe` release asset and bundles `manager` + anime assets into `windows-tweaks-portable.zip`).

## v1.12.1 — Fix Taskbar Icons Disappearing While Animeta Is Enabled

### Fixed
- **Taskbar Buttons & Content Blank/Hidden During Animations (`animeta`)**:
  - Removed the `IApplicationView.SetCloak(1, 2)` (`DWM_CLOAKED_SHELL`) fallback from `ShellCloaker.TryCloak` in `animeta-common.cs`, preventing Windows Explorer from hiding taskbar app buttons as shell-cloaked during window animations.
  - Added strict `WS_CHILD` / `GA_ROOT` checks, caption/sizing-frame requirements (`IsFastOpenCandidate`), Windows 11 taskbar/XAML class exclusions (`Windows.UI.Composition.DesktopWindowContentBridge`, `Windows.UI.Input.InputSite.WindowClass`, `DesktopWindowXamlSource`, `MSTaskListWClass`, `Xaml_WindowedPopupClass`, `TopLevelWindowForOverflowXamlIsland`, etc.), and `explorer.exe` non-folder filtering (`CabinetWClass` / `ExploreWClass` only) across `WindowFilter`, `TempWindowHideGuard`, and `TransitionGuard`.
  - Bounded `GenieRenderer` overlay surfaces to the inner taskbar edge (`iconRect.Top + 8` on bottom taskbar) and clamped `SpringPop` / `Shred` / `Shatter` / `Vaporize` surfaces strictly inside `rcWork` (`AnimMath.ClampWorkBounds`) so `AnimetaOverlayWnd` never covers taskbar icons or spans full `rcMonitor`.
  - Guarded `TaskbarTracker` UIA refreshes with `450 ms` debouncing, oversized container rejection (`<= 400x200`), and COM cleanup for `WScript.Shell`.

## v1.12.0 — Panic Mode Confirmation Prompt, Admin Restore & Bug Fixes

### Added
- **5-Second Auto-Confirm Prompt & Admin Elevation (`workspace`, `shortcuts`, `launcher`, `animeta`)**:
  - Pressing **`Ctrl + Alt + Shift + Backspace`** now displays a topmost dark/light-themed confirmation dialog with a **5-second countdown** (`Enter` / `Y` = immediate restore, `Esc` / `N` / Close = cancel and keep all tweaks running).
  - After approval (manual or automatic at `5s`), standard-user daemons elevate via Windows UAC (`--panic-run`) to perform a complete Administrator restore, falling back cleanly to non-admin rescue if UAC is declined without nagging with duplicate UAC dialogs.

### Fixed
- **Panic Mode Bugs & Incomplete Restore (`workspace`, `shortcuts`, `launcher`, `animeta`)**:
  - Fixed shared mutex `Local\KarioWindowsTweaksPanic` contention causing losing tweak daemons to execute `finally { Environment.Exit(0); }` immediately before prompt confirmation and fixed `_triggered` staying permanently locked if cancelled.
  - Added complete disabling across restarts by removing `HKCU\...\Run` entries and Scheduled Tasks (`WindowsTweaks*`, `KarioWorkspace`) and disabling `animeta.json` (`enabled = false`) and `launcher.json` (`replaceStartMenu = false`, `replaceTaskbarStartButton = false`) while keeping user shortcuts/notes intact.
  - Fixed `workspace`, `shortcuts`, and `launcher` panic handlers missing elevated `taskkill /F /PID` for Admin daemons, missing `SPI_SETANIMATION` (`0x0049`) + `VisualEffects` (`AnimateMinMax` / `DropShadow`) + saved key cleanup, missing `DWMWA_TRANSITIONS_FORCEDISABLED` reset in `animeta`, and missing inline `SystemApps` / `IFEO` / `icacls` fallback if `launcher.exe` is absent.
  - Fixed process termination order so other daemons stop before resetting system visual defaults (preventing `animeta` from re-disabling `MinAnimate` / shadows mid-restore) and `launcher.exe --enable-native-hosts` finishes before `launcher` processes are killed.

## v1.11.1 — Prevent Minimized Apps From Popping Open on Desktop Switch

### Fixed
- **Minimized Apps Auto-Restoring on Desktop Switch (`workspace`, `animeta`)**:
  - Updated `workspace` (`RestoreFocusOnDesktop`, `ForceForeground`, and `RecordCurrentFocus` in `workspace.cs`) so focus restoration skips minimized (`IsIconic`) and app-cloaked (`DWMWA_CLOAKED`) windows instead of calling `ShowWindow(SW_RESTORE)` on them when switching desktops, while still counting minimized windows as occupying their virtual desktop for `prune_empty`.
  - Added explicit `IsIconic` guards to `WindowFilter.IsFastOpenCandidate` and `WindowFilter.IsTrackableWindow` in `animeta-engine.cs`.

## v1.11.0 — Animeta 400ms Default Speed, Bounded Sliders & Custom Speed Support

### Changed
- **Animeta Default & Slider Limits (`animeta`)**:
  - Updated default animation duration from previous presets to **`400 ms`** across all four animation slots (`Open`, `Minimize`, `Close`, and `Destroy`) and the GUI Live Preview stage.
  - Bounded GUI duration sliders strictly to **`300–600 ms`** (`UiMinDurationMs = 300`, `UiMaxDurationMs = 600`).

### Added
- **CLI Speed Control & Custom Manual Speed Preservation (`animeta`)**:
  - Added `animeta speed <ms|default> [all|open|minimize|close|destroy]` (and `animeta.exe --speed ...`) supporting custom values from **`20–5000 ms`** outside the GUI slider range and live-reloading any running engine.
  - Preserved out-of-range custom values (`< 300 ms` or `> 600 ms`) set via CLI or manual `animeta.json` edits when opening or saving unrelated settings in the Settings GUI (labeled as `Xms (custom)` until that slider is moved or `Reset Defaults` is clicked), including preserving custom `closeDurationMs` unless the Minimize & Close slider is explicitly modified.
  - Included per-slot millisecond values (`openMs=...;minMs=...;closeMs=...;destroyMs=...`) in `animeta.exe --status`.

## v1.10.0 — Animeta Window Animations Tweak & Workspace Drag-Follow

### Added
- **New Tweak: `animeta` (`animeta.exe`)**:
  - **Genie Open & Minimize**: Smooth curved Linux-style Genie emergence out of the app's live taskbar icon (`EVENT_OBJECT_SHOW` / `EVENT_SYSTEM_MINIMIZEEND`) and liquid S-curve funnel down into its exact taskbar button on minimize (`EVENT_SYSTEM_MINIMIZESTART`), plus optional `SpringPop`.
  - **Taskbar-Aware Close vs. Unique Destroy**: Closing a window whose app remains on the taskbar (pinned or has another open window) glides back into its taskbar slot (`Genie Close`); closing an unpinned app's final window triggers a fast **Kinetic Shred** (with `Shatter` and `Vaporize` presets) right where the window closed.
  - **Non-Nerd Windows 11 Settings GUI**: Double-clicking `animeta.exe` or running `animeta` starts the engine and opens a Mica Settings GUI featuring an interactive **Live Preview Stage**, **Test on Screen** button, preset selectors, duration/curve/slice sliders, excluded apps, and startup/Admin toggles.
- **Workspace Drag-Follow (`workspace`)**: Dragging any window with the mouse while pressing `Win + 1..9` (or `Win + PageUp/Down` / `Win + MouseWheel`) now carries the dragged window along with the cursor onto the target virtual desktop (`drag_follow = true`).
- **One-Line Uninstaller (`uninstall.ps1`) & Panic Mode (`Ctrl + Alt + Shift + Backspace`)**:
  - Added [`uninstall.ps1`](uninstall.ps1) at the repository root (`irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/uninstall.ps1 | iex`, plus `-Tweak` / `-Select` and local `windows-tweaks-uninstall`) to stop all tweaks, restore native Windows animations, shadows, and Start/Search hosts, remove startup tasks/registry/PATH entries, and clean install files safely.
  - Added global emergency Panic Mode hotkey **`Ctrl + Alt + Shift + Backspace`** across all 4 tweak daemons (`animeta`, `workspace`, `shortcuts`, `launcher`) to immediately uncloak/unhide stuck windows, restore Windows defaults, and terminate all tweaks.

### Fixed
- **Fullscreen & Roblox / Game White-Screen Glitches (`animeta`)**: Excluded Roblox and Direct3D/OpenGL/Vulkan game engine window classes (`WINDOWSCLIENT`, `UnityWndClass`, `UnrealWindow`, `GLFW30`, etc.) and `RobloxPlayerBeta.exe` / `Bloxstrap.exe` / `obs64.exe` from pre-create `WS_EX_LAYERED` hiding and `PrintWindow` capture, lowered the pre-hide timeout to `650 ms`, required newly created windows to have painted non-white content before animating, added fullscreen checks to `IsCandidateForPreHide`, evicted stale cached snapshots when a windowed app enters fullscreen (`HandleMinimize` / `HandleCloseOrHide` / `CaptureAndStore`), and guarded all animations with `SHQueryUserNotificationState` (`QUNS_RUNNING_D3D_FULL_SCREEN` / `QUNS_BUSY` / `QUNS_PRESENTATION_MODE`).
- **System Animation & Shadow Restoration (`animeta`)**: Restored `DWMWA_TRANSITIONS_FORCEDISABLED`, `MinAnimate`, and `SPI_SETDROPSHADOW` on engine disable, stop, uninstall, and process exit.

## v1.9.0 — Taskbar Windows Button Replacement, Admin-Window Support & Updater Fixes

### Added
- **Taskbar Windows Start Button Replacement (`launcher`)**: Optional **Act as Taskbar Windows Start button** (`replaceTaskbarStartButton`) using a zero-idle-CPU `WH_MOUSE_LL` hook + UI Automation `StartButtonTracker` so left-clicking the Windows taskbar logo opens COSMIC Launcher instead of the Windows Start Menu while preserving right-click (`Win+X`).
- **Administrator / UIPI Mode (`even when in admin`)**: Added **Run Launcher as Administrator** toggle (`runElevated`, `--install-admin-task` / `--remove-admin-task` / `--enable-taskbar-admin`) plus interactive prompts during `launcher install` and Settings toggle so `Win`-key tap and Taskbar Start button replacement work even when Admin windows (Task Manager, Admin Terminal, etc.) are focused.

### Fixed
- **Fixed Updater Failure With Open `shortcuts-ui.exe` GUI & Admin Daemons**:
  - `shortcuts.ps1` now automatically closes open `shortcuts-ui.exe` windows cleanly (`Stop-Gui` inside `Stop-Daemon` and `Invoke-Build`) instead of aborting `update.ps1` / `install.ps1` rebuilds.
  - Added elevated PID fallback (`taskkill`) in `Stop-Daemon` across `shortcuts.ps1`, `workspace.ps1`, and `launcher.ps1`, and automatic preservation of existing `-Elevated` Scheduled Tasks (`RunLevel Highest`) across `install.ps1` / `update.ps1` updates.
  - Updated `update.ps1` to recognize existing pre-`1.8.0` installations instead of reporting `not installed`, and included `update.ps1` + `VERSION` in CI release staging/validation.

## v1.8.0 — Horizontal Taskbar Pinned Strip, Custom Quick Actions & One-Line Repo Updater

### Added
- **Horizontal Pinned Taskbar Bar Above Search (`launcher`)**: Automatically reads your pinned Windows 11 taskbar apps in exact order (`.lnk` desktop apps and UWP/MSIX Store apps via `Taskband\Favorites` PIDLs + `IShellItemImageFactory`) and renders a clean horizontal icon bar above the search input (enabled by default; toggleable via `Show pinned taskbar apps bar above search` with live preview).
- **Customizable Quick Actions (`launcher`)**: Added built-in Quick Action checkboxes (`Lock`, `DisplayOff`, `Sleep`, `TaskManager`, `Settings`, `Terminal`, `Explorer`, `Screenshot`, `ControlPanel`, `RunDialog`, `EmptyRecycleBin`, `Restart`, `Shutdown`, `SignOut`) plus custom `Label|Command` entries (`quickActions` in `launcher.json`) with live sidebar preview in the `QuickActions` widget.
- **Simple Repo Updater, CLI Selection & Settings Update Toggle**:
  - Added [update.ps1](update.ps1) at the repository root (`irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1 | iex`) supporting CLI component selection (`-Tweak all|launcher|shortcuts|workspace`, `-Select` interactive picker, `-Check`), plus `windows-tweaks` CLI command (`install.ps1` -> `bin\windows-tweaks.cmd`) and `launcher update` / `shortcuts update` / `workspace update`.
  - Added **Updates** section + **Check for updates on startup** toggle (`autoCheckUpdates`, async `0%` idle CPU check) and target dropdown in `LauncherSettingsWindow`, alongside `launcher.exe --check-update` and `--update`.

## v1.7.0 — DWMBlurGlass-Style Aero Crystal Glass & Dedicated GPU Preference

### Added
- **`AeroGlass` Crystal Preset & Diagonal Reflection Sheen (`launcher`)**: Added DWMBlurGlass-inspired `AeroGlass` backdrop mode (new default) featuring diagonal glossy Aero reflection bands, dual-bevel crystal edge rim lighting (`CornerRadius(8)` aligned cleanly with Windows 11 `DWMWCP_ROUND`), and an adjustable **Aero reflection (`0–100%`)** slider in Launcher Settings with live preview and auto-`Custom` switching.
- **High-Performance Dedicated GPU Preference**: Added `PreferDedicatedGpu` (`preferDedicatedGpu`, default `true`) in Settings and `GpuPreferenceManager.Sync`, setting `GpuPreference=2;` for `launcher.exe` under `HKCU\Software\Microsoft\DirectX\UserGpuPreferences` and enforcing `RenderOptions.ProcessRenderMode = RenderMode.Default` before WPF graphics initialization (automatically removed on `launcher uninstall`).

### Fixed
- **Replaced crushed Windows 11 `SWCA(3)` blur in `GlassBlur` & `AeroGlass`**: Windows 11 24H2+ crushes `ACCENT_ENABLE_BLURBEHIND` toward near-black; `AeroGlass` and `GlassBlur` now use `DWMSBT_TRANSIENTWINDOW` (`Blur > 35%`), light translucent mist (`1–35%`), and crystal-clear `DWMSBT_NONE` (`Blur = 0%`) so background colors and light bleed smoothly through the glass without dark mud.
- **Dynamic Search Icon Contrast (`LauncherIconBrush`)**: Ensures the magnifying glass icon stays bright and readable over vivid colored glass backdrops.

## v1.6.0 — Live Backdrop Preview, Mica Fix & Dynamic Preset Sliders

### Added
- **Live Appearance Preview (`launcher`)**: Adjusting presets, **Base Effect**, sliders, placement, or widgets in Launcher Settings now previews live on `CosmicLauncherWindow` without saving or modifying `launcher.json`. Added a **Preview** button in the Settings footer (alongside tapping `Win`) to open and inspect the launcher before committing; clicking **Cancel** or closing Settings reverts all changes cleanly.
- **Custom Preset & Auto-Switching**: Added a `Custom` preset with a dynamically shown **Base Effect** selector (`GlassBlur`, `FrostedAcrylic`, `Mica`, `Solid`). Changing any preset syncs sliders to its preset defaults (`Mica` at `12%`, `Solid` at `96%`, `FrostedAcrylic` at `85/65/62`, `GlassBlur` at `70/55/72`) and hides/reveals applicable sliders (`Mica` hides `Blur` and `Intensity`; `Solid` hides `Blur`). Dragging any slider while a preset is selected automatically switches the dropdown to `Custom` while preserving the active Base Effect.

### Fixed
- **Mica Preset Rendering Solid Black**: Reduced the `LauncherSurfaceBg` tint overlay in `Mica` mode to an ultra-light neutral veil (`35%` scale around Mica Dark/Light base colors instead of `72%` near-black) and ensured `ResolveBackdropMode` resolves `Custom` base modes cleanly so genuine Windows 11 wallpaper Mica renders properly in both Light and Dark themes.

## v1.5.0 — Custom Glass Blur, Blur Drop Fix & Direct Windows Settings Search

### Added
- **Glass Blur Backdrop & Appearance Sliders (`launcher`)**: Replaced default Acrylic with clean Windows DWM **Glass Blur** (`BackdropStyle`: `GlassBlur`, `FrostedAcrylic`, `Mica`, `Solid`) and added live-configurable **Blur (`0–100%`)**, **Intensity (`0–100%`)**, and **Opacity (`10–100%`)** sliders in `LauncherSettingsWindow` — respecting dynamic Windows Light/Dark themes.
- **Direct Windows Settings Search**: Browse 50+ built-in Windows 11 Settings pages (`ms-settings:...`, e.g. `wifi`, `bluetooth`, `display`, `sound`, `dark mode`, `update`, `startup apps`, `about`) and classic tools (`devmgmt.msc`, `services.msc`, `ncpa.cpl`, `Environment Variables`) directly from the launcher search bar.

### Fixed
- **Prevented blur resetting to flat gray on reopen**: Switched to a unified borderless glass container (no gray outer margin gaps) and re-applied DWM composition + `Render`-priority visual invalidation inside `ShowLauncher()` and `Activated`, so Glass Blur appears immediately on open without needing to type in the search bar first.

## v1.4.1 — Dynamic SystemApps Host Path Discovery

### Changed
- Replaced hardcoded `C:\Windows\SystemApps\..._cw5n1h2txyewy\...` paths with dynamic discovery (`NativeHostsManager.DiscoverTargets`) scanning `%WINDIR%\SystemApps` subdirectories and active host processes, so `SearchHost.exe` and `StartMenuExperienceHost.exe` are located automatically across different Windows drives, builds, and package hashes.

## v1.4.0 — Reliable Binary Rename + ACL Backup for SearchHost & StartMenuExperienceHost

### Changed
- **Switched native Start/Search host disabling to ACL backup + `.bak` binary rename (`NativeHostsManager`)**:
  - Instead of Windows 11 `IFEO UseFilter` (which `StartMenuExperienceHost.exe` bypassed/respawned past), `disable-hosts` / Settings GUI / logon setup now backs up original SDDLs (`icacls /save` to `C:\ProgramData\windows-tweaks\native-hosts-backup\`), grants Admin access on the two exact `.exe` files (`takeown /a` + `icacls /grant *S-1-5-32-544:(F)`), kills both processes in a tight retry loop, and renames both `SearchHost.exe` and `StartMenuExperienceHost.exe` to `.bak` so Windows cannot respawn them.
  - Cleans up any legacy `v1.3.0`/`v1.3.1` IFEO `WindowsTweaksDisabled` entries automatically.
  - **Clean Uninstall / Restore**: `launcher uninstall`, `launcher enable-hosts`, or unchecking logon startup / toggle in `launcher settings` renames `.bak` back to `.exe`, restores saved original ACLs (`icacls /restore` with exact SID fallback), and restores `NT SERVICE\TrustedInstaller` ownership.

## v1.3.1 — Mark Native Host Blocking as Experimental

### Changed
- Labeled the optional `SearchHost.exe` / `StartMenuExperienceHost.exe` IFEO blocker as **`[Experimental]`** across Settings GUI, CLI, and README, noting that Windows 11 packaged UWP/taskbar activation respawns `StartMenuExperienceHost.exe`.

## v1.3.0 — Optional Native Start/Search Host Disable & Restore

### Added
- **Optional Kill & Disable for Native Windows Hosts (`SearchHost.exe` & `StartMenuExperienceHost.exe`)**:
  - When setting `launcher` to run at Windows logon (`launcher install`, `install.ps1`, or toggling **"Run Launcher at Windows logon"** in `launcher settings`), prompts the user if they want to kill and disable:
    - `C:\Windows\SystemApps\MicrosoftWindows.Client.CBS_cw5n1h2txyewy\SearchHost.exe`
    - `C:\Windows\SystemApps\Microsoft.Windows.StartMenuExperienceHost_cw5n1h2txyewy\StartMenuExperienceHost.exe`
  - Uses Administrator UAC (`RunAs`) only when opted in, registering scoped IFEO `UseFilter` + `FilterFullPath` debugger blocks before terminating running instances.
  - **Automatic Re-enable on Uninstall / Disable**: Running `launcher uninstall`, `install.ps1 -Uninstall`, `launcher enable-hosts`, or unchecking logon startup / host block in `launcher settings` prompts for Administrator approval (when disabled) and cleanly restores both native hosts.

## v1.2.0 — Start Menu Scroll Fix & Compact Pill Scrollbars

### Fixed
- **Prevented Start Menu popup after `Super (Win) + MouseWheel`**: Updated `workspace` (`workspace.cs`) to hook wheel events synchronously on `Win` key-down, emit non-modifier mask key `0xE8`, and mask hardware `Win` key-up via `SendMaskAndWinUp` when `Win` was used for desktop switching or scrolling (`launcher` and `shortcuts` aligned on `0xE8`).
- **Replaced classic white scrollbar track in Settings GUIs**: Added a compact Windows 11 floating pill `ScrollBar` template (`10px` lane, `4px` rounded pill expanding to `6px` on hover/drag, transparent track) across `shortcuts-ui.exe`, `LauncherSettingsWindow`, and `CosmicLauncherWindow`, bound dynamically to Windows Light/Dark system theme (`AppsUseLightTheme`) and updating live on `UserPreferenceChanged`.

## v1.1.0 — COSMIC Launcher, Persistent Notes & UI Polish

### Added
- **New `launcher` tweak (`tweaks/launcher`)**: Replaces solo `Win`-key Start Menu tap with a Pop!_OS COSMIC-style floating launcher at **0% idle CPU** while keeping `Win + E`, `Win + 1..9` (`workspace`), and all `Win + <Key>` chords intact.
- **`Ctrl + 1..9` Window & App Switching**: Shows open windows—including minimized windows and windows across Virtual Desktops—when search is empty, plus unified installed app (`shell:AppsFolder`), `=math`, `>powershell`, and `?web` search.
- **Optional Side Widgets (`LeftWidget` / `RightWidget`, off by default)**: `Clock`, `SystemStats`, `QuickActions`, `PinnedApps`, and a directly **editable `Note` widget** saved atomically (`FileOptions.WriteThrough` + `File.Replace`) across reboots.
- **Windows 11 Settings GUI (`launcher settings`)**: Dynamic Light/Dark theme, Windows Accent color, rounded corners, and `Acrylic` / `Mica` backdrop.
- Integrated `launcher` into [install.ps1](install.ps1) (`-Tweak launcher` / `-Tweak all`), [README.md](README.md), portable release zip, and GitHub Actions CI.

### Fixed
- Removed Win32 caption chrome & top-right close button (`WS_CAPTION | WS_SYSMENU`) from the floating launcher overlay while keeping `HwndSource.CompositionTarget.BackgroundColor = Transparent` so Dark Mode Acrylic renders cleanly without light-mode washout.
- Measured launcher layout (`DesiredSize`) prior to first `Show()` and snapped after layout so the initial open is centered cleanly instead of shifting off-center.
- Automated semantic version bumping and structured per-release notes in `.github/workflows/release.yml` so releases never overwrite or repeat changelog lines on `v1.0.0`.

## v1.0.0 — Workspaces & Windows Shortcuts Customizer

- **Added `workspace` tweak**: Linux-style (`i3` / `Hyprland` / `GNOME`) virtual workspaces with `Win + 1..9` switching, auto-creation, gallery slide animations, `Win + Shift + 1..9` window move, and `Win + MouseWheel` scrolling.
- **Added `shortcuts` tweak**: Windows 11 Settings-themed GUI + background daemon for 55 built-in Windows shortcuts plus custom shortcuts with strict conflict blocking so unmodified system shortcuts are untouched.
- Added standalone EXE builds, one-line PowerShell installer (`install.ps1`), portable zip, and `SHA256SUMS.txt` workflow.
