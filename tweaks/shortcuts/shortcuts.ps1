<#
.SYNOPSIS
    Windows 11 custom shortcuts manager & Settings-like GUI launcher.
.DESCRIPTION
    Manages the background keyboard shortcut daemon (0% idle CPU, ~2 MB RAM)
    and opens the Windows 11 themed Settings GUI (shortcuts-ui.exe).
.EXAMPLE
    .\shortcuts.ps1              # Build if needed, start daemon if stopped, and open GUI
    .\shortcuts.ps1 gui          # Open the Windows 11 Settings GUI
    .\shortcuts.ps1 start        # Start background daemon
    .\shortcuts.ps1 stop         # Stop background daemon
    .\shortcuts.ps1 restart      # Stop, rebuild if changed, and start daemon
    .\shortcuts.ps1 status       # Show status, CPU, RAM, and active hook count
    .\shortcuts.ps1 install      # Auto-start daemon at Windows login
    .\shortcuts.ps1 uninstall    # Remove auto-start and stop daemon
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('gui', 'start', 'stop', 'restart', 'status', 'build', 'reload', 'install', 'uninstall', 'update', 'config', 'help', '')]
    [string]$Action = '',

    [switch]$Elevated
)

$ErrorActionPreference = 'Stop'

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

$CommonSource = Join-Path $ScriptDir 'shortcuts-common.cs'
$DaemonSource = Join-Path $ScriptDir 'shortcuts-daemon.cs'
$GuiSource    = Join-Path $ScriptDir 'shortcuts-gui.cs'
$DaemonExe    = Join-Path $AppsDir 'shortcuts.exe'
$GuiExe       = Join-Path $AppsDir 'shortcuts-ui.exe'
$ConfigPath   = Join-Path $ConfigDir 'shortcuts.json'
$TaskName     = 'WindowsTweaksShortcuts'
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

function Get-DaemonProcesses {
    Get-Process -Name 'shortcuts' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -eq $DaemonExe } catch { $true }
    }
}

function Get-GuiProcesses {
    Get-Process -Name 'shortcuts-ui' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -eq $GuiExe } catch { $true }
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

function Invoke-Build {
    param([switch]$Force)
    if (-not (Test-Path -LiteralPath $AppsDir)) {
        New-Item -ItemType Directory -Path $AppsDir -Force | Out-Null
    }
    if (-not (Test-Path -LiteralPath $ConfigDir)) {
        New-Item -ItemType Directory -Path $ConfigDir -Force | Out-Null
    }

    $csc = Find-CscCompiler
    $wpfDir = Join-Path (Split-Path -Parent $csc) 'WPF'
    $platform = if ([Environment]::Is64BitOperatingSystem) { 'x64' } else { 'x86' }
    $icoPath = Resolve-AnimeAsset -FileName 'shortcuts.ico'
    $pngPath = Resolve-AnimeAsset -FileName 'akane.png'
    $daemonSources = @($CommonSource, $DaemonSource)
    if ($icoPath) { $daemonSources += $icoPath }
    $guiSources = @($CommonSource, $GuiSource)
    if ($icoPath) { $guiSources += $icoPath }
    if ($pngPath) { $guiSources += $pngPath }
    $builtAny = $false

    if ($Force -or (Test-NeedsCompile -OutExe $DaemonExe -Sources $daemonSources)) {
        if (@(Get-DaemonProcesses).Count -gt 0) {
            throw "shortcuts daemon is currently running. Run 'shortcuts restart' to stop, rebuild, and start."
        }
        $dArgs = @('/nologo', '/target:winexe', '/optimize+', "/platform:$platform")
        if ($icoPath) { $dArgs += "/win32icon:$icoPath" }
        $dArgs += @("/out:$DaemonExe", $CommonSource, $DaemonSource)
        $out1 = & $csc @dArgs 2>&1
        if ($LASTEXITCODE -ne 0) { throw "Daemon build failed:`n$($out1 -join "`n")" }
        Write-Host "Built $DaemonExe" -ForegroundColor Green
        $builtAny = $true
    }

    if ($Force -or (Test-NeedsCompile -OutExe $GuiExe -Sources $guiSources)) {
        Stop-Gui
        $gArgs = @(
            '/nologo', '/target:winexe', '/optimize+', "/platform:$platform", "/lib:$wpfDir",
            '/r:PresentationFramework.dll', '/r:PresentationCore.dll', '/r:WindowsBase.dll', '/r:System.Xaml.dll'
        )
        if ($icoPath) { $gArgs += "/win32icon:$icoPath" }
        if ($pngPath) { $gArgs += "/resource:$pngPath,OshiNoKo.akane.png" }
        $gArgs += @("/out:$GuiExe", $CommonSource, $GuiSource)
        $out2 = & $csc @gArgs 2>&1
        if ($LASTEXITCODE -ne 0) { throw "GUI build failed:`n$($out2 -join "`n")" }
        Write-Host "Built $GuiExe" -ForegroundColor Green
        $builtAny = $true
    }

    return $builtAny
}

function Invoke-DaemonSync {
    param([string[]]$Arguments)
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $DaemonExe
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

function Start-Daemon {
    $existing = @(Get-DaemonProcesses)
    if ($existing.Count -gt 0) {
        Write-Host "shortcuts daemon is already running (PID $($existing[0].Id))." -ForegroundColor Yellow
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
            Start-Process -FilePath $DaemonExe -ArgumentList $startArgs -Verb RunAs -WindowStyle Hidden
        }
    } else {
        Start-Process -FilePath $DaemonExe -ArgumentList $startArgs -WindowStyle Hidden
    }

    for ($i = 0; $i -lt 30; $i++) {
        Start-Sleep -Milliseconds 50
        $procs = @(Get-DaemonProcesses)
        if ($procs.Count -gt 0) {
            Write-Host "shortcuts daemon started (PID $($procs[0].Id))." -ForegroundColor Green
            return
        }
    }
    Write-Warning "shortcuts daemon was launched, but its process was not detected immediately."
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

function Stop-Gui {
    $guis = @(Get-GuiProcesses)
    if ($guis.Count -eq 0) { return }
    foreach ($g in $guis) {
        try { $null = $g.CloseMainWindow() } catch { }
    }
    for ($i = 0; $i -lt 12; $i++) {
        if (@(Get-GuiProcesses).Count -eq 0) { return }
        Start-Sleep -Milliseconds 50
    }
    $elevatedPids = @()
    foreach ($g in @(Get-GuiProcesses)) {
        try {
            Stop-Process -Id $g.Id -Force -ErrorAction Stop
            $g.WaitForExit(800) | Out-Null
        } catch {
            $elevatedPids += $g.Id
        }
    }
    if ($elevatedPids.Count -gt 0) { Stop-ElevatedPids -Pids $elevatedPids }
}

function Stop-Daemon {
    Stop-Gui
    $procs = @(Get-DaemonProcesses)
    if ($procs.Count -eq 0) {
        Write-Host "shortcuts daemon is not running." -ForegroundColor Yellow
        return
    }

    if (Test-Path -LiteralPath $DaemonExe) {
        $res = Invoke-DaemonSync -Arguments @('--stop')
        if ($res.ExitCode -eq 0) {
            for ($i = 0; $i -lt 30; $i++) {
                if (@(Get-DaemonProcesses).Count -eq 0) {
                    Write-Host "shortcuts daemon stopped." -ForegroundColor Green
                    return
                }
                Start-Sleep -Milliseconds 50
            }
        }
    }

    $elevatedPids = @()
    foreach ($p in @(Get-DaemonProcesses)) {
        try {
            Stop-Process -Id $p.Id -Force -ErrorAction Stop
            $p.WaitForExit(1000) | Out-Null
        } catch {
            $elevatedPids += $p.Id
        }
    }
    if ($elevatedPids.Count -gt 0) { Stop-ElevatedPids -Pids $elevatedPids }
    Write-Host "shortcuts daemon stopped." -ForegroundColor Green
}

function Open-Gui {
    $null = Invoke-Build
    if (@(Get-DaemonProcesses).Count -eq 0) {
        Start-Daemon
    }
    Start-Process -FilePath $GuiExe -ArgumentList @("`"$ConfigPath`"")
}

function Show-Status {
    $procs = @(Get-DaemonProcesses)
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

    if (Test-Path -LiteralPath $DaemonExe) {
        $res = Invoke-DaemonSync -Arguments @('--status', $ConfigPath)
        if ($res.Output) {
            Write-Host "Rules  : $($res.Output)"
        }
    }
    Write-Host "Config : $ConfigPath"
}

function Install-Startup {
    $null = Invoke-Build
    if ($Elevated) {
        $actionObj = New-ScheduledTaskAction -Execute $DaemonExe -Argument "--daemon `"$ConfigPath`""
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
        Set-ItemProperty -Path $RunKeyPath -Name $TaskName -Value "`"$DaemonExe`" --daemon `"$ConfigPath`""
        Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue
        Write-Host "Installed startup entry at $RunKeyPath\$TaskName." -ForegroundColor Green
    }
}

function Uninstall-Startup {
    Remove-ItemProperty -Path $RunKeyPath -Name $TaskName -ErrorAction SilentlyContinue
    Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue
    Stop-Daemon
    Write-Host "Uninstalled shortcuts startup entries." -ForegroundColor Green
}

function Show-Help {
    Write-Host @"
shortcuts - Windows 11 custom shortcut manager & Windows-themed Settings GUI

Commands:
  shortcuts                 Start daemon (if stopped) & open Settings GUI
  shortcuts gui             Open the Windows 11 Settings GUI
  shortcuts start [-Elevated]
  shortcuts stop
  shortcuts restart [-Elevated]
  shortcuts status
  shortcuts reload          Reload config\shortcuts.json
  shortcuts build           Compile shortcuts.exe & shortcuts-ui.exe
  shortcuts install [-Elevated]
  shortcuts uninstall
  shortcuts config          Print shortcuts.json path
  shortcuts update          Update shortcuts to newest GitHub version
"@
}

if ([string]::IsNullOrEmpty($Action) -or $Action.ToLowerInvariant() -eq 'gui') {
    Open-Gui
    exit 0
}

switch ($Action.ToLowerInvariant()) {
    'start' { Start-Daemon }
    'stop' { Stop-Daemon }
    'restart' { Stop-Daemon; $null = Invoke-Build; Start-Daemon }
    'build' { $built = Invoke-Build -Force; if (-not $built) { Write-Host "Already up to date." } }
    'reload' {
        if (Test-Path -LiteralPath $DaemonExe) {
            $res = Invoke-DaemonSync -Arguments @('--reload')
            if ($res.ExitCode -eq 0) { Write-Host "Reloaded shortcuts config." -ForegroundColor Green }
            else { Write-Warning "shortcuts daemon is not running." }
        }
    }
    'status' { Show-Status }
    'install' { Install-Startup; Start-Daemon }
    'uninstall' { Uninstall-Startup }
    'config' { Write-Host "Config path: $ConfigPath" -ForegroundColor Cyan }
    'update' {
        $upd = Join-Path $ScriptDir 'update.ps1'
        if (Test-Path -LiteralPath $upd) { & $upd -Tweak shortcuts -Dir $RootDir -Elevated:$Elevated }
        else {
            try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }
            $uCode = (Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1' -UseBasicParsing -TimeoutSec 30).Content
            & ([scriptblock]::Create($uCode)) -Tweak shortcuts -Dir $RootDir -Elevated:$Elevated
        }
    }
    'help' { Show-Help }
}
