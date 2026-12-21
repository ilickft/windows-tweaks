<#
.SYNOPSIS
    COSMIC-style Linux launcher & Windows Start Menu replacement manager.
.DESCRIPTION
    Manages the background COSMIC Launcher daemon (0% idle CPU, instant Win-key popup,
    Ctrl+1..9 open/minimized window switching, app search, calculator, optional left/right widgets)
    and its Windows 11 Settings-themed configuration GUI.
.EXAMPLE
    .\launcher.ps1              # Build if needed & start background launcher daemon
    .\launcher.ps1 settings     # Open COSMIC Launcher Settings GUI (configure left/right widgets, etc.)
    .\launcher.ps1 toggle       # Toggle launcher overlay via CLI
    .\launcher.ps1 status       # Show status, CPU, RAM, and widget configuration
    .\launcher.ps1 install      # Auto-start at Windows login
    .\launcher.ps1 uninstall    # Remove auto-start and stop daemon
#>
[CmdletBinding()]
param(
    [Parameter(Position = 0)]
    [ValidateSet('start', 'stop', 'restart', 'status', 'build', 'reload', 'toggle', 'settings', 'install', 'uninstall', 'disable-hosts', 'enable-hosts', 'update', 'config', 'help', '')]
    [string]$Action = '',

    [switch]$Elevated,

    [ValidateSet('ask', 'yes', 'no')]
    [string]$DisableSystemHosts = 'ask',

    [ValidateSet('ask', 'yes', 'no')]
    [string]$TaskbarStartButton = 'ask'
)

$ErrorActionPreference = 'Stop'

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$FolderName = Split-Path -Leaf $ScriptDir
if ($FolderName -ieq 'scripts') {
    $RootDir = Split-Path -Parent $ScriptDir
    $ExePath = Join-Path (Join-Path $RootDir 'apps') 'launcher.exe'
    $ConfigPath = Join-Path (Join-Path $RootDir 'config') 'launcher.json'
} else {
    $RootDir = $ScriptDir
    $ExePath = Join-Path (Join-Path $ScriptDir 'bin') 'launcher.exe'
    $ConfigPath = Join-Path $ScriptDir 'launcher.json'
}

$SourcePath = Join-Path $ScriptDir 'launcher.cs'
$TaskName   = 'WindowsTweaksLauncher'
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

function Get-DaemonProcesses {
    Get-Process -Name 'launcher' -ErrorAction SilentlyContinue | Where-Object {
        try { $_.Path -eq $ExePath } catch { $true }
    }
}

function Invoke-Build {
    param([switch]$Force)
    $appsDir = Split-Path -Parent $ExePath
    if (-not (Test-Path -LiteralPath $appsDir)) {
        New-Item -ItemType Directory -Path $appsDir -Force | Out-Null
    }
    $cfgDir = Split-Path -Parent $ConfigPath
    if (-not (Test-Path -LiteralPath $cfgDir)) {
        New-Item -ItemType Directory -Path $cfgDir -Force | Out-Null
    }
    if (-not (Test-Path -LiteralPath $SourcePath)) {
        throw "Source file missing: $SourcePath"
    }

    $icoPath = Resolve-AnimeAsset -FileName 'launcher.ico'
    $pngPath = Resolve-AnimeAsset -FileName 'memcho.png'
    $needsBuild = $Force -or (-not (Test-Path -LiteralPath $ExePath))
    if (-not $needsBuild) {
        $srcTime = (Get-Item -LiteralPath $SourcePath).LastWriteTimeUtc
        $exeTime = (Get-Item -LiteralPath $ExePath).LastWriteTimeUtc
        if ($srcTime -gt $exeTime) { $needsBuild = $true }
        if ($icoPath -and (Get-Item -LiteralPath $icoPath).LastWriteTimeUtc -gt $exeTime) { $needsBuild = $true }
        if ($pngPath -and (Get-Item -LiteralPath $pngPath).LastWriteTimeUtc -gt $exeTime) { $needsBuild = $true }
    }
    if (-not $needsBuild) { return $false }

    if (@(Get-DaemonProcesses).Count -gt 0) {
        throw "launcher is currently running. Run 'launcher restart' to stop, rebuild, and start."
    }

    $csc = Find-CscCompiler
    $wpfDir = Join-Path (Split-Path -Parent $csc) 'WPF'
    $platform = if ([Environment]::Is64BitOperatingSystem) { 'x64' } else { 'x86' }
    $cscArgs = @(
        '/nologo', '/target:winexe', '/optimize+', "/platform:$platform", "/lib:$wpfDir",
        '/r:PresentationFramework.dll', '/r:PresentationCore.dll', '/r:WindowsBase.dll',
        '/r:System.Xaml.dll', '/r:System.Drawing.dll', '/r:UIAutomationClient.dll', '/r:UIAutomationTypes.dll'
    )
    if ($icoPath) { $cscArgs += "/win32icon:$icoPath" }
    if ($pngPath) { $cscArgs += "/resource:$pngPath,OshiNoKo.memcho.png" }
    $cscArgs += @("/out:$ExePath", $SourcePath)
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

function Start-Daemon {
    $existing = @(Get-DaemonProcesses)
    if ($existing.Count -gt 0) {
        Write-Host "launcher is already running (PID $($existing[0].Id))." -ForegroundColor Yellow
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
            Write-Host "launcher started (PID $($procs[0].Id)). Tap Win key to open COSMIC Launcher." -ForegroundColor Green
            return
        }
    }
    Write-Warning "launcher was launched, but its process was not detected immediately."
}

function Stop-Daemon {
    $procs = @(Get-DaemonProcesses)
    if ($procs.Count -eq 0) {
        Write-Host "launcher is not running." -ForegroundColor Yellow
        return
    }

    if (Test-Path -LiteralPath $ExePath) {
        $res = Invoke-ExeSync -Arguments @('--stop')
        if ($res.ExitCode -eq 0) {
            for ($i = 0; $i -lt 30; $i++) {
                if (@(Get-DaemonProcesses).Count -eq 0) {
                    Write-Host "launcher stopped." -ForegroundColor Green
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
    Write-Host "launcher stopped." -ForegroundColor Green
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
        $res = Invoke-ExeSync -Arguments @('--status', $ConfigPath)
        if ($res.Output) {
            Write-Host "Shell  : $($res.Output)"
        }
    }
    Write-Host "Config : $ConfigPath"
}

function Test-IsAdmin {
    $id = [Security.Principal.WindowsIdentity]::GetCurrent()
    $p = New-Object Security.Principal.WindowsPrincipal($id)
    return $p.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

function Test-NativeHostsDisabled {
    $sysApps = Join-Path $env:WINDIR 'SystemApps'
    if (Test-Path -LiteralPath $sysApps) {
        $dirs = @($sysApps)
        $dirs += @(Get-ChildItem -LiteralPath $sysApps -Directory -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName })
        foreach ($d in $dirs) {
            foreach ($exe in @('SearchHost.exe', 'StartMenuExperienceHost.exe')) {
                $full = Join-Path $d $exe
                if ((Test-Path -LiteralPath ($full + '.bak')) -and (-not (Test-Path -LiteralPath $full))) {
                    return $true
                }
            }
        }
    }
    $base = 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options'
    foreach ($name in @('SearchHost.exe', 'StartMenuExperienceHost.exe')) {
        if (Test-Path -LiteralPath (Join-Path $base "$name\WindowsTweaksDisabled")) {
            return $true
        }
    }
    return $false
}

function Invoke-ElevatedHostToggle {
    param([Parameter(Mandatory=$true)][string[]]$ArgList)
    $null = Invoke-Build
    if (Test-IsAdmin) {
        $res = Invoke-ExeSync -Arguments $ArgList
        return ($res.ExitCode -eq 0)
    }
    try {
        $p = Start-Process -FilePath $ExePath -ArgumentList $ArgList -Verb RunAs -Wait -PassThru -WindowStyle Hidden
        return ($null -ne $p -and $p.ExitCode -eq 0)
    } catch {
        return $false
    }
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

    $wantDisable = $false
    if ($DisableSystemHosts -eq 'yes') {
        $wantDisable = $true
    } elseif ($DisableSystemHosts -eq 'ask' -and (-not (Test-NativeHostsDisabled))) {
        if ([Environment]::UserInteractive -and (-not [Console]::IsInputRedirected)) {
            Write-Host ""
            Write-Host "Optional (requires Administrator UAC prompt):" -ForegroundColor Yellow
            Write-Host "  Kill & disable native Windows SearchHost.exe and StartMenuExperienceHost.exe?"
            Write-Host "  (Backs up original permissions, kills both, and renames both .exe files to .bak so Windows stops respawning them.)"
            Write-Host "  (Restored automatically with TrustedInstaller ownership on 'launcher uninstall'.)"
            $ans = Read-Host "Disable native Windows SearchHost & StartMenuExperienceHost? [y/N]"
            if ($ans -match '^(y|yes)$') { $wantDisable = $true }
        }
    }

    if ($wantDisable) {
        if (Invoke-ElevatedHostToggle -ArgList @('--disable-native-hosts')) {
            Write-Host "Killed and disabled SearchHost.exe & StartMenuExperienceHost.exe." -ForegroundColor Green
        } else {
            Write-Warning "Administrator prompt was cancelled or failed; native Start/Search hosts remain enabled."
        }
    }

    $wantTaskbarBtn = $false
    if ($TaskbarStartButton -eq 'yes') {
        $wantTaskbarBtn = $true
    } elseif ($TaskbarStartButton -eq 'ask' -and (-not $Elevated)) {
        if ([Environment]::UserInteractive -and (-not [Console]::IsInputRedirected)) {
            Write-Host ""
            Write-Host "Optional (requires Administrator UAC prompt):" -ForegroundColor Yellow
            Write-Host "  Make clicking the Taskbar Windows Start button open COSMIC Launcher AND work even over Admin windows?"
            Write-Host "  (Right-click Win+X quick menu stays intact; runs elevated logon task with RunLevel Highest.)"
            $ansBtn = Read-Host "Enable Taskbar Windows button + Admin support? [y/N]"
            if ($ansBtn -match '^(y|yes)$') { $wantTaskbarBtn = $true }
        }
    }

    if ($wantTaskbarBtn) {
        $okBtn = Invoke-ElevatedHostToggle -ArgList @('--enable-taskbar-admin', "`"$ConfigPath`"")
        if ($okBtn) {
            $script:Elevated = $true
            Write-Host "Enabled Taskbar Windows button replacement + Admin logon task." -ForegroundColor Green
        } else {
            Write-Warning "Administrator prompt was cancelled; Taskbar Start button override was not enabled."
        }
    }
}

function Uninstall-Startup {
    Remove-ItemProperty -Path $RunKeyPath -Name $TaskName -ErrorAction SilentlyContinue
    Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue
    Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\DirectX\UserGpuPreferences' -Name $ExePath -ErrorAction SilentlyContinue
    Stop-Daemon
    if (Test-NativeHostsDisabled) {
        Write-Host "Re-enabling SearchHost.exe and StartMenuExperienceHost.exe (Administrator required)..." -ForegroundColor Yellow
        if (Invoke-ElevatedHostToggle -ArgFlag '--enable-native-hosts') {
            Write-Host "Re-enabled native SearchHost.exe & StartMenuExperienceHost.exe." -ForegroundColor Green
        } else {
            Write-Warning "Administrator prompt was cancelled; SearchHost.exe & StartMenuExperienceHost.exe are still disabled. Run 'launcher enable-hosts' as Admin to restore them."
        }
    }
    Write-Host "Uninstalled launcher startup entries." -ForegroundColor Green
}

function Show-Help {
    Write-Host @"
launcher - Linux COSMIC-style launcher & Windows Start Menu replacement

Usage while running:
  Tap Win key         Open / close COSMIC Launcher (preserves Win+E, Win+1..9, etc.)
  Type to search      Search open windows, installed apps, =math, >cmd, ?web
  Ctrl + 1..9         Instantly switch to open window or launch result #1..#9
  Up / Down / Enter   Navigate and launch or focus selected item
  Gear icon           Open Launcher Settings (configure Left/Right widgets, etc.)

Commands:
  launcher                    Build if needed & start background daemon
  launcher settings           Open Launcher Settings GUI
  launcher toggle             Toggle launcher overlay
  launcher start [-Elevated]  Start background daemon
  launcher stop               Stop background daemon
  launcher restart [-Elevated] Rebuild if source changed & restart
  launcher status             Show PID, CPU, RAM, and widget configuration
  launcher reload             Reload launcher.json
  launcher build              Compile launcher.exe
  launcher install [-Elevated] Auto-start at Windows logon (asks whether to disable native Search/Start hosts)
  launcher uninstall          Remove auto-start, restore native Search/Start hosts (Admin if disabled), & stop
  launcher disable-hosts      Save ACLs, kill & rename SearchHost/StartMenuExperienceHost to .bak (Admin)
  launcher enable-hosts       Rename .bak back & restore original ACLs + TrustedInstaller owner (Admin)
  launcher config             Print launcher.json path
  launcher update             Update launcher to newest GitHub version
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

switch ($Action.ToLowerInvariant()) {
    'start' { Start-Daemon }
    'stop' { Stop-Daemon }
    'restart' { Stop-Daemon; $null = Invoke-Build; Start-Daemon }
    'build' { $built = Invoke-Build -Force; if (-not $built) { Write-Host "Already up to date." } }
    'reload' {
        if (Test-Path -LiteralPath $ExePath) {
            $res = Invoke-ExeSync -Arguments @('--reload')
            if ($res.ExitCode -eq 0) { Write-Host "Reloaded launcher config." -ForegroundColor Green }
            else { Write-Warning "launcher is not running." }
        }
    }
    'toggle' {
        $null = Invoke-Build
        if (@(Get-DaemonProcesses).Count -eq 0) { Start-Daemon }
        $null = Invoke-ExeSync -Arguments @('--toggle')
    }
    'settings' {
        $null = Invoke-Build
        Start-Process -FilePath $ExePath -ArgumentList @('--settings', "`"$ConfigPath`"")
    }
    'status' { Show-Status }
    'install' { Install-Startup; Start-Daemon }
    'uninstall' { Uninstall-Startup }
    'disable-hosts' {
        if (Invoke-ElevatedHostToggle -ArgList @('--disable-native-hosts')) {
            Write-Host "Killed and disabled SearchHost.exe & StartMenuExperienceHost.exe." -ForegroundColor Green
        } else {
            Write-Warning "Administrator prompt was cancelled or failed."
            exit 1
        }
    }
    'enable-hosts' {
        if (Invoke-ElevatedHostToggle -ArgList @('--enable-native-hosts')) {
            Write-Host "Re-enabled SearchHost.exe & StartMenuExperienceHost.exe." -ForegroundColor Green
        } else {
            Write-Warning "Administrator prompt was cancelled or failed."
            exit 1
        }
    }
    'config' { Write-Host "Config path: $ConfigPath" -ForegroundColor Cyan }
    'update' {
        $upd = Join-Path $ScriptDir 'update.ps1'
        if (Test-Path -LiteralPath $upd) { & $upd -Tweak launcher -Dir $RootDir -Elevated:$Elevated }
        else {
            try { [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12 } catch { }
            $uCode = (Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/ilickft/windows-tweaks/main/update.ps1' -UseBasicParsing -TimeoutSec 30).Content
            & ([scriptblock]::Create($uCode)) -Tweak launcher -Dir $RootDir -Elevated:$Elevated
        }
    }
    'help' { Show-Help }
}
