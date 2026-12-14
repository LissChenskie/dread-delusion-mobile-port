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
            // Medium: повторная проверка после UPM-миграции (OOM был на dummy-сборках).
            PlayerSettings.SetManagedStrippingLevel(
                BuildTargetGroup.Android, ManagedStrippingLevel.Medium);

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
            // Полная игра: все 26 сцен в билде (PreBoot первая — точка входа).
            // Регионы подгружаются аддитивно в рантайме proximity-стримером PortBootstrap.
            var desiredScenes = new[]
            {
                "Assets/__Scenes/DelusionPreBoot.unity",
                "Assets/__Scenes/DelusionBoot.unity",
                "Assets/__Scenes/DelusionMain.unity",
                "Assets/__Scenes/DelusionMenu.unity",
                "Assets/__Scenes/DelusionAudio.unity",
                "Assets/__Scenes/DelusionCredits.unity",
                "Assets/__Scenes/DelusionCombatTest.unity",
                "Assets/__Scenes/REGION_Starting.unity",
                "Assets/__Scenes/REGION_Hallowshire.unity",
                "Assets/__Scenes/REGION_Endless.unity",
                "Assets/__Scenes/REGION_Clockwork.unity",
                "Assets/__Scenes/REGION_Underlands.unity",
                "Assets/__Scenes/REGION_Cradle.unity",
                "Assets/__Scenes/REGION_MushroomIsle.unity",
                "Assets/__Scenes/REGION_ObservatoryIsle.unity",
                "Assets/__Scenes/REGION_DemoIsle.unity",
                "Assets/__Scenes/REGION_WikkanIsle.unity",
                "Assets/__Scenes/REGION_MinesHallow.unity",
                "Assets/__Scenes/REGION_MinesEndless.unity",
                "Assets/__Scenes/REGION_PlayerHouse.unity",
                "Assets/__Scenes/REGION_DungeonEmberian.unity",
                "Assets/__Scenes/REGION_DungeonEndless.unity",
                "Assets/__Scenes/REGION_DesertIsland.unity",
                "Assets/__Scenes/REGION_GodWarIsland.unity",
                "Assets/__Scenes/REGION_CreatureIsland.unity",
                "Assets/__Scenes/REGION_TinyIslands.unity",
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

            // Центры+радиусы REGION-сцен: открываем аддитивно, меряем суммарные bounds рендереров,
            // пишем Resources/PortRegionCenters.json — рантайм-стример грузит регионы по близости к игроку.
            try
            {
                var items = new System.Text.StringBuilder();
                int itemCount = 0;
                foreach (var sp in desiredScenes)
                {
                    string fileName = Path.GetFileNameWithoutExtension(sp);
                    if (!fileName.StartsWith("REGION_") && fileName != "DelusionCombatTest")
                    {
                        continue;
                    }
                    try
                    {
                        // Main уже открыта Single выше — аддитивно поверх неё.
                        var scene = EditorSceneManager.OpenScene(sp, OpenSceneMode.Additive);
                        var agg = new Bounds();
                        bool any = false;
                        foreach (var r in UnityEngine.Object.FindObjectsOfType<Renderer>(true))
                        {
                            if (r.gameObject.scene != scene)
                            {
                                continue;
                            }
                            if (!any)
                            {
                                agg = r.bounds;
                                any = true;
                            }
                            else
                            {
                                agg.Encapsulate(r.bounds);
                            }
                        }
                        if (any)
                        {
                            if (itemCount > 0) items.Append(",");
                            items.Append("{\"scene\":\"").Append(fileName).Append("\",\"cx\":")
                                .Append(agg.center.x.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append(",\"cy\":").Append(agg.center.y.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append(",\"cz\":").Append(agg.center.z.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append(",\"r\":").Append(agg.extents.magnitude.ToString("R", System.Globalization.CultureInfo.InvariantCulture))
                                .Append("}");
                            itemCount++;
                            Debug.Log($"[PortBuild] REGIONCENTER {fileName} center={agg.center} radius={agg.extents.magnitude:F0}");
                        }
                        EditorSceneManager.CloseScene(scene, true);
                    }
                    catch (Exception exScene)
                    {
                        Debug.LogWarning($"[PortBuild] region center scan failed for {sp}: {exScene.Message}");
                    }
                }
                string resDir = Path.Combine(Application.dataPath, "Resources");
                Directory.CreateDirectory(resDir);
                string jsonPath = Path.Combine(resDir, "PortRegionCenters.json");
                File.WriteAllText(jsonPath, "{\"items\":[" + items + "]}");
                AssetDatabase.ImportAsset("Assets/Resources/PortRegionCenters.json");
                Debug.Log($"[PortBuild] region centers written: {itemCount} -> {jsonPath}");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] region center scan failed: {ex.Message}");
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

            // Шейдеры: dummy-шейдеры AssetRipper'а рендерят мусор (чёрные дыры/маджента).
            // Перенацеливаем материалы на настоящий URP Lit/Unlit, текстуры и цвета переносим.
            try
            {
                var lit = Shader.Find("Universal Render Pipeline/Lit");
                var unlit = Shader.Find("Universal Render Pipeline/Unlit");
                int fixedCount = 0, skipped = 0;
                if (lit != null)
                {
                    foreach (var g in AssetDatabase.FindAssets("t:Material"))
                    {
                        var path = AssetDatabase.GUIDToAssetPath(g);
                        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                        if (mat == null) continue;
                        string shName = mat.shader != null ? mat.shader.name : "";
                        if (shName.StartsWith("Universal Render Pipeline/") || shName.StartsWith("Sprites/")
                            || shName.StartsWith("Skybox/") || shName.StartsWith("UI/")
                            || shName.StartsWith("TextMeshPro/") || shName.StartsWith("Hidden/"))
                        {
                            skipped++;
                            continue;
                        }
                        // Unlit для всех: Lit на Vulkan/Mali дорог по фрагментам (FPS 22 даже после calлов);
                        // PSX-стиль игры плоских текстур не страдает, а URP-пайплайн теперь активен (remap починен).
                        var target = unlit != null ? unlit : lit;
                        Texture mainTex = null;
                        if (mat.HasProperty("_MainTex")) mainTex = mat.GetTexture("_MainTex");
                        if (mainTex == null && mat.HasProperty("_BaseMap")) mainTex = mat.GetTexture("_BaseMap");
                        Color baseColor = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
                        mat.shader = target;
                        // Старые ключевые слова dummy-шейдеров ломают компиляцию Lit (маджента) — чистим.
                        mat.shaderKeywords = System.Array.Empty<string>();
                        if (mainTex != null && mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", mainTex);
                        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
                        EditorUtility.SetDirty(mat);
                        fixedCount++;
                    }
                    AssetDatabase.SaveAssets();
                }
                Debug.Log($"[PortBuild] materials retargeted to URP: {fixedCount}, skipped: {skipped}");

                var pipeAsset = AssetDatabase.LoadMainAssetAtPath("Assets/MonoBehaviour/DreadPipeline.asset");
                Debug.Log($"[PortBuild] pipeline asset: {(pipeAsset != null ? pipeAsset.GetType().FullName : "NULL")} lit={(lit != null)} unlit={(unlit != null)}");
                if (pipeAsset != null)
                {
                    var so = new SerializedObject(pipeAsset);
                    var rp = so.FindProperty("m_RenderScale");
                    if (rp != null && rp.floatValue > 0.57f)
                    {
                        rp.floatValue = 0.55f;
                        so.ApplyModifiedProperties();
                        Debug.Log("[PortBuild] URP renderScale set to 0.55 (A51 budget, FPS~21 at 0.6)");
                    }
                    var msaa = so.FindProperty("m_MSAA");
                    if (msaa != null && msaa.intValue != 0)
                    {
                        Debug.Log($"[PortBuild] URP m_MSAA was {msaa.intValue}, setting 0 (off, Mali bandwidth)");
                        msaa.intValue = 0;
                        so.ApplyModifiedProperties();
                    }
                }

                // Тени off + mipmaps ×½ на всех уровнях качества (бюджет A51, см. S46).
                int prevLevel = QualitySettings.GetQualityLevel();
                for (int i = 0; i < QualitySettings.names.Length; i++)
                {
                    QualitySettings.SetQualityLevel(i, false);
                    QualitySettings.shadows = ShadowQuality.Disable;
                }
                QualitySettings.SetQualityLevel(prevLevel, true);
                QualitySettings.globalTextureMipmapLimit = 1;
                Debug.Log("[PortBuild] shadows OFF all levels, globalTextureMipmapLimit=1");
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[PortBuild] material retarget failed: {ex.Message}");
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
