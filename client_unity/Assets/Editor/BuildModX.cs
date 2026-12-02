// BuildModX — Trình build 1-Click Windows Mono cho MOD X - H TEAM (Unity 2022.3.62f2).
// Dùng trực tiếp từ Unity Menu: "MOD X - H TEAM -> Build Windows Mono (ModX_Game.exe)"
// Hoặc chạy tự động qua CLI:
//   Unity.exe -batchmode -quit -projectPath client_unity -executeMethod BuildModX.BuildWindowsMono [-buildOutput <path>] [-buildTarget x86|x64]
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildModX
{
    private const string CompanyName = "MOD X - H TEAM";
    private const string ProductName = "ModX_Game";
    private const string BundleVersion = "2.0.0";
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
