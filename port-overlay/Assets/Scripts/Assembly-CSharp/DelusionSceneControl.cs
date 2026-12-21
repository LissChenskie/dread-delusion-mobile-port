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
		if (PortFlags.FaithfulBoot)
		{
			// Оригинал (ISIL BootGame): fader=1, аудио-сцена аддитивно, затем (если активна Boot) — меню-сцена.
			EnsureOps();
			if (faderCanvasGroup != null)
			{
				faderCanvasGroup.alpha = 1f;
			}
			if (!string.IsNullOrEmpty(audioScene))
			{
				SceneManager.LoadSceneAsync(audioScene, LoadSceneMode.Additive);
			}
			if (SceneManager.GetActiveScene().name == bootScene && !string.IsNullOrEmpty(menuScene))
			{
				Debug.Log($"[SceneControl] BootGame (original flow) -> menu '{menuScene}' + audio '{audioScene}'");
				LoadSceneAndSetActive(menuScene);
			}
			return;
		}
		string target = string.IsNullOrEmpty(mainPlayScene) ? "DelusionMain" : mainPlayScene;
		Debug.Log($"[SceneControl] BootGame -> '{target}'");
		StartCoroutine(FadeAndSwitchScenes(target));
	}

	// ISIL DelayedAudioAdd: если аудио-сцена ещё не загружена — лог и аддитивная загрузка.
	private IEnumerator DelayedAudioAdd()
	{
		if (!string.IsNullOrEmpty(audioScene) && !SceneManager.GetSceneByName(audioScene).isLoaded)
		{
			Debug.Log("No audio scene loaded");
			SceneManager.LoadSceneAsync(audioScene, LoadSceneMode.Additive);
		}
		yield break;
	}

	public void LoadAdditiveScene(string sceneName)
	{
		// ISIL: сцена грузится, только если имя задано и она ещё не загружена (иначе дубли менеджеров/объектов).
		if (string.IsNullOrEmpty(sceneName) || SceneManager.GetSceneByName(sceneName).isLoaded)
		{
			return;
		}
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
		if (PortFlags.FaithfulBoot)
		{
			// Оригинал (ISIL FadeAndLoadScene): защита от повторов, DeactivateGUI, SCENE_SWITCH, корутина смены сцен.
			if (sceneSwitchDelay)
			{
				return;
			}
			DelusionGUI gui = DelusionGUI.Instance;
			if (gui != null)
			{
				gui.DeactivateGUI();
			}
			sceneSwitchDelay = true;
			StartCoroutine(ActivateSceneSwitchDelay());
			if (!isFading)
			{
				DelusionManager mgr = DelusionManager.Instance;
				if (mgr != null)
				{
					mgr.UpdateState(DelusionManager.GameState.SCENE_SWITCH);
				}
				StartCoroutine(FadeAndSwitchScenes(sceneName));
			}
			return;
		}
		StartCoroutine(FadeAndSwitchScenes(sceneName));
	}

	private IEnumerator ActivateSceneSwitchDelay()
	{
		sceneSwitchDelay = true;
		if (PortFlags.FaithfulBoot)
		{
			// Оригинал: WaitForSecondsRealtime(1) перед снятием защиты от повторной смены сцены.
			yield return new WaitForSecondsRealtime(1f);
		}
		else
		{
			yield return null;
		}
		sceneSwitchDelay = false;
	}

	private IEnumerator FadeAndSwitchScenes(string sceneName)
	{
		if (PortFlags.FaithfulBoot)
		{
			// Оригинал (ISIL FadeAndSwitchScenes): показать загрузочный UI, затемнить, ВЫГРУЗИТЬ активную сцену
			// (меню/игру; Boot с UI остаётся), включить dummyCamera, загрузить новую сцену аддитивно.
			if (rotatingIcon != null) rotatingIcon.SetActive(true);
			if (loadScreenCanvas != null) loadScreenCanvas.SetActive(true);
			if (loadingArtwork != null) loadingArtwork.SetActive(true);
			yield return Fade(1f, FadeDuration());
			Scene active = SceneManager.GetActiveScene();
			if (active.IsValid() && active.isLoaded && active.name != bootScene)
			{
				AsyncOperation unload = SceneManager.UnloadSceneAsync(active);
				if (unload != null)
				{
					yield return unload;
				}
			}
			if (dummyCamera != null)
			{
				dummyCamera.gameObject.SetActive(true);
			}
			LoadSceneAndSetActive(sceneName);
			yield break;
		}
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
		Debug.Log($"[SceneControl] LoadSceneAndSetActive '{levelName}' (faithful={PortFlags.FaithfulBoot})");
		if (PortFlags.FaithfulBoot)
		{
			// Оригинал: перед загрузкой сцены читается сохранение (DelusionSave.Load).
			DelusionSave save = DelusionSave.Instance;
			if (save != null)
			{
				try
				{
					save.Load();
				}
				catch (System.Exception ex)
				{
					Debug.LogException(ex);
				}
			}
		}
		var op = SceneManager.LoadSceneAsync(levelName, PortFlags.FaithfulBoot ? LoadSceneMode.Additive : LoadSceneMode.Single);
		if (op == null)
		{
			Debug.LogError("[SceneControl] Unable to load level " + levelName);
		}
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
			// Порт: оригинал берёт «последнюю сцену по индексу», но рядом аддитивно грузится аудио-сцена — индекс может
			// указать на не загруженную сцену, а исключение здесь обрывало метод до AfterLoadAndFade (fader навсегда = 1,
			// активной оставалась Boot). Ищем только что загруженную сцену по имени; каждый шаг защищён.
			try
			{
				Scene target = SceneManager.GetSceneByName(currentSceneName);
				if (!target.IsValid() || !target.isLoaded)
				{
					target = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
				}
				SceneManager.SetActiveScene(target);
				Debug.Log($"[SceneControl] active scene -> '{target.name}'");
			}
			catch (System.Exception ex)
			{
				Debug.LogError("[SceneControl] SetActiveScene failed: " + ex.Message);
			}
			try
			{
				bool bootNow = currentSceneName == bootScene;
				DelusionManager.Instance.UpdateState(bootNow ? DelusionManager.GameState.PREGAME : DelusionManager.GameState.RUNNING);
				if (dummyCamera != null)
				{
					dummyCamera.gameObject.SetActive(bootNow);
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogError("[SceneControl] state update failed: " + ex.Message);
			}
			StartCoroutine(AfterLoadAndFade());
		}
		try
		{
			DelusionManager.Instance.StartGame_AfterLoad();
		}
		catch (System.Exception ex)
		{
			Debug.LogError("[SceneControl] StartGame_AfterLoad failed: " + ex);
		}
		Debug.Log("Load Complete.");
	}

	private IEnumerator AfterLoadAndFade()
	{
		if (PortFlags.FaithfulBoot)
		{
			// Оригинал (ISIL AfterLoadAndFade): в игровой сцене ждём 1 с и окончания старта игры, затем fade-in,
			// скрытие загрузочного UI и событие OnSceneSwitch.
			DelusionManager mgr = DelusionManager.Instance;
			if (mgr != null && SceneManager.GetActiveScene().name == mainPlayScene)
			{
				yield return new WaitForSeconds(1f);
				float guard = 0f;
				while (mgr != null && mgr.IsWaitingForGameToStart && guard < 60f)
				{
					guard += Time.unscaledDeltaTime;
					yield return null;
				}
			}
			yield return Fade(0f, FadeDuration());
			if (rotatingIcon != null) rotatingIcon.SetActive(false);
			if (loadScreenCanvas != null) loadScreenCanvas.SetActive(false);
			try
			{
				if (OnSceneSwitch != null)
				{
					OnSceneSwitch.Invoke(currentSceneName);
				}
			}
			catch (System.Exception ex)
			{
				Debug.LogException(ex);
			}
			yield break;
		}
		yield return Fade(0f, FadeDuration());
	}

	private IEnumerator Fade(float finalAlpha, float fadeDuration)
	{
		if (faderCanvasGroup == null)
		{
			yield break;
		}
		isFading = true;
		// ISIL Fade: на время затемнения включается загрузочный канвас, а fader блокирует касания (blocksRaycasts).
		if (loadScreenCanvas != null)
		{
			loadScreenCanvas.SetActive(true);
		}
		faderCanvasGroup.blocksRaycasts = true;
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
				// ISIL: по окончании любого фейда касания снова проходят (иначе прозрачный fader глушит меню).
				faderCanvasGroup.blocksRaycasts = false;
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
