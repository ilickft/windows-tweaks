<#
.SYNOPSIS
    Installer for windows-tweaks (Linux-style virtual workspaces for Windows 11).
.DESCRIPTION
    Supports both one-line remote execution (irm ... | iex) and local cloned installation.
    Compiles workspace.exe natively with the built-in .NET Framework csc.exe compiler,
    adds the `workspace` CLI command to user PATH, configures optional Windows logon startup,
    and starts the background daemon.
.EXAMPLE
    irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/install.ps1 | iex
.EXAMPLE
    .\install.ps1 -Elevated
.EXAMPLE
    .\install.ps1 -Dir "$HOME\tools\windows-tweaks" -NoStartup
.EXAMPLE
    .\install.ps1 -Uninstall
#>
[CmdletBinding()]
param(
    [string]$Dir = '',
    [switch]$Elevated,
    [switch]$NoStartup,
    [switch]$ForceConfig,
    [switch]$Uninstall
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest

$scriptRoot = $null
if ($null -ne $MyInvocation -and $null -ne $MyInvocation.MyCommand -and $MyInvocation.MyCommand.PSObject.Properties['Path']) {
    $entryPath = $MyInvocation.MyCommand.Path
    if (-not [string]::IsNullOrEmpty($entryPath)) {
        $scriptRoot = Split-Path -Parent $entryPath
    }
}

function Invoke-WindowsTweaksInstall {
    param(
        [string]$InstallDir,
        [string]$LocalSourceDir,
        [switch]$UseElevated,
        [switch]$SkipStartup,
        [switch]$OverwriteConfig,
        [switch]$DoUninstall
    )

    try {
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    } catch { }

    if ([string]::IsNullOrWhiteSpace($InstallDir)) {
        $InstallDir = Join-Path $env:LOCALAPPDATA 'windows-tweaks'
    }

    $repoRawBase = 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main'
    $scriptsDir = Join-Path $InstallDir 'scripts'
    $configDir  = Join-Path $InstallDir 'config'
    $appsDir    = Join-Path $InstallDir 'apps'
    $binDir     = Join-Path $InstallDir 'bin'
    $wsScript   = Join-Path $scriptsDir 'workspace.ps1'
    $wsSource   = Join-Path $scriptsDir 'workspace.cs'
    $wsConfig   = Join-Path $configDir  'workspace.ini'
    $wsCmd      = Join-Path $binDir     'workspace.cmd'

    # Detect local repo directory if invoked from a cloned repo
    $localRoot = $null
    if (-not [string]::IsNullOrEmpty($LocalSourceDir)) {
        if ((Test-Path -LiteralPath (Join-Path $LocalSourceDir 'scripts\workspace.cs')) -and
            (Test-Path -LiteralPath (Join-Path $LocalSourceDir 'scripts\workspace.ps1'))) {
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

    if ($DoUninstall) {
        Write-Host "Uninstalling windows-tweaks from $InstallDir..." -ForegroundColor Yellow
        if (Test-Path -LiteralPath $wsScript) {
            try { & $wsScript uninstall } catch { }
        }
        Remove-FromUserPath -TargetBin $binDir
        if (Test-Path -LiteralPath $InstallDir) {
            Remove-Item -LiteralPath $InstallDir -Recurse -Force -ErrorAction SilentlyContinue
        }
        Write-Host "Uninstalled windows-tweaks." -ForegroundColor Green
        return
    }

    Write-Host "Installing windows-tweaks into $InstallDir..." -ForegroundColor Cyan

    # Stop any running instance at target before overwriting files
    if (Test-Path -LiteralPath $wsScript) {
        try { & $wsScript stop | Out-Null } catch { }
    }

    foreach ($d in @($InstallDir, $scriptsDir, $configDir, $appsDir, $binDir)) {
        if (-not (Test-Path -LiteralPath $d)) {
            New-Item -ItemType Directory -Path $d -Force | Out-Null
        }
    }

    function Install-PayloadFile {
        param(
            [string]$RelPath,
            [string]$Destination
        )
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

    Write-Host "[1/4] Fetching workspace source and launcher..." -ForegroundColor Yellow
    Install-PayloadFile -RelPath 'scripts\workspace.cs' -Destination $wsSource
    Install-PayloadFile -RelPath 'scripts\workspace.ps1' -Destination $wsScript

    if ($OverwriteConfig -or (-not (Test-Path -LiteralPath $wsConfig))) {
        Install-PayloadFile -RelPath 'config\workspace.ini' -Destination $wsConfig
    } else {
        Write-Host "      Preserving existing config: $wsConfig" -ForegroundColor DarkGray
    }

    Write-Host "[2/4] Creating 'workspace' CLI shim and updating user PATH..." -ForegroundColor Yellow
    $cmdContent = "@echo off`r`npowershell.exe -NoProfile -ExecutionPolicy Bypass -File `"%~dp0..\scripts\workspace.ps1`" %*`r`n"
    Set-Content -LiteralPath $wsCmd -Value $cmdContent -Encoding Ascii
    Add-ToUserPath -TargetBin $binDir

    Write-Host "[3/4] Compiling workspace.exe with built-in .NET csc.exe..." -ForegroundColor Yellow
    & $wsScript build

    Write-Host "[4/4] Starting workspace daemon..." -ForegroundColor Yellow
    if ($SkipStartup) {
        if ($UseElevated) { & $wsScript start -Elevated }
        else { & $wsScript start }
    } else {
        if ($UseElevated) { & $wsScript install -Elevated }
        else { & $wsScript install }
    }

    Write-Host ""
    Write-Host "windows-tweaks installed successfully!" -ForegroundColor Green
    Write-Host "  Install dir : $InstallDir"
    Write-Host "  Config file : $wsConfig"
    Write-Host "  CLI command : workspace status | reload | stop | restart | config"
    Write-Host ""
    Write-Host "Shortcuts active now:" -ForegroundColor Cyan
    Write-Host "  Win + 1..9         Switch to workspace 1..9 (auto-creates if missing)"
    Write-Host "  Win + Shift + 1..9 Move active window to workspace 1..9 and follow"
    Write-Host "  Win + Alt + 1..9   Move active window silently"
    Write-Host "  Win + PageUp/Down  Previous / Next workspace"
    Write-Host "  Win + MouseWheel   Scroll through workspaces"
    Write-Host "  Win + ``            Toggle back and forth to previous workspace"
}

Invoke-WindowsTweaksInstall -InstallDir $Dir -LocalSourceDir $scriptRoot -UseElevated:$Elevated -SkipStartup:$NoStartup -OverwriteConfig:$ForceConfig -DoUninstall:$Uninstall
