$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
$mechNpc = Join-Path $root 'Content\NPCs\CosmicMechs'
$mechItems = Join-Path $root 'Content\Items\CosmicMechs'
$lab = Join-Path $root 'TerrariaGods\Content\Tiles'
$accessories = Join-Path $root 'TerrariaGods\Content\Items\Accessories'
foreach ($path in @($mechNpc, $mechItems, $lab, $accessories)) {
	New-Item -ItemType Directory -Force $path | Out-Null
}

$outline = [System.Drawing.Color]::FromArgb(255, 12, 8, 22)
$crevice = [System.Drawing.Color]::FromArgb(255, 36, 20, 48)
$steel = [System.Drawing.Color]::FromArgb(255, 74, 73, 112)
$lightSteel = [System.Drawing.Color]::FromArgb(255, 155, 169, 210)
$white = [System.Drawing.Color]::FromArgb(255, 236, 244, 255)
$ramps = @(
	@{ Base = [System.Drawing.Color]::FromArgb(255, 178, 42, 64); Shadow = [System.Drawing.Color]::FromArgb(255, 86, 27, 47); Glow = [System.Drawing.Color]::FromArgb(255, 255, 74, 92) },
	@{ Base = [System.Drawing.Color]::FromArgb(255, 50, 133, 77); Shadow = [System.Drawing.Color]::FromArgb(255, 27, 72, 55); Glow = [System.Drawing.Color]::FromArgb(255, 117, 255, 143) },
	@{ Base = [System.Drawing.Color]::FromArgb(255, 65, 103, 172); Shadow = [System.Drawing.Color]::FromArgb(255, 29, 49, 96); Glow = [System.Drawing.Color]::FromArgb(255, 105, 212, 255) },
	@{ Base = [System.Drawing.Color]::FromArgb(255, 151, 129, 90); Shadow = [System.Drawing.Color]::FromArgb(255, 72, 61, 58); Glow = [System.Drawing.Color]::FromArgb(255, 255, 202, 92) }
)
$names = @('Fr2Tumiriz', 'Ds6Tomiris', 'Zx8Thumatoz', 'Va7Thariz')
$hover = @(0, -1, -2, -1, 1, 0)

function New-Pen($color, [single]$width = 1) {
	return [System.Drawing.Pen]::new($color, $width)
}

function Draw-Ring($g, $x, $y, $width, $height, $color, [single]$stroke = 1) {
	$pen = New-Pen $color $stroke
	$g.DrawEllipse($pen, $x, $y, $width, $height)
	$pen.Dispose()
}

function Draw-Panel($g, $points, $fill, $edge) {
	$brush = [System.Drawing.SolidBrush]::new($fill)
	$pen = New-Pen $edge 1
	$g.FillPolygon($brush, [System.Drawing.Point[]]$points)
	$g.DrawPolygon($pen, [System.Drawing.Point[]]$points)
	$brush.Dispose()
	$pen.Dispose()
}

function Draw-MechFrame($g, [int]$kind, [int]$offset, $ramp) {
	$g.Clear([System.Drawing.Color]::Transparent)
	$y = 46 + $offset
	$auraPen = New-Pen ([System.Drawing.Color]::FromArgb(105, $ramp.Glow)) 1
	$g.DrawEllipse($auraPen, 20, $y - 28, 70, 57)
	$g.DrawArc($auraPen, 14, $y - 35, 82, 72, 202, 74)
	$auraPen.Dispose()
	$baseBrush = [System.Drawing.SolidBrush]::new($ramp.Base)
	$shadowBrush = [System.Drawing.SolidBrush]::new($ramp.Shadow)
	$outlineBrush = [System.Drawing.SolidBrush]::new($outline)
	$glowBrush = [System.Drawing.SolidBrush]::new($ramp.Glow)
	$steelBrush = [System.Drawing.SolidBrush]::new($steel)
	$highlightBrush = [System.Drawing.SolidBrush]::new($lightSteel)
	$whiteBrush = [System.Drawing.SolidBrush]::new($white)
	$innerPen = New-Pen $crevice 2
	$edgePen = New-Pen $lightSteel 1
	$glowPen = New-Pen $ramp.Glow 2

	if ($kind -eq 1) {
		Draw-Panel $g @([System.Drawing.Point]::new(33, $y - 13), [System.Drawing.Point]::new(22, $y - 26), [System.Drawing.Point]::new(39, $y - 21), [System.Drawing.Point]::new(45, $y - 15)) $ramp.Shadow $outline
		Draw-Panel $g @([System.Drawing.Point]::new(77, $y - 13), [System.Drawing.Point]::new(88, $y - 26), [System.Drawing.Point]::new(71, $y - 21), [System.Drawing.Point]::new(65, $y - 15)) $ramp.Shadow $outline
		Draw-Panel $g @([System.Drawing.Point]::new(32, $y + 11), [System.Drawing.Point]::new(20, $y + 24), [System.Drawing.Point]::new(41, $y + 19), [System.Drawing.Point]::new(45, $y + 14)) $steel $outline
		Draw-Panel $g @([System.Drawing.Point]::new(78, $y + 11), [System.Drawing.Point]::new(90, $y + 24), [System.Drawing.Point]::new(69, $y + 19), [System.Drawing.Point]::new(65, $y + 14)) $steel $outline
		$g.FillEllipse($outlineBrush, 28, $y - 25, 54, 51)
		$g.FillEllipse($baseBrush, 32, $y - 21, 46, 43)
		$g.FillEllipse($shadowBrush, 37, $y - 16, 36, 34)
		$g.FillEllipse($steelBrush, 42, $y - 12, 27, 25)
		Draw-Ring $g 39 ($y - 17) 34 32 $lightSteel 1
		$g.FillEllipse($glowBrush, 47, $y - 7, 18, 14)
		$g.FillRectangle($whiteBrush, 52, $y - 2, 9, 3)
		$g.DrawLine($innerPen, 42, $y + 16, 39, $y + 31)
		$g.DrawLine($innerPen, 68, $y + 16, 71, $y + 31)
		$g.DrawLine($edgePen, 37, $y - 19, 47, $y - 24)
	} elseif ($kind -eq 2) {
		Draw-Panel $g @([System.Drawing.Point]::new(37, $y - 15), [System.Drawing.Point]::new(29, $y - 31), [System.Drawing.Point]::new(46, $y - 23), [System.Drawing.Point]::new(49, $y - 17)) $steel $outline
		Draw-Panel $g @([System.Drawing.Point]::new(73, $y - 15), [System.Drawing.Point]::new(81, $y - 31), [System.Drawing.Point]::new(64, $y - 23), [System.Drawing.Point]::new(61, $y - 17)) $steel $outline
		Draw-Panel $g @([System.Drawing.Point]::new(35, $y + 12), [System.Drawing.Point]::new(20, $y + 21), [System.Drawing.Point]::new(42, $y + 19), [System.Drawing.Point]::new(46, $y + 14)) $ramp.Shadow $outline
		Draw-Panel $g @([System.Drawing.Point]::new(75, $y + 12), [System.Drawing.Point]::new(90, $y + 21), [System.Drawing.Point]::new(68, $y + 19), [System.Drawing.Point]::new(64, $y + 14)) $ramp.Shadow $outline
		$g.FillEllipse($outlineBrush, 29, $y - 25, 52, 48)
		$g.FillEllipse($baseBrush, 33, $y - 21, 44, 40)
		$g.FillEllipse($shadowBrush, 38, $y - 16, 34, 30)
		$g.FillEllipse($steelBrush, 43, $y - 12, 24, 23)
		Draw-Ring $g 39 ($y - 17) 33 31 $lightSteel 1
		$g.FillEllipse($glowBrush, 47, $y - 7, 18, 13)
		$g.FillRectangle($whiteBrush, 51, $y - 2, 10, 3)
		$g.DrawLine($innerPen, 42, $y + 15, 36, $y + 31)
		$g.DrawLine($innerPen, 68, $y + 15, 74, $y + 31)
	} elseif ($kind -eq 3) {
		for ($i = 0; $i -lt 12; $i++) {
			$x = 13 + $i * 6
			$segmentY = 54 + [int]([Math]::Sin(($i + $offset) * 0.42) * 15)
			$size = [Math]::Max(7, 18 - [int]($i / 2))
			$segOutline = [System.Drawing.SolidBrush]::new($outline)
			$segBase = [System.Drawing.SolidBrush]::new($(if ($i % 2 -eq 0) { $ramp.Base } else { $steel }))
			$segGlow = [System.Drawing.SolidBrush]::new($ramp.Glow)
			$g.FillEllipse($segOutline, $x - 4, $segmentY - 5, $size + 8, $size + 9)
			$g.FillEllipse($segBase, $x - 2, $segmentY - 3, $size + 4, $size + 5)
			if ($i % 3 -eq 0) { $g.FillEllipse($segGlow, $x + 2, $segmentY + 1, 4, 4) }
			$segOutline.Dispose(); $segBase.Dispose(); $segGlow.Dispose()
		}
		$g.FillEllipse($outlineBrush, 75, $y - 12, 29, 23)
		$g.FillEllipse($baseBrush, 78, $y - 9, 24, 17)
		Draw-Panel $g @([System.Drawing.Point]::new(84, $y - 8), [System.Drawing.Point]::new(101, $y - 17), [System.Drawing.Point]::new(96, $y - 6)) $steel $outline
		$g.FillEllipse($glowBrush, 88, $y - 5, 9, 7)
		$g.FillRectangle($whiteBrush, 91, $y - 3, 5, 2)
		$g.DrawLine($edgePen, 18, 58, 83, $y + 1)
	} else {
		$g.FillRectangle($outlineBrush, 34, $y - 14, 43, 52)
		$g.FillRectangle($baseBrush, 38, $y - 10, 35, 44)
		$g.FillRectangle($shadowBrush, 42, $y - 6, 27, 35)
		$g.FillRectangle($outlineBrush, 42, $y - 34, 28, 23)
		$g.FillRectangle($steelBrush, 45, $y - 31, 22, 17)
		$g.FillRectangle($glowBrush, 49, $y - 27, 14, 7)
		$g.FillRectangle($whiteBrush, 53, $y - 25, 7, 3)
		Draw-Panel $g @([System.Drawing.Point]::new(35, $y - 9), [System.Drawing.Point]::new(22, $y - 3), [System.Drawing.Point]::new(22, $y + 7), [System.Drawing.Point]::new(37, $y + 4)) $steel $outline
		Draw-Panel $g @([System.Drawing.Point]::new(76, $y - 9), [System.Drawing.Point]::new(89, $y - 3), [System.Drawing.Point]::new(89, $y + 7), [System.Drawing.Point]::new(74, $y + 4)) $steel $outline
		for ($gun = 0; $gun -lt 3; $gun++) {
			$gy = $y - 11 + $gun * 12
			$g.FillRectangle($outlineBrush, 9, $gy, 20, 5)
			$g.FillRectangle($steelBrush, 12, $gy + 1, 16, 2)
			$g.FillRectangle($glowBrush, 8, $gy + 1, 3, 2)
			$g.FillRectangle($outlineBrush, 82, $gy, 20, 5)
			$g.FillRectangle($steelBrush, 83, $gy + 1, 16, 2)
			$g.FillRectangle($glowBrush, 99, $gy + 1, 3, 2)
		}
		$g.DrawLine($glowPen, 39, $y + 25, 25, $y + 37)
		$g.DrawLine($glowPen, 71, $y + 25, 85, $y + 37)
		$g.DrawLine($edgePen, 39, $y + 29, 30, $y + 41)
		$g.DrawLine($edgePen, 71, $y + 29, 80, $y + 41)
		$g.DrawLine($innerPen, 44, $y + 10, 56, $y + 15)
		$g.DrawLine($innerPen, 68, $y + 10, 56, $y + 15)
	}

	foreach ($resource in @($baseBrush, $shadowBrush, $outlineBrush, $glowBrush, $steelBrush, $highlightBrush, $whiteBrush, $innerPen, $edgePen, $glowPen)) { $resource.Dispose() }
}

function Save-MechSheet([string]$name, [int]$kind) {
	$sheet = [System.Drawing.Bitmap]::new(220, 1440, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$sheetGraphics = [System.Drawing.Graphics]::FromImage($sheet)
	$sheetGraphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
	$sheetGraphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
	for ($frame = 0; $frame -lt 6; $frame++) {
		$small = [System.Drawing.Bitmap]::new(110, 120, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
		$g = [System.Drawing.Graphics]::FromImage($small)
		$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
		$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
		Draw-MechFrame $g $kind $hover[$frame] $ramps[$kind - 1]
		$sheetGraphics.DrawImage($small, [System.Drawing.Rectangle]::new(0, $frame * 240, 220, 240), [System.Drawing.Rectangle]::new(0, 0, 110, 120), [System.Drawing.GraphicsUnit]::Pixel)
		$g.Dispose(); $small.Dispose()
	}
	$sheetGraphics.Dispose()
	$sheet.Save((Join-Path $mechNpc ($name + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)
	$sheet.Dispose()
}

function Save-HeadIcon([string]$name, [int]$kind) {
	$image = [System.Drawing.Bitmap]::new(40, 40, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$g = [System.Drawing.Graphics]::FromImage($image)
	$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
	$g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
	$ramp = $ramps[$kind - 1]
	$outlineBrush = [System.Drawing.SolidBrush]::new($outline)
	$baseBrush = [System.Drawing.SolidBrush]::new($ramp.Base)
	$glowBrush = [System.Drawing.SolidBrush]::new($ramp.Glow)
	$whiteBrush = [System.Drawing.SolidBrush]::new($white)
	$g.FillEllipse($outlineBrush, 3, 4, 34, 33)
	$g.FillEllipse($baseBrush, 6, 7, 28, 27)
	if ($kind -eq 1 -or $kind -eq 2) {
		$g.FillEllipse($glowBrush, 11, 13, 18, 13)
		$g.FillRectangle($whiteBrush, 16, 18, 9, 3)
	} elseif ($kind -eq 3) {
		$g.FillEllipse($glowBrush, 21, 13, 12, 10)
		$g.FillRectangle($whiteBrush, 24, 16, 5, 3)
	} else {
		$g.FillRectangle($glowBrush, 12, 12, 16, 8)
		$g.FillRectangle($whiteBrush, 17, 14, 7, 3)
	}
	$g.Dispose(); $outlineBrush.Dispose(); $baseBrush.Dispose(); $glowBrush.Dispose(); $whiteBrush.Dispose()
	$image.Save((Join-Path $mechNpc ($name + '_Head.png')), [System.Drawing.Imaging.ImageFormat]::Png)
	$image.Dispose()
}

function Save-Sigil([string]$name, [int]$kind) {
	$image = [System.Drawing.Bitmap]::new(32, 32, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$g = [System.Drawing.Graphics]::FromImage($image)
	$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
	$ramp = $ramps[$kind - 1]
	$outer = New-Pen $outline 4
	$inner = New-Pen $ramp.Base 2
	$glowPen = New-Pen $ramp.Glow 2
	$g.DrawEllipse($outer, 3, 3, 26, 26)
	$g.DrawEllipse($inner, 6, 6, 20, 20)
	$g.DrawLine($glowPen, 10, 16, 22, 16)
	$g.DrawLine($glowPen, 16, 10, 16, 22)
	$g.FillEllipse([System.Drawing.SolidBrush]::new($white), 14, 14, 4, 4)
	$g.Dispose(); $outer.Dispose(); $inner.Dispose(); $glowPen.Dispose(); $image.Save((Join-Path $mechItems ($name + '.png')), [System.Drawing.Imaging.ImageFormat]::Png); $image.Dispose()
}

function Save-WormSegment([string]$name, [bool]$tail) {
	$image = [System.Drawing.Bitmap]::new(64, 64, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$g = [System.Drawing.Graphics]::FromImage($image)
	$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
	$outlineBrush = [System.Drawing.SolidBrush]::new($outline)
	$baseBrush = [System.Drawing.SolidBrush]::new($ramps[2].Base)
	$shadowBrush = [System.Drawing.SolidBrush]::new($ramps[2].Shadow)
	$glowBrush = [System.Drawing.SolidBrush]::new($ramps[2].Glow)
	if ($tail) {
		Draw-Panel $g @([System.Drawing.Point]::new(4, 11), [System.Drawing.Point]::new(59, 23), [System.Drawing.Point]::new(34, 34), [System.Drawing.Point]::new(59, 43), [System.Drawing.Point]::new(4, 54)) $ramps[2].Base $outline
		$g.FillEllipse($glowBrush, 19, 27, 10, 10)
	} else {
		$g.FillEllipse($outlineBrush, 2, 10, 60, 44)
		$g.FillEllipse($baseBrush, 5, 13, 54, 38)
		$g.FillEllipse($shadowBrush, 13, 18, 39, 28)
		$g.FillRectangle($glowBrush, 27, 23, 8, 18)
		$g.FillRectangle([System.Drawing.SolidBrush]::new($lightSteel), 29, 27, 4, 10)
	}
	$g.Dispose(); $outlineBrush.Dispose(); $baseBrush.Dispose(); $shadowBrush.Dispose(); $glowBrush.Dispose()
	$image.Save((Join-Path $mechNpc ($name + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)
	$image.Dispose()
}

function Save-LabTile([string]$name, [int]$size, [bool]$wall) {
	$image = [System.Drawing.Bitmap]::new($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$g = [System.Drawing.Graphics]::FromImage($image)
	$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
	$darkBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(255, 20, 29, 42))
	$steelBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(255, 57, 78, 94))
	$linePen = New-Pen ([System.Drawing.Color]::FromArgb(255, 85, 141, 164)) 1
	$glowBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(255, 52, 202, 218))
	$g.Clear([System.Drawing.Color]::FromArgb(255, 27, 39, 52))
	if ($wall) {
		for ($y = 2; $y -lt $size; $y += 8) {
			$g.DrawLine($linePen, 0, $y, $size, $y)
			$g.DrawLine($linePen, 8, $y, 8, [Math]::Min($size, $y + 8))
			$g.DrawLine($linePen, 24, $y + 1, 24, [Math]::Min($size, $y + 8))
		}
		$g.FillRectangle($glowBrush, 13, 13, 4, 4)
		$g.FillRectangle($glowBrush, 28, 27, 3, 3)
	} else {
		$g.FillRectangle($darkBrush, 1, 1, $size - 2, $size - 2)
		$g.DrawRectangle($linePen, 1, 1, $size - 3, $size - 3)
		$g.FillRectangle($steelBrush, 4, 4, $size - 8, $size - 8)
		$g.FillRectangle($glowBrush, 5, 5, 3, 3)
		$g.DrawLine($linePen, 4, $size - 5, $size - 5, 4)
	}
	$g.Dispose(); $darkBrush.Dispose(); $steelBrush.Dispose(); $linePen.Dispose(); $glowBrush.Dispose()
	$image.Save((Join-Path $lab ($name + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)
	$image.Dispose()
}

function Save-AbyssalWings {
	$small = [System.Drawing.Bitmap]::new(40, 20, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$g = [System.Drawing.Graphics]::FromImage($small)
	$g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
	$edge = [System.Drawing.Color]::FromArgb(255, 37, 13, 39)
	$wing = [System.Drawing.Color]::FromArgb(255, 125, 35, 99)
	$bright = [System.Drawing.Color]::FromArgb(255, 232, 91, 177)
	$cyan = [System.Drawing.Color]::FromArgb(255, 105, 225, 238)
	Draw-Panel $g @([System.Drawing.Point]::new(19, 11), [System.Drawing.Point]::new(4, 1), [System.Drawing.Point]::new(8, 8), [System.Drawing.Point]::new(2, 14), [System.Drawing.Point]::new(13, 11), [System.Drawing.Point]::new(8, 19), [System.Drawing.Point]::new(19, 15)) $wing $edge
	Draw-Panel $g @([System.Drawing.Point]::new(21, 11), [System.Drawing.Point]::new(36, 1), [System.Drawing.Point]::new(32, 8), [System.Drawing.Point]::new(38, 14), [System.Drawing.Point]::new(27, 11), [System.Drawing.Point]::new(32, 19), [System.Drawing.Point]::new(21, 15)) $wing $edge
	$pen = New-Pen $bright 1
	$g.DrawLine($pen, 18, 11, 6, 4); $g.DrawLine($pen, 17, 13, 5, 13); $g.DrawLine($pen, 18, 14, 11, 18)
	$g.DrawLine($pen, 22, 11, 34, 4); $g.DrawLine($pen, 23, 13, 35, 13); $g.DrawLine($pen, 22, 14, 29, 18)
	$pen.Dispose()
	$g.FillRectangle([System.Drawing.SolidBrush]::new($cyan), 19, 8, 2, 7)
	$g.Dispose()
	$final = [System.Drawing.Bitmap]::new(80, 40, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
	$fg = [System.Drawing.Graphics]::FromImage($final)
	$fg.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
	$fg.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
	$fg.DrawImage($small, [System.Drawing.Rectangle]::new(0, 0, 80, 40), [System.Drawing.Rectangle]::new(0, 0, 40, 20), [System.Drawing.GraphicsUnit]::Pixel)
	$fg.Dispose(); $small.Dispose()
	$final.Save((Join-Path $accessories 'AbyssalSeraphWings_Wings.png'), [System.Drawing.Imaging.ImageFormat]::Png)
	$final.Dispose()
}

for ($i = 0; $i -lt $names.Length; $i++) {
	$kind = $i + 1
	Save-MechSheet $names[$i] $kind
	Save-HeadIcon $names[$i] $kind
}
Save-WormSegment 'Zx8Thumatoz_Body' $false
Save-WormSegment 'Zx8Thumatoz_Tail' $true
Save-Sigil 'TumirizSigil' 1
Save-Sigil 'TomirisSigil' 2
Save-Sigil 'ThumatozSigil' 3
Save-Sigil 'TharizSigil' 4
Save-LabTile 'DreadnoughtLabBlock' 16 $false
Save-LabTile 'DreadnoughtLabWall' 32 $true
Save-AbyssalWings
Write-Output 'Generated six-frame Cosmic Mech sheets, boss heads, summons, worm segments, lab tiles, and wings.'
