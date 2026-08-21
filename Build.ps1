param([switch]$Start)

$ErrorActionPreference = 'Stop'
$outputDirectory = Join-Path $PSScriptRoot 'dist'
$output = Join-Path $outputDirectory 'ChatGPTWindowLabeler.exe'
$source = Join-Path $PSScriptRoot 'Program.cs'
$icon = Join-Path $PSScriptRoot 'assets\App.ico'

New-Item -ItemType Directory -Path $outputDirectory -Force | Out-Null
if (-not (Test-Path -LiteralPath $icon)) {
    & (Join-Path $PSScriptRoot 'tools\CreateIcon.ps1')
}
$compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}

& $compiler /nologo /target:winexe /platform:anycpu /optimize+ /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/win32icon:$icon" "/out:$output" $source
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE."
}

Write-Output "Built: $output"
if ($Start) {
    Start-Process -FilePath $output
    Write-Output 'Started. Press Ctrl+Alt+T while a ChatGPT window is active.'
}
