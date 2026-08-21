$ErrorActionPreference = 'Stop'
$taskName = 'ChatGPT Window Labeler'
$installDirectory = Join-Path $env:LOCALAPPDATA 'ChatGPTWindowLabeler'

Stop-ScheduledTask -TaskName $taskName -ErrorAction SilentlyContinue
Unregister-ScheduledTask -TaskName $taskName -Confirm:$false -ErrorAction SilentlyContinue

$running = Get-Process -Name 'ChatGPTWindowLabeler' -ErrorAction SilentlyContinue
if ($running) {
    $running | Stop-Process
    $running | Wait-Process -Timeout 10 -ErrorAction SilentlyContinue
}

if (Test-Path -LiteralPath $installDirectory) {
    Remove-Item -LiteralPath $installDirectory -Recurse -Force
}

Write-Output "Removed: $taskName"
