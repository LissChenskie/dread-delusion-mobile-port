using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Порт: минимальная реализация SceneControl (fade + загрузка сцен).
// Поля и сигнатуры сохранены как в дампе; сгенерированные итераторы убраны.
public class DelusionSceneControl : MonoSingleton<DelusionSceneControl>
{
	[SerializeField]
	private Camera dummyCamera;

	private string currentSceneName;

	private List<AsyncOperation> _loadOperations;

	[Header("Scenes")]
	public string mainPlayScene;

	public string bootScene;

	public string menuScene;

	public string audioScene;

	public string debugScene;

	public string creditsScene;

	public string additiveDebugScene;

	[Header("UI Elements")]
	public GameObject rotatingIcon;

	public GameObject loadScreenCanvas;

	public CanvasGroup faderCanvasGroup;

	public GameObject loadingArtwork;

	public float setFadeDuration;

	private bool isFading;

	private bool sceneSwitchDelay;

	public Events.EventSceneSwitch OnSceneSwitch;

	// Последняя Single-загрузка: фейд-ин должен дождаться её окончания (AUDIT-018).
	private AsyncOperation lastSingleLoad;

	public CreditScreenOption creditScreenOption;

	public override void Init()
	{
		_loadOperations = new List<AsyncOperation>();
		Debug.Log($"[SceneControl] Init mainPlayScene='{mainPlayScene}' bootScene='{bootScene}' audioScene='{audioScene}'");
	}

	public void SetDummyCameraActive(bool active)
	{
		if (dummyCamera != null)
		{
			dummyCamera.gameObject.SetActive(active);
		}
	}

	public void BootGame()
	{
		string target = string.IsNullOrEmpty(mainPlayScene) ? "DelusionMain" : mainPlayScene;
		Debug.Log($"[SceneControl] BootGame -> '{target}'");
		StartCoroutine(FadeAndSwitchScenes(target));
	}

	private IEnumerator DelayedAudioAdd()
	{
		yield break;
	}

	public void LoadAdditiveScene(string sceneName)
	{
		EnsureOps();
		var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		if (op != null)
		{
			_loadOperations.Add(op);
			op.completed += OnLoadOperationComplete;
		}
	}

	public void FadeAndLoadScene(string sceneName)
	{
		StartCoroutine(FadeAndSwitchScenes(sceneName));
	}

	private IEnumerator ActivateSceneSwitchDelay()
	{
		sceneSwitchDelay = true;
		yield return null;
		sceneSwitchDelay = false;
	}

	private IEnumerator FadeAndSwitchScenes(string sceneName)
	{
		yield return Fade(1f, FadeDuration());
		lastSingleLoad = null;
		LoadSceneAndSetActive(sceneName);
		// Раньше фейд-ин стартовал сразу, пока сцена ещё грузилась (мигание старой сцены). Ждём с таймаутом.
		float waited = 0f;
		while (lastSingleLoad != null && !lastSingleLoad.isDone && waited < 60f)
		{
			waited += Time.unscaledDeltaTime;
			yield return null;
		}
		if (waited >= 60f)
		{
			Debug.LogWarning($"[SceneControl] load of '{sceneName}' did not finish in 60s, fading in anyway");
		}
		try
		{
			if (OnSceneSwitch != null)
			{
				OnSceneSwitch.Invoke(sceneName);
			}
		}
		catch (System.Exception ex)
		{
			Debug.LogException(ex);
		}
		yield return AfterLoadAndFade();
	}

	public void LoadSceneAndSetActive(string levelName)
	{
		EnsureOps();
		currentSceneName = levelName;
		Debug.Log($"[SceneControl] LoadSceneAndSetActive '{levelName}'");
		var op = SceneManager.LoadSceneAsync(levelName, LoadSceneMode.Single);
		lastSingleLoad = op;
		if (op != null)
		{
			_loadOperations.Add(op);
			op.completed += OnLoadOperationComplete;
		}
	}

	private void OnLoadOperationComplete(AsyncOperation ao)
	{
		if (_loadOperations.Contains(ao))
		{
			_loadOperations.Remove(ao);
			SceneManager.SetActiveScene(SceneManager.GetSceneAt(SceneManager.sceneCount - 1));
			if (currentSceneName == bootScene)
			{
				DelusionManager.Instance.UpdateState(DelusionManager.GameState.PREGAME);
				dummyCamera.gameObject.SetActive(true);
			}
			else
			{
				DelusionManager.Instance.UpdateState(DelusionManager.GameState.RUNNING);
				dummyCamera.gameObject.SetActive(false);
			}
			StartCoroutine(AfterLoadAndFade());
		}
		DelusionManager.Instance.StartGame_AfterLoad();
		Debug.Log("Load Complete.");
	}

	private IEnumerator AfterLoadAndFade()
	{
		yield return Fade(0f, FadeDuration());
	}

	private IEnumerator Fade(float finalAlpha, float fadeDuration)
	{
		if (faderCanvasGroup == null)
		{
			yield break;
		}
		isFading = true;
		float start = faderCanvasGroup.alpha;
		float t = 0f;
		float dur = Mathf.Max(fadeDuration, 0.01f);
		while (t < 1f)
		{
			t += Time.unscaledDeltaTime / dur;
			// Фейдер может быть уничтожен свипом канвасов — не даём корутине загрузки умереть.
			if (faderCanvasGroup == null)
			{
				break;
			}
			try
			{
				faderCanvasGroup.alpha = Mathf.Lerp(start, finalAlpha, Mathf.Clamp01(t));
			}
			catch (MissingReferenceException)
			{
				break;
			}
			yield return null;
		}
		if (faderCanvasGroup != null)
		{
			try
			{
				faderCanvasGroup.alpha = finalAlpha;
			}
			catch (MissingReferenceException)
			{
			}
		}
		isFading = false;
	}

	private float FadeDuration()
	{
		return setFadeDuration > 0f ? setFadeDuration : 0.3f;
	}

	private void EnsureOps()
	{
		if (_loadOperations == null)
		{
			_loadOperations = new List<AsyncOperation>();
		}
	}
}
