param(
    [switch]$SkipIcon,
    [ValidateSet("Both", "All", "Player", "Admin", "Store")]
    [string]$Edition = "Both",
    [string]$OutExeName = "",
    [string]$SignCertThumbprint = "",
    [string]$TimestampUrl = "http://timestamp.digicert.com"
)

$ErrorActionPreference = "Stop"

$LauncherDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$AssetsDir = Join-Path (Split-Path -Parent $LauncherDir) "assets"
$PngPath = Join-Path $AssetsDir "watermelonia-icon.png"
$AlpineJpgPath = Join-Path $AssetsDir "alpine-bg.jpg"
$SpawnJpgPath = Join-Path $AssetsDir "spawn-citadel.jpg"
$SkyDocksJpgPath = Join-Path $AssetsDir "sky-docks.jpg"
$IcoPath = Join-Path $LauncherDir "watermelonia.ico"
$SrcDir = Join-Path $LauncherDir "src"

function Test-FileLocked([string]$Path) {
    if (-not (Test-Path $Path)) { return $false }
    try {
        $fs = [System.IO.File]::Open($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
        $fs.Close()
        return $false
    } catch {
        return $true
    }
}

$FwDir = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
$CscExe = Join-Path $FwDir "csc.exe"
$WpfDir = Join-Path $FwDir "WPF"

if (-not (Test-Path $CscExe)) {
    throw "csc.exe not found at $CscExe"
}
if (-not (Test-Path $PngPath)) {
    throw "Brand icon PNG not found at $PngPath"
}

function New-MultiSizeIco {
    param(
        [string]$SourcePng,
        [string]$TargetIco,
        [int[]]$Sizes = @(16, 24, 32, 48, 64, 128, 256)
    )

    Add-Type -AssemblyName System.Drawing
    $srcImg = [System.Drawing.Image]::FromFile($SourcePng)
    try {
        $pngPayloads = New-Object System.Collections.Generic.List[byte[]]
        foreach ($sz in $Sizes) {
            $bmp = New-Object System.Drawing.Bitmap($sz, $sz, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
            $g = [System.Drawing.Graphics]::FromImage($bmp)
            try {
                $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
                $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
                $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
                $g.Clear([System.Drawing.Color]::Transparent)
                $g.DrawImage($srcImg, 0, 0, $sz, $sz)
            }
            finally {
                $g.Dispose()
            }

            $ms = New-Object System.IO.MemoryStream
            try {
                $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
                $pngPayloads.Add($ms.ToArray())
            }
            finally {
                $ms.Dispose()
                $bmp.Dispose()
            }
        }

        $fs = New-Object System.IO.FileStream($TargetIco, [System.IO.FileMode]::Create, [System.IO.FileAccess]::Write)
        $bw = New-Object System.IO.BinaryWriter($fs)
        try {
            $bw.Write([uint16]0)              # Reserved
            $bw.Write([uint16]1)              # Type (1 = ICO)
            $bw.Write([uint16]$Sizes.Count)   # Image count

            $offset = 6 + (16 * $Sizes.Count)
            for ($i = 0; $i -lt $Sizes.Count; $i++) {
                $sz = $Sizes[$i]
                $data = $pngPayloads[$i]
                $dimByte = if ($sz -ge 256) { [byte]0 } else { [byte]$sz }
                $bw.Write($dimByte)
                $bw.Write($dimByte)
                $bw.Write([byte]0)
                $bw.Write([byte]0)
                $bw.Write([uint16]1)
                $bw.Write([uint16]32)
                $bw.Write([uint32]$data.Length)
                $bw.Write([uint32]$offset)
                $offset += $data.Length
            }

            for ($i = 0; $i -lt $pngPayloads.Count; $i++) {
                $bw.Write($pngPayloads[$i])
            }
        }
        finally {
            $bw.Dispose()
            $fs.Dispose()
        }
    }
    finally {
        $srcImg.Dispose()
    }
}

if (-not $SkipIcon -or -not (Test-Path $IcoPath)) {
    Write-Host "Generating $IcoPath from $PngPath ..."
    New-MultiSizeIco -SourcePng $PngPath -TargetIco $IcoPath
}

$Sources = Get-ChildItem -Path $SrcDir -Filter "*.cs" | Sort-Object Name | ForEach-Object { $_.FullName }
if (-not $Sources -or $Sources.Count -eq 0) {
    throw "No .cs files found in $SrcDir"
}

function Invoke-LauncherBuild {
    param(
        [string]$TargetEdition,
        [string]$ExeName
    )

    $OutExe = if ([System.IO.Path]::IsPathRooted($ExeName)) { $ExeName } else { Join-Path $LauncherDir $ExeName }
    if (Test-FileLocked $OutExe) {
        $AltName = [System.IO.Path]::GetFileNameWithoutExtension($OutExe) + ".new.exe"
        $AltDir = Split-Path -Parent $OutExe
        Write-Warning "$([System.IO.Path]::GetFileName($OutExe)) is currently in use (running). Building to $AltName instead."
        $OutExe = Join-Path $AltDir $AltName
    }

    $DefineSymbol = "PLAYER_EDITION"
    $PlatformTarget = "anycpu"
    if ($TargetEdition -eq "Admin") {
        $DefineSymbol = "ADMIN_EDITION"
    } elseif ($TargetEdition -eq "Store") {
        $DefineSymbol = "STORE_EDITION"
        $PlatformTarget = "x64"
    }

    $ResourceArgs = @(
        "/resource:$PngPath,WatermeloniaIcon.png"
    )
    if (Test-Path $AlpineJpgPath) {
        $ResourceArgs += "/resource:$AlpineJpgPath,AlpineBg.jpg"
    }
    if (Test-Path $SpawnJpgPath) {
        $ResourceArgs += "/resource:$SpawnJpgPath,SpawnCitadelBg.jpg"
    }
    if (Test-Path $SkyDocksJpgPath) {
        $ResourceArgs += "/resource:$SkyDocksJpgPath,SkyDocksBg.jpg"
    }

    $ArgsList = @(
        "/nologo",
        "/target:winexe",
        "/platform:$PlatformTarget",
        "/optimize+",
        "/warn:4",
        "/utf8output",
        "/define:$DefineSymbol",
        "/win32icon:$IcoPath",
        "/out:$OutExe",
        "/r:$WpfDir\PresentationFramework.dll",
        "/r:$WpfDir\PresentationCore.dll",
        "/r:$WpfDir\WindowsBase.dll",
        "/r:$FwDir\System.Xaml.dll",
        "/r:$FwDir\System.Web.Extensions.dll",
        "/r:$FwDir\System.Drawing.dll",
        "/r:$FwDir\System.Windows.Forms.dll",
        "/r:$FwDir\System.Net.Http.dll",
        "/r:$FwDir\System.IO.Compression.dll",
        "/r:$FwDir\System.IO.Compression.FileSystem.dll"
    ) + $ResourceArgs + $Sources

    Write-Host "Compiling [$TargetEdition] ($($Sources.Count) source files, /define:$DefineSymbol) into $OutExe ..."
    $Output = & $CscExe @ArgsList 2>&1
    $ExitCode = $LASTEXITCODE

    if ($Output) {
        $Output | ForEach-Object { Write-Host $_ }
    }

    if ($ExitCode -ne 0) {
        throw "csc.exe failed for $TargetEdition edition with exit code $ExitCode"
    }

    $ExeInfo = Get-Item $OutExe
    Write-Host ("BUILD SUCCEEDED [{0}]: {1} ({2:N0} bytes)" -f $TargetEdition, $ExeInfo.FullName, $ExeInfo.Length)

    if (-not [string]::IsNullOrWhiteSpace($SignCertThumbprint)) {
        $SignTool = Get-Command "signtool.exe" -ErrorAction SilentlyContinue | Select-Object -ExpandProperty Source
        if (-not $SignTool) {
            $WinKitsBin = "${env:ProgramFiles(x86)}\Windows Kits\10\bin"
            if (Test-Path $WinKitsBin) {
                $SignTool = Get-ChildItem -Path $WinKitsBin -Recurse -Filter "signtool.exe" -ErrorAction SilentlyContinue |
                    Where-Object { $_.FullName -like "*\x64\signtool.exe" } |
                    Sort-Object FullName -Descending |
                    Select-Object -First 1 -ExpandProperty FullName
            }
        }
        if (-not $SignTool) {
            throw "signtool.exe not found on PATH or under Windows Kits 10 bin. Install the Windows SDK or omit -SignCertThumbprint."
        }

        Write-Host "Signing $OutExe with cert thumbprint $SignCertThumbprint (timestamp: $TimestampUrl) ..."
        $SignArgs = @(
            "sign",
            "/sha1", $SignCertThumbprint,
            "/fd", "SHA256",
            "/tr", $TimestampUrl,
            "/td", "SHA256",
            $OutExe
        )
        $SignOutput = & $SignTool @SignArgs 2>&1
        $SignExit = $LASTEXITCODE
        if ($SignOutput) {
            $SignOutput | ForEach-Object { Write-Host $_ }
        }
        if ($SignExit -ne 0) {
            throw "signtool.exe failed for $OutExe with exit code $SignExit"
        }
        Write-Host "SIGN SUCCEEDED [$TargetEdition]: $OutExe"
    }
}

$BaseName = if ([string]::IsNullOrWhiteSpace($OutExeName)) {
    "WatermeloniaLauncher"
} else {
    [System.IO.Path]::GetFileNameWithoutExtension($OutExeName)
}

if ($Edition -eq "Both") {
    Invoke-LauncherBuild -TargetEdition "Player" -ExeName "$BaseName-Player.exe"
    Invoke-LauncherBuild -TargetEdition "Admin" -ExeName "$BaseName-Admin.exe"
} elseif ($Edition -eq "All") {
    Invoke-LauncherBuild -TargetEdition "Player" -ExeName "$BaseName-Player.exe"
    Invoke-LauncherBuild -TargetEdition "Admin" -ExeName "$BaseName-Admin.exe"
    Invoke-LauncherBuild -TargetEdition "Store" -ExeName "$BaseName-Store.exe"
} else {
    $TargetName = if ([string]::IsNullOrWhiteSpace($OutExeName)) {
        "WatermeloniaLauncher-$Edition.exe"
    } else {
        $OutExeName
    }
    Invoke-LauncherBuild -TargetEdition $Edition -ExeName $TargetName
}
