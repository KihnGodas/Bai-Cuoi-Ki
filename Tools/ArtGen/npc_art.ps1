# Original pixel art for the Ruins NPCs / enemies, drawn as character grids.
#
#   powershell -NoProfile -File Tools/ArtGen/npc_art.ps1                 # write every PNG into Art/Sprites
#   powershell -NoProfile -File Tools/ArtGen/npc_art.ps1 -Preview <dir>  # 6x preview strips only
#
# For every character it writes:
#   Placeholder_<X>.png   overworld still (frame 0, 1x)  - referenced by the scenes, GUID must not change
#   <X>_Battle.png        battle still    (frame 0, 2x)  - EnemyData.sprite
#   Anim_<X>.png          overworld idle frames, left to right (1x)
#   Anim_<X>_Battle.png   battle idle frames (2x)
# Frames are sliced in Unity by Tools/Final Gem/26. Apply NPC Animations (Editor/NpcAnimationSetup.cs),
# which must list the same frame counts as $chars below.
param([string]$Preview)
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$SpriteDir = Join-Path $PSScriptRoot '..\..\Assets\_Project\Art\Sprites'

# ---------------------------------------------------------------- helpers

function Pal([object[]]$raw) {
  $p = New-Object System.Collections.Hashtable([System.StringComparer]::Ordinal)
  for ($j = 0; $j -lt $raw.Count; $j += 5) { $p[$raw[$j]] = @($raw[$j + 1], $raw[$j + 2], $raw[$j + 3], $raw[$j + 4]) }
  return $p
}

function Check([string]$name, [string[]]$art, [int]$w) {
  for ($i = 0; $i -lt $art.Count; $i++) {
    if ($art[$i].Length -ne $w) { throw "$name row $i has length $($art[$i].Length), expected $w : '$($art[$i])'" }
  }
}

# Character substitution, e.g. Sub $art 'y' 'K' (case-sensitive).
function Sub([string[]]$art, [string]$from, [string]$to) {
  $out = New-Object string[] $art.Count
  for ($i = 0; $i -lt $art.Count; $i++) {
    $chars = $art[$i].ToCharArray()
    for ($x = 0; $x -lt $chars.Length; $x++) {
      $k = $from.IndexOf($chars[$x]); if ($k -ge 0) { $chars[$x] = $to[$k] }
    }
    $out[$i] = -join $chars
  }
  return , $out
}

# Moves the drawing down by $n rows (the bottom rows must be empty).
function Down([string[]]$art, [int]$n) {
  $w = $art[0].Length; $out = New-Object string[] $art.Count
  for ($i = 0; $i -lt $art.Count; $i++) { $out[$i] = $(if ($i -lt $n) { '.' * $w } else { $art[$i - $n] }) }
  return , $out
}

# Replaces whole rows: Rows $art @{ 6 = '....'; 7 = '....' }
function Rows([string[]]$art, [hashtable]$rows) {
  $out = [string[]]$art.Clone()
  foreach ($k in $rows.Keys) { $out[[int]$k] = $rows[$k] }
  return , $out
}

function Render([string[]]$art, $pal, [int]$scale) {
  $w = $art[0].Length * $scale; $h = $art.Count * $scale
  $bmp = New-Object System.Drawing.Bitmap([int]$w, [int]$h, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  for ($y = 0; $y -lt $h; $y++) {
    $row = $art[[int][math]::Floor($y / $scale)]
    for ($x = 0; $x -lt $w; $x++) {
      $ch = [string]$row[[int][math]::Floor($x / $scale)]
      if ($ch -eq '.') { $c = [System.Drawing.Color]::FromArgb(0, 0, 0, 0) }
      else {
        $p = $pal[$ch]; if ($null -eq $p) { throw "No color for '$ch'" }
        $c = [System.Drawing.Color]::FromArgb($p[3], $p[0], $p[1], $p[2])
      }
      $bmp.SetPixel($x, $y, $c)
    }
  }
  return $bmp
}

# Frames side by side in one PNG.
function SaveStrip([object[]]$frames, $pal, [int]$scale, [string]$path, [int]$gap = 0) {
  $fw = $frames[0][0].Length * $scale; $fh = $frames[0].Count * $scale
  $strip = New-Object System.Drawing.Bitmap([int](($fw + $gap) * $frames.Count - $gap), [int]$fh, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g = [System.Drawing.Graphics]::FromImage($strip)
  for ($i = 0; $i -lt $frames.Count; $i++) {
    $bmp = Render $frames[$i] $pal $scale
    $g.DrawImageUnscaled($bmp, $i * ($fw + $gap), 0); $bmp.Dispose()
  }
  $g.Dispose(); $strip.Save($path, [System.Drawing.Imaging.ImageFormat]::Png); $strip.Dispose()
}

# Places layers on a $w x $h canvas; each layer = @(art, left, bottom) in pixels from the bottom-left.
function Compose([int]$w, [int]$h, [object[]]$layers) {
  $grid = @(); for ($y = 0; $y -lt $h; $y++) { $grid += , ([char[]]('.' * $w)) }
  foreach ($l in $layers) {
    $src = $l[0]; $left = $l[1]; $bottom = $l[2]
    $top = $h - $bottom - $src.Count
    for ($y = 0; $y -lt $src.Count; $y++) {
      for ($x = 0; $x -lt $src[$y].Length; $x++) {
        if ($src[$y][$x] -ne '.') { $grid[$top + $y][$left + $x] = $src[$y][$x] }
      }
    }
  }
  $out = New-Object string[] $h
  for ($y = 0; $y -lt $h; $y++) { $out[$y] = -join $grid[$y] }
  return , $out
}

# ---------------------------------------------------------------- Hình Nộm Cổ (20x30)
$dummyPal = Pal @('o',58,36,22,255, 'l',204,152,96,255, 'w',166,115,64,255, 'd',112,72,38,255,
                  'r',222,198,138,255, 'R',160,134,82,255, 's',232,204,98,255, 'S',178,142,52,255,
                  'g',104,150,76,255, 'G',62,98,50,255, 'k',128,124,116,255, 'K',86,82,78,255, 'c',110,205,192,255,
                  'C',170,240,228,255)
$dummy = @(
"......oooooooo......",
".....ollllwwwwo.....",
"....ollwwwwwwwwdo...",
"....olwwwwwwwwwdo...",
"....olwoowwwoowdo...",
"....olwoowwwoowdo...",
"....olwwwwwwwwwdo...",
"....olwwwdddwwwdo...",
"....oddwwwwwwwddo...",
".....odddddddddo....",
"......ooRrrrRoo.....",
"sSooooooooooooooooSs",
"sswwwwwwwRrRwwwwwdss",
"SsdddddddRrRddddddsS",
".soooooooooooooooos.",
"......olwwwwwdo.....",
"......olwwgwwdo.....",
"......olwgGgwdo.....",
"......olwwwwwdo.....",
"......oRrrrrrRo.....",
"......oRRRRRRRo.....",
"......olwwwwwdo.....",
"......oddwwwddo.....",
".......oodddoo......",
"........olwdo.......",
"........olwdo.......",
"........olgdo.......",
"....okkkkkkkkkkko...",
"....okkKccKckkKko...",
"....ooooooooooooo..."
)
# Straw tufts rustle and the rune on the base glows brighter.
$dummy1 = Rows $dummy @{ 11 = "SsooooooooooooooooSs"; 12 = ".swwwwwwwRrRwwwwwds."; 13 = "sSdddddddRrRddddddSs"; 14 = "s.oooooooooooooooo.s"; 28 = "....okkKCCKCkkKko..." }

# ---------------------------------------------------------------- Wispy (16x20)
$wispyPal = Pal @('h',150,210,255,140, 'H',190,232,255,210, 'b',175,222,255,255, 'W',246,252,255,255,
                  'B',110,170,240,255, 'e',40,60,110,255)
$wispy = @(
".......h........",
"......hbh.......",
".....hbWbh......",
"....hbWWWbh.....",
"...hbWWWWWbh....",
"..hbWWWWWWWbh...",
"..hbWWWWWWWbh...",
".hbWWeWWWeWWbh..",
".hbWWeWWWeWWbh..",
".hbWWWWWWWWWbh..",
".hbWWWWbWWWWbh..",
"..hbWWWWWWWbh...",
"..hBbWWWWWbBh...",
"...hBbbbbbBh....",
"....hBBbBBh.....",
".....hBBBh......",
"......hBBh......",
".......hBh......",
"........hh......",
"................"
)
$wispyBright = Sub $wispy 'h' 'H'
# The tail sways left on the low frames.
$wispyLow = Rows (Down $wispy 1) @{ 17 = "......hBBh......"; 18 = "......hBh......."; 19 = "......hh........" }
$wispyFrames = @($wispy, $wispyBright, $wispyLow, (Sub $wispyLow 'h' 'H'))

# ---------------------------------------------------------------- Golem Nhỏ (20x24) + Dơi Đá (16x16)
$stonePal = Pal @('o',45,38,34,255, 'k',140,128,115,255, 'K',95,86,78,255, 'L',182,170,154,255,
                  'y',255,225,110,255, 'g',104,150,76,255, 'G',62,98,50,255)
$golem = @(
"......oooooooo......",
".....oLLkkkkkKo.....",
".....oLkkkkkkKo.....",
".....okyykkyyKo.....",
".....okkkkkkkKo.....",
".....oKkKKKKkKo.....",
"..oooooKKKKKKooooo..",
".oLLLkkkkkkkkkkkKKo.",
"oLLkkkkkkkkkkkkkkKKo",
"oLKo.oLkkkkkkKo.oLKo",
"oLKo.okkggkkkKo.oLKo",
"okKo.okgGgkkkKo.okKo",
"okKo.okkkkkKkKo.okKo",
"oKKo.okkkkKkkKo.oKKo",
"oLko.okkkKkkkKo.oLko",
"oooo.oKKKKKKKKo.oooo",
".....oKKKKKKKKo.....",
".....okKo..okKo.....",
".....oLKo..oLKo.....",
".....okKo..okKo.....",
".....okKo..okKo.....",
"....oLkKo..oLkKo....",
"....oKKKo..oKKKo....",
"....ooooo..ooooo...."
)
$golemBlink = Rows $golem @{ 3 = ".....okKKkkKKKo....." }
$golemFrames = @($golem, $golem, $golem, $golem, $golem, $golem, $golem, $golemBlink)

$batPal = Pal @('o',38,30,48,255, 'p',120,105,155,255, 'P',78,66,108,255, 'q',165,150,195,255,
                'y',255,225,110,255, 'f',240,240,235,255)
$e16 = '................'
$batUp = @(
$e16,
"o.....o..o.....o",
"oo...oqooqo...oo",
"oPo..oqppqo..oPo",
"oPPo.oyppyo.oPPo",
"oPpPooppppooPpPo",
"oPppPpqppqpPppPo",
".oPpppfppfpppPo.",
"..oPPoppppoPPo..",
"...oo.oPPo.oo...",
"......oooo......",
$e16, $e16, $e16, $e16, $e16
)
$batMid = @(
$e16, $e16,
"......o..o......",
".....oqooqo.....",
".....oyppyo.....",
".oooooppppooooo.",
"oPpPpPqppqPpPpPo",
".oPpPpfppfpPpPo.",
"..ooooPPPPoooo..",
"......oooo......",
$e16, $e16, $e16, $e16, $e16, $e16
)
$batDown = @(
$e16, $e16,
"......o..o......",
".....oqooqo.....",
".....oyppyo.....",
"..ooooppppoooo..",
".oPpPpqppqpPpPo.",
"oPppPpfppfpPppPo",
"oPPo.oPPPPo.oPPo",
"oPo...oooo...oPo",
"oo............oo",
"o..............o",
$e16, $e16, $e16, $e16
)
$batFrames = @($batUp, $batMid, $batDown, $batMid)

# Overworld: the golem with the bat hovering to its right; 16 frames at 8 fps (blink every 2 s).
$gbPal = Pal @('o',45,38,34,255, 'k',140,128,115,255, 'K',95,86,78,255, 'L',182,170,154,255, 'y',255,225,110,255,
               'g',104,150,76,255, 'G',62,98,50,255, 'p',120,105,155,255, 'P',78,66,108,255, 'q',165,150,195,255,
               'f',240,240,235,255)
$golemBatFrames = @()
for ($i = 0; $i -lt 16; $i++) {
  $gf = $(if ($i -eq 15) { $golemBlink } else { $golem })
  $golemBatFrames += , (Compose 40 30 @(@($gf, 1, 0), @($batFrames[$i % 4], 23, 8)))
}

# ---------------------------------------------------------------- Hint NPC (14x18)
$npcPal = Pal @('o',36,44,38,255, 'c',110,140,110,255, 'C',70,98,74,255, 'n',152,180,142,255,
                'f',232,212,180,255, 'e',40,40,50,255, 'a',255,200,90,255, 'E',255,240,170,255)
$npc = @(
".....oooo.....",
"...oonncco....",
"..onnccccCCo..",
"..oncooooCCo..",
"..onceffeCCo..",
"..oncffffCCo..",
"..onncoocCCo..",
".onnccccccCCo.",
".onccfaafcCCo.",
".onccoaaocCCo.",
".onnccooccCCo.",
"onnccccccccCCo",
"onncccccccCCCo",
"oncccccccccCCo",
"onncccccccCCCo",
"oncccccccccCCo",
"oCCCCCCCCCCCCo",
".oooooooooooo."
)
$npcFrames = @($npc, (Sub $npc 'a' 'E'))

# ---------------------------------------------------------------- Hiệp Sĩ Mù (24x32)
$knightPal = Pal @('o',34,36,46,255, 'a',185,190,205,255, 'A',110,115,132,255, 'm',228,232,242,255,
                   'x',196,58,58,255, 'X',130,35,40,255, 'z',225,235,255,255, 'Z',150,170,200,255,
                   'h',214,172,72,255, 'g',110,70,40,255)
$kl = @(
".......oooooo.....",
"......ommmaaAo....",
".....ommaaaaaAo...",
".....omaaaaaaAo...",
".....oxxxxxxxxo...",
".....oXXXXXXXXo...",
"....xomaaaaaaAo...",
"...xX.oaAAAAAo....",
"..xoooooooooooooo.",
"..ommmaaaaaaaaaAAo",
"..omaaaaaaaaaaaAAo",
"..omaaaaaaaaaaoAAo",
"..omaaaahhaaaaoAAo",
"..omaaahhhhaaaoAAo",
"..omaaaahhaaaaoAAo",
"..omaaaaaaaaaaoAAo",
"..oAAAAAAAAAAAoAAo",
"..ohhhhhhhhhhhoaao",
"..oaaaaaaaaaaao.oo",
"..oXxxxxxxxxxXo...",
"..oXxxxxxxxxxXo...",
"..oXXxxxxxxxXXo...",
"...oAAo...oAAo....",
"...oaAo...oaAo....",
"...oaAo...oaAo....",
"...omAo...omAo....",
"...oaAo...oaAo....",
"...oaAo...oaAo....",
"...oAAo...oAAo....",
"..oaaAo...oaaAo...",
"..oAAAo...oAAAo...",
"..ooooo...ooooo..."
)
$kr = @(
"......", "......", "......", "......", "......", "......", "......", "......", "......",
"..hh..", "..gg..", "..gg..", "..gg..", ".hhhh.",
".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.",
".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.", ".ozZo.",
"..zZ..", "..oo.."
)
function Knight([string[]]$left) {
  $out = New-Object string[] $left.Count
  for ($i = 0; $i -lt $left.Count; $i++) { $out[$i] = $left[$i] + $kr[$i] }
  return , $out
}
# The blindfold's tail flutters: lifted, then trailing low.
$klUp = Rows $kl @{ 5 = "....xoXXXXXXXXo..."; 6 = "..xX.omaaaaaaAo..."; 7 = "......oaAAAAAo...."; 8 = "...oooooooooooooo." }
$klLow = Rows $kl @{ 7 = "....x.oaAAAAAo...."; 8 = "..Xoooooooooooooo." }
$knightFrames = @((Knight $kl), (Knight $klUp), (Knight $kl), (Knight $klLow))

# ---------------------------------------------------------------- Kẻ Canh Giữ (30x40)
$guardPal = Pal @('o',30,20,25,255, 'r',78,58,66,255, 'R',52,38,46,255, 'q',112,86,94,255,
                  'm',176,166,158,255, 'M',120,112,106,255, 'y',255,220,120,255, 'Y',255,250,200,255,
                  'e',255,130,50,255, 'E',255,205,95,255, 'd',190,70,30,255)
function Guardian([int]$f) {
  $side = '......'
  $eyes = $(if ($f -eq 1 -or $f -eq 2) { 'MYymmyYM' } else { 'MyymmyyM' })
  $rows = @(
    "..............oo..............",
    ".............oRRo.............",
    "............oRrrRo............",
    "...........oRrqqrRo...........",
    "..........oRrqqqqrRo..........",
    ".........oRrqooooqrRo.........",
    "........oRrqoMMMMoqrRo........",
    ($side + "oRrro" + "MmmmmmmM" + "orrRo" + $side),
    ($side + "oRrro" + $eyes + "orrRo" + $side),
    ($side + "oRrro" + "MmmmmmmM" + "orrRo" + $side),
    ($side + "oRrro" + "MmmddmmM" + "orrRo" + $side),
    ($side + "oRrro" + "oMMMMMMo" + "orrRo" + $side)
  )
  # Sparks drift up 2 px per frame and wrap (y, x, color).
  $sparks = @(@(14, 4, 'e'), @(17, 26, 'E'), @(20, 3, 'E'), @(23, 25, 'e'), @(28, 2, 'e'), @(31, 27, 'E'), @(35, 1, 'E'), @(34, 28, 'e'))
  $orbCore = @(1.6, 2.6, 3.2, 2.6)[$f]
  for ($y = 12; $y -le 39; $y++) {
    $hw = [int][math]::Floor(9 + ($y - 12) * 0.16)
    $a = 15 - $hw; $b = 14 + $hw
    $row = [char[]]('.' * 30)
    for ($x = $a; $x -le $b; $x++) {
      $c = 'r'
      if ($x -eq $a -or $x -eq $b) { $c = 'o' }
      elseif ($x -eq $a + 1) { $c = 'q' }
      elseif ($x -eq $b - 1) { $c = 'R' }
      elseif ($y -ge 22 -and ($x -eq 10 -or $x -eq 19)) { $c = 'R' }
      if ($y -eq 39) { $c = 'o' }
      elseif ($y -ge 37 -and $x -gt $a -and $x -lt $b) { $c = $(if ((($x + $y + [int]($f / 2)) % 2) -eq 0) { 'e' } else { 'd' }) }
      elseif ($y -ge 14 -and $y -le 15 -and $x -gt $a + 1 -and $x -lt $b - 1) { $c = 'R' }
      $row[$x] = $c
    }
    $dy = $y - 18.5
    for ($x = 11; $x -le 18; $x++) {
      $dx = $x - 14.5; $d = $dx * $dx + $dy * $dy
      if ($d -le $orbCore) { $row[$x] = 'E' }
      elseif ($d -le 5.2) { $row[$x] = 'e' }
      elseif ($d -le 8.5 -and $y -ge 18) { $row[$x] = 'm' }
    }
    foreach ($s in $sparks) {
      $sy = $s[0] - 2 * $f; if ($sy -lt 13) { $sy += 24 }
      if ($sy -eq $y -and $row[$s[1]] -eq '.') { $row[$s[1]] = $s[2] }   # never over the robe
    }
    $rows += -join $row
  }
  return , [string[]]$rows
}
$guardFrames = @((Guardian 0), (Guardian 1), (Guardian 2), (Guardian 3))

# ---------------------------------------------------------------- output

# name, frames, palette, width, overworld still name (or $null), battle still name (or $null)
$chars = @(
  @('Dummy',    @($dummy, $dummy1), $dummyPal, 20, 'Placeholder_Dummy', 'Dummy_Battle'),
  @('Wispy',    $wispyFrames,       $wispyPal, 16, 'Placeholder_Wispy', 'Wispy_Battle'),
  @('Golem',    $golemFrames,       $stonePal, 20, $null,               'Golem_Battle'),
  @('Bat',      $batFrames,         $batPal,   16, $null,               'Bat_Battle'),
  @('GolemBat', $golemBatFrames,    $gbPal,    40, 'Placeholder_GolemBat', $null),
  @('HintNpc',  $npcFrames,         $npcPal,   14, 'Placeholder_HintNpc', $null),
  @('Knight',   $knightFrames,      $knightPal, 24, 'Placeholder_Knight', 'Knight_Battle'),
  @('Guardian', $guardFrames,       $guardPal, 30, 'Placeholder_Guardian', 'Guardian_Battle')
)

foreach ($c in $chars) {
  $h = $c[1][0].Count
  for ($i = 0; $i -lt $c[1].Count; $i++) {
    Check "$($c[0]) frame $i" $c[1][$i] $c[3]
    if ($c[1][$i].Count -ne $h) { throw "$($c[0]) frame $i has $($c[1][$i].Count) rows, expected $h" }
  }
}

if ($Preview) {
  foreach ($c in $chars) { SaveStrip $c[1] $c[2] 6 (Join-Path $Preview "preview_$($c[0]).png") 12 }
  "preview written to $Preview"; return
}

foreach ($c in $chars) {
  $name = $c[0]; $frames = $c[1]; $pal = $c[2]
  if ($c[4]) { $b = Render $frames[0] $pal 1; $b.Save((Join-Path $SpriteDir "$($c[4]).png"), [System.Drawing.Imaging.ImageFormat]::Png); $b.Dispose() }
  if ($c[5]) { $b = Render $frames[0] $pal 2; $b.Save((Join-Path $SpriteDir "$($c[5]).png"), [System.Drawing.Imaging.ImageFormat]::Png); $b.Dispose() }
  if ($name -ne 'Golem' -and $name -ne 'Bat') { SaveStrip $frames $pal 1 (Join-Path $SpriteDir "Anim_$name.png") }
  if ($c[5]) { SaveStrip $frames $pal 2 (Join-Path $SpriteDir "Anim_${name}_Battle.png") }
  "$name : $($frames.Count) frames"
}
