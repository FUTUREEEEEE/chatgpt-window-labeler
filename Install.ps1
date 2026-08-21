$ErrorActionPreference = 'Stop'
$taskName = 'ChatGPT Window Labeler'
$installDirectory = Join-Path $env:LOCALAPPDATA 'ChatGPTWindowLabeler'
$installedExecutable = Join-Path $installDirectory 'ChatGPTWindowLabeler.exe'
$packagedExecutable = Join-Path $PSScriptRoot 'ChatGPTWindowLabeler.exe'
$builtExecutable = Join-Path $PSScriptRoot 'dist\ChatGPTWindowLabeler.exe'

Stop-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue
$running = Get-Process -Name 'ChatGPTWindowLabeler' -ErrorAction SilentlyContinue
if ($running) {
    $running | Stop-Process
    $running | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue
}

if (Test-Path -LiteralPath $packagedExecutable) {
    $sourceExecutable = $packagedExecutable
}
else {
    & (Join-Path $PSScriptRoot 'Build.ps1')
    $sourceExecutable = $builtExecutable
}

New-Item -ItemType Directory -Path $installDirectory -Force | Out-Null
Copy-Item -LiteralPath $sourceExecutable -Destination $installedExecutable -Force

$action = New-ScheduledTaskAction -Execute $installedExecutable
$trigger = New-ScheduledTaskTrigger -AtLogOn -User $env:USERNAME
$principal = New-ScheduledTaskPrincipal -UserId ([Security.Principal.WindowsIdentity]::GetCurrent().Name) -LogonType Interactive -RunLevel Limited
$settings = New-ScheduledTaskSettingsSet -MultipleInstances IgnoreNew -RestartCount 3 -RestartInterval (New-TimeSpan -Minutes 1) -StartWhenAvailable -ExecutionTimeLimit ([TimeSpan]::Zero) -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries

Register-ScheduledTask -TaskName $taskName -Action $action -Trigger $trigger -Principal $principal -Settings $settings -Description 'Label active ChatGPT windows with Ctrl+Alt+T.' -Force | Out-Null
Start-ScheduledTask -TaskName $taskName

Write-Output "Installed and started: $taskName"
Write-Output "Executable: $installedExecutable"
