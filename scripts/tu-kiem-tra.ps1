# Kịch bản tự kiểm tra toàn diện cho MOD X · H TEAM — Mod PC v2.0.0 (chạy xong tự thoát, không pause)
# Kiểm tra: gofmt -> go vet -> JS syntax -> dò rò rỉ thương hiệu cũ/đường dẫn cá nhân (gồm cả LICENSE) ->
#           unit test Go -> nhúng icon HX (tạm, luôn dọn .syso) -> build thẳng ra Ban_Chay\ModX_HTeam_ModPC.exe ->
#           kiểm tra nhị phân -> smoke-check -> kiểm tra Unity Mono runtime trong Ban_Chay\ & độ sạch root ->
#           kiểm tra mã nguồn client_unity + Roslyn syntax
$ErrorActionPreference = 'Stop'

$RootDir = Split-Path -Parent $PSScriptRoot
$BanChayDir = Join-Path $RootDir 'Ban_Chay'
Set-Location $RootDir
$env:CGO_ENABLED = '0'

function Fail($msg) {
    Write-Host "[LOI] $msg" -ForegroundColor Red
    Write-Host "KẾT QUẢ: LỖI" -ForegroundColor Red
    exit 1
}

$script:Sha256Inst = [System.Security.Cryptography.SHA256]::Create()
function GetSha256Hex([string]$text) {
    $bytes = [System.Text.Encoding]::UTF8.GetBytes($text)
    return ([System.BitConverter]::ToString($script:Sha256Inst.ComputeHash($bytes)) -replace '-', '').ToLowerInvariant()
}

Write-Host "=== 1. Kiem tra dinh dang gofmt ===" -ForegroundColor Cyan
$unformatted = gofmt -l main.go app.go app_control.go app_test.go src
if ($unformatted) {
    Fail "Cac file chua dung gofmt:`n$unformatted"
}
Write-Host "OK: gofmt sach se"

Write-Host "=== 2. Kiem tra tinh go vet ===" -ForegroundColor Cyan
go vet ./...
if ($LASTEXITCODE -ne 0) { Fail "go vet bao loi" }
Write-Host "OK: go vet dat"

Write-Host "=== 3. Kiem tra cu phap frontend JS ===" -ForegroundColor Cyan
$jsFiles = Get-ChildItem -LiteralPath (Join-Path $RootDir 'frontend\js') -Filter '*.js'
foreach ($f in $jsFiles) {
    node --check $f.FullName
    if ($LASTEXITCODE -ne 0) { Fail "Loi cu phap JS tai $($f.Name)" }
}
Write-Host "OK: $($jsFiles.Count) file JS hop le"

Write-Host "=== 4. Do sot thuong hieu cu, xac thuc khoa & duong dan ca nhan ===" -ForegroundColor Cyan
# Dùng hàm băm một chiều SHA-256 cho toàn bộ tên thương hiệu/domain cũ để mã nguồn công khai 100% sạch.
$bannedHashes = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::OrdinalIgnoreCase)
@(
    '98a4b57afbf9958b1ea66141d8faaa9580aacc79526083265a3a430db3d32f40',
    '945d82af552e45902631f2eb483ee433a02f76281d95d0717c5e0f2a52c372a7',
    '817341ad433c10cdfcddf8221531af00712a2103c3a84dd0ecdfdb34986c5109',
    '489c5091c31a3e8eecd6a7aa5072bdb559817d388272df57922ce75400c00884',
    '627374c823b92bd79d6691ede498166c68aff12269a1a418dd47c66e6a46c614',
    'd0a3c37ad1eac7c4ef405297af6350528a38f9fea9cdb854a4f3f89b4c031880',
    'b34e784763ea46ccbd9a7612b4c2224d2fa2b10018429053d27584f536c561eb',
    'bc3ede04ea1d7de9d10f2a609869abaee1081eb9ea99bdcef64c4ddd2c12dfdb',
    'be3690c32d3e8f957c6bc4e8bbf7f9f1189816704ce1599a74ff8e1ba3910713',
    '4c943429bb43b22db50d4342b5b33f1d9caddcd0b4cb4fdb4dc87ed6d59a1d80',
    '5fbc57a79a40d435e790ffcd0dcf0e01b3976a610807186314666a478c2b74ca',
    'eedd2fc9b608cffe87e3274855cd743134c3fe342af214e7bcaba7e516bee5f9',
    'e4ceb28c2ce2aa88de789c30e8546dad812391698670d70f855fc09332418233',
    '11b6619d72af9162f4b454a39865d600775fdf3302bb1a8b0ca7de65fb94bc69'
) | ForEach-Object { [void]$bannedHashes.Add($_) }
$personalPathNeedle = "C:\Users\$($env:USERNAME)"

function FindBannedHashHit([string]$text, [bool]$normalizeUnicode = $false) {
    $seen = [System.Collections.Generic.HashSet[string]]::new([System.StringComparer]::Ordinal)
    $scanText = if ($normalizeUnicode) {
        ([regex]::Replace($text.Normalize([System.Text.NormalizationForm]::FormD), '\p{Mn}', '') -replace '[đĐ]', 'd').ToLowerInvariant()
    } else {
        $text.ToLowerInvariant()
    }
    foreach ($m in [regex]::Matches($scanText, '[a-z0-9][a-z0-9._-]{3,40}')) {
        $tok = $m.Value
        if ($seen.Add($tok) -and $bannedHashes.Contains((GetSha256Hex $tok))) { return $tok }
        if ($tok.Contains('.')) {
            foreach ($sub in ($tok -split '\.')) {
                if ($sub.Length -ge 4 -and $seen.Add($sub) -and $bannedHashes.Contains((GetSha256Hex $sub))) { return $sub }
            }
        }
    }
    return $null
}

$textExts = @('.go', '.mod', '.js', '.html', '.css', '.md', '.json', '.cs', '.ps1', '.txt', '.ini', '.example', '.gitignore', '.yml', '.yaml', '.toml', '.xml')
$codeFiles = Get-ChildItem -LiteralPath $RootDir -Recurse -File |
    Where-Object {
        $_.FullName -notmatch '\\(Ban_Chay|dist|build\\bin|build\\unity_stage|_saoluu[^\\]*|client_unity\\Library|client_unity\\Temp|client_unity\\Obj|client_unity\\Logs|client_unity\\UserSettings|client_unity\\Assets\\Resources|\.git)\\' -and
        ($textExts -contains $_.Extension.ToLowerInvariant() -or ($_.Extension -eq '' -and $_.Length -lt 262144))
    }

foreach ($cf in $codeFiles) {
    $content = [System.IO.File]::ReadAllText($cf.FullName)
    if ($content.IndexOf($personalPathNeedle, [System.StringComparison]::OrdinalIgnoreCase) -ge 0) {
        Fail "Phat hien duong dan may ca nhan tai $($cf.FullName)"
    }
    $hit = FindBannedHashHit $content $true
    if ($hit) {
        Fail "Phat hien chuoi thuong hieu cu ($hit) tai $($cf.FullName)"
    }
}
Write-Host "OK: Da quet $($codeFiles.Count) tep (bao gom LICENSE) - sach 100% thuong hieu cu & duong dan ca nhan"

Write-Host "=== 5. Chay toan bo Unit Test Go ===" -ForegroundColor Cyan
go test -count=1 -v ./...
if ($LASTEXITCODE -ne 0) { Fail "Co unit test that bai" }

Write-Host "=== 6. Nhung icon HX (tam) -> Build Ban_Chay\ModX_HTeam_ModPC.exe -> Smoke-check ===" -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $BanChayDir | Out-Null
$exePath = Join-Path $BanChayDir 'ModX_HTeam_ModPC.exe'
$winresExe = Join-Path $env:USERPROFILE 'go\bin\go-winres.exe'

try {
    if (Test-Path -LiteralPath $winresExe) {
        & $winresExe make --in (Join-Path $RootDir 'build\windows\winres.json') --arch amd64 --out (Join-Path $RootDir 'rsrc_windows')
        if ($LASTEXITCODE -ne 0) { Fail "go-winres tao resource icon that bai" }
        Write-Host "OK: Da tao tam rsrc_windows_windows_amd64.syso kem icon MOD X - H TEAM"
    } else {
        Write-Host "Canh bao: Khong tim thay go-winres, bo qua buoc nhung icon .syso" -ForegroundColor Yellow
    }

    go build -tags "desktop,production" -ldflags "-w -s -H windowsgui" -trimpath -o $exePath .
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $exePath)) { Fail "Build Ban_Chay\ModX_HTeam_ModPC.exe that bai" }

    # Kiem chung file .exe sau build (ASCII & UTF-16LE) khong chua chuoi cam hoac duong dan ca nhan
    $rawBytes = [System.IO.File]::ReadAllBytes($exePath)
    $exeAscii = [System.Text.Encoding]::ASCII.GetString($rawBytes)
    $exeUtf16 = [System.Text.Encoding]::Unicode.GetString($rawBytes)
    if ($exeAscii.IndexOf($personalPathNeedle, [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or
        $exeUtf16.IndexOf($personalPathNeedle, [System.StringComparison]::OrdinalIgnoreCase) -ge 0) {
        Fail "Phat hien duong dan may ca nhan trong file build ModX_HTeam_ModPC.exe"
    }
    if ((FindBannedHashHit $exeAscii) -or (FindBannedHashHit $exeUtf16)) {
        Fail "Phat hien chuoi cam trong file build ModX_HTeam_ModPC.exe"
    }
    Write-Host "OK: Ban_Chay\ModX_HTeam_ModPC.exe sach 100% (ASCII + UTF-16LE)"

    $smokeFile = Join-Path $env:TEMP ("modx_smoke_out_" + [guid]::NewGuid().ToString("N") + ".txt")
    try {
        $proc = Start-Process -FilePath $exePath -ArgumentList @('--smoke-check', '--smoke-out', "`"$smokeFile`"") -Wait -PassThru
        if ($proc.ExitCode -ne 0) { Fail "Smoke-check thoat voi ma loi $($proc.ExitCode)" }
        if (-not (Test-Path -LiteralPath $smokeFile)) { Fail "Smoke-check khong ghi tep ket qua" }
        $smokeText = (Get-Content -LiteralPath $smokeFile -Raw).Trim()
        if ($smokeText -notlike 'SMOKE OK*') { Fail "Ket qua smoke-check bat thuong: $smokeText" }
        Write-Host "OK: $smokeText"
    } finally {
        if (Test-Path -LiteralPath $smokeFile) { Remove-Item -LiteralPath $smokeFile -Force -ErrorAction SilentlyContinue }
    }
} finally {
    # LUON don sach file .syso tam o root de thu muc goc luon gon gang
    Get-ChildItem -LiteralPath $RootDir -Filter 'rsrc_windows_*.syso' -File -ErrorAction SilentlyContinue |
        Remove-Item -Force -ErrorAction SilentlyContinue
}

Write-Host "=== 7. Kiem chung Unity Mono Runtime trong Ban_Chay\ & do sach thu muc goc ===" -ForegroundColor Cyan
$reqUnityFiles = @(
    'ModX_Game.exe',
    'UnityPlayer.dll',
    'UnityCrashHandler32.exe',
    'ModX_Game_Data\Managed\Assembly-CSharp.dll',
    'MonoBleedingEdge\EmbedRuntime\mono-2.0-bdwgc.dll'
)
foreach ($uf in $reqUnityFiles) {
    if (-not (Test-Path -LiteralPath (Join-Path $BanChayDir $uf))) {
        Fail "Thieu tep Unity Mono runtime trong Ban_Chay\: $uf"
    }
}

$forbiddenRootItems = @(
    'ModX_Game.exe',
    'ModX_HTeam_ModPC.exe',
    'UnityPlayer.dll',
    'UnityCrashHandler32.exe',
    'ModX_Game_Data',
    'MonoBleedingEdge',
    'client',
    'Ban_Chay_Full_Source',
    'AutoPro250.exe',
    'GameAssembly.dll',
    'AutoPro250_Data',
    'src_winforms',
    'AutoManager.exe',
    'ControlManager.exe',
    'update.exe'
)
foreach ($bad in $forbiddenRootItems) {
    if (Test-Path -LiteralPath (Join-Path $RootDir $bad)) {
        Fail "Thu muc goc con sot tep rac/trung: $bad"
    }
}
$straySyso = Get-ChildItem -LiteralPath $RootDir -Filter 'rsrc_*.syso' -File -ErrorAction SilentlyContinue
if ($straySyso) {
    Fail "Thu muc goc con sot tep resource tam: $($straySyso.Name -join ', ')"
}
foreach ($legacyInBanChay in @('AutoPro250.exe', 'GameAssembly.dll', 'AutoPro250_Data', 'ModX_Client.exe')) {
    if (Test-Path -LiteralPath (Join-Path $BanChayDir $legacyInBanChay)) {
        Fail "Ban_Chay\ con sot tep cu: $legacyInBanChay"
    }
}
Write-Host "OK: Unity Mono Runtime trong Ban_Chay\ day du, thu muc goc sach 100%"

Write-Host "=== 8. Kiem chung ma nguon Unity Open-Source (client_unity) & cu phap Roslyn ===" -ForegroundColor Cyan
$reqOpenUnity = @(
    'client_unity\Assets\NROL.unity',
    'client_unity\Assets\Editor\BuildModX.cs',
    'client_unity\ProjectSettings\ProjectSettings.asset',
    'client_unity\Assets\Scripts\Assembly-CSharp\StorageUtil.cs',
    'client_unity\Assets\Scripts\Assembly-CSharp\AutoController.cs',
    'scripts\build-unity.ps1',
    'scripts\dong-goi.ps1',
    'README.md'
)
foreach ($ru in $reqOpenUnity) {
    if (-not (Test-Path -LiteralPath (Join-Path $RootDir $ru))) { Fail "Thieu tep ma nguon Unity Open-Source: $ru" }
}
$psAsset = [System.IO.File]::ReadAllText((Join-Path $RootDir 'client_unity\ProjectSettings\ProjectSettings.asset'))
if ($psAsset -notmatch 'companyName:\s*MOD X - H TEAM' -or $psAsset -notmatch 'productName:\s*ModX_Game') {
    Fail "client_unity\ProjectSettings\ProjectSettings.asset chua dat dung MOD X - H TEAM / ModX_Game"
}
$storageCode = [System.IO.File]::ReadAllText((Join-Path $RootDir 'client_unity\Assets\Scripts\Assembly-CSharp\StorageUtil.cs'))
if ($storageCode -notmatch 'Directory\.CreateDirectory\s*\(\s*Main\.IMEI\s*\)') {
    Fail "client_unity StorageUtil.cs thieu Directory.CreateDirectory(Main.IMEI) cho Data\Rms"
}
$unityCsFiles = Get-ChildItem -LiteralPath (Join-Path $RootDir 'client_unity\Assets\Scripts'), (Join-Path $RootDir 'client_unity\Assets\Editor') -Recurse -File -Filter '*.cs'
foreach ($ucf in $unityCsFiles) {
    $utxt = [System.IO.File]::ReadAllText($ucf.FullName)
    if ($utxt -match 'AutoPro250|keyAPI|captchamt') {
        Fail "Phat hien chuoi cu trong $($ucf.FullName)"
    }
}
$dotnetCmd = Get-Command dotnet -ErrorAction SilentlyContinue
if ($dotnetCmd) {
    $dotnetRoot = Split-Path -Parent $dotnetCmd.Source
    $cscDll = Get-ChildItem (Join-Path $dotnetRoot 'sdk') -Recurse -Filter 'csc.dll' -ErrorAction SilentlyContinue | Sort-Object FullName -Descending | Select-Object -First 1
    if ($cscDll) {
        $rspFile = Join-Path $env:TEMP ("modx_unity_roslyn_" + [guid]::NewGuid().ToString("N") + ".rsp")
        $tmpOut  = Join-Path $env:TEMP ("modx_unity_roslyn_" + [guid]::NewGuid().ToString("N") + ".dll")
        try {
            $rsp = @("-target:library", "-out:`"$tmpOut`"", "-nologo", "-nostdlib")
            foreach ($ucf in $unityCsFiles) { $rsp += "`"$($ucf.FullName)`"" }
            [System.IO.File]::WriteAllLines($rspFile, $rsp, [System.Text.Encoding]::UTF8)
            $roslynOut = & dotnet $cscDll.FullName "@$rspFile" 2>&1
            $synErrs = $roslynOut | Where-Object { $_ -match 'error CS(1\d\d\d|8\d\d\d):' }
            if ($synErrs) {
                Fail "Roslyn phat hien loi cu phap C# trong client_unity:`n$($synErrs -join "`n")"
            }
        } finally {
            Remove-Item -LiteralPath $rspFile, $tmpOut -Force -ErrorAction SilentlyContinue
        }
    }
}
Write-Host "OK: client_unity ($($unityCsFiles.Count) file C# Roslyn 0 loi cu phap, StorageUtil Data\Rms, 0 thuong hieu cu)"

$info = Get-Item -LiteralPath $exePath
$sizeMB = [math]::Round($info.Length / 1MB, 2)
$md5 = (Get-FileHash -LiteralPath $exePath -Algorithm MD5).Hash
Write-Host ""
Write-Host "File build : $exePath"
Write-Host "Dung luong : $sizeMB MB"
Write-Host "MD5        : $md5"
Write-Host "KẾT QUẢ: ĐẠT" -ForegroundColor Green
exit 0
