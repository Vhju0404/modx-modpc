<#
.SYNOPSIS
    Tu dong tim Unity 2022.3.62f2 va build ModX_Game.exe (Windows Mono) tu client_unity\.
.DESCRIPTION
    Build Unity Mono vao thu muc tam sach build\unity_stage\ModX_Game.exe,
    dong bo runtime sang Ban_Chay\ (KHONG xoa Ban_Chay\Data\ hay Ban_Chay\ModX_HTeam_ModPC.exe),
    sau do don sach build\unity_stage\ va ghi log vao build\unity_build.log.
#>
[CmdletBinding()]
param(
    [string]$UnityPath = "",
    [string]$ProjectPath = "",
    [string]$LogFile = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $ProjectPath = Join-Path $repoRoot "client_unity"
}
if ([string]::IsNullOrWhiteSpace($LogFile)) {
    $LogFile = Join-Path $repoRoot "build\unity_build.log"
}

$logDir = Split-Path -Parent $LogFile
if (-not [string]::IsNullOrWhiteSpace($logDir) -and -not (Test-Path -LiteralPath $logDir)) {
    New-Item -ItemType Directory -Force -Path $logDir | Out-Null
}

function Find-UnityEditor {
    param([string]$PreferredPath)

    if (-not [string]::IsNullOrWhiteSpace($PreferredPath)) {
        if (Test-Path -LiteralPath $PreferredPath) {
            return (Resolve-Path -LiteralPath $PreferredPath).Path
        }
        Write-Warning "Khong tim thay Unity tai duong dan chi dinh: $PreferredPath"
    }

    if (-not [string]::IsNullOrWhiteSpace($env:UNITY_EDITOR_PATH) -and (Test-Path -LiteralPath $env:UNITY_EDITOR_PATH)) {
        return (Resolve-Path -LiteralPath $env:UNITY_EDITOR_PATH).Path
    }

    $candidates = @(
        "D:\Unity\2022.3.62f2\Editor\Unity.exe",
        "D:\Unity\Hub\Editor\2022.3.62f2\Editor\Unity.exe",
        "C:\Program Files\Unity\Hub\Editor\2022.3.62f2\Editor\Unity.exe",
        "D:\Program Files\Unity\Hub\Editor\2022.3.62f2\Editor\Unity.exe",
        (Join-Path $env:LOCALAPPDATA "Unity\Hub\Editor\2022.3.62f2\Editor\Unity.exe")
    )
    foreach ($candidate in $candidates) {
        if (-not [string]::IsNullOrWhiteSpace($candidate) -and (Test-Path -LiteralPath $candidate)) {
            return $candidate
        }
    }

    # Quet cac ban 2022.3.x khac neu da cai trong Unity Hub mac dinh
    foreach ($hubRoot in @("C:\Program Files\Unity\Hub\Editor", "D:\Unity\Hub\Editor", "D:\Program Files\Unity\Hub\Editor")) {
        if (Test-Path -LiteralPath $hubRoot) {
            $other = Get-ChildItem -LiteralPath $hubRoot -Directory -Filter "2022.3.*" -ErrorAction SilentlyContinue |
                Sort-Object Name -Descending |
                ForEach-Object { Join-Path $_.FullName "Editor\Unity.exe" } |
                Where-Object { Test-Path -LiteralPath $_ } |
                Select-Object -First 1
            if ($other) {
                Write-Warning "Chua thay dung ban 2022.3.62f2, thu dung ban cung nhanh: $other"
                return $other
            }
        }
    }

    return $null
}

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "  MOD X - H TEAM | Build Unity Client (ModX_Game.exe Mono)  " -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

if (-not (Test-Path -LiteralPath $ProjectPath)) {
    Write-Error "Khong tim thay thu muc du an Unity: $ProjectPath"
    exit 1
}

$buildScript = Join-Path $ProjectPath "Assets\Editor\BuildModX.cs"
if (-not (Test-Path -LiteralPath $buildScript)) {
    Write-Error "Khong tim thay kich ban build Unity: $buildScript"
    exit 1
}

$unityExe = Find-UnityEditor -PreferredPath $UnityPath
if (-not $unityExe) {
    Write-Host ""
    Write-Host "[CHUA CAI DAT UNITY 2022.3.62f2]" -ForegroundColor Yellow
    Write-Host "May hien chua co Unity Editor 2022.3.62f2 de tu dong build ModX_Game.exe." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Huong dan cai dat nhanh:" -ForegroundColor White
    Write-Host "  1. Tai va cai Unity Hub: https://unity.com/download"
    Write-Host "  2. Trong Unity Hub -> Installs -> Install Editor -> chon dung ban 2022.3.62f2."
    Write-Host "  3. Tich chon module: Windows Build Support (Mono)."
    Write-Host "  4. Sau khi cai xong, chay lai lenh:"
    Write-Host "       powershell -ExecutionPolicy Bypass -File scripts\build-unity.ps1" -ForegroundColor Green
    Write-Host "     Hoac truyen duong dan tuy chinh:"
    Write-Host "       powershell -ExecutionPolicy Bypass -File scripts\build-unity.ps1 -UnityPath `"<duong-dan>\Unity.exe`"" -ForegroundColor Green
    Write-Host "  5. Hoac mo thu muc client_unity\ trong Unity Hub -> menu 'MOD X - H TEAM/Build Windows Mono (ModX_Game.exe)'."
    Write-Host ""
    Write-Host "Luu y: Runtime Unity Mono san co van nam trong thu muc Ban_Chay\ de ban choi game binh thuong." -ForegroundColor DarkGray
    exit 2
}

$stageDir = Join-Path $repoRoot "build\unity_stage"
$stageExe = Join-Path $stageDir "ModX_Game.exe"
$banChayDir = Join-Path $repoRoot "Ban_Chay"
$targetGameExe = Join-Path $banChayDir "ModX_Game.exe"

$runningGame = Get-Process -Name "ModX_Game" -ErrorAction SilentlyContinue | Where-Object {
    $procPath = $null
    try { $procPath = $_.Path } catch {}
    [string]::IsNullOrEmpty($procPath) -or [string]::Equals($procPath, $targetGameExe, [System.StringComparison]::OrdinalIgnoreCase)
}
if ($runningGame) {
    Write-Host "[LOI] Phat hien ModX_Game.exe dang chay (PID: $(($runningGame.Id) -join ', ')). Hay dong toan bo cua so game truoc khi build & dong bo vao Ban_Chay\." -ForegroundColor Red
    exit 3
}

Write-Host "Unity Editor : $unityExe" -ForegroundColor Gray
Write-Host "Unity Project: $ProjectPath" -ForegroundColor Gray
Write-Host "Stage Output : $stageExe" -ForegroundColor Gray
Write-Host "Target Dir   : $banChayDir" -ForegroundColor Gray
Write-Host "Build Log    : $LogFile" -ForegroundColor Gray
Write-Host ""

try {
    if (Test-Path -LiteralPath $stageDir) {
        Remove-Item -LiteralPath $stageDir -Recurse -Force
    }
    New-Item -ItemType Directory -Force -Path $stageDir | Out-Null

    Write-Host "Dang chay Unity batchmode: BuildModX.BuildWindowsMono ..." -ForegroundColor Cyan

    $unityArgs = @(
        "-projectPath", "`"$ProjectPath`"",
        "-quit",
        "-batchmode",
        "-nographics",
        "-executeMethod", "BuildModX.BuildWindowsMono",
        "-buildOutput", "`"$stageExe`"",
        "-logFile", "`"$LogFile`""
    )

    $proc = Start-Process -FilePath $unityExe -ArgumentList $unityArgs -Wait -PassThru
    if ($proc.ExitCode -ne 0) {
        Write-Host ""
        Write-Host "[THAT BAI] Unity batchmode tra ve ma loi $($proc.ExitCode)." -ForegroundColor Red
        if (Test-Path -LiteralPath $LogFile) {
            Write-Host "--- 30 dong cuoi trong $LogFile ---" -ForegroundColor Yellow
            Get-Content -LiteralPath $LogFile -Tail 30
        }
        exit $proc.ExitCode
    }

    if (-not (Test-Path -LiteralPath $stageExe)) {
        Write-Host ""
        Write-Host "[CANH BAO] Unity ket thuc ma 0 nhung chua thay $stageExe." -ForegroundColor Yellow
        Write-Host "Vui long kiem tra log build: $LogFile" -ForegroundColor Yellow
        exit 1
    }

    # Dong bo runtime Unity Mono sang Ban_Chay\ (GIU NGUYEN Ban_Chay\Data\ va Ban_Chay\ModX_HTeam_ModPC.exe)
    Write-Host "Dang dong bo runtime Unity Mono sang Ban_Chay\ ..." -ForegroundColor Cyan
    New-Item -ItemType Directory -Force -Path $banChayDir, (Join-Path $banChayDir "Data"), (Join-Path $banChayDir "Data\Rms"), (Join-Path $banChayDir "Data\Login"), (Join-Path $banChayDir "Backgrounds"), (Join-Path $banChayDir "CaptureScreen") | Out-Null

    foreach ($binFile in @("ModX_Game.exe", "UnityPlayer.dll", "UnityCrashHandler32.exe")) {
        $srcFile = Join-Path $stageDir $binFile
        if (-not (Test-Path -LiteralPath $srcFile)) {
            throw "Thieu tep runtime trong stage: $srcFile"
        }
        Copy-Item -LiteralPath $srcFile -Destination (Join-Path $banChayDir $binFile) -Force
    }

    foreach ($runtimeDir in @("ModX_Game_Data", "MonoBleedingEdge")) {
        $srcDir = Join-Path $stageDir $runtimeDir
        $dstDir = Join-Path $banChayDir $runtimeDir
        if (-not (Test-Path -LiteralPath $srcDir)) {
            throw "Thieu thu muc runtime trong stage: $srcDir"
        }
        if (Test-Path -LiteralPath $dstDir) {
            Remove-Item -LiteralPath $dstDir -Recurse -Force
        }
        Copy-Item -LiteralPath $srcDir -Destination $dstDir -Recurse -Force
    }

    $exeInfo = Get-Item -LiteralPath (Join-Path $banChayDir "ModX_Game.exe")
    $sizeMB = [Math]::Round($exeInfo.Length / 1MB, 2)
    Write-Host ""
    Write-Host "[THANH CONG] Da build & dong bo ModX_Game.exe ($sizeMB MB) vao Ban_Chay\" -ForegroundColor Green
    Write-Host "Duong dan: $($exeInfo.FullName)" -ForegroundColor Green
} finally {
    if (Test-Path -LiteralPath $stageDir) {
        Remove-Item -LiteralPath $stageDir -Recurse -Force -ErrorAction SilentlyContinue
    }
}

exit 0
