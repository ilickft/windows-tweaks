<#
.SYNOPSIS
One-line uninstaller for windows-tweaks (all tweaks or selected tweaks).

.EXAMPLE
irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/uninstall.ps1 | iex

.EXAMPLE
& ([scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/uninstall.ps1))) -Tweak animeta

.EXAMPLE
& ([scriptblock]::Create((irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/uninstall.ps1))) -Select
#>

[CmdletBinding()]
param(
    [ValidateSet('all', 'workspace', 'shortcuts', 'launcher', 'animeta', 'manager', 'select')]
    [string]$Tweak = 'all',
    [string]$Dir = '',
    [switch]$Select,
    [switch]$KeepConfig
)

$ErrorActionPreference = 'Stop'

function Resolve-TargetTweaks {
    param(
        [string]$InitialTweak,
        [switch]$PromptSelect
    )

    if ($PromptSelect -or $InitialTweak -eq 'select') {
        Write-Host ""
        Write-Host "Uninstall windows-tweaks:" -ForegroundColor Cyan
        Write-Host "  1) workspace   (Virtual desktops & window movement)"
        Write-Host "  2) shortcuts   (Global hotkeys & app launcher triggers)"
        Write-Host "  3) launcher    (COSMIC-style floating app launcher)"
        Write-Host "  4) animeta     (Genie & Shred window animations)"
        Write-Host "  5) manager     (One-click Tweaks Manager GUI)"
        Write-Host "  6) all         (Uninstall everything and restore Windows defaults)"
        Write-Host "  q) cancel"
        Write-Host ""

        $raw = Read-Host "Pick numbers/names comma-separated (e.g. 1,4 or all)"
        if ([string]::IsNullOrWhiteSpace($raw)) { return @('all') }
        $raw = $raw.Trim().ToLowerInvariant()
        if ($raw -in @('q', 'quit', 'cancel', 'exit')) { return @() }
        if ($raw -in @('6', 'a', 'all')) { return @('workspace', 'shortcuts', 'launcher', 'animeta', 'manager') }

        $picked = New-Object System.Collections.Generic.List[string]
        foreach ($tok in ($raw -split '[,\s]+')) {
            $t = $tok.Trim()
            if ([string]::IsNullOrEmpty($t)) { continue }
            $mapped = switch ($t) {
                '1'         { 'workspace' }
                'workspace' { 'workspace' }
                'ws'        { 'workspace' }
                '2'         { 'shortcuts' }
                'shortcuts' { 'shortcuts' }
                'sc'        { 'shortcuts' }
                '3'         { 'launcher' }
                'launcher'  { 'launcher' }
                'la'        { 'launcher' }
                '4'         { 'animeta' }
                'animeta'   { 'animeta' }
                'an'        { 'animeta' }
                '5'         { 'manager' }
                'manager'   { 'manager' }
                'mgr'       { 'manager' }
                '6'         { 'all' }
                'all'       { 'all' }
                default     { '' }
            }
            if ($mapped -eq 'all') {
                return @('workspace', 'shortcuts', 'launcher', 'animeta', 'manager')
            }
            if ($mapped -and -not $picked.Contains($mapped)) {
                $picked.Add($mapped)
            }
        }
        return $picked.ToArray()
    }

    if ($InitialTweak -eq 'all') {
        return @('workspace', 'shortcuts', 'launcher', 'animeta', 'manager')
    }
    return @($InitialTweak)
}

function Add-UniqueDir {
    param(
        [System.Collections.Generic.List[string]]$List,
        [string]$Candidate
    )
    if ([string]::IsNullOrWhiteSpace($Candidate)) { return }
    try {
        $full = [System.IO.Path]::GetFullPath($Candidate.Trim().Trim('"')).TrimEnd('\', '/')
    } catch {
        return
    }
    if (-not (Test-Path -LiteralPath $full -PathType Container)) { return }
    foreach ($existing in $List) {
        if ($existing.Equals($full, [System.StringComparison]::OrdinalIgnoreCase)) { return }
    }
    $List.Add($full)
}

function Get-ParentInstallRootFromExePath {
    param([string]$ExePath)
    if ([string]::IsNullOrWhiteSpace($ExePath)) { return $null }
    $clean = $ExePath.Trim().Trim('"')
    if ($clean -match '^(.+?)[\\/](?:apps|scripts|bin)[\\/][^\\/]+$') {
        return $Matches[1]
    }
    return $null
}

function Discover-InstallDirs {
    param([string]$ExplicitDir)

    $dirs = New-Object System.Collections.Generic.List[string]
    if (-not [string]::IsNullOrWhiteSpace($ExplicitDir)) {
        Add-UniqueDir -List $dirs -Candidate $ExplicitDir
        return $dirs.ToArray()
    }

    if ($PSScriptRoot) {
        if ((Split-Path -Leaf $PSScriptRoot) -ieq 'scripts') {
            $parent = Split-Path -Parent $PSScriptRoot
            if ((Test-Path -LiteralPath (Join-Path $parent 'apps')) -or
                (Test-Path -LiteralPath (Join-Path $parent 'scripts\animeta.ps1')) -or
                (Test-Path -LiteralPath (Join-Path $parent 'scripts\workspace.ps1')) -or
                (Test-Path -LiteralPath (Join-Path $parent 'scripts\shortcuts.ps1')) -or
                (Test-Path -LiteralPath (Join-Path $parent 'scripts\launcher.ps1'))) {
                Add-UniqueDir -List $dirs -Candidate $parent
            }
        }
    }

    foreach ($cmdName in @('windows-tweaks', 'workspace', 'shortcuts', 'launcher', 'animeta')) {
        try {
            $cmd = Get-Command -Name $cmdName -ErrorAction SilentlyContinue | Select-Object -First 1
            if ($cmd -and $cmd.Source) {
                $root = Get-ParentInstallRootFromExePath -ExePath $cmd.Source
                if ($root) { Add-UniqueDir -List $dirs -Candidate $root }
            }
        } catch { }
    }

    $runPath = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
    if (Test-Path -LiteralPath $runPath) {
        try {
            $props = Get-ItemProperty -LiteralPath $runPath
            foreach ($name in @('WindowsTweaksWorkspace', 'WindowsTweaksShortcuts', 'WindowsTweaksLauncher', 'WindowsTweaksAnimeta')) {
                $val = [string]$props.$name
                if (-not [string]::IsNullOrWhiteSpace($val)) {
                    if ($val -match '"([^"]+)"') { $val = $Matches[1] }
                    $root = Get-ParentInstallRootFromExePath -ExePath $val
                    if ($root) { Add-UniqueDir -List $dirs -Candidate $root }
                }
            }
        } catch { }
    }

    try {
        foreach ($taskName in @('WindowsTweaksWorkspace', 'WindowsTweaksShortcuts', 'WindowsTweaksLauncher', 'WindowsTweaksAnimeta')) {
            $task = Get-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue
            if ($task) {
                foreach ($act in $task.Actions) {
                    foreach ($text in @($act.Execute, $act.Arguments)) {
                        if ($text -match '([A-Za-z]:\\[^"]*?[\\/](?:apps|scripts)[\\/][^"\s]+)') {
                            $root = Get-ParentInstallRootFromExePath -ExePath $Matches[1]
                            if ($root) { Add-UniqueDir -List $dirs -Candidate $root }
                        }
                    }
                }
            }
        }
    } catch { }

    $userPath = [Environment]::GetEnvironmentVariable('Path', 'User')
    if (-not [string]::IsNullOrWhiteSpace($userPath)) {
        foreach ($entry in ($userPath -split ';')) {
            $trimmed = $entry.Trim().Trim('"').TrimEnd('\', '/')
            if ([string]::IsNullOrEmpty($trimmed)) { continue }
            if ((Split-Path -Leaf $trimmed) -ieq 'bin') {
                $cand = Split-Path -Parent $trimmed
                if ((Test-Path -LiteralPath (Join-Path $cand 'bin\workspace.cmd')) -or
                    (Test-Path -LiteralPath (Join-Path $cand 'bin\shortcuts.cmd')) -or
                    (Test-Path -LiteralPath (Join-Path $cand 'bin\launcher.cmd')) -or
                    (Test-Path -LiteralPath (Join-Path $cand 'bin\animeta.cmd')) -or
                    (Test-Path -LiteralPath (Join-Path $cand 'bin\windows-tweaks.cmd'))) {
                    Add-UniqueDir -List $dirs -Candidate $cand
                }
            }
        }
    }

    Add-UniqueDir -List $dirs -Candidate (Join-Path $env:LOCALAPPDATA 'windows-tweaks')
    return $dirs.ToArray()
}

function Remove-FromUserPath {
    param([string]$TargetBin)
    if ([string]::IsNullOrWhiteSpace($TargetBin)) { return }
    $current = [Environment]::GetEnvironmentVariable('Path', 'User')
    if ([string]::IsNullOrWhiteSpace($current)) { return }
    $normTarget = $TargetBin.TrimEnd('\', '/').ToLowerInvariant()
    $kept = New-Object System.Collections.Generic.List[string]
    $changed = $false
    foreach ($part in ($current -split ';')) {
        $trim = $part.Trim()
        if ([string]::IsNullOrEmpty($trim)) { continue }
        if ($trim.Trim('"').TrimEnd('\', '/').ToLowerInvariant() -eq $normTarget) {
            $changed = $true
            continue
        }
        $kept.Add($trim)
    }
    if ($changed) {
        [Environment]::SetEnvironmentVariable('Path', ($kept -join ';'), 'User')
        $envParts = @()
        foreach ($p in ($env:Path -split ';')) {
            if (-not [string]::IsNullOrWhiteSpace($p) -and $p.Trim().Trim('"').TrimEnd('\', '/').ToLowerInvariant() -ne $normTarget) {
                $envParts += $p
            }
        }
        $env:Path = ($envParts -join ';')
    }
}

function Stop-TweakProcesses {
    param([string[]]$Targets)

    $eventMap = @{
        'workspace' = 'Local\KarioWorkspaceStop'
        'shortcuts' = 'Local\WindowsTweaksShortcutsStop'
        'launcher'  = 'Local\WindowsTweaksLauncherStop'
        'animeta'   = 'Local\KarioAnimetaStop'
    }
    $procMap = @{
        'workspace' = @('workspace')
        'shortcuts' = @('shortcuts', 'shortcuts-ui')
        'launcher'  = @('launcher')
        'animeta'   = @('animeta')
        'manager'   = @('manager')
    }

    foreach ($t in $Targets) {
        $evName = $eventMap[$t]
        if ($evName) {
            try {
                $ev = [System.Threading.EventWaitHandle]::OpenExisting($evName)
                $null = $ev.Set()
                $ev.Dispose()
            } catch { }
        }
    }

    Start-Sleep -Milliseconds 300

    $namesToKill = New-Object System.Collections.Generic.List[string]
    foreach ($t in $Targets) {
        foreach ($pn in $procMap[$t]) {
            $namesToKill.Add($pn)
        }
    }

    $needsElevation = $false
    foreach ($pn in $namesToKill) {
        foreach ($proc in (Get-Process -Name $pn -ErrorAction SilentlyContinue)) {
            try {
                Stop-Process -Id $proc.Id -Force -ErrorAction Stop
            } catch {
                $needsElevation = $true
            }
        }
    }

    if ($needsElevation) {
        $killCmds = ($namesToKill | ForEach-Object { "taskkill /F /IM `"$_.exe`"" }) -join ' & '
        try {
            $p = Start-Process -FilePath 'cmd.exe' -ArgumentList @('/c', $killCmds) -Verb RunAs -WindowStyle Hidden -Wait -PassThru
            if ($p) { Start-Sleep -Milliseconds 250 }
        } catch {
            Write-Warning "Could not elevate to stop one or more elevated tweak processes."
        }
    }

    Start-Sleep -Milliseconds 200
}

function Restore-WindowsDefaultsInline {
    try {
        if (-not ('WindowsTweaks.UninstallNative' -as [type])) {
            Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
namespace WindowsTweaks {
    public static class UninstallNative {
        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll")] public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] public static extern IntPtr GetWindowLongPtr64(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] public static extern int GetWindowLong32(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")] public static extern bool GetLayeredWindowAttributes(IntPtr hWnd, out uint pcrKey, out byte pbAlpha, out uint pdwFlags);
        [DllImport("user32.dll")] public static extern bool SetLayeredWindowAttributes(IntPtr hWnd, uint crKey, byte bAlpha, uint dwFlags);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
        [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);
        [DllImport("dwmapi.dll")] public static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);
        public static void Restore() {
            int zero = 0;
            EnumWindows(delegate(IntPtr hwnd, IntPtr lParam) {
                if (hwnd == IntPtr.Zero || !IsWindow(hwnd)) return true;
                DwmSetWindowAttribute(hwnd, 3, ref zero, sizeof(int));
                int cloaked = 0;
                if (DwmGetWindowAttribute(hwnd, 14, out cloaked, sizeof(int)) == 0 && (cloaked & 1) != 0)
                    DwmSetWindowAttribute(hwnd, 13, ref zero, sizeof(int));
                long ex = IntPtr.Size == 8 ? GetWindowLongPtr64(hwnd, -20).ToInt64() : GetWindowLong32(hwnd, -20);
                if ((ex & 0x00080000L) != 0 && IsWindowVisible(hwnd)) {
                    uint key; byte alpha; uint flags;
                    if (GetLayeredWindowAttributes(hwnd, out key, out alpha, out flags) && (flags & 2) != 0 && alpha == 0)
                        SetLayeredWindowAttributes(hwnd, 0, 255, 2);
                }
                return true;
            }, IntPtr.Zero);
            SystemParametersInfo(0x1025, 0, new IntPtr(1), 3);
            SystemParametersInfo(0x0049, 0, IntPtr.Zero, 2);
        }
    }
}
"@ -ErrorAction SilentlyContinue | Out-Null
        }
        [WindowsTweaks.UninstallNative]::Restore()
    } catch { }

    try {
        $metricsPath = 'HKCU:\Control Panel\Desktop\WindowMetrics'
        if (-not (Test-Path -LiteralPath $metricsPath)) {
            $null = New-Item -Path $metricsPath -Force
        }
        Set-ItemProperty -LiteralPath $metricsPath -Name 'MinAnimate' -Value '1' -Type String
    } catch { }
}

function Restore-NativeWindowsStartHosts {
    param([string[]]$CandidateLauncherExes)

    $sysApps = Join-Path $env:WINDIR 'SystemApps'
    $needsRestore = $false
    if (Test-Path -LiteralPath $sysApps) {
        foreach ($d in (Get-ChildItem -LiteralPath $sysApps -Directory -ErrorAction SilentlyContinue)) {
            if ((Test-Path -LiteralPath (Join-Path $d.FullName 'SearchHost.exe.bak')) -or
                (Test-Path -LiteralPath (Join-Path $d.FullName 'StartMenuExperienceHost.exe.bak'))) {
                $needsRestore = $true
                break
            }
        }
    }
    if (-not $needsRestore) {
        foreach ($hn in @('SearchHost.exe', 'StartMenuExperienceHost.exe')) {
            if (Test-Path -LiteralPath "HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\$hn\WindowsTweaksDisabled") {
                $needsRestore = $true
                break
            }
        }
    }
    if (-not $needsRestore) { return }

    foreach ($exe in $CandidateLauncherExes) {
        if ($exe -and (Test-Path -LiteralPath $exe)) {
            try {
                Write-Host "[launcher] Restoring disabled native Windows Start/Search hosts..." -ForegroundColor Yellow
                $p = Start-Process -FilePath $exe -ArgumentList '--enable-native-hosts' -Verb RunAs -WindowStyle Hidden -Wait -PassThru
                if ($p -and $p.ExitCode -eq 0) { return }
            } catch { }
        }
    }

    # Direct elevated PowerShell fallback if launcher.exe is absent
    $script = @'
$sysApps = Join-Path $env:WINDIR 'SystemApps'
foreach ($d in (Get-ChildItem -LiteralPath $sysApps -Directory -ErrorAction SilentlyContinue)) {
    foreach ($name in @('SearchHost.exe', 'StartMenuExperienceHost.exe')) {
        $bak = Join-Path $d.FullName ($name + '.bak')
        $cur = Join-Path $d.FullName $name
        if ((Test-Path -LiteralPath $bak) -and -not (Test-Path -LiteralPath $cur)) {
            try { Move-Item -LiteralPath $bak -Destination $cur -Force } catch { }
        }
    }
}
foreach ($name in @('SearchHost.exe', 'StartMenuExperienceHost.exe')) {
    $ifeo = "HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\$name"
    $marker = "$ifeo\WindowsTweaksDisabled"
    if (Test-Path -LiteralPath $marker) {
        try { Remove-ItemProperty -LiteralPath $ifeo -Name 'Debugger' -ErrorAction SilentlyContinue } catch { }
        try { Remove-Item -LiteralPath $marker -Recurse -Force -ErrorAction SilentlyContinue } catch { }
    }
}
'@
    $encoded = [Convert]::ToBase64String([System.Text.Encoding]::Unicode.GetBytes($script))
    try {
        Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile', '-EncodedCommand', $encoded) -Verb RunAs -WindowStyle Hidden -Wait | Out-Null
    } catch {
        Write-Warning "Could not elevate to re-enable StartMenuExperienceHost/SearchHost .bak files in SystemApps."
    }
}

function Remove-TaskAndRunEntry {
    param([string]$TweakName)

    $entryMap = @{
        'workspace' = 'WindowsTweaksWorkspace'
        'shortcuts' = 'WindowsTweaksShortcuts'
        'launcher'  = 'WindowsTweaksLauncher'
        'animeta'   = 'WindowsTweaksAnimeta'
    }
    $entry = $entryMap[$TweakName]
    if (-not $entry) { return }

    $runPath = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
    if (Test-Path -LiteralPath $runPath) {
        try { Remove-ItemProperty -LiteralPath $runPath -Name $entry -ErrorAction SilentlyContinue } catch { }
    }

    $taskExists = $false
    try {
        if (Get-ScheduledTask -TaskName $entry -ErrorAction SilentlyContinue) { $taskExists = $true }
    } catch { }

    if ($taskExists) {
        try {
            Unregister-ScheduledTask -TaskName $entry -Confirm:$false -ErrorAction Stop
        } catch {
            try {
                Start-Process -FilePath 'schtasks.exe' -ArgumentList @('/Delete', '/TN', $entry, '/F') -Verb RunAs -WindowStyle Hidden -Wait | Out-Null
            } catch {
                Write-Warning "Could not remove scheduled task '$entry'."
            }
        }
    }
}

function Remove-FilesIfExists {
    param([string[]]$Paths)
    foreach ($p in $Paths) {
        if ([string]::IsNullOrWhiteSpace($p)) { continue }
        if (Test-Path -LiteralPath $p) {
            try { Remove-Item -LiteralPath $p -Force -ErrorAction SilentlyContinue } catch { }
        }
    }
}

function Remove-DirIfEmpty {
    param([string]$Path)
    if (-not (Test-Path -LiteralPath $Path -PathType Container)) { return }
    $items = Get-ChildItem -LiteralPath $Path -Force -ErrorAction SilentlyContinue
    if (-not $items -or $items.Count -eq 0) {
        try { Remove-Item -LiteralPath $Path -Force -ErrorAction SilentlyContinue } catch { }
    }
}

function Clean-InstallDir {
    param(
        [string]$InstallDir,
        [string[]]$Targets,
        [bool]$AllTweaks,
        [switch]$KeepCfg
    )

    $isGitRepo = Test-Path -LiteralPath (Join-Path $InstallDir '.git')
    $appsDir = Join-Path $InstallDir 'apps'
    $scriptsDir = Join-Path $InstallDir 'scripts'
    $binDir = Join-Path $InstallDir 'bin'
    $configDir = Join-Path $InstallDir 'config'

    $gpuReg = 'HKCU:\Software\Microsoft\DirectX\UserGpuPreferences'
    $exeByTweak = @{
        'workspace' = @('workspace.exe')
        'shortcuts' = @('shortcuts.exe', 'shortcuts-ui.exe')
        'launcher'  = @('launcher.exe')
        'animeta'   = @('animeta.exe')
        'manager'   = @('manager.exe')
    }

    if (Test-Path -LiteralPath $gpuReg) {
        foreach ($t in $Targets) {
            foreach ($exe in $exeByTweak[$t]) {
                $fullExe = Join-Path $appsDir $exe
                try { Remove-ItemProperty -LiteralPath $gpuReg -Name $fullExe -ErrorAction SilentlyContinue } catch { }
            }
        }
    }

    if ($Targets -contains 'workspace') {
        Remove-FilesIfExists @(
            (Join-Path $appsDir 'workspace.exe'),
            (Join-Path $scriptsDir 'workspace.ps1'),
            (Join-Path $scriptsDir 'workspace.cs'),
            (Join-Path $scriptsDir 'run-workspace.vbs'),
            (Join-Path $binDir 'workspace.cmd')
        )
        if (-not $KeepCfg) {
            Remove-FilesIfExists @((Join-Path $configDir 'workspace.json'))
        }
    }

    if ($Targets -contains 'shortcuts') {
        Remove-FilesIfExists @(
            (Join-Path $appsDir 'shortcuts.exe'),
            (Join-Path $appsDir 'shortcuts-ui.exe'),
            (Join-Path $scriptsDir 'shortcuts.ps1'),
            (Join-Path $scriptsDir 'shortcuts-common.cs'),
            (Join-Path $scriptsDir 'shortcuts-daemon.cs'),
            (Join-Path $scriptsDir 'shortcuts-ui.cs'),
            (Join-Path $scriptsDir 'shortcuts-ui.vbs'),
            (Join-Path $scriptsDir 'run-shortcuts.vbs'),
            (Join-Path $binDir 'shortcuts.cmd')
        )
        if (-not $KeepCfg) {
            Remove-FilesIfExists @(
                (Join-Path $configDir 'shortcuts.json'),
                (Join-Path $configDir 'shortcuts-stats.json'),
                (Join-Path $configDir 'shortcuts.lock'),
                (Join-Path $configDir 'shortcuts-daemon.log')
            )
        }
    }

    if ($Targets -contains 'launcher') {
        Remove-FilesIfExists @(
            (Join-Path $appsDir 'launcher.exe'),
            (Join-Path $scriptsDir 'launcher.ps1'),
            (Join-Path $scriptsDir 'launcher.cs'),
            (Join-Path $scriptsDir 'run-launcher.vbs'),
            (Join-Path $binDir 'launcher.cmd')
        )
        if (-not $KeepCfg) {
            Remove-FilesIfExists @(
                (Join-Path $configDir 'launcher.json'),
                (Join-Path $configDir 'launcher-notes.json'),
                (Join-Path $configDir 'launcher-clipboard.json'),
                (Join-Path $configDir 'launcher-recent.json')
            )
        }
    }

    if ($Targets -contains 'animeta') {
        Remove-FilesIfExists @(
            (Join-Path $appsDir 'animeta.exe'),
            (Join-Path $scriptsDir 'animeta.ps1'),
            (Join-Path $scriptsDir 'animeta-common.cs'),
            (Join-Path $scriptsDir 'animeta-engine.cs'),
            (Join-Path $scriptsDir 'animeta-gui.cs'),
            (Join-Path $scriptsDir 'run-animeta.vbs'),
            (Join-Path $binDir 'animeta.cmd')
        )
        if (-not $KeepCfg) {
            Remove-FilesIfExists @((Join-Path $configDir 'animeta.json'))
        }
    }

    if ($Targets -contains 'manager') {
        Remove-FilesIfExists @(
            (Join-Path $appsDir 'manager.exe'),
            (Join-Path $scriptsDir 'manager.ps1'),
            (Join-Path $scriptsDir 'manager.cs'),
            (Join-Path $binDir 'manager.cmd')
        )
    }

    if ($AllTweaks) {
        Remove-FilesIfExists @(
            (Join-Path $scriptsDir 'update.ps1'),
            (Join-Path $scriptsDir 'uninstall.ps1'),
            (Join-Path $binDir 'windows-tweaks.cmd'),
            (Join-Path $binDir 'windows-tweaks-uninstall.cmd')
        )
        if (-not $isGitRepo) {
            Remove-FilesIfExists @((Join-Path $InstallDir 'VERSION'))
            $assetsDir = Join-Path $InstallDir 'assets'
            if (Test-Path -LiteralPath $assetsDir) {
                try { Remove-Item -LiteralPath $assetsDir -Recurse -Force -ErrorAction SilentlyContinue } catch { }
            }
        }
        Remove-FromUserPath -TargetBin $binDir
    }

    Remove-DirIfEmpty $appsDir
    Remove-DirIfEmpty $scriptsDir
    Remove-DirIfEmpty $binDir
    if (-not $KeepCfg) {
        Remove-DirIfEmpty $configDir
    }

    if ($AllTweaks -and -not $isGitRepo) {
        $remaining = Get-ChildItem -LiteralPath $InstallDir -Force -ErrorAction SilentlyContinue
        if (-not $remaining -or $remaining.Count -eq 0) {
            try {
                Remove-Item -LiteralPath $InstallDir -Force -ErrorAction Stop
                Write-Host "Removed empty install folder: $InstallDir" -ForegroundColor DarkGray
            } catch { }
        } else {
            Write-Host "Kept non-empty folder (other user files remain): $InstallDir" -ForegroundColor DarkGray
        }
    }
}

$targets = Resolve-TargetTweaks -InitialTweak $Tweak -PromptSelect:$Select
if (-not $targets -or $targets.Count -eq 0) {
    Write-Host "Uninstall cancelled." -ForegroundColor Yellow
    return
}

$allTweaks = (($targets -contains 'workspace') -and
              ($targets -contains 'shortcuts') -and
              ($targets -contains 'launcher') -and
              ($targets -contains 'animeta') -and
              ($targets -contains 'manager'))

$installDirs = Discover-InstallDirs -ExplicitDir $Dir
Write-Host ""
Write-Host "Uninstalling windows-tweaks ($($targets -join ', '))..." -ForegroundColor Cyan

# Run animeta --restore-system BEFORE stopping or deleting binaries
foreach ($d in $installDirs) {
    $anExe = Join-Path $d 'apps\animeta.exe'
    if (($targets -contains 'animeta') -and (Test-Path -LiteralPath $anExe)) {
        try { & $anExe --restore-system 2>$null | Out-Null } catch { }
    }
}

Stop-TweakProcesses -Targets $targets

if (($targets -contains 'animeta') -or ($targets -contains 'workspace')) {
    Restore-WindowsDefaultsInline
}

if ($targets -contains 'launcher') {
    $launcherCandidates = @($installDirs | ForEach-Object { Join-Path $_ 'apps\launcher.exe' })
    Restore-NativeWindowsStartHosts -CandidateLauncherExes $launcherCandidates
}

foreach ($t in $targets) {
    Remove-TaskAndRunEntry -TweakName $t
}

if ($allTweaks) {
    if (Test-Path -LiteralPath 'HKCU:\Software\WindowsTweaks') {
        try { Remove-Item -LiteralPath 'HKCU:\Software\WindowsTweaks' -Recurse -Force -ErrorAction SilentlyContinue } catch { }
    }
} else {
    foreach ($t in $targets) {
        $sub = "HKCU:\Software\WindowsTweaks\$t"
        if (Test-Path -LiteralPath $sub) {
            try { Remove-Item -LiteralPath $sub -Recurse -Force -ErrorAction SilentlyContinue } catch { }
        }
    }
}

foreach ($d in $installDirs) {
    Write-Host "Cleaning $d..." -ForegroundColor DarkGray
    Clean-InstallDir -InstallDir $d -Targets $targets -AllTweaks:$allTweaks -KeepCfg:$KeepConfig
}

Write-Host ""
Write-Host "windows-tweaks uninstalled ($($targets -join ', ')) and Windows defaults restored." -ForegroundColor Green
