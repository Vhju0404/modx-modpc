# Kịch bản đóng gói bản chạy sạch v2.0.0 — MOD X · H TEAM (Mod PC: Go + Wails + Unity Mono)
# 1) Đảm bảo thư mục chạy cục bộ Ban_Chay\ đầy đủ runtime & cấu hình (KHÔNG xóa/ghi đè Data\app.data*, Data\Rms\*, Data\Login\* của người dùng).
# 2) Tạo bản stage sạch 100% (KHÔNG có app.data*, Login\*, Rms\*, KHÔNG có source .go/src/frontend, KHÔNG có .NET 10 / DLL thừa),
#    nén thành dist\ModX_HTeam_ModPC.zip (chuẩn POSIX '/'), dọn stage, kiểm chứng giải nén & in SHA-256 + dung lượng.
$ErrorActionPreference = 'Stop'

$Version = '2.0.0'
$RootDir = Split-Path -Parent $PSScriptRoot
$BanChayDir = Join-Path $RootDir 'Ban_Chay'
$DistDir = Join-Path $RootDir 'dist'
$ZipPath = Join-Path $DistDir 'ModX_HTeam_ModPC.zip'
$LegacyZipPath = Join-Path $DistDir ("ModX_HTeam_ModPC-v$Version.zip")
$GoExePath = Join-Path $BanChayDir 'ModX_HTeam_ModPC.exe'

if (-not (Test-Path -LiteralPath $GoExePath)) {
    Write-Host "Chua thay Ban_Chay\ModX_HTeam_ModPC.exe, dang chay scripts\tu-kiem-tra.ps1 de build..." -ForegroundColor Cyan
    & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'tu-kiem-tra.ps1')
    if ($LASTEXITCODE -ne 0) { exit 1 }
}

$goVi = (Get-Item -LiteralPath $GoExePath).VersionInfo
if (-not $goVi.FileVersion -or -not $goVi.FileVersion.StartsWith($Version)) {
    throw "PE VersionInfo cua Ban_Chay\ModX_HTeam_ModPC.exe chua khop $Version (nhan: '$($goVi.FileVersion)'). Hay chay scripts\tu-kiem-tra.ps1 truoc!"
}
Write-Host "OK: PE VersionInfo ModX_HTeam_ModPC.exe = $($goVi.ProductName) v$($goVi.FileVersion)" -ForegroundColor Green

$reqUnityFiles = @(
    'ModX_Game.exe',
    'UnityPlayer.dll',
    'UnityCrashHandler32.exe',
    'ModX_Game_Data\Managed\Assembly-CSharp.dll',
    'MonoBleedingEdge\EmbedRuntime\mono-2.0-bdwgc.dll'
)
foreach ($uf in $reqUnityFiles) {
    $uPath = Join-Path $BanChayDir $uf
    if (-not (Test-Path -LiteralPath $uPath)) {
        throw "Thieu tep Unity Mono runtime trong Ban_Chay\: $uf (hay chay scripts\build-unity.ps1 truoc!)"
    }
}

$utf8NoBom = [System.Text.UTF8Encoding]::new($false)
$guide = @"
=== MOD X · H TEAM — MOD PC v$Version (Go + Wails QLTK + Unity Mono Client) ===

1. Bam dup vao ModX_HTeam_ModPC.exe de mo QLTK & ControlManager (Quan ly tai khoan, 20 phim nhanh + lenh dieu khien, Auto Up SKH, Cai dat).
2. Khi bam Dang nhap, ModX_HTeam_ModPC.exe se tu dong khoi chay client game ModX_Game.exe (Unity 2022.3.62f2 Mono) va ket noi TCP 127.0.0.1:20177.
3. Giu nguyen cac thu muc ModX_Game_Data\, MonoBleedingEdge\, Data\, Backgrounds\, CaptureScreen\ cung cap voi ModX_HTeam_ModPC.exe.
4. Sao luu / chuyen may: tat app -> chep tep Data\app.data (va Data\Rms\ neu can) sang thu muc Data\ cua may moi -> mo lai.
"@

function CopyDirectoryClean([string]$srcDir, [string]$dstDir, [string[]]$excludeExts) {
    if (-not (Test-Path -LiteralPath $srcDir)) { return }
    $srcResolved = (Resolve-Path -LiteralPath $srcDir).Path
    New-Item -ItemType Directory -Force -Path $dstDir | Out-Null
    $prefixLen = $srcResolved.TrimEnd('\').Length + 1
    Get-ChildItem -LiteralPath $srcResolved -Recurse -File | ForEach-Object {
        if ($excludeExts -and ($excludeExts -contains $_.Extension.ToLowerInvariant())) { return }
        $rel = $_.FullName.Substring($prefixLen)
        $target = Join-Path $dstDir $rel
        $parent = Split-Path -Parent $target
        if (-not (Test-Path -LiteralPath $parent)) {
            New-Item -ItemType Directory -Force -Path $parent | Out-Null
        }
        Copy-Item -LiteralPath $_.FullName -Destination $target -Force
    }
}

Write-Host "=== 1. Dong bo cau hinh chuan cho Ban_Chay\ (BAO TOAN Data\app.data*, Rms\*, Login\*) ===" -ForegroundColor Cyan
$banChayData = Join-Path $BanChayDir 'Data'
$banChayLogoOpt = Join-Path $banChayData 'LogoOption'
New-Item -ItemType Directory -Force -Path `
    $banChayData, `
    $banChayLogoOpt, `
    (Join-Path $banChayData 'Login'), `
    (Join-Path $banChayData 'Rms'), `
    (Join-Path $BanChayDir 'Backgrounds'), `
    (Join-Path $BanChayDir 'CaptureScreen') | Out-Null

$DefaultReleaseUpdateURL = 'https://github.com/Vhju0404/modx-modpc/releases/latest/download/ModX_HTeam_ModPC.zip'
# Chi tao port.ini neu chua co; cap nhat update.ini neu chua co hoac dang rong
$portFile = Join-Path $banChayData 'port.ini'
if (-not (Test-Path -LiteralPath $portFile)) {
    [System.IO.File]::WriteAllText($portFile, '20177', $utf8NoBom)
}
$updateFile = Join-Path $banChayData 'update.ini'
if (-not (Test-Path -LiteralPath $updateFile) -or [string]::IsNullOrWhiteSpace((Get-Content -LiteralPath $updateFile -Raw -ErrorAction SilentlyContinue))) {
    [System.IO.File]::WriteAllText($updateFile, $DefaultReleaseUpdateURL, $utf8NoBom)
}
[System.IO.File]::WriteAllText((Join-Path $banChayData 'version'), '0.2.8', $utf8NoBom)

$logoSrc = Join-Path $RootDir 'build\client_logos\logo_option.png'
if (-not (Test-Path -LiteralPath $logoSrc)) {
    throw "Khong tim thay tep logo nguon: $logoSrc"
}
Copy-Item -LiteralPath $logoSrc -Destination (Join-Path $banChayLogoOpt 'logo.png') -Force

$licenseSrc = Join-Path $RootDir 'LICENSE'
if (Test-Path -LiteralPath $licenseSrc) {
    Copy-Item -LiteralPath $licenseSrc -Destination (Join-Path $BanChayDir 'LICENSE') -Force
}
[System.IO.File]::WriteAllText((Join-Path $BanChayDir 'HUONG-DAN-CHAY.txt'), $guide, $utf8NoBom)

# Don tep cu neu sot trong Ban_Chay\ (TUYET DOI KHONG dung app.data*, Rms\, Login\)
foreach ($legacy in @('ModX_Client.exe', 'DotNetZip.dll', 'e_sqlite3.dll', 'assets', 'src', 'frontend', 'AutoPro250.exe', 'GameAssembly.dll', 'AutoPro250_Data', 'Data\RmsLite', 'Data\logo', 'Data\version.ini')) {
    $lp = Join-Path $BanChayDir $legacy
    if (Test-Path -LiteralPath $lp) { Remove-Item -LiteralPath $lp -Recurse -Force }
}
Write-Host "OK: Ban_Chay\ da day du runtime, Data\, Backgrounds\, CaptureScreen\, HUONG-DAN-CHAY.txt, LICENSE" -ForegroundColor Green

Write-Host "=== 2. Kiem tra smoke-check Ban_Chay\ModX_HTeam_ModPC.exe ===" -ForegroundColor Cyan
$smokeFile = Join-Path $env:TEMP ("modx_pack_smoke_" + [guid]::NewGuid().ToString("N") + ".txt")
try {
    $p = Start-Process -FilePath $GoExePath -ArgumentList @('--smoke-check', '--smoke-out', "`"$smokeFile`"") -Wait -PassThru
    if ($p.ExitCode -ne 0 -or -not (Test-Path -LiteralPath $smokeFile)) {
        throw "Ban_Chay\ModX_HTeam_ModPC.exe smoke-check that bai!"
    }
    $smokeText = (Get-Content -LiteralPath $smokeFile -Raw).Trim()
    if ($smokeText -notlike 'SMOKE OK*') { throw "Ket qua smoke-check bat thuong: $smokeText" }
    Write-Host "OK: $smokeText" -ForegroundColor Green
} finally {
    if (Test-Path -LiteralPath $smokeFile) { Remove-Item -LiteralPath $smokeFile -Force -ErrorAction SilentlyContinue }
}

Write-Host "=== 3. Tao ban stage sach & nen dist\ModX_HTeam_ModPC.zip ===" -ForegroundColor Cyan
$releaseStage = Join-Path $env:TEMP ("modx_release_stage_" + [guid]::NewGuid().ToString("N"))
$tmpZipPath = "$ZipPath.tmp"
try {
    New-Item -ItemType Directory -Force -Path $releaseStage | Out-Null
    $releaseStage = (Resolve-Path -LiteralPath $releaseStage).Path

    foreach ($binFile in @('ModX_HTeam_ModPC.exe', 'ModX_Game.exe', 'UnityPlayer.dll', 'UnityCrashHandler32.exe', 'HUONG-DAN-CHAY.txt', 'LICENSE')) {
        $srcFile = Join-Path $BanChayDir $binFile
        if (Test-Path -LiteralPath $srcFile) {
            Copy-Item -LiteralPath $srcFile -Destination (Join-Path $releaseStage $binFile) -Force
        }
    }

    foreach ($runtimeDir in @('ModX_Game_Data', 'MonoBleedingEdge')) {
        CopyDirectoryClean -srcDir (Join-Path $BanChayDir $runtimeDir) -dstDir (Join-Path $releaseStage $runtimeDir) -excludeExts @('.bak', '.log', '.pdb', '.data')
    }

    $stageData = Join-Path $releaseStage 'Data'
    $stageLogoOpt = Join-Path $stageData 'LogoOption'
    New-Item -ItemType Directory -Force -Path `
        $stageData, `
        $stageLogoOpt, `
        (Join-Path $stageData 'Login'), `
        (Join-Path $stageData 'Rms'), `
        (Join-Path $releaseStage 'Backgrounds'), `
        (Join-Path $releaseStage 'CaptureScreen') | Out-Null

    [System.IO.File]::WriteAllText((Join-Path $stageData 'port.ini'), '20177', $utf8NoBom)
    [System.IO.File]::WriteAllText((Join-Path $stageData 'update.ini'), $DefaultReleaseUpdateURL, $utf8NoBom)
    [System.IO.File]::WriteAllText((Join-Path $stageData 'version'), '0.2.8', $utf8NoBom)
    Copy-Item -LiteralPath $logoSrc -Destination (Join-Path $stageLogoOpt 'logo.png') -Force

    # Kiem tra nghiem ngat ban stage khong chua du lieu ca nhan hay ma nguon/DLL thua
    $forbidden = Get-ChildItem -LiteralPath $releaseStage -Recurse -File | Where-Object {
        $_.Extension.ToLowerInvariant() -in @('.data', '.bak', '.log', '.pdb', '.go') -or
        $_.Name -like 'app.data*' -or
        $_.Name -in @('ModX_Client.exe', 'DotNetZip.dll', 'e_sqlite3.dll', 'version.ini') -or
        $_.FullName -match '\\(Data\\Login|Data\\Rms|Data\\RmsLite|src|frontend|assets)\\'
    }
    if ($forbidden) {
        throw "Ban stage phat hanh chua tep cam: $($forbidden[0].FullName)"
    }

    New-Item -ItemType Directory -Force -Path $DistDir | Out-Null
    if (Test-Path -LiteralPath $tmpZipPath) { Remove-Item -LiteralPath $tmpZipPath -Force }

    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [System.IO.Compression.ZipFile]::Open($tmpZipPath, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        $stagePrefixLen = $releaseStage.TrimEnd('\').Length + 1
        foreach ($item in (Get-ChildItem -LiteralPath $releaseStage -Recurse -File)) {
            $relPosix = $item.FullName.Substring($stagePrefixLen) -replace '\\', '/'
            [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $item.FullName, $relPosix, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
        }
        foreach ($emptyDir in @('Data/Login/', 'Data/Rms/', 'Backgrounds/', 'CaptureScreen/')) {
            [void]$archive.CreateEntry($emptyDir)
        }
    } finally {
        $archive.Dispose()
    }
    Move-Item -LiteralPath $tmpZipPath -Destination $ZipPath -Force
    if ((Test-Path -LiteralPath $LegacyZipPath) -and ($LegacyZipPath -ne $ZipPath)) {
        Remove-Item -LiteralPath $LegacyZipPath -Force
    }
} finally {
    if (Test-Path -LiteralPath $tmpZipPath) {
        Remove-Item -LiteralPath $tmpZipPath -Force -ErrorAction SilentlyContinue
    }
    if (Test-Path -LiteralPath $releaseStage) {
        Remove-Item -LiteralPath $releaseStage -Recurse -Force -ErrorAction SilentlyContinue
    }
}

Write-Host "=== 4. Kiem chung giai nen tep .zip bang Go updater.extractZipSafe ===" -ForegroundColor Cyan
Push-Location $RootDir
try {
    $env:CGO_ENABLED = '0'
    $env:MODX_TEST_RELEASE_ZIP = $ZipPath
    go test -count=1 -v ./src/updater -run TestExtractRealReleaseZipWhenProvided
    if ($LASTEXITCODE -ne 0) {
        throw "Kiem chung giai nen goi phat hanh bang Go updater that bai!"
    }
} finally {
    Remove-Item Env:\MODX_TEST_RELEASE_ZIP -ErrorAction SilentlyContinue
    Pop-Location
}

$goSha256 = (Get-FileHash -LiteralPath $GoExePath -Algorithm SHA256).Hash
$zipSha256 = (Get-FileHash -LiteralPath $ZipPath -Algorithm SHA256).Hash
$goMB = [math]::Round((Get-Item -LiteralPath $GoExePath).Length / 1MB, 2)
$zipMB = [math]::Round((Get-Item -LiteralPath $ZipPath).Length / 1MB, 2)

Write-Host ""
Write-Host "Thu muc chay cuc bo  : $BanChayDir" -ForegroundColor Green
Write-Host "ModX_HTeam_ModPC.exe : $goMB MB | SHA-256: $goSha256" -ForegroundColor Green
Write-Host "Goi phat hanh ZIP    : $ZipPath ($zipMB MB)" -ForegroundColor Green
Write-Host "Release ZIP SHA-256  : $zipSha256" -ForegroundColor Green
Write-Host "DONG GOI             : THANH CONG" -ForegroundColor Green
exit 0
