<#
.SYNOPSIS
    Tu dong tim Unity 2022.3.62f2 va build file APK Android (ModX_HTeam_ModAndroid.apk) tu client_unity\.
.DESCRIPTION
    Chay Unity batchmode target Android goi BuildModX.BuildAndroidApk,
    xuat APK ra dist\ModX_HTeam_ModAndroid.apk va ghi log vao build\unity_android_build.log.
    Giu nguyen toan bo file runtime PC trong Ban_Chay\.
#>
[CmdletBinding()]
param(
    [string]$UnityPath = "",
    [string]$ProjectPath = "",
    [string]$OutputApk = "",
    [ValidateSet("il2cpp", "mono")]
    [string]$Backend = "il2cpp",
    [ValidateSet("all", "arm", "arm64", "armv7", "x86_64")]
    [string]$Arch = "all",
    [string]$LogFile = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($ProjectPath)) {
    $ProjectPath = Join-Path $repoRoot "client_unity"
}
if ([string]::IsNullOrWhiteSpace($OutputApk)) {
    $OutputApk = Join-Path $repoRoot "dist\ModX_HTeam_ModAndroid.apk"
}
if ([string]::IsNullOrWhiteSpace($LogFile)) {
    $LogFile = Join-Path $repoRoot "build\unity_android_build.log"
}

foreach ($dirPath in @((Split-Path -Parent $OutputApk), (Split-Path -Parent $LogFile))) {
    if (-not [string]::IsNullOrWhiteSpace($dirPath) -and -not (Test-Path -LiteralPath $dirPath)) {
        New-Item -ItemType Directory -Force -Path $dirPath | Out-Null
    }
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
    return $null
}

Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host "  MOD X - H TEAM | Build Android APK (ModX_HTeam_ModAndroid)  " -ForegroundColor Cyan
Write-Host "==============================================================" -ForegroundColor Cyan

if (-not (Test-Path -LiteralPath $ProjectPath)) {
    Write-Error "Khong tim thay thu muc du an Unity: $ProjectPath"
    exit 1
}

$unityExe = Find-UnityEditor -PreferredPath $UnityPath
if (-not $unityExe) {
    Write-Host "[LOI] Khong tim thay Unity Editor 2022.3.62f2." -ForegroundColor Red
    exit 2
}

$editorDir = Split-Path -Parent $unityExe
$androidPlayer = Join-Path $editorDir "Data\PlaybackEngines\AndroidPlayer"
if (-not (Test-Path -LiteralPath (Join-Path $androidPlayer "UnityEditor.Android.Extensions.dll"))) {
    Write-Host "[LOI] Unity Editor chua cai module Android Build Support tai: $androidPlayer" -ForegroundColor Red
    exit 3
}

Write-Host "Unity Editor : $unityExe" -ForegroundColor Gray
Write-Host "Unity Project: $ProjectPath" -ForegroundColor Gray
Write-Host "Backend/Arch : $Backend / $Arch" -ForegroundColor Gray
Write-Host "Output APK   : $OutputApk" -ForegroundColor Gray
Write-Host "Build Log    : $LogFile" -ForegroundColor Gray
Write-Host ""

$unityArgs = @(
    "-projectPath", "`"$ProjectPath`"",
    "-buildTarget", "Android",
    "-quit",
    "-batchmode",
    "-nographics",
    "-executeMethod", "BuildModX.BuildAndroidApk",
    "-androidBackend", $Backend,
    "-androidArch", $Arch,
    "-buildOutput", "`"$OutputApk`"",
    "-logFile", "`"$LogFile`""
)

Write-Host "Dang chay Unity batchmode: BuildModX.BuildAndroidApk ..." -ForegroundColor Cyan
$proc = Start-Process -FilePath $unityExe -ArgumentList $unityArgs -Wait -PassThru
if ($proc.ExitCode -ne 0) {
    Write-Host ""
    Write-Host "[THAT BAI] Unity batchmode tra ve ma loi $($proc.ExitCode)." -ForegroundColor Red
    if (Test-Path -LiteralPath $LogFile) {
        Write-Host "--- 50 dong cuoi trong $LogFile ---" -ForegroundColor Yellow
        Get-Content -LiteralPath $LogFile -Tail 50
    }
    exit $proc.ExitCode
}

if (-not (Test-Path -LiteralPath $OutputApk)) {
    Write-Host "[LOI] Unity tra ma 0 nhung khong tim thay file APK: $OutputApk" -ForegroundColor Red
    exit 1
}

$apkInfo = Get-Item -LiteralPath $OutputApk
$sizeMB = [Math]::Round($apkInfo.Length / 1MB, 2)
$sha256 = (Get-FileHash -LiteralPath $OutputApk -Algorithm SHA256).Hash
Write-Host ""
Write-Host "[THANH CONG] Da build Android APK: $($apkInfo.FullName)" -ForegroundColor Green
Write-Host "Dung luong : $sizeMB MB" -ForegroundColor Green
Write-Host "SHA-256    : $sha256" -ForegroundColor Green
exit 0
