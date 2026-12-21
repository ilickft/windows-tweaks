<#
.SYNOPSIS
    Windows Tweaks Manager - One-click toggle dashboard & settings launcher.
.DESCRIPTION
    Compiles and launches the unified Windows Tweaks Manager GUI (manager.exe)
    with one-click On/Off toggles, per-tweak Settings openers, one-time Admin elevation
    retained for the open session, and complete shutdown on window close.
.EXAMPLE
    .\manager.ps1
    .\manager.ps1 build
    .\manager.ps1 status
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('gui', 'open', 'workspace-settings', 'build', 'status', 'update', 'help', '')]
    [string]$Action = '',

    [switch]$Elevated
)

$ErrorActionPreference = 'Stop'

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$FolderName = Split-Path -Leaf $ScriptDir
if ($FolderName -ieq 'scripts') {
    $RootDir = Split-Path -Parent $ScriptDir
    $ExePath = Join-Path (Join-Path $RootDir 'apps') 'manager.exe'
    $AssetsDir = Join-Path (Join-Path $RootDir 'assets') 'anime'
} else {
    $RootDir = $ScriptDir
    $ExePath = Join-Path (Join-Path $ScriptDir 'bin') 'manager.exe'
    $RepoRoot = Split-Path -Parent (Split-Path -Parent $ScriptDir)
    $AssetsDir = Join-Path (Join-Path $RepoRoot 'assets') 'anime'
}

$SourcePath = Join-Path $ScriptDir 'manager.cs'

function Find-CscCompiler {
    $candidates = @(
        (Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'),
        (Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe')
    )
    foreach ($c in $candidates) {
        if (Test-Path -LiteralPath $c) { return $c }
    }
    throw "Could not locate .NET Framework csc.exe compiler."
}

function Invoke-Build {
    param([switch]$Force)
    $appsDir = Split-Path -Parent $ExePath
    if (-not (Test-Path -LiteralPath $appsDir)) {
        New-Item -ItemType Directory -Path $appsDir -Force | Out-Null
    }
    if (-not (Test-Path -LiteralPath $SourcePath)) {
        throw "Source file missing: $SourcePath"
    }

    $needsBuild = $Force -or (-not (Test-Path -LiteralPath $ExePath))
    if (-not $needsBuild) {
        $exeTime = (Get-Item -LiteralPath $ExePath).LastWriteTimeUtc
        if ((Get-Item -LiteralPath $SourcePath).LastWriteTimeUtc -gt $exeTime) { $needsBuild = $true }
        foreach ($assetName in @('ai-chibi.png', 'aqua.png', 'akane.png', 'memcho.png', 'ai.png', 'manager.ico')) {
            $ap = Join-Path $AssetsDir $assetName
            if ((Test-Path -LiteralPath $ap) -and ((Get-Item -LiteralPath $ap).LastWriteTimeUtc -gt $exeTime)) {
                $needsBuild = $true
            }
        }
    }
    if (-not $needsBuild) { return $false }

    $running = @(Get-Process -Name 'manager' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -eq $ExePath } catch { $true }
    })
    foreach ($rp in $running) {
        try { $rp.CloseMainWindow() | Out-Null; $rp.WaitForExit(1000) | Out-Null } catch { }
        if (-not $rp.HasExited) {
            try { Stop-Process -Id $rp.Id -Force -ErrorAction SilentlyContinue } catch { }
        }
    }

    $csc = Find-CscCompiler
    $wpfDir = Join-Path (Split-Path -Parent $csc) 'WPF'
    $platform = if ([Environment]::Is64BitOperatingSystem) { 'x64' } else { 'x86' }

    $cscArgs = New-Object System.Collections.Generic.List[string]
    $cscArgs.Add('/nologo')
    $cscArgs.Add('/target:winexe')
    $cscArgs.Add('/optimize+')
    $cscArgs.Add("/platform:$platform")
    $cscArgs.Add("/lib:$wpfDir")
    $cscArgs.Add('/r:System.Core.dll')
    $cscArgs.Add('/r:PresentationFramework.dll')
    $cscArgs.Add('/r:PresentationCore.dll')
    $cscArgs.Add('/r:WindowsBase.dll')
    $cscArgs.Add('/r:System.Xaml.dll')

    $icoPath = Join-Path $AssetsDir 'manager.ico'
    if (Test-Path -LiteralPath $icoPath) {
        $cscArgs.Add("/win32icon:$icoPath")
    }
    foreach ($resName in @('ai-chibi.png', 'aqua.png', 'akane.png', 'memcho.png', 'ai.png')) {
        $rp = Join-Path $AssetsDir $resName
        if (Test-Path -LiteralPath $rp) {
            $cscArgs.Add("/resource:$rp,OshiNoKo.$resName")
        }
    }

    $cscArgs.Add("/out:$ExePath")
    $cscArgs.Add($SourcePath)

    $output = & $csc @cscArgs 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "Compilation failed:`n$($output -join "`n")"
    }
    Write-Host "Built $ExePath" -ForegroundColor Green
    return $true
}

switch ($Action.ToLowerInvariant()) {
    'build' {
        $built = Invoke-Build -Force
        if (-not $built) { Write-Host "Already up to date." }
    }
    'status' {
        $null = Invoke-Build
        & $ExePath --status
    }
    'workspace-settings' {
        $null = Invoke-Build
        Start-Process -FilePath $ExePath -ArgumentList '--workspace-settings'
    }
    'update' {
        $upd = Join-Path $ScriptDir 'update.ps1'
        if (Test-Path -LiteralPath $upd) { & $upd -Tweak manager -Dir $RootDir -Elevated:$Elevated }
        else {
            try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }
            $uCode = (Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1' -UseBasicParsing -TimeoutSec 30).Content
            & ([scriptblock]::Create($uCode)) -Tweak manager -Dir $RootDir -Elevated:$Elevated
        }
    }
    'help' {
        Write-Host @"
manager - Windows Tweaks Manager GUI

Usage:
  manager                     Open Windows Tweaks Manager GUI
  manager workspace-settings  Open Workspace settings directly
  manager status              Print tweak summary
  manager build               Compile manager.exe
"@
    }
    default {
        $null = Invoke-Build
        if ($Elevated) {
            Start-Process -FilePath $ExePath -Verb RunAs
        } else {
            Start-Process -FilePath $ExePath
        }
    }
}
