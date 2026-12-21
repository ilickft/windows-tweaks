<#
.SYNOPSIS
    Simple updater for windows-tweaks (all tweaks or selected component).
.DESCRIPTION
    Checks installed version vs newest release on GitHub main, displays interactive
    or CLI selection (-Tweak all|launcher|shortcuts|workspace or -Select), preserves
    existing configuration files, downloads updated sources, recompiles locally, and restarts daemons.
.EXAMPLE
    irm https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1 | iex
.EXAMPLE
    .\update.ps1 launcher
.EXAMPLE
    .\update.ps1 -Select
.EXAMPLE
    .\update.ps1 -Check
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('all', 'workspace', 'shortcuts', 'launcher', 'animeta', 'manager', 'select', '')]
    [string]$Tweak = '',

    [string]$Dir = '',
    [switch]$Select,
    [switch]$Check,
    [switch]$Force,
    [switch]$Elevated
)

$ErrorActionPreference = 'Stop'

function Resolve-TargetTweak {
    param([string]$Requested, [switch]$Interactive, [string]$InstallDir)

    if ($Requested -eq 'select' -or $Interactive) {
        Write-Host ""
        Write-Host "Select tweak to update to newest:" -ForegroundColor Cyan
        Write-Host "  [1] all        (Update all tweaks)"
        Write-Host "  [2] launcher   (COSMIC Start Menu replacement)"
        Write-Host "  [3] shortcuts  (Windows 11 Custom Shortcuts)"
        Write-Host "  [4] workspace  (Virtual Desktop switcher)"
        Write-Host "  [5] animeta    (Genie & Shred window animations)"
        Write-Host "  [6] manager    (One-click Tweaks Manager & GUIs)"
        $ans = (Read-Host "Choice [1-6 or name, default=all]").Trim().ToLowerInvariant()
        switch ($ans) {
            '' { return 'all' }
            '1' { return 'all' }
            'all' { return 'all' }
            '2' { return 'launcher' }
            'launcher' { return 'launcher' }
            '3' { return 'shortcuts' }
            'shortcuts' { return 'shortcuts' }
            '4' { return 'workspace' }
            'workspace' { return 'workspace' }
            '5' { return 'animeta' }
            'animeta' { return 'animeta' }
            '6' { return 'manager' }
            'manager' { return 'manager' }
            default { throw "Unknown selection '$ans'. Valid choices: all, launcher, shortcuts, workspace, animeta, manager." }
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($Requested)) {
        return $Requested.ToLowerInvariant()
    }

    # Auto-detect installed components when omitted; fallback to 'all'
    $scriptsDir = Join-Path $InstallDir 'scripts'
    if (Test-Path -LiteralPath $scriptsDir) {
        $hasWs  = Test-Path -LiteralPath (Join-Path $scriptsDir 'workspace.ps1')
        $hasSc  = Test-Path -LiteralPath (Join-Path $scriptsDir 'shortcuts.ps1')
        $hasLa  = Test-Path -LiteralPath (Join-Path $scriptsDir 'launcher.ps1')
        $hasAn  = Test-Path -LiteralPath (Join-Path $scriptsDir 'animeta.ps1')
        $hasMgr = Test-Path -LiteralPath (Join-Path $scriptsDir 'manager.ps1')
        if ($hasLa  -and -not $hasWs -and -not $hasSc -and -not $hasAn -and -not $hasMgr) { return 'launcher' }
        if ($hasSc  -and -not $hasWs -and -not $hasLa -and -not $hasAn -and -not $hasMgr) { return 'shortcuts' }
        if ($hasWs  -and -not $hasSc -and -not $hasLa -and -not $hasAn -and -not $hasMgr) { return 'workspace' }
        if ($hasAn  -and -not $hasWs -and -not $hasSc -and -not $hasLa -and -not $hasMgr) { return 'animeta' }
        if ($hasMgr -and -not $hasWs -and -not $hasSc -and -not $hasLa -and -not $hasAn) { return 'manager' }
    }
    return 'all'
}

function Parse-VersionSafe {
    param([string]$Text)
    if ([string]::IsNullOrWhiteSpace($Text)) { return $null }
    $clean = ($Text.Trim() -replace '^[vV]', '')
    try { return [Version]$clean } catch { return $null }
}

$scriptPath = $null
if ($null -ne $MyInvocation -and $null -ne $MyInvocation.MyCommand -and $MyInvocation.MyCommand.PSObject.Properties['Path']) {
    $scriptPath = $MyInvocation.MyCommand.Path
}

if ([string]::IsNullOrWhiteSpace($Dir)) {
    if (-not [string]::IsNullOrEmpty($scriptPath)) {
        $p1 = Split-Path -Parent $scriptPath
        if ((Split-Path -Leaf $p1) -ieq 'scripts') {
            $Dir = Split-Path -Parent $p1
        } else {
            $Dir = Join-Path $env:LOCALAPPDATA 'windows-tweaks'
        }
    } else {
        $Dir = Join-Path $env:LOCALAPPDATA 'windows-tweaks'
    }
}

try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }

$repoRawBase = 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main'
$localVerFile = Join-Path $Dir 'VERSION'
if (-not (Test-Path -LiteralPath $localVerFile) -and -not [string]::IsNullOrEmpty($scriptPath)) {
    $candidateVer = Join-Path (Split-Path -Parent $scriptPath) 'VERSION'
    if (Test-Path -LiteralPath $candidateVer) { $localVerFile = $candidateVer }
}

$hasPre180Install = (-not (Test-Path -LiteralPath $localVerFile)) -and ((Test-Path -LiteralPath (Join-Path $Dir 'apps\launcher.exe')) -or (Test-Path -LiteralPath (Join-Path $Dir 'apps\shortcuts.exe')) -or (Test-Path -LiteralPath (Join-Path $Dir 'apps\workspace.exe')) -or (Test-Path -LiteralPath (Join-Path $Dir 'apps\animeta.exe')) -or (Test-Path -LiteralPath (Join-Path $Dir 'apps\manager.exe')))
$localVerStr = if (Test-Path -LiteralPath $localVerFile) {
    (Get-Content -LiteralPath $localVerFile -Raw).Trim()
} elseif ($hasPre180Install) {
    'installed (pre-1.8.0)'
} else {
    'not installed'
}
$remoteVerStr = $null
try {
    $remoteVerStr = (Invoke-WebRequest -Uri "$repoRawBase/VERSION" -UseBasicParsing -TimeoutSec 15).Content.Trim()
} catch {
    throw "Failed to fetch newest version info from GitHub: $($_.Exception.Message)"
}

$localVer = Parse-VersionSafe $localVerStr
$remoteVer = Parse-VersionSafe $remoteVerStr

$target = Resolve-TargetTweak -Requested $Tweak -Interactive:$Select -InstallDir $Dir
Write-Host ("windows-tweaks updater | Target: {0}" -f $target) -ForegroundColor Cyan
Write-Host ("  Current : {0}" -f $localVerStr)
Write-Host ("  Newest  : {0}" -f $remoteVerStr)

$isOutdated = ($null -eq $localVer) -or ($null -ne $remoteVer -and $remoteVer -gt $localVer)
if ($Check) {
    if ($isOutdated) {
        Write-Host "Update available (v$remoteVerStr). Run without -Check to update." -ForegroundColor Yellow
        exit 10
    } else {
        Write-Host "Already up to date." -ForegroundColor Green
        exit 0
    }
}

if (-not $isOutdated -and -not $Force) {
    Write-Host "Already on newest version ($remoteVerStr). Pass -Force to reinstall anyway." -ForegroundColor Green
    exit 0
}

Write-Host "Downloading latest installer from GitHub..." -ForegroundColor Yellow
$installCode = (Invoke-WebRequest -Uri "$repoRawBase/install.ps1" -UseBasicParsing -TimeoutSec 30).Content
$sb = [scriptblock]::Create($installCode)
$params = @{
    Tweak              = $target
    Dir                = $Dir
    DisableSystemHosts = 'no'
}
if ($Elevated) { $params['Elevated'] = $true }
& $sb @params
