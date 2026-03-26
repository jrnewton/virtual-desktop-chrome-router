<#
.SYNOPSIS
    Generates app.ico for VDRouter using System.Drawing.
#>
param(
    [string]$OutputPath = (Join-Path $PSScriptRoot "..\src\VDRouter\app.ico")
)

Add-Type -AssemblyName System.Drawing

function New-VDRouterBitmap([int]$size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::Transparent)

    # Blue circle background
    $blue = [System.Drawing.Color]::FromArgb(255, 66, 133, 244)
    $brush = New-Object System.Drawing.SolidBrush($blue)
    $pad = [math]::Max(1, [int]($size * 0.06))
    $g.FillEllipse($brush, $pad, $pad, $size - 2 * $pad, $size - 2 * $pad)
    $brush.Dispose()

    # White "V" letter
    $penWidth = [math]::Max(1.5, $size * 0.09)
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, $penWidth)
    $pen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
    $pen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round

    $left   = [int]($size * 0.25)
    $right  = [int]($size * 0.75)
    $top    = [int]($size * 0.28)
    $bottom = [int]($size * 0.72)
    $midX   = [int]($size * 0.50)

    $g.DrawLine($pen, $left, $top, $midX, $bottom)
    $g.DrawLine($pen, $midX, $bottom, $right, $top)
    $pen.Dispose()

    # Small chrome-colored arc at bottom-right (router hint)
    if ($size -ge 32) {
        $arcPen = New-Object System.Drawing.Pen([System.Drawing.Color]::FromArgb(200, 255, 255, 255), [math]::Max(1, $size * 0.04))
        $arcSize = [int]($size * 0.22)
        $arcX = [int]($size * 0.62)
        $arcY = [int]($size * 0.58)
        $g.DrawArc($arcPen, $arcX, $arcY, $arcSize, $arcSize, 200, 140)
        $arcPen.Dispose()
    }

    $g.Dispose()
    return $bmp
}

# Generate bitmaps at standard icon sizes
$sizes = @(16, 24, 32, 48, 64, 128, 256)
$bitmaps = @()
foreach ($s in $sizes) {
    $bitmaps += New-VDRouterBitmap $s
}

# Build ICO file manually (ICO format spec)
$ms = New-Object System.IO.MemoryStream

# ICONDIR header: reserved(2) + type(2) + count(2)
$writer = New-Object System.IO.BinaryWriter($ms)
$writer.Write([UInt16]0)           # reserved
$writer.Write([UInt16]1)           # type = ICO
$writer.Write([UInt16]$bitmaps.Count)

# First pass: serialize each bitmap to PNG bytes
$pngDataList = @()
foreach ($bmp in $bitmaps) {
    $pngStream = New-Object System.IO.MemoryStream
    $bmp.Save($pngStream, [System.Drawing.Imaging.ImageFormat]::Png)
    $pngDataList += ,($pngStream.ToArray())
    $pngStream.Dispose()
}

# Calculate offset: header(6) + entries(16 each)
$dataOffset = 6 + ($bitmaps.Count * 16)

# ICONDIRENTRY for each image
for ($i = 0; $i -lt $bitmaps.Count; $i++) {
    $s = $sizes[$i]
    $w = if ($s -ge 256) { 0 } else { $s }
    $h = if ($s -ge 256) { 0 } else { $s }

    $writer.Write([byte]$w)        # width
    $writer.Write([byte]$h)        # height
    $writer.Write([byte]0)         # color palette
    $writer.Write([byte]0)         # reserved
    $writer.Write([UInt16]1)       # color planes
    $writer.Write([UInt16]32)      # bits per pixel
    $writer.Write([UInt32]$pngDataList[$i].Length)  # size
    $writer.Write([UInt32]$dataOffset)              # offset

    $dataOffset += $pngDataList[$i].Length
}

# Image data
foreach ($pngData in $pngDataList) {
    $writer.Write($pngData)
}

# Write to file
[System.IO.File]::WriteAllBytes($OutputPath, $ms.ToArray())

$writer.Dispose()
$ms.Dispose()
foreach ($bmp in $bitmaps) { $bmp.Dispose() }

Write-Host "Generated icon: $OutputPath ($($sizes -join ', ')px)" -ForegroundColor Green
