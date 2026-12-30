$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore
$mark = [xml](Get-Content -Raw -Encoding utf8 -LiteralPath (Join-Path $PSScriptRoot '../src/WickedTools/UI/Logo.svg'))
$path = $mark.svg.g.path
if ($path.fill -ne '#B89B66') { throw 'Unexpected logo color' }
$geometry = [Windows.Media.Geometry]::Parse($path.d)
$scale = [Math]::Min(560 / $geometry.Bounds.Width, 420 / $geometry.Bounds.Height)
$visual = [Windows.Media.DrawingVisual]::new()
$context = $visual.RenderOpen()
$context.PushTransform([Windows.Media.ScaleTransform]::new($scale,$scale))
$context.DrawGeometry([Windows.Media.Brushes]::White, $null, $geometry)
$context.Pop()
$context.Close()
$bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new(560,420,96,96,[Windows.Media.PixelFormats]::Pbgra32)
$bitmap.Render($visual)
$rgba = [byte[]]::new(560*420*4)
$bitmap.CopyPixels($rgba,2240,0)
$mask = [byte[]]::new(280*210)
for ($y=0; $y -lt 210; $y++) {
    for ($x=0; $x -lt 280; $x++) {
        $i = $y*4480+$x*8+3
        $mask[$y*280+$x] = ($rgba[$i]+$rgba[$i+4]+$rgba[$i+2240]+$rgba[$i+2244])/4
    }
}
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot '../src/WickedTools/UI/Logo.alpha'),$mask)
