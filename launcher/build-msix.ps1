param(
    [string]$IdentityName = "Watermelonia.WatermeloniaLauncher",
    [string]$Publisher = "CN=00000000-0000-0000-0000-000000000000",
    [string]$DisplayName = "Watermelonia Launcher",
    [string]$PublisherDisplayName = "Watermelonia",
    [string]$Version = "1.3.0.0",
    [string]$OutMsixPath = ""
)

$ErrorActionPreference = "Stop"

$LauncherDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RepoRoot = Split-Path -Parent $LauncherDir
$AssetsDir = Join-Path $RepoRoot "assets"
$PngPath = Join-Path $AssetsDir "watermelonia-icon.png"
$BuildPs1 = Join-Path $LauncherDir "build.ps1"
$TemplatePath = Join-Path (Join-Path $LauncherDir "msix") "AppxManifest.template.xml"
$StageDir = Join-Path (Join-Path $LauncherDir "msix") "staging"
$StageAssetsDir = Join-Path $StageDir "Assets"
$PublishDir = Join-Path $LauncherDir "publish"

if ([string]::IsNullOrWhiteSpace($OutMsixPath)) {
    $OutMsixPath = Join-Path $PublishDir "WatermeloniaLauncher.msix"
}

# Locate makeappx.exe from Windows 10/11 SDK
$MakeAppx = Get-Command "makeappx.exe" -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source
if (-not $MakeAppx) {
    $WinKitsBin = "${env:ProgramFiles(x86)}\Windows Kits\10\bin"
    if (Test-Path $WinKitsBin) {
        $MakeAppx = Get-ChildItem -Path $WinKitsBin -Recurse -Filter "makeappx.exe" -ErrorAction SilentlyContinue |
            Where-Object { $_.FullName -like "*\x64\makeappx.exe" } |
            Sort-Object FullName -Descending |
            Select-Object -First 1 -ExpandProperty FullName
    }
}
if (-not $MakeAppx) {
    throw "makeappx.exe was not found under Windows Kits 10 bin."
}

# 1. Clean staging & compile STORE_EDITION executable
if (Test-Path $StageDir) {
    Remove-Item -Path $StageDir -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $StageDir | Out-Null
New-Item -ItemType Directory -Force -Path $StageAssetsDir | Out-Null
New-Item -ItemType Directory -Force -Path $PublishDir | Out-Null

$StagedExe = Join-Path $StageDir "WatermeloniaLauncher.exe"
& powershell -NoProfile -ExecutionPolicy Bypass -File $BuildPs1 -Edition Store -OutExeName $StagedExe
if ($LASTEXITCODE -ne 0 -or -not (Test-Path $StagedExe)) {
    throw "Failed to compile Store Edition executable."
}

# Also copy WatermeloniaLauncher-Store.exe into launcher/ for convenience
Copy-Item -Path $StagedExe -Destination (Join-Path $LauncherDir "WatermeloniaLauncher-Store.exe") -Force

# 2. Generate crisp PNG visual assets required by Microsoft Store MSIX
Add-Type -AssemblyName System.Drawing

function New-StoreTilePng {
    param(
        [string]$SourceIconPath,
        [string]$DestPngPath,
        [int]$Width,
        [int]$Height,
        [double]$IconScale = 0.72
    )

    $src = [System.Drawing.Image]::FromFile($SourceIconPath)
    try {
        $bmp = New-Object System.Drawing.Bitmap($Width, $Height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        $g = [System.Drawing.Graphics]::FromImage($bmp)
        try {
            $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
            $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
            $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
            $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality

            # Obsidian dark slate background matching launcher palette (#0B0F14)
            $g.Clear([System.Drawing.Color]::FromArgb(255, 11, 15, 20))

            $minDim = [Math]::Min($Width, $Height)
            $iconSz = [int][Math]::Max(16, [Math]::Round($minDim * $IconScale))
            $ix = [int][Math]::Round(($Width - $iconSz) / 2.0)
            $iy = [int][Math]::Round(($Height - $iconSz) / 2.0)
            $g.DrawImage($src, $ix, $iy, $iconSz, $iconSz)
        }
        finally {
            $g.Dispose()
        }
        $bmp.Save($DestPngPath, [System.Drawing.Imaging.ImageFormat]::Png)
        $bmp.Dispose()
    }
    finally {
        $src.Dispose()
    }
}

Write-Host "Generating Microsoft Store MSIX tile assets ..."
New-StoreTilePng -SourceIconPath $PngPath -DestPngPath (Join-Path $StageAssetsDir "StoreLogo.png") -Width 50 -Height 50 -IconScale 0.84
New-StoreTilePng -SourceIconPath $PngPath -DestPngPath (Join-Path $StageAssetsDir "Square44x44Logo.png") -Width 44 -Height 44 -IconScale 0.86
New-StoreTilePng -SourceIconPath $PngPath -DestPngPath (Join-Path $StageAssetsDir "Square150x150Logo.png") -Width 150 -Height 150 -IconScale 0.72
New-StoreTilePng -SourceIconPath $PngPath -DestPngPath (Join-Path $StageAssetsDir "Wide310x150Logo.png") -Width 310 -Height 150 -IconScale 0.74

# 3. Stamp AppxManifest.xml (UTF-8 without BOM)
function Escape-XmlText([string]$Value) {
    if ($null -eq $Value) { return "" }
    return [System.Security.SecurityElement]::Escape($Value)
}

$RawTemplate = [System.IO.File]::ReadAllText($TemplatePath, [System.Text.Encoding]::UTF8)
$ManifestXml = $RawTemplate.
    Replace("__IDENTITY_NAME__", (Escape-XmlText $IdentityName)).
    Replace("__PUBLISHER__", (Escape-XmlText $Publisher)).
    Replace("__VERSION__", (Escape-XmlText $Version)).
    Replace("__DISPLAY_NAME__", (Escape-XmlText $DisplayName)).
    Replace("__PUBLISHER_DISPLAY_NAME__", (Escape-XmlText $PublisherDisplayName))

$ManifestOutPath = Join-Path $StageDir "AppxManifest.xml"
$Utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText($ManifestOutPath, $ManifestXml, $Utf8NoBom)

# 4. Pack MSIX via makeappx.exe
Write-Host "Packing MSIX with $MakeAppx -> $OutMsixPath ..."
$PackOutput = & $MakeAppx pack /d $StageDir /p $OutMsixPath /o 2>&1
$PackExit = $LASTEXITCODE
if ($PackOutput) {
    $PackOutput | ForEach-Object { Write-Host $_ }
}
if ($PackExit -ne 0 -or -not (Test-Path $OutMsixPath)) {
    throw "makeappx.exe failed with exit code $PackExit"
}

$MsixInfo = Get-Item $OutMsixPath
Write-Host ""
Write-Host ("MSIX BUILD SUCCEEDED: {0} ({1:N0} bytes)" -f $MsixInfo.FullName, $MsixInfo.Length)
Write-Host ("  Identity Name         : {0}" -f $IdentityName)
Write-Host ("  Publisher             : {0}" -f $Publisher)
Write-Host ("  PublisherDisplayName  : {0}" -f $PublisherDisplayName)
Write-Host ("  Version               : {0}" -f $Version)
