param([string]$Version = '1.0.0')

$ErrorActionPreference = 'Stop'
$releaseRoot = Join-Path $PSScriptRoot 'release'
$staging = Join-Path $releaseRoot "ChatGPTWindowLabeler-v$Version-win-x64"
$zip = Join-Path $releaseRoot "ChatGPTWindowLabeler-v$Version-win-x64.zip"
$checksum = "$zip.sha256"

& (Join-Path $PSScriptRoot 'Build.ps1')

if (Test-Path -LiteralPath $staging) {
    Remove-Item -LiteralPath $staging -Recurse -Force
}
New-Item -ItemType Directory -Path $staging -Force | Out-Null

Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'dist\ChatGPTWindowLabeler.exe') -Destination (Join-Path $staging 'ChatGPTWindowLabeler.exe')
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Install.ps1') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Uninstall.ps1') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Stop.ps1') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Program.cs') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Build.ps1') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'LICENSE') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'README.md') -Destination $staging
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'assets') -Destination (Join-Path $staging 'assets') -Recurse
New-Item -ItemType Directory -Path (Join-Path $staging 'tools') -Force | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'tools\CreateIcon.ps1') -Destination (Join-Path $staging 'tools\CreateIcon.ps1')

if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path (Join-Path $staging '*') -DestinationPath $zip -CompressionLevel Optimal
$hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath $checksum -Value "$hash  $(Split-Path $zip -Leaf)" -Encoding ascii

Write-Output "Release: $zip"
Write-Output "SHA256: $hash"
