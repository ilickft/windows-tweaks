<#
.SYNOPSIS
    Unified installer for windows-tweaks (workspace + shortcuts).
.DESCRIPTION
    Supports both one-line remote execution (irm ... | iex) and local cloned execution.
    Installs selected tweaks into %LOCALAPPDATA%\windows-tweaks (or -Dir), compiles
    lightweight native binaries with built-in csc.exe, adds CLI commands to user PATH,
    registers optional logon startup, and launches the tweaks.
.EXAMPLE
    irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1 | iex
.EXAMPLE
    .\install.ps1 -Tweak shortcuts
.EXAMPLE
    .\install.ps1 -Tweak workspace -Elevated
.EXAMPLE
    .\install.ps1 -Uninstall
#>
[CmdletBinding()]
param(
    [ValidateSet('all', 'workspace', 'shortcuts', 'launcher', 'animeta', 'manager')]
    [string]$Tweak = 'all',

    [string]$Dir = '',
    [switch]$Elevated,
    [switch]$NoStartup,
    [switch]$ForceConfig,
    [switch]$OpenGui,
    [switch]$Uninstall,
    [ValidateSet('ask', 'yes', 'no')]
    [string]$DisableSystemHosts = 'ask',
    [switch]$Update,
    [switch]$Select
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

if ($Update -or $Select) {
    $localUpdate = $null
    if ($null -ne $MyInvocation -and $null -ne $MyInvocation.MyCommand -and $MyInvocation.MyCommand.PSObject.Properties['Path'] -and -not [string]::IsNullOrEmpty($MyInvocation.MyCommand.Path)) {
        $cand = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) 'update.ps1'
        if (Test-Path -LiteralPath $cand) { $localUpdate = $cand }
    }
    if ($localUpdate) {
        & $localUpdate -Tweak $Tweak -Dir $Dir -Select:$Select -Elevated:$Elevated
    } else {
        try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }
        $uCode = (Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1' -UseBasicParsing -TimeoutSec 30).Content
        & ([scriptblock]::Create($uCode)) -Tweak $Tweak -Dir $Dir -Select:$Select -Elevated:$Elevated
    }
    return
}

$scriptRoot = $null
if ($null -ne $MyInvocation -and $null -ne $MyInvocation.MyCommand -and $MyInvocation.MyCommand.PSObject.Properties['Path']) {
    $entryPath = $MyInvocation.MyCommand.Path
    if (-not [string]::IsNullOrEmpty($entryPath)) {
        $scriptRoot = Split-Path -Parent $entryPath
    }
}

function Invoke-WindowsTweaksInstall {
    param(
        [string]$SelectedTweak,
        [string]$InstallDir,
        [string]$LocalSourceDir,
        [switch]$UseElevated,
        [switch]$SkipStartup,
        [switch]$OverwriteConfig,
        [switch]$LaunchGui,
        [switch]$DoUninstall,
        [string]$HostDisableMode = 'ask'
    )

    try {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    } catch { }

    if ([string]::IsNullOrWhiteSpace($InstallDir)) {
        $InstallDir = Join-Path $env:LOCALAPPDATA 'windows-tweaks'
    }

    $repoRawBase = 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main'
    $scriptsDir     = Join-Path $InstallDir 'scripts'
    $configDir      = Join-Path $InstallDir 'config'
    $appsDir        = Join-Path $InstallDir 'apps'
    $binDir         = Join-Path $InstallDir 'bin'
    $assetsAnimeDir = Join-Path (Join-Path $InstallDir 'assets') 'anime'

    $wsScript  = Join-Path $scriptsDir 'workspace.ps1'
    $scScript  = Join-Path $scriptsDir 'shortcuts.ps1'
    $laScript  = Join-Path $scriptsDir 'launcher.ps1'
    $anScript  = Join-Path $scriptsDir 'animeta.ps1'
    $mgrScript = Join-Path $scriptsDir 'manager.ps1'

    $localRoot = $null
    if (-not [string]::IsNullOrEmpty($LocalSourceDir)) {
        if ((Test-Path -LiteralPath (Join-Path $LocalSourceDir 'tweaks\workspace\workspace.cs')) -or
            (Test-Path -LiteralPath (Join-Path $LocalSourceDir 'tweaks\shortcuts\shortcuts-daemon.cs')) -or
            (Test-Path -LiteralPath (Join-Path $LocalSourceDir 'tweaks\launcher\launcher.cs')) -or
            (Test-Path -LiteralPath (Join-Path $LocalSourceDir 'tweaks\animeta\animeta-common.cs')) -or
            (Test-Path -LiteralPath (Join-Path $LocalSourceDir 'tweaks\manager\manager.cs'))) {
            $localRoot = $LocalSourceDir
        }
    }

    function Get-UserPathRaw {
        $envKey = 'HKCU:\Environment'
        if (-not (Test-Path -LiteralPath $envKey)) { return '' }
        $prop = Get-ItemProperty -Path $envKey -Name 'Path' -ErrorAction SilentlyContinue
        if ($null -ne $prop -and $prop.PSObject.Properties['Path'] -and $null -ne $prop.Path) {
            return [string]$prop.Path
        }
        return ''
    }

    function Remove-FromUserPath {
        param([string]$TargetBin)
        $raw = Get-UserPathRaw
        if ([string]::IsNullOrEmpty($raw)) { return }
        $norm = $TargetBin.TrimEnd('\')
        $parts = @($raw -split ';' | Where-Object {
            -not [string]::IsNullOrWhiteSpace($_) -and ($_.TrimEnd('\') -ne $norm)
        })
        Set-ItemProperty -Path 'HKCU:\Environment' -Name 'Path' -Value ($parts -join ';')
    }

    function Add-ToUserPath {
        param([string]$TargetBin)
        $envKey = 'HKCU:\Environment'
        if (-not (Test-Path -LiteralPath $envKey)) {
            New-Item -Path $envKey -Force | Out-Null
        }
        $raw = Get-UserPathRaw
        $norm = $TargetBin.TrimEnd('\')
        $parts = @()
        if (-not [string]::IsNullOrEmpty($raw)) {
            $parts = @($raw -split ';' | Where-Object { -not [string]::IsNullOrWhiteSpace($_) })
        }
        $already = $false
        foreach ($p in $parts) {
            if ($p.TrimEnd('\') -eq $norm) { $already = $true; break }
        }
        if (-not $already) {
            $parts += $TargetBin
            Set-ItemProperty -Path $envKey -Name 'Path' -Value ($parts -join ';')
        }
        if (($env:PATH -split ';') -notcontains $TargetBin) {
            $env:PATH = "$TargetBin;$env:PATH"
        }
    }

    function Install-PayloadFile {
        param([string]$RelPath, [string]$Destination)
        if ($null -ne $localRoot) {
            $src = [System.IO.Path]::GetFullPath((Join-Path $localRoot $RelPath))
            $dst = [System.IO.Path]::GetFullPath($Destination)
            if ($src -ine $dst) {
                Copy-Item -LiteralPath $src -Destination $dst -Force
            }
        } else {
            $url = "$repoRawBase/" + ($RelPath -replace '\\', '/')
            Invoke-WebRequest -Uri $url -OutFile $Destination -UseBasicParsing -TimeoutSec 30
        }
        Unblock-File -LiteralPath $Destination -ErrorAction SilentlyContinue
    }

    function Test-IsElevatedTask {
        param([string]$TaskName)
        try {
            $t = Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue
            return ($null -ne $t -and $t.Principal.RunLevel -eq 'Highest')
        } catch { return $false }
    }

    $installWs  = ($SelectedTweak -eq 'all' -or $SelectedTweak -eq 'workspace')
    $installSc  = ($SelectedTweak -eq 'all' -or $SelectedTweak -eq 'shortcuts')
    $installLa  = ($SelectedTweak -eq 'all' -or $SelectedTweak -eq 'launcher')
    $installAn  = ($SelectedTweak -eq 'all' -or $SelectedTweak -eq 'animeta')
    $installMgr = ($SelectedTweak -eq 'all' -or $SelectedTweak -eq 'manager')

    if ($DoUninstall) {
        Write-Host "Uninstalling windows-tweaks ($SelectedTweak) from $InstallDir..." -ForegroundColor Yellow
        if ($installWs -and (Test-Path -LiteralPath $wsScript)) {
            try { & $wsScript uninstall } catch { }
        }
        if ($installSc -and (Test-Path -LiteralPath $scScript)) {
            try { & $scScript uninstall } catch { }
        }
        if ($installLa -and (Test-Path -LiteralPath $laScript)) {
            try { & $laScript uninstall } catch { }
        }
        if ($installAn -and (Test-Path -LiteralPath $anScript)) {
            try { & $anScript uninstall } catch { }
        }
        if ($installMgr) {
            $mgrExePath = Join-Path $appsDir 'manager.exe'
            Get-Process -Name 'manager' -ErrorAction SilentlyContinue | Where-Object {
                try { $_.Path -eq $mgrExePath } catch { $true }
            } | Stop-Process -Force -ErrorAction SilentlyContinue
        }
        if ($SelectedTweak -eq 'all') {
            Remove-FromUserPath -TargetBin $binDir
            if (Test-Path -LiteralPath $InstallDir) {
                Remove-Item -LiteralPath $InstallDir -Recurse -Force -ErrorAction SilentlyContinue
            }
        }
        Write-Host "Uninstalled windows-tweaks ($SelectedTweak)." -ForegroundColor Green
        return
    }

    Write-Host "Installing windows-tweaks ($SelectedTweak) into $InstallDir..." -ForegroundColor Cyan

    foreach ($d in @($InstallDir, $scriptsDir, $configDir, $appsDir, $binDir, $assetsAnimeDir)) {
        if (-not (Test-Path -LiteralPath $d)) {
            New-Item -ItemType Directory -Path $d -Force | Out-Null
        }
    }

    $animeAssets = @(
        'ai-chibi.png', 'ai.png', 'aqua.png', 'akane.png', 'memcho.png',
        'manager.ico', 'workspace.ico', 'shortcuts.ico', 'launcher.ico', 'animeta.ico'
    )
    Write-Host "[assets] Syncing Oshi no Ko icons & renders..." -ForegroundColor Yellow
    foreach ($assetName in $animeAssets) {
        Install-PayloadFile -RelPath ("assets\anime\" + $assetName) -Destination (Join-Path $assetsAnimeDir $assetName)
    }

    if ($installWs) {
        $wsWasElevated = $UseElevated -or (Test-IsElevatedTask 'WindowsTweaksWorkspace')
        if (Test-Path -LiteralPath $wsScript) {
            try { & $wsScript stop | Out-Null } catch { }
        }
        Write-Host "[workspace] Fetching files & compiling..." -ForegroundColor Yellow
        Install-PayloadFile -RelPath 'tweaks\workspace\workspace.cs' -Destination (Join-Path $scriptsDir 'workspace.cs')
        Install-PayloadFile -RelPath 'tweaks\workspace\workspace.ps1' -Destination $wsScript
        $wsCfg = Join-Path $configDir 'workspace.ini'
        if ($OverwriteConfig -or (-not (Test-Path -LiteralPath $wsCfg))) {
            Install-PayloadFile -RelPath 'tweaks\workspace\workspace.ini' -Destination $wsCfg
        } else {
            Write-Host "  Preserving existing $wsCfg" -ForegroundColor DarkGray
        }

        $wsCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\workspace.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'workspace.cmd') -Value $wsCmd -Encoding Ascii
        & $wsScript build

        if ($SkipStartup) {
            if ($wsWasElevated) { & $wsScript start -Elevated } else { & $wsScript start }
        } else {
            if ($wsWasElevated) { & $wsScript install -Elevated } else { & $wsScript install }
        }
    }

    if ($installSc) {
        $scWasElevated = $UseElevated -or (Test-IsElevatedTask 'WindowsTweaksShortcuts')
        if (Test-Path -LiteralPath $scScript) {
            try { & $scScript stop | Out-Null } catch { }
        }
        Write-Host "[shortcuts] Fetching files & compiling GUI + daemon..." -ForegroundColor Yellow
        Install-PayloadFile -RelPath 'tweaks\shortcuts\shortcuts-common.cs' -Destination (Join-Path $scriptsDir 'shortcuts-common.cs')
        Install-PayloadFile -RelPath 'tweaks\shortcuts\shortcuts-daemon.cs' -Destination (Join-Path $scriptsDir 'shortcuts-daemon.cs')
        Install-PayloadFile -RelPath 'tweaks\shortcuts\shortcuts-gui.cs'    -Destination (Join-Path $scriptsDir 'shortcuts-gui.cs')
        Install-PayloadFile -RelPath 'tweaks\shortcuts\shortcuts.ps1'       -Destination $scScript

        $scCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\shortcuts.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'shortcuts.cmd') -Value $scCmd -Encoding Ascii
        & $scScript build

        if ($SkipStartup) {
            if ($scWasElevated) { & $scScript start -Elevated } else { & $scScript start }
        } else {
            if ($scWasElevated) { & $scScript install -Elevated } else { & $scScript install }
        }

        if ($LaunchGui) {
            & $scScript gui
        }
    }

    if ($installLa) {
        $laAlreadyInstalled = Test-Path -LiteralPath $laScript
        $laWasElevated = $UseElevated -or (Test-IsElevatedTask 'WindowsTweaksLauncher')
        if ($laAlreadyInstalled) {
            try { & $laScript stop | Out-Null } catch { }
        }
        Write-Host "[launcher] Fetching files & compiling COSMIC launcher..." -ForegroundColor Yellow
        Install-PayloadFile -RelPath 'tweaks\launcher\launcher.cs'  -Destination (Join-Path $scriptsDir 'launcher.cs')
        Install-PayloadFile -RelPath 'tweaks\launcher\launcher.ps1' -Destination $laScript

        $laCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\launcher.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'launcher.cmd') -Value $laCmd -Encoding Ascii
        & $laScript build

        $tbBtnMode = if ($laAlreadyInstalled) { 'no' } else { 'ask' }
        if ($SkipStartup) {
            if ($laWasElevated) { & $laScript start -Elevated } else { & $laScript start }
        } else {
            if ($laWasElevated) {
                & $laScript install -Elevated -DisableSystemHosts $HostDisableMode -TaskbarStartButton no
            } else {
                & $laScript install -DisableSystemHosts $HostDisableMode -TaskbarStartButton $tbBtnMode
            }
        }
    }

    if ($installAn) {
        $anWasElevated = $UseElevated -or (Test-IsElevatedTask 'WindowsTweaksAnimeta')
        if (Test-Path -LiteralPath $anScript) {
            try { & $anScript stop | Out-Null } catch { }
        }
        Write-Host "[animeta] Fetching files & compiling animation engine + GUI..." -ForegroundColor Yellow
        Install-PayloadFile -RelPath 'tweaks\animeta\animeta-common.cs' -Destination (Join-Path $scriptsDir 'animeta-common.cs')
        Install-PayloadFile -RelPath 'tweaks\animeta\animeta-engine.cs' -Destination (Join-Path $scriptsDir 'animeta-engine.cs')
        Install-PayloadFile -RelPath 'tweaks\animeta\animeta-gui.cs'    -Destination (Join-Path $scriptsDir 'animeta-gui.cs')
        Install-PayloadFile -RelPath 'tweaks\animeta\animeta.ps1'       -Destination $anScript

        $anCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\animeta.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'animeta.cmd') -Value $anCmd -Encoding Ascii
        & $anScript build

        if ($SkipStartup) {
            if ($anWasElevated) { & $anScript start -Elevated } else { & $anScript start }
        } else {
            if ($anWasElevated) { & $anScript install -Elevated } else { & $anScript install }
        }

        if ($LaunchGui) {
            & $anScript gui
        }
    }

    if ($installMgr) {
        $mgrExePath = Join-Path $appsDir 'manager.exe'
        Get-Process -Name 'manager' -ErrorAction SilentlyContinue | Where-Object {
            try { $_.Path -eq $mgrExePath } catch { $true }
        } | Stop-Process -Force -ErrorAction SilentlyContinue

        Write-Host "[manager] Fetching files & compiling Tweaks Manager GUI..." -ForegroundColor Yellow
        Install-PayloadFile -RelPath 'tweaks\manager\manager.cs'  -Destination (Join-Path $scriptsDir 'manager.cs')
        Install-PayloadFile -RelPath 'tweaks\manager\manager.ps1' -Destination $mgrScript

        $mgrCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\manager.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'manager.cmd') -Value $mgrCmd -Encoding Ascii
        & $mgrScript build

        if ($LaunchGui -or $SelectedTweak -eq 'manager') {
            & $mgrScript gui
        }
    }

    Add-ToUserPath -TargetBin $binDir

    try { Install-PayloadFile -RelPath 'VERSION' -Destination (Join-Path $InstallDir 'VERSION') } catch { }
    try {
        Install-PayloadFile -RelPath 'update.ps1' -Destination (Join-Path $scriptsDir 'update.ps1')
        $wtCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\update.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'windows-tweaks.cmd') -Value $wtCmd -Encoding Ascii
    } catch { }
    try {
        Install-PayloadFile -RelPath 'uninstall.ps1' -Destination (Join-Path $scriptsDir 'uninstall.ps1')
        $wuCmd = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\uninstall.ps1`" %*`r`n"
        Set-Content -LiteralPath (Join-Path $binDir 'windows-tweaks-uninstall.cmd') -Value $wuCmd -Encoding Ascii
    } catch { }

    Write-Host ""
    Write-Host "windows-tweaks installed successfully!" -ForegroundColor Green
    Write-Host "  Install dir : $InstallDir"
    Write-Host "  Config dir  : $configDir"
    Write-Host "  Updater CLI : run 'windows-tweaks' (or 'windows-tweaks launcher|shortcuts|workspace|animeta')" -ForegroundColor DarkCyan
    if ($installWs) {
        Write-Host "  workspace   : running (Win+1..9 workspaces) -> run 'workspace status'" -ForegroundColor Cyan
    }
    if ($installSc) {
        Write-Host "  shortcuts   : running (Settings GUI)      -> run 'shortcuts' to open GUI" -ForegroundColor Cyan
    }
    if ($installLa) {
        Write-Host "  launcher    : running (Win tap COSMIC)      -> run 'launcher settings' for widgets/options" -ForegroundColor Cyan
    }
    if ($installAn) {
        Write-Host "  animeta     : running (Genie & Shred FX)    -> run 'animeta' to open GUI" -ForegroundColor Cyan
    }
    if ($installMgr) {
        Write-Host "  manager     : ready (one-click toggles + GUIs) -> run 'manager' to open Manager" -ForegroundColor Cyan
    }
}

Invoke-WindowsTweaksInstall -SelectedTweak $Tweak -InstallDir $Dir -LocalSourceDir $scriptRoot -UseElevated:$Elevated -SkipStartup:$NoStartup -OverwriteConfig:$ForceConfig -LaunchGui:$OpenGui -DoUninstall:$Uninstall -HostDisableMode $DisableSystemHosts
