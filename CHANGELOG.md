# Changelog

All notable releases and changes to **windows-tweaks** are documented here.
Feature updates increment the minor version (`v1.X.0`), and pushes to `main` automatically increment the patch version (`v1.X.Y`) when `VERSION` matches an existing tag.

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
