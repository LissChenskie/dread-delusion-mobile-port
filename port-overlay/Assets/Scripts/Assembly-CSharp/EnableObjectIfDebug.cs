using UnityEngine;

public class EnableObjectIfDebug : MonoBehaviour
{
	public enum DebugMode
	{
		DebugMode = 0,
		DemoMode = 1,
		AlternateStart = 2
	}

	public DebugMode debugModeToCheck;

	[Header("These objects will be ENABLED:")]
	public GameObject[] debugObjects;

	[Header("These objects will be DISABLED:")]
	public GameObject[] disableObjects;

	private bool hasBeenInitialized;

	private void OnEnable()
	{
		if (!hasBeenInitialized)
				{
					ToggleObjects();
				}
	}

	private void Start()
	{
		ToggleObjects();
	}

	private void ToggleObjects()
	{
		hasBeenInitialized = true;
				// Порт: тестовый APK — Development Build, поэтому isDebugBuild открывал в меню кнопки Test 1/2/3,
				// запускающие DelusionCombatTest вместо кампании. На телефоне отладочные объекты всегда скрыты.
				bool isDebug = UnityEngine.Debug.isDebugBuild && !Application.isMobilePlatform;
				bool shouldEnable = false;
				switch (debugModeToCheck)
				{
					case DebugMode.DebugMode:
						shouldEnable = isDebug;
						break;
					case DebugMode.DemoMode:
						shouldEnable = DemoModeCheck();
						break;
					case DebugMode.AlternateStart:
						shouldEnable = AlternateStartCheck();
						break;
				}
				ActivateObjects(shouldEnable, !shouldEnable);
	}

	private void ActivateObjects(bool isActive, bool disableObjs)
	{
		SetArray(debugObjects, isActive);
				SetArray(disableObjects, disableObjs);
	}
	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null) go.SetActive(isActive);
		}
	}

	private bool DemoModeCheck()
	{
		var save = DelusionSave.Instance;
		bool demo = false;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("demoMode", out demo);
		}
		return demo;
	}

	private bool AlternateStartCheck()
	{
		var save = DelusionSave.Instance;
		bool alt = false;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("alternateStart", out alt);
		}
		return alt;
	}
}
