<#
.SYNOPSIS
    Animeta - Linux-style animated window open, minimize, taskbar close & unique destroy effects.
.DESCRIPTION
    Manages the lightweight Animeta animation daemon (0% idle CPU, GPU-friendly layered overlay)
    and opens the Windows 11 Settings-themed GUI for configuring Genie & Shred/Destroy animations.
.EXAMPLE
    .\animeta.ps1              # Build if needed, start engine if stopped, and open GUI
    .\animeta.ps1 gui          # Open the Animeta Settings GUI
    .\animeta.ps1 start        # Start background animation daemon
    .\animeta.ps1 stop         # Stop background daemon
    .\animeta.ps1 status       # Show status, CPU, RAM, and active presets
    .\animeta.ps1 install      # Auto-start at Windows login
    .\animeta.ps1 uninstall    # Remove auto-start and stop daemon
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('gui', 'settings', 'start', 'stop', 'restart', 'status', 'build', 'reload', 'install', 'uninstall', 'preview', 'speed', 'duration', 'update', 'config', 'help', '')]
    [string]$Action = '',

    [Parameter(Position = 1)]
    [string]$Arg = 'open',

    [Parameter(Position = 2)]
    [string]$Arg2 = '',

    [switch]$Elevated
)

$ErrorActionPreference = 'Stop'
$HasArg = $PSBoundParameters.ContainsKey('Arg')

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$FolderName = Split-Path -Leaf $ScriptDir
if ($FolderName -ieq 'scripts') {
    $RootDir = Split-Path -Parent $ScriptDir
    $AppsDir = Join-Path $RootDir 'apps'
    $ConfigDir = Join-Path $RootDir 'config'
} else {
    $RootDir = $ScriptDir
    $AppsDir = Join-Path $ScriptDir 'bin'
    $ConfigDir = Join-Path $ScriptDir 'config'
}

$CommonSource = Join-Path $ScriptDir 'animeta-common.cs'
$EngineSource = Join-Path $ScriptDir 'animeta-engine.cs'
$GuiSource    = Join-Path $ScriptDir 'animeta-gui.cs'
$ExePath      = Join-Path $AppsDir 'animeta.exe'
$ConfigPath   = Join-Path $ConfigDir 'animeta.json'
$TaskName     = 'WindowsTweaksAnimeta'
$RunKeyPath   = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

function Resolve-AnimeAsset {
    param([string]$FileName)
    $candidates = @(
        (Join-Path (Join-Path (Join-Path $RootDir 'assets') 'anime') $FileName),
        (Join-Path (Join-Path (Join-Path (Split-Path -Parent (Split-Path -Parent $ScriptDir)) 'assets') 'anime') $FileName),
        (Join-Path (Join-Path (Join-Path $ScriptDir 'assets') 'anime') $FileName)
    )
    foreach ($c in $candidates) {
        if (Test-Path -LiteralPath $c) { return $c }
    }
    return $null
}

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

function Get-AnimetaProcesses {
    Get-Process -Name 'animeta' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -eq $ExePath } catch { $true }
    }
}

function Test-NeedsCompile {
    param([string]$OutExe, [string[]]$Sources)
    if (-not (Test-Path -LiteralPath $OutExe)) { return $true }
    $exeTime = (Get-Item -LiteralPath $OutExe).LastWriteTimeUtc
    foreach ($s in $Sources) {
        if ((Get-Item -LiteralPath $s).LastWriteTimeUtc -gt $exeTime) { return $true }
    }
    return $false
}

function Stop-ElevatedPids {
    param([int[]]$Pids)
    if (-not $Pids -or $Pids.Count -eq 0) { return }
    $killArgs = ($Pids | ForEach-Object { "/PID $_" }) -join ' '
    try {
        $p = Start-Process -FilePath 'taskkill.exe' -ArgumentList "/F $killArgs" -Verb RunAs -Wait -PassThru -WindowStyle Hidden
        $null = $p
    } catch { }
}

function Invoke-Build {
    param([switch]$Force)
    if (-not (Test-Path -LiteralPath $AppsDir)) {
        New-Item -ItemType Directory -Path $AppsDir -Force | Out-Null
    }
    if (-not (Test-Path -LiteralPath $ConfigDir)) {
        New-Item -ItemType Directory -Path $ConfigDir -Force | Out-Null
    }

    $icoPath = Resolve-AnimeAsset -FileName 'animeta.ico'
    $pngPath = Resolve-AnimeAsset -FileName 'ai.png'
    $sources = @($CommonSource, $EngineSource, $GuiSource)
    foreach ($s in $sources) {
        if (-not (Test-Path -LiteralPath $s)) {
            throw "Source file missing: $s"
        }
    }
    $stampSources = @($sources)
    if ($icoPath) { $stampSources += $icoPath }
    if ($pngPath) { $stampSources += $pngPath }

    if (-not ($Force -or (Test-NeedsCompile -OutExe $ExePath -Sources $stampSources))) {
        return $false
    }

    if (@(Get-AnimetaProcesses).Count -gt 0) {
        throw "animeta is currently running. Run 'animeta restart' (or 'animeta stop') before rebuilding."
    }

    $csc = Find-CscCompiler
    $wpfDir = Join-Path (Split-Path -Parent $csc) 'WPF'
    $platform = if ([Environment]::Is64BitOperatingSystem) { 'x64' } else { 'x86' }
    $cscArgs = @(
        '/nologo', '/target:winexe', '/optimize+', '/unsafe', "/platform:$platform", "/lib:$wpfDir",
        '/r:PresentationFramework.dll', '/r:PresentationCore.dll', '/r:WindowsBase.dll',
        '/r:System.Xaml.dll', '/r:System.Drawing.dll', '/r:UIAutomationClient.dll', '/r:UIAutomationTypes.dll'
    )
    if ($icoPath) { $cscArgs += "/win32icon:$icoPath" }
    if ($pngPath) { $cscArgs += "/resource:$pngPath,OshiNoKo.ai.png" }
    $cscArgs += @("/out:$ExePath", $CommonSource, $EngineSource, $GuiSource)
    $output = & $csc @cscArgs 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "Compilation failed:`n$($output -join "`n")"
    }
    Write-Host "Built $ExePath" -ForegroundColor Green
    return $true
}

function Invoke-ExeSync {
    param([string[]]$Arguments)
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $ExePath
    $psi.Arguments = ($Arguments | ForEach-Object {
        if ($_ -match '\s') { '"' + $_ + '"' } else { $_ }
    }) -join ' '
    $psi.UseShellExecute = $false
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $psi.CreateNoWindow = $true
    $proc = [System.Diagnostics.Process]::Start($psi)
    $stdout = $proc.StandardOutput.ReadToEnd()
    $stderr = $proc.StandardError.ReadToEnd()
    $proc.WaitForExit()
    [PSCustomObject]@{
        ExitCode = $proc.ExitCode
        Output   = ($stdout + $stderr).Trim()
    }
}

function Test-AnimetaDaemonRunning {
    if (-not (Test-Path -LiteralPath $ExePath)) { return $false }
    $res = Invoke-ExeSync -Arguments @('--status', $ConfigPath)
    return ($res.Output -match 'running=True')
}

function Start-Daemon {
    if (Test-AnimetaDaemonRunning) {
        Write-Host "animeta is already running." -ForegroundColor Yellow
        return
    }

    $null = Invoke-Build
    $startArgs = @('--daemon', "`"$ConfigPath`"")
    if ($Elevated) {
        $startedViaTask = $false
        try {
            $t = Get-ScheduledTask -TaskName $TaskName -ErrorAction SilentlyContinue
            if ($null -ne $t -and $t.Principal.RunLevel -eq 'Highest') {
                Start-ScheduledTask -TaskName $TaskName
                $startedViaTask = $true
            }
        } catch { }
        if (-not $startedViaTask) {
            Start-Process -FilePath $ExePath -ArgumentList $startArgs -Verb RunAs -WindowStyle Hidden
        }
    } else {
        Start-Process -FilePath $ExePath -ArgumentList $startArgs -WindowStyle Hidden
    }

    for ($i = 0; $i -lt 30; $i++) {
        Start-Sleep -Milliseconds 50
        if (Test-AnimetaDaemonRunning) {
            $procs = @(Get-AnimetaProcesses)
            $pidTxt = if ($procs.Count -gt 0) { " (PID $($procs[0].Id))" } else { "" }
            Write-Host "animeta started$pidTxt." -ForegroundColor Green
            return
        }
    }
    Write-Warning "animeta was launched, but its daemon was not detected immediately."
}

function Stop-Daemon {
    $procs = @(Get-AnimetaProcesses)
    if ($procs.Count -eq 0) {
        if (Test-Path -LiteralPath $ExePath) {
            try { $null = Invoke-ExeSync -Arguments @('--restore-system') } catch { }
        }
        Write-Host "animeta is not running." -ForegroundColor Yellow
        return
    }

    foreach ($p in $procs) {
        try {
            if ($p.MainWindowHandle -ne [IntPtr]::Zero) {
                $null = $p.CloseMainWindow()
            }
        } catch { }
    }

    if (Test-Path -LiteralPath $ExePath) {
        $res = Invoke-ExeSync -Arguments @('--stop')
        if ($res.ExitCode -eq 0) {
            for ($i = 0; $i -lt 30; $i++) {
                if (@(Get-AnimetaProcesses).Count -eq 0) {
                    try { $null = Invoke-ExeSync -Arguments @('--restore-system') } catch { }
                    Write-Host "animeta stopped." -ForegroundColor Green
                    return
                }
                Start-Sleep -Milliseconds 50
            }
        }
    }

    $elevatedPids = @()
    foreach ($p in @(Get-AnimetaProcesses)) {
        try {
            Stop-Process -Id $p.Id -Force -ErrorAction Stop
            $p.WaitForExit(1000) | Out-Null
        } catch {
            $elevatedPids += $p.Id
        }
    }
    if ($elevatedPids.Count -gt 0) { Stop-ElevatedPids -Pids $elevatedPids }
    if (Test-Path -LiteralPath $ExePath) {
        try { $null = Invoke-ExeSync -Arguments @('--restore-system') } catch { }
    }
    Write-Host "animeta stopped." -ForegroundColor Green
}

function Open-Gui {
    $null = Invoke-Build
    if (-not (Test-AnimetaDaemonRunning)) {
        Start-Daemon
    }
    Start-Process -FilePath $ExePath -ArgumentList @('--gui', "`"$ConfigPath`"")
}

function Show-Status {
    $procs = @(Get-AnimetaProcesses)
    if ($procs.Count -eq 0) {
        Write-Host "Status : stopped" -ForegroundColor Yellow
    } else {
        $p = $procs[0]
        $p.Refresh()
        $wsMb = [math]::Round($p.WorkingSet64 / 1MB, 2)
        $privMb = [math]::Round($p.PrivateMemorySize64 / 1MB, 2)
        $cpuSec = [math]::Round($p.TotalProcessorTime.TotalSeconds, 3)
        Write-Host "Status : running (PID $($p.Id))" -ForegroundColor Green
        Write-Host "Memory : ${wsMb} MB working set (${privMb} MB private)"
        Write-Host "CPU    : ${cpuSec}s total"
    }

    if (Test-Path -LiteralPath $ExePath) {
        $res = Invoke-ExeSync -Arguments @('--status', $ConfigPath)
        if ($res.Output) {
            Write-Host "Engine : $($res.Output)"
        }
    }
    Write-Host "Config : $ConfigPath"
}

function Install-Startup {
    $null = Invoke-Build
    if ($Elevated) {
        $actionObj = New-ScheduledTaskAction -Execute $ExePath -Argument "--daemon `"$ConfigPath`""
        $triggerObj = New-ScheduledTaskTrigger -AtLogOn -User $env:USERNAME
        $principalObj = New-ScheduledTaskPrincipal -UserId $env:USERNAME -LogonType Interactive -RunLevel Highest
        $settingsObj = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit ([TimeSpan]::Zero)
        Register-ScheduledTask -TaskName $TaskName -Action $actionObj -Trigger $triggerObj -Principal $principalObj -Settings $settingsObj -Force | Out-Null
        Remove-ItemProperty -Path $RunKeyPath -Name $TaskName -ErrorAction SilentlyContinue
        Write-Host "Installed elevated logon task '$TaskName'." -ForegroundColor Green
    } else {
        if (-not (Test-Path -LiteralPath $RunKeyPath)) {
            New-Item -Path $RunKeyPath -Force | Out-Null
        }
        Set-ItemProperty -Path $RunKeyPath -Name $TaskName -Value "`"$ExePath`" --daemon `"$ConfigPath`""
        Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue
        Write-Host "Installed startup entry at $RunKeyPath\$TaskName." -ForegroundColor Green
    }
}

function Uninstall-Startup {
    Remove-ItemProperty -Path $RunKeyPath -Name $TaskName -ErrorAction SilentlyContinue
    Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue
    Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\DirectX\UserGpuPreferences' -Name $ExePath -ErrorAction SilentlyContinue
    Stop-Daemon
    if (Test-Path -LiteralPath $ExePath) {
        try { $null = Invoke-ExeSync -Arguments @('--restore-system') } catch { }
    }
    Write-Host "Uninstalled animeta startup entries." -ForegroundColor Green
}

function Set-AnimetaSpeed {
    if (-not $HasArg -or [string]::IsNullOrWhiteSpace($Arg)) {
        Write-Host "Usage: animeta speed <ms|default> [all|open|minimize|close|destroy]" -ForegroundColor Yellow
        exit 2
    }
    $null = Invoke-Build
    $cmdArgs = @('--speed', $Arg)
    if (-not [string]::IsNullOrWhiteSpace($Arg2)) {
        $cmdArgs += $Arg2
    }
    $cmdArgs += $ConfigPath
    $res = Invoke-ExeSync -Arguments $cmdArgs
    if (-not [string]::IsNullOrWhiteSpace($res.Output)) {
        Write-Host $res.Output.TrimEnd()
    }
    if ($res.ExitCode -ne 0) {
        exit $res.ExitCode
    }
}

function Show-Help {
    Write-Host @"
animeta - Linux-style animated window open, minimize, taskbar close & unique destroy effects

Default Animations:
  Open (from Taskbar)        Genie Open (curved emergence from app's taskbar button)
  Minimize                   Genie Minimize (curved S-funnel into app's taskbar button)
  Close (stays on Taskbar)   Genie Close (sinks smoothly into its taskbar button)
  Close (leaves Taskbar)     Kinetic Shred (unique sliced ribbon destroy animation)

Commands:
  animeta                 Start daemon (if stopped) & open Settings GUI
  animeta gui             Open the Windows 11 Settings GUI with live preview
  animeta start [-Elevated]
  animeta stop
  animeta restart [-Elevated]
  animeta status
  animeta preview [open|minimize|close|destroy]
  animeta speed <ms|default> [all|open|minimize|close|destroy]  Set animation duration (UI 300-600ms; custom 20-5000ms)
  animeta reload          Reload config\animeta.json
  animeta build           Compile animeta.exe
  animeta install [-Elevated]
  animeta uninstall
  animeta config          Print animeta.json path
  animeta update          Update animeta to newest GitHub version
"@
}

if ([string]::IsNullOrEmpty($Action) -or $Action.ToLowerInvariant() -eq 'gui' -or $Action.ToLowerInvariant() -eq 'settings') {
    Open-Gui
    exit 0
}

switch ($Action.ToLowerInvariant()) {
    'start' { Start-Daemon }
    'stop' { Stop-Daemon }
    'restart' { Stop-Daemon; $null = Invoke-Build; Start-Daemon }
    'build' { $built = Invoke-Build -Force; if (-not $built) { Write-Host "Already up to date." } }
    'reload' {
        if (Test-Path -LiteralPath $ExePath) {
            $res = Invoke-ExeSync -Arguments @('--reload')
            if ($res.ExitCode -eq 0) { Write-Host "Reloaded animeta config." -ForegroundColor Green }
            else { Write-Warning "animeta daemon is not running." }
        }
    }
    'status' { Show-Status }
    'preview' {
        $null = Invoke-Build
        Start-Process -FilePath $ExePath -ArgumentList @('--preview', $Arg, "`"$ConfigPath`"")
    }
    'speed' { Set-AnimetaSpeed }
    'duration' { Set-AnimetaSpeed }
    'install' { Install-Startup; Start-Daemon }
    'uninstall' { Uninstall-Startup }
    'config' { Write-Host "Config path: $ConfigPath" -ForegroundColor Cyan }
    'update' {
        $upd = Join-Path $ScriptDir 'update.ps1'
        if (Test-Path -LiteralPath $upd) { & $upd -Tweak animeta -Dir $RootDir -Elevated:$Elevated }
        else {
            try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }
            $uCode = (Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1' -UseBasicParsing -TimeoutSec 30).Content
            & ([scriptblock]::Create($uCode)) -Tweak animeta -Dir $RootDir -Elevated:$Elevated
        }
    }
    'help' { Show-Help }
}
