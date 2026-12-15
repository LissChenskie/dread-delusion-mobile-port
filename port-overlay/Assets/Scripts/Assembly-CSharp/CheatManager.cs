using UnityEngine;

public static class CheatManager
{
	private const string SaveDataKey = "dd_enable_debug";

	public static bool AllowCheats { get; private set; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	[UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void OnStartup()
	{
		Initialize();
	}

	private static void UserDataInterface_InitializationCompleted()
	{
		Initialize();
	}

	private static void Initialize()
	{
		AllowCheats = UnityEngine.PlayerPrefs.GetInt(SaveDataKey, 0) != 0;
				UnityEngine.Debug.Log($"[CheatManager] cheats {(AllowCheats ? "enabled" : "disabled")}");
	}
}
