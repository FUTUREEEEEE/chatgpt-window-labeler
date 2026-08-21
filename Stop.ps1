$process = Get-Process -Name 'ChatGPTWindowLabeler' -ErrorAction SilentlyContinue
if ($process) {
    $process | Stop-Process
    Write-Output 'ChatGPT Window Labeler stopped.'
}
else {
    Write-Output 'ChatGPT Window Labeler is not running.'
}
