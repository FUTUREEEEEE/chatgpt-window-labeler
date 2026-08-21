$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$assetsDirectory = Join-Path (Split-Path $PSScriptRoot -Parent) 'assets'
$output = Join-Path $assetsDirectory 'App.ico'
New-Item -ItemType Directory -Path $assetsDirectory -Force | Out-Null

$bitmap = [Drawing.Bitmap]::new(64, 64)
$graphics = [Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([Drawing.Color]::Transparent)
$points = [Drawing.Point[]]@(
    [Drawing.Point]::new(6, 14),
    [Drawing.Point]::new(34, 14),
    [Drawing.Point]::new(58, 38),
    [Drawing.Point]::new(36, 60),
    [Drawing.Point]::new(6, 30)
)
$fill = [Drawing.SolidBrush]::new([Drawing.Color]::FromArgb(18, 132, 121))
$border = [Drawing.Pen]::new([Drawing.Color]::FromArgb(7, 77, 70), 4)
$hole = [Drawing.SolidBrush]::new([Drawing.Color]::White)
$graphics.FillPolygon($fill, $points)
$graphics.DrawPolygon($border, $points)
$graphics.FillEllipse($hole, 14, 20, 12, 12)

$handle = $bitmap.GetHicon()
$icon = [Drawing.Icon]::FromHandle($handle)
$stream = [IO.File]::Create($output)
try { $icon.Save($stream) }
finally {
    $stream.Dispose()
    $icon.Dispose()
    $fill.Dispose()
    $border.Dispose()
    $hole.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
}

Write-Output "Created: $output"
