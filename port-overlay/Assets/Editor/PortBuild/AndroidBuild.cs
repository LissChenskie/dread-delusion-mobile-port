// PortBuild.AndroidBuild — сборка Android APK для Samsung Galaxy A51 (SM-A515F).
// Вызывается из GitHub Actions (game-ci/unity-builder, customBuildMethod).
// База проекта — AssetRipper-экспорт оригинальной Windows-сборки (2.0.0, ScriptContentLevel 3):
// сцены/ассеты настоящие, тела игровых скриптов пока пустые (dummy) — это smoke-сборка.
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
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
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel34;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
            // Smoke build on Mono: IL2CPP conversion fails on Cpp2IL dummy assemblies
            // ("entry assembly name ''", run 49010414735). Mono bypasses IL2CPP entirely.
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.OpenGLES3 });
            // Disabled: Medium stripping suspected in player OOM (serialized layout mismatch
            // vs editor, garbage string length 1970302538B on Starting load — diag runs clean in Editor).
            PlayerSettings.SetManagedStrippingLevel(
                BuildTargetGroup.Android, ManagedStrippingLevel.Disabled);

            // Landscape-lock (игра горизонтальная, A51 — 2400x1080)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            // --- Сцены smoke-сборки: только точка входа ---
            // В batchmode на свежем проекте AssetDatabase может ещё не видеть сцены
            // (run 48996706684: "is an incorrect path for a scene file") — форсим импорт и поиск.
            // --- Диагностика контейнера: файлы на диске vs AssetDatabase ---
            Debug.Log($"[PortBuild] dataPath={Application.dataPath}");
            try
            {
                var topDirs = Directory.GetDirectories(Application.dataPath);
                Debug.Log($"[PortBuild] Assets subdirs ({topDirs.Length}): " +
                    string.Join(", ", Array.ConvertAll(topDirs, d => Path.GetFileName(d))));
                var scenesDir = Path.Combine(Application.dataPath, "__Scenes");
                Debug.Log($"[PortBuild] __Scenes dir exists: {Directory.Exists(scenesDir)}");
                if (Directory.Exists(scenesDir))
                {
                    var sceneFiles = Directory.GetFiles(scenesDir, "*.unity");
                    Debug.Log($"[PortBuild] .unity files on disk: {sceneFiles.Length} (first: {(sceneFiles.Length > 0 ? Path.GetFileName(sceneFiles[0]) : "none")})");
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] FS diagnostics failed: {ex.Message}");
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var scenePath = "Assets/__Scenes/REGION_Starting.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null
                && File.Exists(Path.Combine(Application.dataPath, "__Scenes/REGION_Starting.unity")))
            {
                Debug.Log("[PortBuild] scene file on disk but not in AssetDatabase — ForceUpdate import");
                AssetDatabase.ImportAsset(scenePath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            }
            var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
            Debug.Log($"[PortBuild] scene '{scenePath}' asset = {(sceneAsset != null ? "FOUND" : "MISSING")}");
            if (sceneAsset == null)
            {
                var found = AssetDatabase.FindAssets("t:SceneAsset");
                Debug.Log($"[PortBuild] SceneAssets in project: {found.Length}");
                foreach (var guid in found)
                {
                    var p = AssetDatabase.GUIDToAssetPath(guid);
                    Debug.Log($"[PortBuild]   scene asset: {p}");
                    if (sceneAsset == null && p.EndsWith("REGION_Starting.unity"))
                    {
                        scenePath = p;
                        sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(p);
                    }
                }
            }
            if (sceneAsset == null)
            {
                throw new Exception($"[PortBuild] REGION_Starting scene not found in AssetDatabase (tried '{scenePath}')");
            }
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true),
            };

            // --- Сборка ---
            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var outDir = Path.Combine(projectRoot, "build-output");
            Directory.CreateDirectory(outDir);
            var outPath = Path.Combine(outDir, ApkFileName);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { scenePath },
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
