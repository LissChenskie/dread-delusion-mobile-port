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
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            // IL2CPP again: dummy .exe plugin assemblies are gone after UPM migration (M3),
            // entry-assembly failure of run 49010414735 should not reproduce.
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetGraphicsAPIs(
                BuildTarget.Android,
                new[] { GraphicsDeviceType.Vulkan });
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
            // Boot vertical slice: PreBoot -> Boot -> Main -> Starting (аддитивно в рантайме).
            var desiredScenes = new[]
            {
                "Assets/__Scenes/DelusionPreBoot.unity",
                "Assets/__Scenes/DelusionBoot.unity",
                "Assets/__Scenes/DelusionMain.unity",
                "Assets/__Scenes/REGION_Starting.unity",
            };
            foreach (var sp in desiredScenes)
            {
                var sa = AssetDatabase.LoadAssetAtPath<SceneAsset>(sp);
                Debug.Log($"[PortBuild] scene '{sp}' asset = {(sa != null ? "FOUND" : "MISSING")}");
                if (sa == null)
                {
                    throw new Exception($"[PortBuild] required scene not found in AssetDatabase: '{sp}'");
                }
            }
            // Камера/игрок в Main: дамп в лог билда (куда смотрит камера в плеере).
            try
            {
                EditorSceneManager.OpenScene("Assets/__Scenes/DelusionMain.unity", OpenSceneMode.Single);
                foreach (var cam in UnityEngine.Object.FindObjectsOfType<Camera>(true))
                {
                    var path = cam.gameObject.name;
                    var t = cam.transform.parent;
                    while (t != null) { path = t.name + "/" + path; t = t.parent; }
                    Debug.Log($"[PortBuild] CAM path={path} enabled={cam.enabled} active={cam.gameObject.activeInHierarchy} tag={cam.tag} pos={cam.transform.position} clear={cam.clearFlags}");
                }
                foreach (var b in UnityEngine.Object.FindObjectsOfType<Cinemachine.CinemachineBrain>(true))
                {
                    string active = b.ActiveVirtualCamera != null ? b.ActiveVirtualCamera.Name : "null";
                    Debug.Log($"[PortBuild] BRAIN {b.gameObject.name} enabled={b.enabled} activeVcam={active}");
                }
                var pm = UnityEngine.Object.FindObjectOfType<PlayerMove>();
                Debug.Log($"[PortBuild] PlayerMove in Main: {(pm != null ? pm.gameObject.name + " at " + pm.transform.position : "NOT FOUND")}");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] camera dump failed: {ex.Message}");
            }

            // ActiveInputHandler=Both через SerializedObject (API в 2022.3 нет публичного сеттера).
            try
            {
                var psObj = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/ProjectSettings.asset");
                if (psObj != null)
                {
                    var so = new SerializedObject(psObj);
                    var prop = so.FindProperty("activeInputHandler");
                    if (prop != null)
                    {
                        Debug.Log($"[PortBuild] activeInputHandler was {prop.intValue}, setting 2 (Both)");
                        prop.intValue = 2;
                        so.ApplyModifiedProperties();
                    }
                    else
                    {
                        Debug.LogWarning("[PortBuild] activeInputHandler property not found in ProjectSettings");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] activeInputHandler set failed: {ex.Message}");
            }

            EditorBuildSettings.scenes = System.Array.ConvertAll(
                desiredScenes, p => new EditorBuildSettingsScene(p, true));

            // --- Сборка ---
            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var outDir = Path.Combine(projectRoot, "build-output");
            Directory.CreateDirectory(outDir);
            var outPath = Path.Combine(outDir, ApkFileName);

            var options = new BuildPlayerOptions
            {
                scenes = desiredScenes,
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
