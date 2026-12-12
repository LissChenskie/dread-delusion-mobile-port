// PortBuild.AndroidBuild — сборка Android APK для Samsung Galaxy A51 (SM-A515F).
// Вызывается из GitHub Actions (game-ci/unity-builder, customBuildMethod).
// База проекта — AssetRipper-экспорт оригинальной Windows-сборки (2.0.0, ScriptContentLevel 3):
// сцены/ассеты настоящие, тела игровых скриптов пока пустые (dummy) — это smoke-сборка.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

namespace PortBuild
{
    public static class AndroidBuild
    {
        private const string AndroidIdentifier = "com.lovelyhellplace.dreaddelusionport";
        private const string ApkFileName = "DreadDelusionPort-smoke.apk";

        public static void BuildSmokeApk()
        {
            // --- PlayerSettings под Android/A51 ---
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, AndroidIdentifier);
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 });
            PlayerSettings.SetManagedStrippingLevel(
                BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

            // Landscape-lock (игра горизонтальная, A51 — 2400x1080)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // --- Сцены smoke-сборки: только точка входа ---
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/__Scenes/DelusionPreBoot.unity", true),
            };

            // --- Сборка ---
            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var outDir = Path.Combine(projectRoot, "build-output");
            Directory.CreateDirectory(outDir);
            var outPath = Path.Combine(outDir, ApkFileName);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/__Scenes/DelusionPreBoot.unity" },
                locationPathName = outPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.Development,
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[PortBuild] result={report.summary.result} size={report.summary.totalSize} errors={report.summary.totalErrors}");
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"Android build failed: {report.summary.result}, errors={report.summary.totalErrors}");
            }
            Debug.Log($"[PortBuild] APK written: {outPath}");
        }
    }
}
