<#
.SYNOPSIS
    Linux-style virtual workspace switcher for Windows (Win + 1..9).
.DESCRIPTION
    Manages the ultra-lightweight background workspace daemon (0% idle CPU, <1 MB RAM working set)
    that mirrors Linux WM/DE workspace behavior (i3 / Hyprland / GNOME).
.EXAMPLE
    .\workspace.ps1              # Build if needed & start in background (or show status if running)
    .\workspace.ps1 start        # Start background daemon
    .\workspace.ps1 stop         # Stop background daemon
    .\workspace.ps1 status       # Show status, memory/CPU footprint, and desktop info
    .\workspace.ps1 install      # Auto-start at Windows login
    .\workspace.ps1 uninstall    # Remove auto-start and stop daemon
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('gui', 'settings', 'start', 'stop', 'restart', 'status', 'build', 'reload', 'install', 'uninstall', 'switch', 'move', 'update', 'config', 'help', '')]
    [string]$Action = '',

    [Parameter(Position = 1)]
    [string]$Arg = '',

    [switch]$Elevated
)

$ErrorActionPreference = 'Stop'

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$FolderName = Split-Path -Leaf $ScriptDir
if ($FolderName -ieq 'scripts') {
    $RootDir = Split-Path -Parent $ScriptDir
    $ExePath = Join-Path (Join-Path $RootDir 'apps') 'workspace.exe'
    $ConfigPath = Join-Path (Join-Path $RootDir 'config') 'workspace.ini'
} else {
    $RootDir = $ScriptDir
    $ExePath = Join-Path (Join-Path $ScriptDir 'bin') 'workspace.exe'
    $ConfigPath = Join-Path $ScriptDir 'workspace.ini'
}
$SourcePath = Join-Path $ScriptDir 'workspace.cs'
$TaskName = 'WindowsTweaksWorkspace'
$RunKeyPath = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'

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

function Invoke-Build {
    param([switch]$Force)
    $appsDir = Split-Path -Parent $ExePath
    if (-not (Test-Path -LiteralPath $appsDir)) {
        New-Item -ItemType Directory -Path $appsDir -Force | Out-Null
    }
    if (-not (Test-Path -LiteralPath $SourcePath)) {
        throw "Source file missing: $SourcePath"
    }

    $icoPath = Resolve-AnimeAsset -FileName 'workspace.ico'
    $needsBuild = $Force -or (-not (Test-Path -LiteralPath $ExePath))
    if (-not $needsBuild) {
        $srcTime = (Get-Item -LiteralPath $SourcePath).LastWriteTimeUtc
        $exeTime = (Get-Item -LiteralPath $ExePath).LastWriteTimeUtc
        if ($srcTime -gt $exeTime) { $needsBuild = $true }
        if ($icoPath -and (Get-Item -LiteralPath $icoPath).LastWriteTimeUtc -gt $exeTime) { $needsBuild = $true }
    }

    if (-not $needsBuild) { return $false }

    if (@(Get-DaemonProcesses).Count -gt 0) {
        throw "workspace is currently running. Run 'workspace restart' to stop, rebuild, and start."
    }

    $csc = Find-CscCompiler
    $platform = if ([Environment]::Is64BitOperatingSystem) { 'x64' } else { 'x86' }
    $cscArgs = @('/nologo', '/target:winexe', '/optimize+', "/platform:$platform")
    if ($icoPath) { $cscArgs += "/win32icon:$icoPath" }
    $cscArgs += @("/out:$ExePath", $SourcePath)
    $output = & $csc @cscArgs 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "Compilation failed:`n$($output -join "`n")"
    }
    Write-Host "Built $ExePath" -ForegroundColor Green
    return $true
}

function Get-DaemonProcesses {
    Get-Process -Name 'workspace' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -eq $ExePath } catch { $true }
    }
}

function Start-Daemon {
    $existing = @(Get-DaemonProcesses)
    if ($existing.Count -gt 0) {
        Write-Host "workspace is already running (PID $($existing[0].Id))." -ForegroundColor Yellow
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
        $procs = @(Get-DaemonProcesses)
        if ($procs.Count -gt 0) {
            Write-Host "workspace started (PID $($procs[0].Id))." -ForegroundColor Green
            return
        }
    }
    Write-Warning "workspace was launched, but its process was not detected immediately."
}

function Invoke-ExeSync {
    param(
        [string[]]$Arguments
    )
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

function Stop-Daemon {
    $procs = @(Get-DaemonProcesses)
    if ($procs.Count -eq 0) {
        Write-Host "workspace is not running." -ForegroundColor Yellow
        return
    }

    if (Test-Path -LiteralPath $ExePath) {
        $res = Invoke-ExeSync -Arguments @('--stop')
        if ($res.ExitCode -eq 0) {
            for ($i = 0; $i -lt 30; $i++) {
                if (@(Get-DaemonProcesses).Count -eq 0) {
                    Write-Host "workspace stopped." -ForegroundColor Green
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
    if ($elevatedPids.Count -gt 0) {
        $killArgs = ($elevatedPids | ForEach-Object { "/PID $_" }) -join ' '
        try { $null = Start-Process -FilePath 'taskkill.exe' -ArgumentList "/F $killArgs" -Verb RunAs -Wait -PassThru -WindowStyle Hidden } catch { }
    }
    Write-Host "workspace stopped." -ForegroundColor Green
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

    if (Test-Path -LiteralPath $ExePath) {
        $res = Invoke-ExeSync -Arguments @('--status')
        if ($res.Output) {
            Write-Host "Shell  : $($res.Output)"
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
    Stop-Daemon
    Write-Host "Uninstalled startup entries." -ForegroundColor Green
}

function Show-Help {
    Write-Host @"
workspace - Linux-style virtual desktops for Windows

Shortcuts (while running in background):
  Win + 1..9         Switch to workspace 1..9 (auto-creates if missing)
  Win + Shift + 1..9 Move active window to workspace 1..9 and follow
  Win + Alt + 1..9   Move active window silently (stay on current)
  Win + PageUp/Down  Previous / Next workspace (wraps around)
  Win + MouseWheel   Scroll through workspaces
  Win + ``            Toggle between current and previous workspace

Commands:
  .\scripts\workspace.ps1 gui                   Open Workspace Settings GUI
  .\scripts\workspace.ps1 start [-Elevated]   Start background daemon
  .\scripts\workspace.ps1 stop                  Stop background daemon
  .\scripts\workspace.ps1 restart [-Elevated] Rebuild if changed & restart
  .\scripts\workspace.ps1 status                Show status, CPU, and RAM
  .\scripts\workspace.ps1 reload                Reload config\workspace.ini
  .\scripts\workspace.ps1 build                 Compile apps\workspace.exe
  .\scripts\workspace.ps1 install [-Elevated] Auto-start at Windows logon
  .\scripts\workspace.ps1 uninstall             Remove auto-start & stop
  .\scripts\workspace.ps1 switch <1-9>          Switch via CLI
  .\scripts\workspace.ps1 move <1-9>            Move active window via CLI
  .\scripts\workspace.ps1 config                Display config\workspace.ini
  .\scripts\workspace.ps1 update                Update workspace to newest GitHub version
"@
}

if ([string]::IsNullOrEmpty($Action)) {
    if (@(Get-DaemonProcesses).Count -gt 0) {
        Show-Status
    } else {
        Start-Daemon
        Show-Help
    }
    exit 0
}

function Open-WorkspaceGui {
    $mgrExeCandidates = @(
        (Join-Path (Join-Path $RootDir 'apps') 'manager.exe'),
        (Join-Path (Join-Path (Split-Path -Parent $ScriptDir) 'manager\bin') 'manager.exe')
    )
    $mgrExe = $mgrExeCandidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if ($mgrExe) {
        Start-Process -FilePath $mgrExe -ArgumentList '--workspace-settings'
        return
    }
    $mgrPs1 = @(
        (Join-Path $ScriptDir 'manager.ps1'),
        (Join-Path (Split-Path -Parent $ScriptDir) 'manager\manager.ps1')
    ) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if ($mgrPs1) {
        & $mgrPs1 workspace-settings
    } else {
        Write-Warning "Manager is not installed yet. Re-run installer with -Tweak all or -Tweak manager."
    }
}

switch ($Action.ToLowerInvariant()) {
    'gui' { Open-WorkspaceGui }
    'settings' { Open-WorkspaceGui }
    'start' { Start-Daemon }
    'stop' { Stop-Daemon }
    'restart' { Stop-Daemon; $null = Invoke-Build; Start-Daemon }
    'build' { $built = Invoke-Build -Force; if (-not $built) { Write-Host "Already up to date." } }
    'reload' {
        if (Test-Path -LiteralPath $ExePath) {
            $res = Invoke-ExeSync -Arguments @('--reload')
            if ($res.ExitCode -eq 0) { Write-Host "Reloaded configuration." -ForegroundColor Green }
            else { Write-Warning "workspace daemon is not running." }
        }
    }
    'status' { Show-Status }
    'install' { Install-Startup; Start-Daemon }
    'uninstall' { Uninstall-Startup }
    'switch' {
        if (-not $Arg) { throw "Usage: workspace switch <1-9>" }
        $null = Invoke-Build
        $res = Invoke-ExeSync -Arguments @('--switch', $Arg)
        if ($res.Output) { Write-Host $res.Output }
        if ($res.ExitCode -ne 0) { exit $res.ExitCode }
    }
    'move' {
        if (-not $Arg) { throw "Usage: workspace move <1-9>" }
        $null = Invoke-Build
        $res = Invoke-ExeSync -Arguments @('--move', $Arg)
        if ($res.Output) { Write-Host $res.Output }
        if ($res.ExitCode -ne 0) { exit $res.ExitCode }
    }
    'config' {
        Write-Host "Config path: $ConfigPath" -ForegroundColor Cyan
        if (Test-Path -LiteralPath $ConfigPath) { Get-Content -LiteralPath $ConfigPath }
    }
    'update' {
        $upd = Join-Path $ScriptDir 'update.ps1'
        if (Test-Path -LiteralPath $upd) { & $upd -Tweak workspace -Dir $RootDir -Elevated:$Elevated }
        else {
            try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }
            $uCode = (Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1' -UseBasicParsing -TimeoutSec 30).Content
            & ([scriptblock]::Create($uCode)) -Tweak workspace -Dir $RootDir -Elevated:$Elevated
        }
    }
    'help' { Show-Help }
}
