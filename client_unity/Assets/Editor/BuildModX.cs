// BuildModX — Trình build 1-Click Windows Mono cho MOD X - H TEAM (Unity 2022.3.62f2).
// Dùng trực tiếp từ Unity Menu: "MOD X - H TEAM -> Build Windows Mono (ModX_Game.exe)"
// Hoặc chạy tự động qua CLI:
//   Unity.exe -batchmode -quit -projectPath client_unity -executeMethod BuildModX.BuildWindowsMono [-buildOutput <path>] [-buildTarget x86|x64]
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

public static class BuildModX
{
    private const string CompanyName = "MOD X - H TEAM";
    private const string ProductName = "ModX_Game";
    private const string AndroidProductName = "MOD X NRO";
    private const string AndroidAppId = "com.modx.hteam.game";
    private const string BundleVersion = "2.0.8";
    private const int AndroidVersionCode = 207;
    private const string DefaultScenePath = "Assets/NROL.unity";

    [MenuItem("MOD X - H TEAM/Build Windows Mono (ModX_Game.exe)")]
    public static void BuildWindowsMono()
    {
        BuildTarget target = ResolveBuildTargetFromArgs(BuildTarget.StandaloneWindows);
        ExecuteBuild(target);
    }

    [MenuItem("MOD X - H TEAM/Build Windows x64 Mono (ModX_Game.exe)")]
    public static void BuildWindowsMono64()
    {
        ExecuteBuild(BuildTarget.StandaloneWindows64);
    }

    [MenuItem("MOD X - H TEAM/Build Android APK (ModX_HTeam_ModAndroid.apk)")]
    public static void BuildAndroidApk()
    {
        ExecuteAndroidBuild();
    }

    private static void ExecuteAndroidBuild()
    {
        string prevProductName = PlayerSettings.productName;
        string prevCompanyName = PlayerSettings.companyName;
        string prevBundleVersion = PlayerSettings.bundleVersion;
        UIOrientation prevOrientation = PlayerSettings.defaultInterfaceOrientation;
        bool prevAutoPortrait = PlayerSettings.allowedAutorotateToPortrait;
        bool prevAutoPortraitDown = PlayerSettings.allowedAutorotateToPortraitUpsideDown;
        bool prevAutoLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeLeft;
        bool prevAutoLandscapeRight = PlayerSettings.allowedAutorotateToLandscapeRight;

        bool buildOk = false;
        string buildMsg = string.Empty;

        try
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string outputPath = ResolveAndroidOutputPath(projectRoot);
            string outputDir = Path.GetDirectoryName(outputPath);

            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            }

            ConfigureAndroidExternalTools();

            string backendArg = GetCliArgValue("-androidBackend");
            bool useMono = string.Equals(backendArg, "mono", StringComparison.OrdinalIgnoreCase);
            ScriptingImplementation backend = useMono ? ScriptingImplementation.Mono2x : ScriptingImplementation.IL2CPP;
            AndroidArchitecture archs = ResolveAndroidArchitectures(useMono);

            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = AndroidProductName;
            PlayerSettings.bundleVersion = BundleVersion;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidAppId);
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, backend);
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Standard_2_0);
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Minimal);
            PlayerSettings.stripEngineCode = false;
            PlayerSettings.gcIncremental = true;
            if (!useMono)
            {
                PlayerSettings.SetIl2CppCompilerConfiguration(BuildTargetGroup.Android, Il2CppCompilerConfiguration.Master);
                PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.Android, Il2CppCodeGeneration.OptimizeSpeed);
            }

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            PlayerSettings.Android.bundleVersionCode = AndroidVersionCode;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.Android.targetArchitectures = archs;
            PlayerSettings.Android.renderOutsideSafeArea = true;
            PlayerSettings.Android.maxAspectRatio = 2.4f;
            PlayerSettings.Android.optimizedFramePacing = false;
            PlayerSettings.Android.blitType = AndroidBlitType.Auto;
            PlayerSettings.SetMobileMTRendering(BuildTargetGroup.Android, true);
            PlayerSettings.Android.useCustomKeystore = false;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3, GraphicsDeviceType.OpenGLES2 });
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

            AssignAndroidIcons();

            string[] scenes = CollectBuildScenes(projectRoot);
            if (scenes.Length == 0)
            {
                buildMsg = "[BuildModX] Không tìm thấy scene nào để build Android (thiếu Assets/NROL.unity).";
                Debug.LogError(buildMsg);
                buildOk = false;
            }
            else
            {
                Debug.Log(string.Format(
                    "[BuildModX] Bắt đầu build Android APK ({0}, Backend={1}, Arch={2}) -> {3}",
                    AndroidAppId,
                    backend,
                    archs,
                    outputPath));

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = outputPath,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                BuildSummary summary = report.summary;

                if (summary.result == BuildResult.Succeeded)
                {
                    buildMsg = string.Format(
                        "[BuildModX] BUILD ANDROID APK THÀNH CÔNG! File: {0} | Dung lượng: {1:0.00} MB | Thời gian: {2:0.1}s",
                        outputPath,
                        summary.totalSize / (1024.0 * 1024.0),
                        summary.totalTime.TotalSeconds);
                    Debug.Log(buildMsg);
                    buildOk = true;
                }
                else
                {
                    buildMsg = string.Format(
                        "[BuildModX] BUILD ANDROID APK THẤT BẠI! Kết quả: {0} | Lỗi: {1} | Cảnh báo: {2}",
                        summary.result,
                        summary.totalErrors,
                        summary.totalWarnings);
                    Debug.LogError(buildMsg);
                    buildOk = false;
                }
            }
        }
        catch (Exception ex)
        {
            buildMsg = "[BuildModX] Ngoại lệ khi build Android APK: " + ex;
            Debug.LogError(buildMsg);
            buildOk = false;
        }
        finally
        {
            // Giữ nguyên ProjectSettings cho bản PC (tu-kiem-tra.ps1 yêu cầu productName = ModX_Game)
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = (string.IsNullOrEmpty(prevProductName) || prevProductName == AndroidProductName) ? ProductName : prevProductName;
            PlayerSettings.bundleVersion = string.IsNullOrEmpty(prevBundleVersion) ? BundleVersion : prevBundleVersion;
            PlayerSettings.defaultInterfaceOrientation = prevOrientation;
            PlayerSettings.allowedAutorotateToPortrait = prevAutoPortrait;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = prevAutoPortraitDown;
            PlayerSettings.allowedAutorotateToLandscapeLeft = prevAutoLandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeRight = prevAutoLandscapeRight;
            AssetDatabase.SaveAssets();
        }
        FinishBuild(buildOk, buildMsg);
    }

    private static string ResolveAndroidOutputPath(string projectRoot)
    {
        string cliOutput = GetCliArgValue("-buildOutput");
        if (!string.IsNullOrEmpty(cliOutput))
        {
            string trimmed = cliOutput.Trim().Trim('"');
            string resolved = Path.IsPathRooted(trimmed)
                ? Path.GetFullPath(trimmed)
                : Path.GetFullPath(Path.Combine(projectRoot, trimmed));
            if (!resolved.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
            {
                resolved = Path.Combine(resolved, "ModX_HTeam_ModAndroid.apk");
            }
            return resolved;
        }
        return Path.GetFullPath(Path.Combine(projectRoot, "..", "dist", "ModX_HTeam_ModAndroid.apk"));
    }

    private static AndroidArchitecture ResolveAndroidArchitectures(bool useMono)
    {
        if (useMono)
        {
            return AndroidArchitecture.ARMv7;
        }
        string archArg = GetCliArgValue("-androidArch");
        if (string.IsNullOrEmpty(archArg) || archArg.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            return AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
        }
        if (archArg.Equals("arm", StringComparison.OrdinalIgnoreCase))
        {
            return AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        }
        if (archArg.Equals("arm64", StringComparison.OrdinalIgnoreCase))
        {
            return AndroidArchitecture.ARM64;
        }
        if (archArg.Equals("armv7", StringComparison.OrdinalIgnoreCase))
        {
            return AndroidArchitecture.ARMv7;
        }
        if (archArg.Equals("x86_64", StringComparison.OrdinalIgnoreCase))
        {
            return AndroidArchitecture.X86_64;
        }
        return AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
    }

    private static void ConfigureAndroidExternalTools()
    {
        try
        {
            string editorDir = Path.GetDirectoryName(EditorApplication.applicationPath);
            string androidPlayer = Path.Combine(editorDir, "Data", "PlaybackEngines", "AndroidPlayer");
            string embeddedJdk = Path.Combine(androidPlayer, "OpenJDK");
            string embeddedSdk = Path.Combine(androidPlayer, "SDK");
            string embeddedNdk = Path.Combine(androidPlayer, "NDK");

            Type extTools = Type.GetType("UnityEditor.Android.AndroidExternalToolsSettings, UnityEditor.Android.Extensions");
            if (extTools == null) return;

            SetPropIfDirExists(extTools, "jdkRootPath", embeddedJdk);
            SetPropIfDirExists(extTools, "sdkRootPath", embeddedSdk);
            SetPropIfDirExists(extTools, "ndkRootPath", embeddedNdk);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[BuildModX] Khong the cau hinh AndroidExternalToolsSettings: " + ex.Message);
        }
    }

    private static void SetPropIfDirExists(Type extTools, string propName, string dirPath)
    {
        if (!Directory.Exists(dirPath)) return;
        PropertyInfo prop = extTools.GetProperty(propName, BindingFlags.Public | BindingFlags.Static);
        if (prop == null || !prop.CanWrite) return;
        string current = prop.GetValue(null, null) as string;
        if (string.IsNullOrEmpty(current) || !Directory.Exists(current))
        {
            prop.SetValue(null, dirPath, null);
            Debug.Log("[BuildModX] Da gan " + propName + " = " + dirPath);
        }
    }

    private static void AssignAndroidIcons()
    {
        try
        {
            Texture2D icon96 = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/AppIcon_Android_96.png");
            if (icon96 == null) return;
            int[] sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Android, IconKind.Any);
            if (sizes == null || sizes.Length == 0) return;
            Texture2D icon72 = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/AppIcon_Android_72.png") ?? icon96;
            Texture2D icon48 = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/AppIcon_Android_48.png") ?? icon72;
            Texture2D icon36 = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icons/AppIcon_Android_36.png") ?? icon48;
            Texture2D[] icons = new Texture2D[sizes.Length];
            for (int i = 0; i < sizes.Length; i++)
            {
                if (sizes[i] <= 36) icons[i] = icon36;
                else if (sizes[i] <= 48) icons[i] = icon48;
                else if (sizes[i] <= 72) icons[i] = icon72;
                else icons[i] = icon96;
            }
            PlayerSettings.SetIcons(NamedBuildTarget.Android, icons, IconKind.Any);
        }
        catch
        {
        }
    }

    private static void ExecuteBuild(BuildTarget buildTarget)
    {
        try
        {
            string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            string outputPath = ResolveOutputPath(projectRoot);
            string outputDir = Path.GetDirectoryName(outputPath);

            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Cấu hình chuẩn MOD X - H TEAM trên nền Unity Mono2x (.NET Standard 2.0)
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = BundleVersion;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone, ScriptingImplementation.Mono2x);
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Standalone, ApiCompatibilityLevel.NET_Standard_2_0);

            string[] scenes = CollectBuildScenes(projectRoot);
            if (scenes.Length == 0)
            {
                string err = "[BuildModX] Không tìm thấy scene nào để build (thiếu Assets/NROL.unity).";
                Debug.LogError(err);
                FinishBuild(false, err);
                return;
            }

            Debug.Log(string.Format(
                "[BuildModX] Bắt đầu build {0} ({1}, Mono2x) -> {2}",
                ProductName,
                buildTarget,
                outputPath));

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = buildTarget,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                string okMsg = string.Format(
                    "[BuildModX] BUILD THÀNH CÔNG! File: {0} | Dung lượng: {1:0.00} MB | Thời gian: {2:0.1}s",
                    outputPath,
                    summary.totalSize / (1024.0 * 1024.0),
                    summary.totalTime.TotalSeconds);
                Debug.Log(okMsg);
                FinishBuild(true, okMsg);
            }
            else
            {
                string failMsg = string.Format(
                    "[BuildModX] BUILD THẤT BẠI! Kết quả: {0} | Lỗi: {1} | Cảnh báo: {2}",
                    summary.result,
                    summary.totalErrors,
                    summary.totalWarnings);
                Debug.LogError(failMsg);
                FinishBuild(false, failMsg);
            }
        }
        catch (Exception ex)
        {
            string exMsg = "[BuildModX] Ngoại lệ khi build: " + ex;
            Debug.LogError(exMsg);
            FinishBuild(false, exMsg);
        }
    }

    private static string ResolveOutputPath(string projectRoot)
    {
        string cliOutput = GetCliArgValue("-buildOutput");
        if (!string.IsNullOrEmpty(cliOutput))
        {
            string trimmed = cliOutput.Trim().Trim('"');
            string resolved = Path.IsPathRooted(trimmed)
                ? Path.GetFullPath(trimmed)
                : Path.GetFullPath(Path.Combine(projectRoot, trimmed));
            if (!resolved.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            {
                resolved = Path.Combine(resolved, ProductName + ".exe");
            }
            return resolved;
        }

        // Mặc định xuất trực tiếp ra ../Ban_Chay/ModX_Game.exe
        return Path.GetFullPath(Path.Combine(projectRoot, "..", "Ban_Chay", ProductName + ".exe"));
    }

    private static BuildTarget ResolveBuildTargetFromArgs(BuildTarget defaultTarget)
    {
        string targetArg = GetCliArgValue("-buildTarget");
        if (string.IsNullOrEmpty(targetArg))
        {
            return defaultTarget;
        }
        if (targetArg.Equals("x64", StringComparison.OrdinalIgnoreCase) ||
            targetArg.Equals("win64", StringComparison.OrdinalIgnoreCase) ||
            targetArg.Equals("StandaloneWindows64", StringComparison.OrdinalIgnoreCase))
        {
            return BuildTarget.StandaloneWindows64;
        }
        if (targetArg.Equals("x86", StringComparison.OrdinalIgnoreCase) ||
            targetArg.Equals("win32", StringComparison.OrdinalIgnoreCase) ||
            targetArg.Equals("StandaloneWindows", StringComparison.OrdinalIgnoreCase))
        {
            return BuildTarget.StandaloneWindows;
        }
        return defaultTarget;
    }

    private static string[] CollectBuildScenes(string projectRoot)
    {
        string defaultFullPath = Path.Combine(projectRoot, DefaultScenePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(defaultFullPath))
        {
            return new[] { DefaultScenePath };
        }

        List<string> enabledScenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene != null && scene.enabled && !string.IsNullOrEmpty(scene.path))
            {
                enabledScenes.Add(scene.path);
            }
        }
        return enabledScenes.ToArray();
    }

    private static string GetCliArgValue(string flagName)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], flagName, StringComparison.OrdinalIgnoreCase))
            {
                string val = args[i + 1];
                if (!string.IsNullOrWhiteSpace(val))
                {
                    return val.Trim();
                }
            }
        }
        return null;
    }

    private static void FinishBuild(bool succeeded, string message)
    {
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(succeeded ? 0 : 1);
            return;
        }

        EditorUtility.DisplayDialog(
            CompanyName + " — Build ModX_Game",
            message,
            "OK");
    }
}
