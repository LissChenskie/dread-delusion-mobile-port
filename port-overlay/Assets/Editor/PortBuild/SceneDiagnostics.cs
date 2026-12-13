// Диагностика сцены Starting: поиск MonoBehaviour с битыми string-полями
// (run 49022858010: аллокация 1970302538B при десериализации строки -> OOM в 32-битном Mono-плеере).
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace PortBuild
{
    public static class SceneDiagnostics
    {
        private static string GetPath(Transform t)
        {
            var parts = new List<string>();
            while (t != null)
            {
                parts.Add(t.name);
                t = t.parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        public static void ScanStartingScene()
        {
            var scenePath = "Assets/__Scenes/REGION_Starting.unity";
            Debug.Log("[Diag] opening " + scenePath);
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Debug.Log($"[Diag] opened roots={scene.rootCount} name={scene.name}");

            int total = 0, missing = 0, huge = 0;
            var missingExamples = new List<string>();

            foreach (var root in scene.GetRootGameObjects())
            {
                var comps = root.GetComponentsInChildren<Component>(true);
                foreach (var c in comps)
                {
                    if (c == null)
                    {
                        missing++;
                        if (missingExamples.Count < 15)
                            missingExamples.Add("[null component] on " + GetPath(root.transform));
                        continue;
                    }
                    var mb = c as MonoBehaviour;
                    if (mb == null) continue;
                    total++;

                    var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                    foreach (var f in mb.GetType().GetFields(flags))
                    {
                        if (f.FieldType != typeof(string)) continue;
                        string v;
                        try { v = (string)f.GetValue(mb); }
                        catch (Exception ex)
                        {
                            Debug.LogWarning($"[Diag] field read threw: {mb.GetType().FullName}.{f.Name} on {GetPath(mb.transform)}: {ex.Message}");
                            continue;
                        }
                        if (v != null && v.Length > 100000)
                        {
                            huge++;
                            Debug.LogWarning($"[Diag] HUGE STRING len={v.Length} type={mb.GetType().FullName} field={f.Name} go={GetPath(mb.transform)}");
                        }
                    }
                }
            }

            Debug.Log($"[Diag] SUMMARY totalMono={total} missingComponents={missing} hugeStrings={huge}");
            foreach (var s in missingExamples) Debug.LogWarning("[Diag] missing: " + s);
            Debug.Log("[Diag] done");
        }

        public static void ScanAllAssets()
        {
            var guids = AssetDatabase.FindAssets("t:MonoBehaviour t:ScriptableObject");
            Debug.Log($"[DiagAll] assets to scan: {guids.Length}");
            int huge = 0, loaded = 0, nulls = 0;
            var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
                if (obj == null) { nulls++; continue; }
                loaded++;
                foreach (var f in obj.GetType().GetFields(flags))
                {
                    if (f.FieldType != typeof(string)) continue;
                    string v;
                    try { v = (string)f.GetValue(obj); }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[DiagAll] field read threw: {obj.GetType().FullName}.{f.Name} asset={path}: {ex.Message}");
                        continue;
                    }
                    if (v != null && v.Length > 100000)
                    {
                        huge++;
                        Debug.LogWarning($"[DiagAll] HUGE STRING len={v.Length} type={obj.GetType().FullName} field={f.Name} asset={path}");
                    }
                }
            }
            Debug.Log($"[DiagAll] SUMMARY loaded={loaded} nulls={nulls} hugeStrings={huge}");
            Debug.Log("[DiagAll] done");
        }

        // M1 миграции на UPM: карта (dllGuid:fileID) -> Полное.ИмяТипа для всех MonoBehaviour
        // из прекомпилированных DLL (Plugins/*.dll). Результат: Logs/dll-map.json (артефакт CI).
        public static void DumpDllMap()
        {
            var map = new Dictionary<string, string>();

            void Record(MonoBehaviour mb)
            {
                if (mb == null) return;
                MonoScript ms;
                try { ms = MonoScript.FromMonoBehaviour(mb); }
                catch { return; }
                if (ms == null) return;
                string assetPath;
                try { assetPath = AssetDatabase.GetAssetPath(ms); }
                catch { return; }
                if (string.IsNullOrEmpty(assetPath) || !assetPath.EndsWith(".dll")) return;
                long fid;
                string guid;
                if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out guid, out fid)) return;
                string key = guid + ":" + fid;
                string tn = mb.GetType().FullName;
                string prev;
                if (map.TryGetValue(key, out prev) && prev != tn)
                    Debug.LogWarning($"[DllMap] CONFLICT {key}: {prev} vs {tn}");
                map[key] = tn;
            }

            void ScanGameObject(GameObject go)
            {
                foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>(true))
                    Record(mb);
            }

            // Сцены
            foreach (var g in AssetDatabase.FindAssets("t:Scene"))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                try
                {
                    var sc = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
                    foreach (var root in sc.GetRootGameObjects()) ScanGameObject(root);
                }
                catch (Exception ex) { Debug.LogWarning($"[DllMap] scene {p}: {ex.Message}"); }
            }
            Debug.Log($"[DllMap] after scenes: {map.Count}");

            // Префабы и ассеты
            foreach (var g in AssetDatabase.FindAssets("t:GameObject"))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (go != null) ScanGameObject(go);
            }
            foreach (var g in AssetDatabase.FindAssets("t:MonoBehaviour t:ScriptableObject"))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                var o = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p);
                var mb = o as MonoBehaviour;
                if (mb != null) Record(mb);
                var so = o as ScriptableObject;
                if (so != null)
                {
                    try
                    {
                        var ms = MonoScript.FromScriptableObject(so);
                        if (ms != null)
                        {
                            var ap = AssetDatabase.GetAssetPath(ms);
                            if (!string.IsNullOrEmpty(ap) && ap.EndsWith(".dll")
                                && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out string guid2, out long fid2))
                            {
                                map[guid2 + ":" + fid2] = so.GetType().FullName;
                            }
                        }
                    }
                    catch { }
                }
            }

            var sb = new System.Text.StringBuilder();
            sb.Append("{\"entries\":[");
            bool first = true;
            foreach (var kv in map)
            {
                if (!first) sb.Append(",");
                first = false;
                sb.Append("{\"key\":\"").Append(kv.Key).Append("\",\"type\":\"").Append(kv.Value).Append("\"}");
            }
            sb.Append("]}");
            System.IO.Directory.CreateDirectory("Logs");
            System.IO.File.WriteAllText("Logs/dll-map.json", sb.ToString());
            Debug.Log($"[DllMap] SUMMARY entries={map.Count} written to Logs/dll-map.json");
        }

        public static void DumpCameras()
        {
            var scenePath = "Assets/__Scenes/REGION_Starting.unity";
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            Debug.Log($"[CamDiag] scene={scene.name} roots={scene.rootCount}");
            foreach (var cam in UnityEngine.Object.FindObjectsOfType<Camera>(true))
            {
                var p = cam.transform.position;
                var e = cam.transform.eulerAngles;
                Debug.Log($"[CamDiag] CAM {GetPath(cam.transform)} enabled={cam.enabled} clear={cam.clearFlags} bg={cam.backgroundColor} pos=({p.x:F2},{p.y:F2},{p.z:F2}) rot=({e.x:F1},{e.y:F1},{e.z:F1}) far={cam.farClipPlane} near={cam.nearClipPlane} mask={cam.cullingMask} depth={cam.depth} tag={cam.tag}");
            }
            var brains = UnityEngine.Object.FindObjectsOfType<Cinemachine.CinemachineBrain>(true);
            foreach (var b in brains)
            {
                string active = b.ActiveVirtualCamera != null ? b.ActiveVirtualCamera.Name : "null";
                Debug.Log($"[CamDiag] BRAIN {GetPath(b.transform)} enabled={b.enabled} activeVcam={active} priority={b.Priority}");
            }
            var player = GameObject.Find("Player");
            if (player != null)
            {
                var pp = player.transform.position;
                Debug.Log($"[CamDiag] PLAYER at ({pp.x:F2},{pp.y:F2},{pp.z:F2}) path={GetPath(player.transform)}");
            }
            else
            {
                Debug.Log("[CamDiag] GameObject 'Player' not found by name");
            }
            int lights = 0;
            foreach (var l in UnityEngine.Object.FindObjectsOfType<Light>(true))
                if (l.enabled && l.gameObject.activeInHierarchy) lights++;
            Debug.Log($"[CamDiag] enabled active lights={lights}");
            Debug.Log("[CamDiag] done");
        }

        // M2 миграции: карта Полное.ИмяТипа -> guid пакетного MonoScript (для remap'а YAML).
        public static void DumpPackageMap()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("{\"entries\":[");
            int n = 0;
            foreach (var g in AssetDatabase.FindAssets("t:MonoScript"))
            {
                var p = AssetDatabase.GUIDToAssetPath(g);
                if (!p.StartsWith("Packages/") && !p.Contains("/Library/PackageCache/") && !p.Contains("PackageCache")) continue;
                var ms = AssetDatabase.LoadAssetAtPath<MonoScript>(p);
                if (ms == null) continue;
                var cls = ms.GetClass();
                if (cls == null) continue;
                if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out string guid, out long fid)) continue;
                if (n++ > 0) sb.Append(",");
                sb.Append("{\"type\":\"").Append(cls.FullName).Append("\",\"guid\":\"").Append(guid).Append("\",\"fid\":").Append(fid).Append("}");
            }
            sb.Append("]}");
            System.IO.Directory.CreateDirectory("Logs");
            System.IO.File.WriteAllText("Logs/package-map.json", sb.ToString());
            Debug.Log($"[PkgMap] SUMMARY entries={n} written to Logs/package-map.json");
        }
    }
}
