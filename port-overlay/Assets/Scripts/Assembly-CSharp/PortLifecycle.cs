using UnityEngine;

// Порт: минимальная обработка жизненного цикла Android (AUDIT-008).
// Раньше в overlay не было ни OnApplicationPause/Focus, ни реакции на нехватку памяти.
// Класс самостоятельный (не зависит от PortBootstrap) и создаётся до загрузки первой сцены.
public class PortLifecycle : MonoBehaviour
{
	private static PortLifecycle instance;

	private float pauseStartedAt;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Create()
	{
		if (instance != null)
		{
			return;
		}
		var go = new GameObject("PortLifecycle");
		DontDestroyOnLoad(go);
		instance = go.AddComponent<PortLifecycle>();
	}

	private void Awake()
	{
		// Экран не должен гаснуть посреди игры (ввод только касаниями).
		Screen.sleepTimeout = SleepTimeout.NeverSleep;
		Application.lowMemory += OnLowMemory;
		// стек-трейс на каждый Debug.Log дорог в IL2CPP; предупреждения и ошибки остаются
		Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
		if (!Debug.isDebugBuild) Debug.unityLogger.filterLogType = LogType.Warning;
	}

	private void OnDestroy()
	{
		Application.lowMemory -= OnLowMemory;
		if (instance == this)
		{
			instance = null;
		}
	}

	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			pauseStartedAt = Time.realtimeSinceStartup;
			// Тихий дроп звука на время паузы: ОС может не вернуть аудио-фокус сразу.
			AudioListener.pause = true;
			Debug.Log("[Lifecycle] pause");
		}
		else
		{
			AudioListener.pause = false;
			Debug.Log($"[Lifecycle] resume after {Time.realtimeSinceStartup - pauseStartedAt:F1}s");
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		Debug.Log($"[Lifecycle] focus={hasFocus}");
	}

	private void OnLowMemory()
	{
		Debug.LogWarning("[Lifecycle] Application.lowMemory: unloading unused assets");
		Resources.UnloadUnusedAssets();
	}
}
