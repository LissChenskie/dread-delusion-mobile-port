using System;
using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SimpleInputNamespace;

// Порт: загрузка приложения без оригинального меню.
// PreBoot грузит Boot; здесь дожидаемся Boot, запускаем BootGame (-> Main),
// в Main поднимаем тач-UI и аддитивно грузим REGION_Starting.
// Тач — вендорная SimpleInput (MIT, yasirkula/UnitySimpleInput, embedded package):
// два динамических джойстика (слева движение, справа обзор) + кнопки действий.
public class PortBootstrap : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Init()
	{
		// Порт: в сборке без Development подавляем Debug.Log (оставляем Warning/Error) — на мобильном каждое сообщение
		// уходит в logcat и крадёт кадры; в проекте ~750 вызовов Log/LogWarning. Development-сборки пишут всё, как раньше.
		if (!Debug.isDebugBuild)
		{
			Debug.unityLogger.filterLogType = LogType.Warning;
		}
		var go = new GameObject("PortBootstrap");
		DontDestroyOnLoad(go);
		go.AddComponent<PortBootstrap>();
		Debug.Log("[PortBoot] initialized");
	}

	private static void OnAnySrpEndCamera(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam)
	{
		if (cam == PlayerCam)
		{
			playerCamRenders++;
		}
	}

	private static void OnAnyPostRender(Camera cam)
	{
		if (cam == PlayerCam)
		{
			playerCamRenders++;
		}
	}

	private float lastAxesLog;
	private float lastSweep;
	private int framesSinceLog;
	private float fpsTimer;

	// Периодический свип канвасов разрешён только после Main: до этого он сносил
	// LoadingCanvas с фейдером во время BootGame-перехода и убивал корутину загрузки.
	public static bool MainReady;

	// Кэшированная камера игрока для лога camEn (аудит чёрного кадра).
	public static Camera PlayerCam;

	// Диагностика batch11: сколько раз PlayerCamera реально отрендерилась.
	private static int playerCamRenders;
	private float lastCamCensus;

	// Batch34: минимальное HP игрока (полноценный CharacterStats — отдельный этап).
	public static float PlayerHP = 100f;
	private static readonly Vector3 SpawnPos = new Vector3(262.3f, -59.8f, -956.7f);

	// Batch46: DeathRespawn-обработчик — телепорт в сохранённую/стартовую позицию.
	// Вызывается из DelusionStats.ChangeHealth при смерти (canDie).
	public static void HandlePlayerDeath()
	{
		var pm = PlayerMove.instance;
		if (pm != null && pm.controller != null)
		{
			// Валидированная позиция (PortPositionStore): мусор/NaN/вне мира -> стартовая точка.
			Vector3 respawn;
			if (!PortPositionStore.TryLoad(out respawn))
			{
				respawn = SpawnPos;
			}
			PortPositionStore.Teleport(pm, respawn);
			Debug.Log($"[PortBoot] player DIED -> respawn at {respawn}");
		}
		PlayerHP = 100f;
	}

	public static void DamagePlayer(float dmg)
	{
		// Batch47: godMode-чит менеджера полностью отменяет урон.
		var dm = DelusionManager.Instance;
		if (dm != null && dm.godMode)
		{
			Debug.Log("[PortBoot] damage ignored (godMode)");
			return;
		}
		// Batch46: при живом DelusionStats+CharacterStats урон идёт туда (источник правды),
		// иначе — легаси-static PlayerHP (batch34).
		var stats = DelusionStats.Instance;
		if (stats != null && stats.characterStats != null)
		{
			stats.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(dmg)), true, false, true);
			PlayerHP = stats.characterStats.currentHealth;
			Debug.Log($"[PortBoot] player damaged {dmg:F0} hp={PlayerHP:F0} (via DelusionStats)");
			return;
		}
		PlayerHP -= dmg;
		// Batch44: красная вспышка урона через DelusionGUI/HUDFlashScript.
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.FlashRedScreen();
		}
		Debug.Log($"[PortBoot] player damaged {dmg:F0} hp={PlayerHP:F0}");
		if (PlayerHP <= 0f)
		{
			HandlePlayerDeath();
		}
	}

	// Batch23: FP-риг оружия + interact + автосейв.
	private float punchStart = -10f;
	private float lastAttackTap = -10f;
	private float lastSaveTime;
	private Vector3 lastSavedPos = new Vector3(float.NaN, 0f, 0f);
	private static Transform weaponRig;
	// Исходная (авторская) localPosition ItemCamera: раньше после взмаха риг возвращали в Vector3.zero.
	private static Vector3 weaponRigHome;
	private static readonly string[] WeaponNames = { "wpn_ShortSwords", "fbx_wpn_GSwords", "fbx_wpn_Daggers", "fbx_wpn_Bows" };
	private static int weaponIndex;

	// Динамический калллинг: рендереры, выключенные нами (far) / включённые рядом (near).
	private readonly System.Collections.Generic.HashSet<Renderer> cullFar = new System.Collections.Generic.HashSet<Renderer>();
	private readonly System.Collections.Generic.HashSet<Renderer> cullNear = new System.Collections.Generic.HashSet<Renderer>();
	// Переиспользуемые буферы PeriodicCull: без аллокаций списков каждые 2 с.
	private readonly System.Collections.Generic.List<Renderer> cullScratchNear = new System.Collections.Generic.List<Renderer>();
	private readonly System.Collections.Generic.List<Renderer> cullScratchFar = new System.Collections.Generic.List<Renderer>();
	private float lastCull;
	private float lastStream;
	private bool streamInitDone;

	[Serializable]
	private class RegionCenterItem
	{
		public string scene;
		public float cx, cy, cz, r;
	}

	[Serializable]
	private class RegionCenterList
	{
		public RegionCenterItem[] items;
	}

	private readonly System.Collections.Generic.List<RegionCenterItem> regionCenters = new System.Collections.Generic.List<RegionCenterItem>();
	private readonly System.Collections.Generic.Dictionary<string, DreadMasterRegions> sceneToRegion = new System.Collections.Generic.Dictionary<string, DreadMasterRegions>();
	private readonly System.Collections.Generic.HashSet<string> streamedLoaded = new System.Collections.Generic.HashSet<string>();

	private float launchTime;

	private GUIStyle fallbackStyle;

	// Экранный лог (до начала игры): последние важные строки Unity-лога видны на скриншоте — adb не нужен.
	private static readonly System.Collections.Generic.List<string> screenLog = new System.Collections.Generic.List<string>();

	private static readonly object screenLogLock = new object();

	private static string screenLogLast = "";

	private static int screenLogRepeat;

	private string diagLatest = "";

	private bool logVisible = true;

	private GUIStyle logStyle;

	private static void OnLogMessage(string msg, string stack, LogType type)
	{
		if (msg.Contains("Ran out of virtual channels"))
		{
			return;
		}
		bool interesting = type != LogType.Log
			|| msg.StartsWith("[Port") || msg.StartsWith("[SceneControl]") || msg.StartsWith("[DelusionTextFiles]")
			|| msg.StartsWith("ToggleMenuCanvas") || msg.StartsWith("[CINEMATICS]") || msg.StartsWith("DeactivatingMenu");
		if (!interesting)
		{
			return;
		}
		string head = type == LogType.Log ? "" : type.ToString().Substring(0, 1) + ": ";
		string line = head + (msg.Length > 170 ? msg.Substring(0, 170) : msg).Replace("\n", " ").Replace("\r", " ");
		lock (screenLogLock)
		{
			if (line == screenLogLast && screenLog.Count > 0)
			{
				screenLogRepeat++;
				screenLog[screenLog.Count - 1] = line + "  (x" + (screenLogRepeat + 1) + ")";
				return;
			}
			screenLogLast = line;
			screenLogRepeat = 0;
			screenLog.Add(line);
			if (screenLog.Count > 16)
			{
				screenLog.RemoveAt(0);
			}
		}
	}

	private void Awake()
	{
		launchTime = Time.realtimeSinceStartup;
		Application.logMessageReceivedThreaded += OnLogMessage;
		SceneManager.sceneLoaded += OnSceneLoaded;
		// Legacy Input отключён в проекте (только InputSystem) — не даём провайдеру спамить исключениями.
		SimpleInput.TrackUnityInput = false;
		if (GetComponent<SimpleInput>() == null)
		{
			gameObject.AddComponent<SimpleInput>();
		}
	}

	// Аварийный переключатель режима запуска (IMGUI рисуется поверх всего, в т.ч. на чёрном экране).
	// Пока игра не началась (MainReady=false): в режиме FaithfulBoot (оригинальное меню) — кнопка «классический
	// старт», если меню не реагирует; в классическом режиме — кнопка вернуться к оригинальному меню (первые 25 с).
	private void DrawScreenLog(float scale)
	{
		GUI.depth = -1001;
		float bx = 12f * scale;
		float by = Screen.height - 46f * scale;
		if (logStyle == null)
		{
			logStyle = new GUIStyle(GUI.skin.box);
			logStyle.alignment = TextAnchor.UpperLeft;
			logStyle.wordWrap = true;
			logStyle.normal.textColor = Color.white;
			logStyle.padding = new RectOffset(6, 6, 4, 4);
		}
		if (GUI.Button(new Rect(bx, by, 150f * scale, 38f * scale), logVisible ? "Hide log" : "Show log"))
		{
			logVisible = !logVisible;
		}
		if (!logVisible)
		{
			return;
		}
		string text;
		lock (screenLogLock)
		{
			text = string.Join("\n", screenLog.ToArray());
		}
		logStyle.fontSize = Mathf.RoundToInt(10f * scale);
		float w = Screen.width * 0.64f;
		float h = Mathf.Min(Screen.height * 0.5f, 230f * scale);
		GUI.color = new Color(1f, 1f, 1f, 0.92f);
		GUI.Box(new Rect(bx, by - h - 4f * scale, w, h), diagLatest + "\n" + text, logStyle);
		GUI.color = Color.white;
	}

	private GUIStyle fpsStyle;

	private float fpsTime;

	private int fpsFrame;

	private string fpsText = "";

	// Только FPS в углу (отладочный лог и кнопка запасного меню убраны).
	private void OnGUI()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		float now = Time.realtimeSinceStartup;
		if (now - fpsTime >= 0.5f)
		{
			fpsText = Mathf.RoundToInt((Time.frameCount - fpsFrame) / (now - fpsTime)) + " FPS";
			fpsTime = now;
			fpsFrame = Time.frameCount;
		}
		if (fpsStyle == null)
		{
			fpsStyle = new GUIStyle(GUI.skin.label);
		}
		fpsStyle.fontSize = Screen.height / 36;
		GUI.depth = -2000;
		GUI.Label(new Rect(Screen.width * 0.04f, 4f, Screen.width * 0.2f, Screen.height * 0.06f), fpsText, fpsStyle);
	}

	// AUDIT-008: жизненный цикл Android — при сворачивании сбрасываем залипшие стики,
	// при возврате логируем (сейвы появятся с портом DelusionSave).
	private void OnApplicationQuit()
	{
		// Порт: на титульном экране сохранять нечего — иначе свернули/закрыли игру в меню и «пустой» слот получил фантомный сейв.
		var save = DelusionSave.Instance;
		if (save != null && MainReady)
		{
			save.Save();
		}
	}

	private void OnApplicationPause(bool paused)
	{
		Debug.Log($"[PortBoot] OnApplicationPause paused={paused}");
		if (paused)
		{
			PortTouchUI.ResetSticksIfIdle();
			if (MainReady)
			{
				PortPositionStore.TrySave(PlayerMove.instance);
			}
			var save = DelusionSave.Instance;
			if (save != null && MainReady)
			{
				save.Save();
			}
		}
	}

	// Диагностика заглавного экрана (до начала игры): при изменении набора активных канвасов/UI-модуля/сцен —
	// строка [PortDiag]; при каждом касании — что лежит под пальцем (какие UI-объекты и кто обработает клик).
	private float diagNextTime;

	private string diagLastSignature = "";

	private void MenuDiag()
	{
		if (Time.realtimeSinceStartup >= diagNextTime)
		{
			diagNextTime = Time.realtimeSinceStartup + 1f;
			var sb = new System.Text.StringBuilder();
			foreach (var c in FindObjectsOfType<Canvas>())
			{
				if (c.rootCanvas != c || !c.isActiveAndEnabled)
				{
					continue;
				}
				sb.Append(c.gameObject.name).Append('(').Append(c.renderMode);
				if (c.worldCamera != null)
				{
					sb.Append("/cam=").Append(c.worldCamera.name).Append(c.worldCamera.enabled ? "+" : "-");
				}
				sb.Append(",order=").Append(c.sortingOrder).Append(") ");
			}
			var es = EventSystem.current;
			sb.Append("| ES=");
			if (es == null)
			{
				sb.Append("none");
			}
			else
			{
				sb.Append(es.gameObject.name).Append('/').Append(es.currentInputModule != null ? es.currentInputModule.GetType().Name : "noModule");
			}
			sb.Append(" | scenes=");
			for (int i = 0; i < SceneManager.sceneCount; i++)
			{
				Scene sc = SceneManager.GetSceneAt(i);
				sb.Append(sc.name);
				if (sc == SceneManager.GetActiveScene())
				{
					sb.Append('*');
				}
				sb.Append(' ');
			}
			var mgr = DelusionManager.Instance;
			if (mgr != null)
			{
				sb.Append("| state=").Append(mgr.CurrentGameState);
			}
			var scCtl = DelusionSceneControl.Instance;
			sb.Append(" | fader=").Append(scCtl != null && scCtl.faderCanvasGroup != null ? scCtl.faderCanvasGroup.alpha.ToString("0.0") : "n/a");
			var menuObj = FindObjectOfType<DelusionMenu>(true);
			sb.Append(" | title=").Append(menuObj != null && menuObj.titleScreen != null ? (menuObj.titleScreen.activeInHierarchy ? "ON" : "off") : "n/a");
			sb.Append(" | faithful=").Append(PortFlags.FaithfulBoot);
			string sig = sb.ToString();
			diagLatest = sig;
			if (sig != diagLastSignature)
			{
				diagLastSignature = sig;
				Debug.Log("[PortDiag] " + sig);
			}
		}
	#if ENABLE_INPUT_SYSTEM
		var ts = UnityEngine.InputSystem.Touchscreen.current;
		if (ts != null && ts.primaryTouch.press.wasPressedThisFrame)
		{
			Vector2 pos = ts.primaryTouch.position.ReadValue();
			var es2 = EventSystem.current;
			if (es2 == null)
			{
				Debug.Log($"[PortDiag] touch at {pos}: NO EventSystem");
			}
			else
			{
				var results = new System.Collections.Generic.List<RaycastResult>();
				es2.RaycastAll(new PointerEventData(es2) { position = pos }, results);
				var tb = new System.Text.StringBuilder();
				for (int i = 0; i < results.Count && i < 4; i++)
				{
					GameObject handler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(results[i].gameObject);
					tb.Append(results[i].gameObject.name).Append(handler != null ? "[click->" + handler.name + "] " : " ");
				}
				Debug.Log($"[PortDiag] touch at {pos}: hits={results.Count} {tb}");
			}
		}
	#endif
	}

	private void Update()
	{
		if (!MainReady && PortFlags.FaithfulBoot)
		{
			MenuDiag();
		}
		// Batch23: Attack — смена оружия + взмах рига; Interact — рейкаст вперёд.
		if (MainReady)
		{
			PortTouchUI.UpdateContextButtons();
		}
		// Атака/каст/блок идут через DelusionInput -> DelusionPlayerActions (подписки Attack/Spell/Block). Прямые вызовы из
		// этого Update дублировали каждое нажатие (двойной удар/каст/блок), поэтому оставлены только как запасной путь.
		bool legacyCombatInput = DelusionPlayerActions.instance == null;
		if (MainReady)
		{
			if (legacyCombatInput && SimpleInput.GetButtonDown("Attack"))
			{
				// Batch30: тап = взмах + урон рейкастом; дабл-тап = смена оружия (игровой комбат — отдельный этап).
				float now = Time.unscaledTime;
				if (now - lastAttackTap < 0.4f)
				{
					CycleWeapon();
				}
				else
				{
					SwingAttack();
				}
				lastAttackTap = now;
				punchStart = now;
			}
			if (SimpleInput.GetButtonDown("Interact"))
			{
				InteractForward();
			}
			// Batch56: каст экипированного спелла по кнопке CastSpell.
			if (legacyCombatInput && SimpleInput.GetButtonDown("CastSpell"))
			{
				CastEquippedSpell();
			}
			// Batch55: блок оружия по удерживаемой кнопке Block (тач-кнопка появится с вводом).
			var weaponsBlock = legacyCombatInput ? DelusionPlayerWeapons.Instance : null;
			if (weaponsBlock != null)
			{
				if (SimpleInput.GetButtonDown("Block"))
				{
					weaponsBlock.BlockRoot();
				}
				else if (SimpleInput.GetButtonUp("Block"))
				{
					weaponsBlock.BlockCancel();
				}
			}
			float punchT = Time.unscaledTime - punchStart;
			if (weaponRig != null && punchT < 0.22f)
			{
				float k = Mathf.Sin(Mathf.Clamp01(punchT / 0.22f) * Mathf.PI);
				weaponRig.localPosition = weaponRigHome + new Vector3(0f, -0.05f * k, -0.35f * k);
			}
			else if (weaponRig != null && weaponRig.localPosition != weaponRigHome)
			{
				weaponRig.localPosition = weaponRigHome;
			}
		}
		// Автосейв позиции каждые 15с при сдвиге >3м (минимальный прогресс до порта сейвов оригинала).
		if (MainReady && Time.time - lastSaveTime > 15f)
		{
			lastSaveTime = Time.time;
			var pmSave = PlayerMove.instance;
			if (pmSave != null && (float.IsNaN(lastSavedPos.x) || Vector3.Distance(pmSave.transform.position, lastSavedPos) > 3f))
			{
				// Только безопасная позиция (на земле, конечные координаты). В прыжке/падении — повтор через ~1 с,
				// иначе плохая позиция сохранялась бы и восстанавливалась при каждом запуске.
				if (PortPositionStore.TrySave(pmSave))
				{
					lastSavedPos = pmSave.transform.position;
				}
				else
				{
					lastSaveTime = Time.time - 14f;
				}
			}
		}
		framesSinceLog++;
		fpsTimer += Time.unscaledDeltaTime;
		if (MainReady && Time.time - lastSweep > 2f)
		{
			lastSweep = Time.time;
			PortTouchUI.SweepForeignCanvases();
		}
		if (MainReady && Time.time - lastCull > 2f)
		{
			lastCull = Time.time;
			PeriodicCull();
		}
		if (MainReady && Time.time - lastStream > 4f)
		{
			lastStream = Time.time;
			PeriodicStream();
		}
		if (Time.time - lastAxesLog > 2f)
		{
			PortTouchUI.ResetSticksIfIdle();
			float fps = fpsTimer > 0f ? framesSinceLog / fpsTimer : 0f;
			var pm = PlayerMove.instance;
			string pos = pm != null
				? $"player=({pm.transform.position.x:F1},{pm.transform.position.y:F1},{pm.transform.position.z:F1}) grounded={(pm.controller != null && pm.controller.isGrounded)}"
				: "player=NULL";
			string camEn = PlayerCam != null ? $"camEn={PlayerCam.enabled}/act={PlayerCam.gameObject.activeInHierarchy}/renders={playerCamRenders}" : "camEn=NOREF";
			// Census включённых камер (batch11): кто ещё рендерит поверх PlayerCamera.
			if (Time.time - lastCamCensus > 5f)
			{
				lastCamCensus = Time.time;
				var census = new System.Text.StringBuilder();
				int enabledCams = 0;
				foreach (var cc in FindObjectsOfType<Camera>(true))
				{
					if (cc.enabled && cc.gameObject.activeInHierarchy)
					{
						enabledCams++;
						if (enabledCams <= 6)
						{
							census.Append(cc.gameObject.name).Append(":d").Append(cc.depth).Append(" ");
						}
					}
				}
				Debug.Log($"[PortBoot] CAMCENSUS enabledActive={enabledCams} [{census}]");
				// Диагностика битой геометрии: что прямо перед камерой (имя/путь/скейл/bounds).
				if (PlayerCam != null)
				{
					if (Physics.Raycast(PlayerCam.transform.position, PlayerCam.transform.forward, out var hit, 30f))
					{
						var tr = hit.collider.transform;
						var rend = hit.collider.GetComponent<Renderer>();
						string rinfo = rend != null
							? $"rend={rend.GetType().Name} boundsSize={rend.bounds.size} mat={(rend.sharedMaterial != null ? rend.sharedMaterial.name : "NULL")}"
							: "rend=NONE";
						Debug.Log($"[PortBoot] CAMRAY hit '{hit.collider.gameObject.name}' path={GetPath(tr)} dist={hit.distance:F1} scale={tr.lossyScale} {rinfo}");
					}
					else
					{
						Debug.Log("[PortBoot] CAMRAY no hit within 30m");
					}
				}
			}
			Debug.Log($"[PortBoot] axes H={SimpleInput.GetAxis("Horizontal"):F2} V={SimpleInput.GetAxis("Vertical"):F2} LX={SimpleInput.GetAxis("LookX"):F2} LY={SimpleInput.GetAxis("LookY"):F2} FPS={fps:F0} {camEn} {pos}");
			lastAxesLog = Time.time;
			framesSinceLog = 0;
			fpsTimer = 0f;
		}
	}

	private static string GetPath(Transform t)
	{
		var path = t.name;
		var p = t.parent;
		while (p != null)
		{
			path = p.name + "/" + path;
			p = p.parent;
		}
		return path;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Debug.Log($"[PortBoot] scene loaded: {scene.name} ({mode})");
		if (scene.name == "DelusionBoot")
		{
			StartCoroutine(BootRoutine());
			if (PortFlags.FaithfulBoot)
			{
				StartCoroutine(MenuSceneWatchdog());
			}
		}
		else if (scene.name == "DelusionMenu")
		{
			SetupMenuCamera(scene);
		}
		else if (scene.name == "DelusionMain")
		{
			StartCoroutine(MainRoutine());
		}
		else if (scene.name.StartsWith("REGION_") || scene.name == "DelusionCombatTest")
		{
			StartCoroutine(StartingRoutine(scene));
		}
	}

	// Камера меню: CinemachineBrain отключается так же, как в Main. Отдельная камера-очистка гарантирует, что на экране
	// не застынет старый кадр (Options поверх чёрного), даже если камера сцены ничего не выведет.
	private static void SetupMenuCamera(Scene scene)
	{
		foreach (var root in scene.GetRootGameObjects())
		{
			foreach (var cam in root.GetComponentsInChildren<Camera>(true))
			{
				var brain = cam.GetComponent("CinemachineBrain") as Behaviour;
				if (brain != null) brain.enabled = false;
				cam.enabled = true;
			}
		}
		var go = new GameObject("PortMenuClearCamera");
		SceneManager.MoveGameObjectToScene(go, scene);
		var clear = go.AddComponent<Camera>();
		clear.clearFlags = CameraClearFlags.SolidColor;
		clear.backgroundColor = Color.black;
		clear.cullingMask = 0;
		clear.depth = -100;
	}

	// Не зависит от BootRoutine: если тот упал или BootGame не загрузил сцену меню, на экране остаётся
	// MenuCanvas в состоянии из сцены (открыты Options) без фона с городом.
	private IEnumerator MenuSceneWatchdog()
	{
		yield return new WaitForSecondsRealtime(5f);
		var sc = FindObjectOfType<DelusionSceneControl>();
		string menuName = sc != null && !string.IsNullOrEmpty(sc.menuScene) ? sc.menuScene : "DelusionMenu";
		if (MainReady)
		{
			yield break;
		}
		if (!SceneManager.GetSceneByName(menuName).IsValid())
		{
			Debug.LogError($"[PortMenu] '{menuName}' not loaded, loading it (active={SceneManager.GetActiveScene().name}, timeScale={Time.timeScale})");
			var op = SceneManager.LoadSceneAsync(menuName, LoadSceneMode.Additive);
			if (op == null)
			{
				Debug.LogError($"[PortMenu] cannot load '{menuName}'");
				yield break;
			}
		}
		float waited = 0f;
		while (!SceneManager.GetSceneByName(menuName).isLoaded && waited < 30f)
		{
			waited += Time.unscaledDeltaTime;
			yield return null;
		}
		yield return new WaitForSecondsRealtime(1f);
		Scene menuScene = SceneManager.GetSceneByName(menuName);
		var gui = DelusionGUI.Instance;
		if (MainReady || !menuScene.isLoaded || gui == null)
		{
			Debug.LogError($"[PortMenu] title not set up: loaded={menuScene.isLoaded} gui={gui != null}");
			yield break;
		}
		SceneManager.SetActiveScene(menuScene);
		// Только если заглавный экран так и не показан: не сбивать открытую игроком панель.
		var menu = DelusionMenu.Instance;
		if (gui.menuState != DelusionGUI.MenuState.title || (menu != null && menu.activeMenuPanel == DelusionMenu.ActiveMenuPanel.root
			&& menu.titleScreen != null && !menu.titleScreen.activeInHierarchy))
		{
			Debug.LogWarning($"[PortMenu] forcing title screen (state={gui.menuState}, menu={menu != null})");
			gui.Restart();
		}
		ReleaseStuckFader();
	}

	private IEnumerator BootRoutine()
	{
		// Realtime: при timeScale=0 обычный WaitForSeconds не дождётся и BootGame не вызовется.
		yield return new WaitForSecondsRealtime(1.5f);
		// Аудит камер: Boot-камеры (PixelPerfectCamera_UI depth5, DummyCamera) не должны жить в Main.
		foreach (var cam in FindObjectsOfType<Camera>(true))
		{
			// FaithfulBoot: UI-камера Boot (PixelPerfectCamera_UI) нужна оригинальному меню/HUD — не трогаем.
			if (!PortFlags.FaithfulBoot && cam.gameObject.scene.name == "DelusionBoot" && cam.enabled)
			{
				cam.enabled = false;
				Debug.Log($"[PortBoot] disabled Boot camera '{cam.gameObject.name}' depth={cam.depth}");
			}
		}
		EnsureSingleton<DelusionManager>();
		EnsureSingleton<DelusionSceneControl>();
		EnsureSingleton<RegionSceneManager>();
		// Меню Boot-сцены (options/title) после remap'а стало видимым и висит поверх Main —
		// глушим все канвасы Boot-сцены (fade при этом просто станет невидимым).
		foreach (var c in FindObjectsOfType<Canvas>(true))
		{
			// FaithfulBoot: канвасы Boot (меню, HUD, пауза, диалоги) — часть оригинального UI, их не отключаем.
			if (!PortFlags.FaithfulBoot && c.gameObject.scene.name == "DelusionBoot")
			{
				c.enabled = false;
				Debug.Log($"[PortBoot] disabled Boot canvas '{c.gameObject.name}'");
			}
		}
		// Вложенные канвасы (Options) отключением родителя не глушатся — вырубаем корень меню целиком.
		var menu = FindObjectOfType<DelusionMenu>();
		if (menu != null && !PortFlags.FaithfulBoot)
		{
			Debug.Log($"[PortBoot] disabling menu root '{menu.gameObject.name}' path={GetPath(menu.transform)}");
			menu.gameObject.SetActive(false);
		}
		var settings = FindObjectOfType<DelusionSettings>();
		if (settings != null && !PortFlags.FaithfulBoot && (menu == null || settings.gameObject != menu.gameObject))
		{
			Debug.Log($"[PortBoot] disabling settings root '{settings.gameObject.name}'");
			settings.gameObject.SetActive(false);
		}
		// Постобработка Boot-сцены спамит NRE в PostProcessVolume.Update каждый кадр — глушим сразу.
		try
		{
			int pp = 0;
			foreach (var v in FindObjectsOfType<UnityEngine.Rendering.PostProcessing.PostProcessVolume>(true))
			{
				if (v.enabled) { v.enabled = false; pp++; }
			}
			// Аудит чёрного кадра: legacy PostProcessLayer на камере при битом PostProcessManager
			// (NRE-спам в логе) может затирать финальный кадр в чёрный — глушим слои везде.
			foreach (var layer in FindObjectsOfType<UnityEngine.Rendering.PostProcessing.PostProcessLayer>(true))
			{
				if (layer.enabled) { layer.enabled = false; pp++; }
			}
			// URP Volume не трогаем (амбиент сцены), глушим только legacy PostProcessVolume.
			Debug.Log($"[PortBoot] Boot post-processing disabled on {pp} components");
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] Boot post disable failed: {ex.Message}");
		}
		// Вложенный канвас OptionsRoot переживает отключение родительских канвасов — вырубаем по имени.
		foreach (var tr in FindObjectsOfType<Transform>(true))
		{
			if (!PortFlags.FaithfulBoot && tr.name.IndexOf("Option", System.StringComparison.OrdinalIgnoreCase) >= 0
				&& tr.GetComponentInParent<Canvas>() != null)
			{
				Debug.Log($"[PortBoot] disabling options object '{GetPath(tr)}'");
				tr.gameObject.SetActive(false);
			}
		}
		#if ENABLE_INPUT_SYSTEM
		if (PortFlags.FaithfulBoot)
		{
			// Меню оригинала рассчитано на мышь/геймпад: даём UI-модулю Boot стандартные действия
			// Input System (Point/Click/Navigate/Submit с поддержкой Touchscreen), чтобы кнопки меню жали пальцем.
			foreach (var uiModule in FindObjectsOfType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>(true))
			{
				try
				{
					uiModule.AssignDefaultActions();
					Debug.Log($"[PortBoot] UI module '{uiModule.gameObject.name}': default actions assigned (touch-capable)");
				}
				catch (Exception ex)
				{
					Debug.LogWarning($"[PortBoot] AssignDefaultActions failed: {ex.Message}");
				}
			}
		}
		#endif
		var sc = DelusionSceneControl.Instance;
		if (sc != null)
		{
			Debug.Log("[PortBoot] calling BootGame");
			sc.BootGame();
			if (PortFlags.FaithfulBoot)
			{
				StartCoroutine(TitleGuard());
			}
			}
		else
		{
			Debug.LogWarning("[PortBoot] DelusionSceneControl.Instance is null after ensure");
		}
	}

	// Страж заглавного экрана (FaithfulBoot). Если в сцене Boot видны только «Options» (их включённое по умолчанию
	// состояние), значит ActivateMenu/Restart не отработали. Страж ждёт загрузки сцены меню, проверяет Title_Root и,
	// если он не показан, пишет причину в лог и принудительно показывает заглавный экран.
	private IEnumerator TitleGuard()
	{
		var sc = DelusionSceneControl.Instance;
		string menuName = sc != null && !string.IsNullOrEmpty(sc.menuScene) ? sc.menuScene : "DelusionMenu";
		float waited = 0f;
		while (waited < 20f && !SceneManager.GetSceneByName(menuName).isLoaded)
		{
			waited += Time.unscaledDeltaTime;
			yield return null;
		}
		if (!SceneManager.GetSceneByName(menuName).isLoaded)
		{
			Debug.LogError($"[PortGuard] menu scene '{menuName}' NOT loaded after 20s (active scene: {SceneManager.GetActiveScene().name}) -> forcing load");
			if (sc != null)
			{
				sc.LoadSceneAndSetActive(menuName);
			}
			waited = 0f;
			while (waited < 20f && !SceneManager.GetSceneByName(menuName).isLoaded)
			{
				waited += Time.unscaledDeltaTime;
				yield return null;
			}
		}
		Debug.Log($"[PortGuard] menu scene loaded={SceneManager.GetSceneByName(menuName).isLoaded}");
		yield return new WaitForSecondsRealtime(3f);
		// 1) Активная сцена должна быть сценой меню (освещение/скайбокс берутся из активной сцены).
		try
		{
			Scene menuScn = SceneManager.GetSceneByName(menuName);
			if (menuScn.IsValid() && menuScn.isLoaded && SceneManager.GetActiveScene() != menuScn)
			{
				SceneManager.SetActiveScene(menuScn);
				Debug.LogWarning($"[PortGuard] active scene was not the menu -> set '{menuName}'");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PortGuard] SetActiveScene threw: " + ex.Message);
		}
		// 2) У EventSystem должен быть рабочий input-модуль (иначе кнопки меню не получают касаний).
		try
		{
			var esNow = EventSystem.current;
			if (esNow != null && esNow.currentInputModule == null)
			{
		#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
				var ism = esNow.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
				if (ism == null)
				{
					ism = esNow.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
				}
				ism.enabled = true;
				ism.AssignDefaultActions();
		#else
				var std = esNow.GetComponent<StandaloneInputModule>();
				if (std == null)
				{
					std = esNow.gameObject.AddComponent<StandaloneInputModule>();
				}
				std.enabled = true;
		#endif
				Debug.LogWarning("[PortGuard] EventSystem had no input module -> repaired");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[PortGuard] module repair threw: " + ex.Message);
		}
		for (int attempt = 1; attempt <= 3 && !MainReady; attempt++)
		{
			yield return new WaitForSecondsRealtime(2f);
			if (MainReady)
			{
				yield break;
			}
			var dm = FindObjectOfType<DelusionMenu>(true);
			var gui = DelusionGUI.Instance;
			bool titleShown = dm != null && dm.titleScreen != null && dm.titleScreen.activeInHierarchy;
			if (titleShown)
			{
				Debug.Log($"[PortGuard] title screen is visible (attempt {attempt})");
				ReleaseStuckFader();
				yield break;
			}
			Debug.LogError($"[PortGuard] title NOT visible (attempt {attempt}): DelusionMenu={(dm != null)} DelusionGUI={(gui != null)} " +
				$"EventSystem={(EventSystem.current != null)} menuState={(gui != null ? gui.menuState.ToString() : "n/a")} " +
				$"menuCanvasActive={(gui != null && gui.menuCanvas != null && gui.menuCanvas.activeInHierarchy)}");
			ReleaseStuckFader();
			if (EventSystem.current == null)
			{
				// Без EventSystem падает ActivateMenu -> DisableAllPanels -> ClearSelectedObject (NRE) и заглавный экран не включается.
				var esGo = new GameObject("PortGuardEventSystem");
				DontDestroyOnLoad(esGo);
				esGo.AddComponent<EventSystem>();
	#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
				var mod = esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
				mod.AssignDefaultActions();
	#else
				esGo.AddComponent<StandaloneInputModule>();
	#endif
				Debug.LogWarning("[PortGuard] EventSystem was missing -> created one");
			}
			try
			{
				if (gui != null)
				{
					gui.Restart();
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("[PortGuard] DelusionGUI.Restart threw: " + ex);
				// Ручной показ: выключить все панели и включить Title_Root.
				try
				{
					if (dm != null)
					{
						dm.DisableAllPanels();
					}
				}
				catch (Exception ex2)
				{
					Debug.LogWarning("[PortGuard] DisableAllPanels threw: " + ex2.Message);
				}
				if (gui != null)
				{
					gui.menuState = DelusionGUI.MenuState.title;
					if (gui.menuCanvas != null)
					{
						gui.menuCanvas.SetActive(true);
					}
				}
				if (dm != null && dm.titleScreen != null)
				{
					dm.titleScreen.SetActive(true);
				}
			}
		}
	}

	// Если fade-in заглавной сцены не отработал (fader навсегда = 1), снимаем чёрную заливку и загрузочный UI.
	private static void ReleaseStuckFader()
	{
		var sc = DelusionSceneControl.Instance;
		if (sc == null)
		{
			return;
		}
		if (sc.faderCanvasGroup != null && sc.faderCanvasGroup.alpha > 0.9f)
		{
			sc.faderCanvasGroup.alpha = 0f;
			Debug.LogWarning("[PortGuard] fader was stuck at 1 -> released");
		}
		if (sc.rotatingIcon != null) sc.rotatingIcon.SetActive(false);
		if (sc.loadScreenCanvas != null) sc.loadScreenCanvas.SetActive(false);
	}

	private IEnumerator MainRoutine()
	{
		// Экран загрузки и удержание игрока до появления пола (PortWorldLoading).
		var loading = GetComponent<PortWorldLoading>();
		if (loading != null) Destroy(loading);
		gameObject.AddComponent<PortWorldLoading>();
		yield return new WaitForSeconds(1.0f);
		// В Main активны несколько камер (PlayerCamera + AirshipCamera и др.) —
		// Unity рисует последнюю по глубине, поверх оказывается обзорная AirshipCamera.
		// Оставляем только PlayerCamera игрока.
		foreach (var cam in FindObjectsOfType<Camera>(true))
		{
			var path = cam.gameObject.name;
			var t = cam.transform.parent;
			while (t != null) { path = t.name + "/" + path; t = t.parent; }
			bool isPlayerCam = cam.gameObject.name == "PlayerCamera" && path.Contains("DreadPlayer");
			if (isPlayerCam)
			{
				cam.enabled = true;
				PlayerCam = cam;
				cam.depth = 10;
				Camera.onPostRender += OnAnyPostRender;
				// Camera.onPostRender в URP не вызывается — считаем кадры через RenderPipelineManager.
				UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= OnAnySrpEndCamera;
				UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += OnAnySrpEndCamera;
				Debug.Log($"[PortBoot] player camera kept: {path} pos={cam.transform.position}");
			}
			else if (cam.enabled && !(PortFlags.FaithfulBoot && cam.gameObject.scene.name == "DelusionBoot"))
			{
				cam.enabled = false;
				Debug.Log($"[PortBoot] disabled camera: {path}");
			}
		}
		// Аудит чёрного кадра (batch9: куб невидим, SRP активен): CinemachineBrain без активной
		// vcam (логика в dummy пустая) может отключать PlayerCamera каждый кадр — глушим все brain'ы.
		try
		{
			int brains = 0;
			foreach (var brain in FindObjectsOfType<Cinemachine.CinemachineBrain>(true))
			{
				if (brain.enabled)
				{
					brain.enabled = false;
					brains++;
					Debug.Log($"[PortBoot] disabled CinemachineBrain on '{brain.gameObject.name}' path={GetPath(brain.transform)} activeVcam={(brain.ActiveVirtualCamera != null ? brain.ActiveVirtualCamera.Name : "null")}");
				}
			}
			Debug.Log($"[PortBoot] CinemachineBrains disabled: {brains}");
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] brain disable failed: {ex.Message}");
		}
		// FP-риг (batch23): авторские позы ригов верны — оффсет batch19 убран.
		// Оставляем активным только wpn_ShortSwords: potionDrink_AllDrinks («шприц» по центру)
		// в оригинале включается анимацией питья, у нас аниматор без скриптов — гасим его и прочие не-оружия.
		try
		{
			if (PlayerCam != null)
			{
				var itemCam = PlayerCam.transform.Find("ItemCamera");
				if (itemCam != null)
				{
					InitWeaponRig(itemCam);
					// Восстановление позиции из сейва (batch23, минимальный прогресс).
					var pmRestore = PlayerMove.instance;
					Vector3 savedPos;
					if (pmRestore != null && pmRestore.controller != null && PortPositionStore.TryLoad(out savedPos))
					{
						PortPositionStore.Teleport(pmRestore, savedPos);
						lastSavedPos = savedPos;
						Debug.Log($"[PortBoot] player position restored from save: {savedPos}");
					}
				}
				else
				{
					Debug.LogWarning("[PortBoot] ItemCamera rig not found under PlayerCamera");
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] item rig init failed: {ex.Message}");
		}
		// Диагностика чёрного кадра: состояние камеры игрока, свет, фейдер.
		try
		{
			var pmCam = PlayerMove.instance;
			if (pmCam != null)
			{
				var parts = pmCam.GetComponentsInChildren<Camera>(true);
				foreach (var c in parts)
				{
					if (c.gameObject.name == "PlayerCamera")
					{
						Debug.Log($"[PortBoot] CAMERA en={c.enabled} depth={c.depth} near={c.nearClipPlane} far={c.farClipPlane} clear={c.clearFlags} bg={c.backgroundColor} mask={c.cullingMask} rect={c.rect} euler={c.transform.eulerAngles} pos={c.transform.position}");
						Debug.Log($"[PortBoot] CAMERA fov={c.fieldOfView} fwd={c.transform.forward} skyboxMat={(RenderSettings.skybox != null ? RenderSettings.skybox.shader.name : "NULL")}");
						var compNames = new System.Text.StringBuilder();
						foreach (var comp in c.GetComponents<Component>())
						{
							compNames.Append(comp != null ? comp.GetType().Name : "MISSING").Append(";");
						}
						Debug.Log($"[PortBoot] CAMERA components: {compNames}");
						Debug.Log($"[PortBoot] AMBIENT mode={RenderSettings.ambientMode} skyColor={RenderSettings.ambientSkyColor} equ={RenderSettings.ambientEquatorColor} gnd={RenderSettings.ambientGroundColor} intensity={RenderSettings.ambientIntensity}");
						// Batch16: форсированный SolidColor снят (world рендерится, шейдеры неба
						// заменяет AndroidBuild); оставляем исходный Skybox-clear камеры.
					}
				}
			}
			int lights = 0;
			foreach (var l in FindObjectsOfType<Light>(true))
			{
				if (l.enabled) lights++;
			}
			Debug.Log($"[PortBoot] enabled Lights in Main: {lights}");
			// Образцы материалов ближних рендереров: чем рендерит мир на самом деле.
			if (pmCam != null)
			{
				int shown = 0;
				foreach (var r in FindObjectsOfType<Renderer>(true))
				{
					if (!r.enabled || shown >= 6)
					{
						continue;
					}
					float d = Vector3.Distance(r.bounds.ClosestPoint(pmCam.transform.position), pmCam.transform.position);
					if (d > 60f)
					{
						continue;
					}
					var m = r.sharedMaterial;
					string mn = m != null ? m.name : "NULL";
					string sn = m != null && m.shader != null ? m.shader.name : "NULL";
					bool hasBase = m != null && m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null;
					bool hasMain = m != null && m.HasProperty("_MainTex") && m.GetTexture("_MainTex") != null;
					Color bc = m != null && m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : new Color(-1, -1, -1, -1);
					Debug.Log($"[PortBoot] NEAR-REND '{r.gameObject.name}' dist={d:F0} mat={mn} shader={sn} baseMap={hasBase} mainTex={hasMain} baseColor={bc}");
					shown++;
				}
				Debug.Log($"[PortBoot] NEAR-REND shown={shown}");
			}
			// Batch16: тест-куб снят (world рендерится с batch15), SRP-лог оставлен.
			try
			{
				var srp = UnityEngine.Rendering.RenderPipelineManager.currentPipeline;
				Debug.Log($"[PortBoot] SRP current={(srp != null ? srp.GetType().FullName : "BUILT-IN (null)")}");
			}
			catch (Exception exCube)
			{
				Debug.LogWarning($"[PortBoot] SRP log failed: {exCube.Message}");
			}
			var scDiag = DelusionSceneControl.Instance;
			if (scDiag != null && scDiag.faderCanvasGroup != null)
			{
				Debug.Log($"[PortBoot] fader alpha BEFORE={scDiag.faderCanvasGroup.alpha} active={scDiag.faderCanvasGroup.gameObject.activeInHierarchy}");
				scDiag.faderCanvasGroup.alpha = 0f;
				Debug.Log("[PortBoot] fader alpha forced to 0");
			}
			else
			{
				Debug.Log("[PortBoot] faderCanvasGroup is null/destroyed");
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] camera diag failed: {ex.Message}");
		}
		// Main-сцена содержит ВЕСЬ мир ([DELUSION WORLD] со всеми регионами) —
		// дальние регионы не рендерим (FPS 3-9 на A51), оставляем окрестность спауна.
		try
		{
			var world = GameObject.Find("[DELUSION WORLD]");
			var pm = PlayerMove.instance;
			if (world != null && pm != null)
			{
				Vector3 playerPos = pm.transform.position;
				// Корни мира НЕ деактивируем (коллайдеры/логика должны жить везде) —
				// только лог для карты стриминга; видимость режет по-рендерерный калллинг ниже.
				int farCount = 0, nearCount = 0;
				foreach (Transform child in world.transform)
				{
					if (!child.gameObject.activeSelf)
					{
						continue;
					}
					var rends = child.GetComponentsInChildren<Renderer>(true);
					if (rends.Length == 0)
					{
						nearCount++;
						continue;
					}
					var bounds = rends[0].bounds;
					for (int i = 1; i < rends.Length; i++)
					{
						bounds.Encapsulate(rends[i].bounds);
					}
					float dist = Vector3.Distance(bounds.center, playerPos);
					Debug.Log($"[PortBoot] world child '{child.name}' center={bounds.center} radius={bounds.extents.magnitude:F0} dist={dist:F0} renderers={rends.Length}");
					if (dist > 250f)
					{
						farCount++;
					}
					else
					{
						nearCount++;
					}
				}
				Debug.Log($"[PortBoot] world children scan: far={farCount} near={nearCount} (no deactivation)");
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] world cull failed: {ex.Message}");
		}
		// Глушим все чужие канвасы (Boot-остатки DDOL + меню Main): панель опций жила
		// во вложенном канвасе и переживала отключение родителей.
		PortTouchUI.SweepForeignCanvases();
		// По-рендерерный калллинг дальних объектов Main (FPS на A51) с регистрацией для динамики.
		try
		{
			RegisterCull(default(Scene), false);
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] renderer cull failed: {ex.Message}");
		}
		// Постобработка оригинала (Bloom/DoF/MotionBlur через Volume) на Mali жрёт FPS — глушим.
		try
		{
			int pp = 0;
			foreach (var cam in FindObjectsOfType<Camera>(true))
			{
				var uacd = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
				if (uacd != null && uacd.enabled)
				{
					uacd.renderPostProcessing = false;
					pp++;
				}
			}
			foreach (var v in FindObjectsOfType<UnityEngine.Rendering.PostProcessing.PostProcessVolume>(true))
			{
				if (v.enabled)
				{
					v.enabled = false;
					pp++;
				}
			}
			foreach (var layer in FindObjectsOfType<UnityEngine.Rendering.PostProcessing.PostProcessLayer>(true))
			{
				if (layer.enabled)
				{
					layer.enabled = false;
					pp++;
				}
			}
			// URP Volume НЕ глушим: там может жить амбиентный свет сцены (batch6: мир стал чёрным).
			Debug.Log($"[PortBoot] post-processing disabled on {pp} components (URP Volume kept)");
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] post disable failed: {ex.Message}");
		}
		PortTouchUI.Create();
		MainReady = true;
		var rsm = RegionSceneManager.Instance;
		if (rsm == null)
		{
			EnsureSingleton<RegionSceneManager>();
			rsm = RegionSceneManager.Instance;
		}
		if (rsm != null)
		{
			rsm.AllowLoadingRegions(true);
			rsm.LoadRegion(DreadMasterRegions.Starting);
			// Batch73: трекинг мастер-региона.
			var regionsStart = DelusionRegions.Instance;
			if (regionsStart != null)
			{
				regionsStart.RegisterMasterRegion(DreadMasterRegions.Starting);
			}
			// Batch59: стартовая музыка региона Starting (индексы DreadMasterRegions совпадают с MusicMommy).
			if (MusicMommy.instance != null)
			{
				MusicMommy.instance.ChangeRegions((int)DreadMasterRegions.Starting, 0);
			}
		}
		else
		{
			Debug.LogWarning("[PortBoot] RegionSceneManager is null");
		}
	}

	private IEnumerator StartingRoutine(Scene scene)
	{
		yield return null;
		try
		{
			// Аудит чёрного кадра: камеры аддитивных регионов не должны перехватывать рендер.
			int camsOff = 0;
			foreach (var cam in FindObjectsOfType<Camera>(true))
			{
				if (cam.gameObject.scene == scene && cam.enabled)
				{
					cam.enabled = false;
					camsOff++;
				}
			}
			if (camsOff > 0)
			{
				Debug.Log($"[PortBoot] region {scene.name}: disabled {camsOff} cameras");
			}
			RegisterCull(scene, true);
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] region cull failed: {ex.Message}");
		}
		PortTouchUI.SweepForeignCanvases();
	}

	private void RegisterCull(Scene sceneFilter, bool filterByScene)
	{
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		int disabled = 0, kept = 0;
		foreach (var r in FindObjectsOfType<Renderer>(true))
		{
			if (filterByScene && r.gameObject.scene != sceneFilter)
			{
				continue;
			}
			if (r is ParticleSystemRenderer)
			{
				continue;
			}
			float d = Vector3.Distance(r.bounds.ClosestPoint(pm.transform.position), pm.transform.position);
			if (d > 100f)
			{
				// Только рендереры, включённые игрой: выключенные игрой не трогаем и не регистрируем.
				if (r.enabled)
				{
					r.enabled = false;
					disabled++;
					cullFar.Add(r);
					cullNear.Remove(r);
				}
			}
			else
			{
				// Не трогаем рендереры, выключенные самой игрой до нас: в near кладём только включённые.
				if (r.enabled)
				{
					kept++;
					cullNear.Add(r);
					cullFar.Remove(r);
				}
			}
		}
		Debug.Log($"[PortBoot] register cull scene={sceneFilter.name}: disabledNow={disabled} keptNow={kept}");
	}

	private void PeriodicCull()
	{
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		Vector3 pp = pm.transform.position;
		// Far -> near: включить ближние.
		var toNear = cullScratchNear;
		toNear.Clear();
		foreach (var r in cullFar)
		{
			if (r == null)
			{
				toNear.Add(r);
				continue;
			}
			float d = Vector3.Distance(r.bounds.ClosestPoint(pp), pp);
			if (d < 100f)
			{
				r.enabled = true;
				toNear.Add(r);
				cullNear.Add(r);
			}
		}
		foreach (var r in toNear)
		{
			cullFar.Remove(r);
		}
		// Near -> far: выключить уехавшие.
		var toFar = cullScratchFar;
		toFar.Clear();
		foreach (var r in cullNear)
		{
			if (r == null)
			{
				toFar.Add(r);
				continue;
			}
			float d = Vector3.Distance(r.bounds.ClosestPoint(pp), pp);
			if (d > 150f)
			{
				r.enabled = false;
				toFar.Add(r);
				cullFar.Add(r);
			}
		}
		foreach (var r in toFar)
		{
			cullNear.Remove(r);
		}
	}

	private void PeriodicStream()
	{
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		if (!streamInitDone)
		{
			streamInitDone = true;
			try
			{
				var ta = Resources.Load<TextAsset>("PortRegionCenters");
				if (ta != null)
				{
					var list = JsonUtility.FromJson<RegionCenterList>(ta.text);
					if (list != null && list.items != null)
					{
						regionCenters.AddRange(list.items);
					}
				}
				Debug.Log($"[PortBoot] region centers loaded: {regionCenters.Count}");
			}
			catch (Exception ex)
			{
				Debug.LogWarning($"[PortBoot] region centers load failed: {ex.Message}");
			}
			foreach (DreadMasterRegions reg in System.Enum.GetValues(typeof(DreadMasterRegions)))
			{
				string sn = RegionSceneLoader.SceneFromMasterRegion(reg);
				if (!string.IsNullOrEmpty(sn) && !sceneToRegion.ContainsKey(sn))
				{
					sceneToRegion[sn] = reg;
				}
			}
		}
		var rsm = RegionSceneManager.Instance;
		if (rsm == null || regionCenters.Count == 0)
		{
			return;
		}
		Vector3 pp = pm.transform.position;
		// Batch9: грузим только 3 ближайших желаемых региона (batch8 по раздутым радиусам
		// загрузил всё -> trim memory/OOM). Пороги уже: load r+150, unload r+600.
		var desired = new System.Collections.Generic.List<System.Tuple<RegionCenterItem, DreadMasterRegions, float>>();
		foreach (var item in regionCenters)
		{
			if (item.scene == "DelusionCombatTest")
			{
				continue;
			}
			if (!sceneToRegion.TryGetValue(item.scene, out var reg))
			{
				continue;
			}
			float dist = Vector3.Distance(new Vector3(item.cx, item.cy, item.cz), pp);
			if (dist < item.r + 150f)
			{
				desired.Add(System.Tuple.Create(item, reg, dist));
			}
			else if (dist > item.r + 600f && streamedLoaded.Contains(item.scene))
			{
				streamedLoaded.Remove(item.scene);
				Debug.Log($"[PortBoot] stream UNLOAD {item.scene} dist={dist:F0} r={item.r:F0}");
				rsm.UnloadRegion(reg);
			}
		}
		desired.Sort((a, b) => a.Item3.CompareTo(b.Item3));
		int toLoad = 0;
		foreach (var d in desired)
		{
			if (streamedLoaded.Contains(d.Item1.scene))
			{
				toLoad++;
				continue;
			}
			if (toLoad >= 3)
			{
				break;
			}
			toLoad++;
			streamedLoaded.Add(d.Item1.scene);
			Debug.Log($"[PortBoot] stream LOAD {d.Item1.scene} dist={d.Item3:F0} r={d.Item1.r:F0}");
			rsm.LoadRegion(d.Item2);
			// Batch73: трекинг мастер-региона при стриминге.
			var regionsNow = DelusionRegions.Instance;
			if (regionsNow != null)
			{
				regionsNow.RegisterMasterRegion(d.Item2);
			}
			// Batch59: музыка нового региона (ближайший загруженный — в PeriodicStream выше).
			if (MusicMommy.instance != null)
			{
				MusicMommy.instance.ChangeRegions((int)d.Item2, 0);
			}
		}
	}

	private static void InitWeaponRig(Transform itemCam)
	{
		weaponRig = itemCam;
		weaponRigHome = itemCam.localPosition;
		var keepOff = new[] { "potionDrink_AllDrinks", "throwing_wpn", "bookSpellCastblend", "fbx_compass", "fbx_scope", "fbx_map" };
		foreach (var n in keepOff)
		{
			var t = itemCam.Find(n);
			if (t != null)
			{
				t.gameObject.SetActive(false);
			}
		}
		weaponIndex = 0;
		ApplyWeapon();
		Debug.Log("[PortBoot] weapon rig init: ShortSwords equipped, potion rig off");
	}

	private static void ApplyWeapon()
	{
		if (weaponRig == null)
		{
			return;
		}
		for (int i = 0; i < WeaponNames.Length; i++)
		{
			var t = weaponRig.Find(WeaponNames[i]);
			if (t != null)
			{
				t.gameObject.SetActive(i == weaponIndex);
			}
		}
	}

	// Batch56: каст первого экипированного (или любого) спелла из инвентаря.
	private static void CastEquippedSpell()
	{
		var spellSys = DelusionPlayerSpell.Instance;
		var inv = DelusionInventory.Instance;
		if (spellSys == null || inv == null)
		{
			return;
		}
		var list = inv.InvListPublicForWeapons();
		if (list == null)
		{
			return;
		}
		ItemInstance chosen = null;
		foreach (var it in list)
		{
			if (it != null && it.item != null && it.item.itemCategory == ItemCategory.SPELL)
			{
				if (it.isEquipped)
				{
					chosen = it;
					break;
				}
				if (chosen == null)
				{
					chosen = it;
				}
			}
		}
		if (chosen == null)
		{
			Debug.Log("[PortBoot] CastSpell: no spell item in inventory");
			return;
		}
		spellSys.StartCharging(chosen);
	}

	private static void SwingAttack()
	{
		if (PlayerCam == null)
		{
			return;
		}
		// Batch41: звук взмаха из DelusionAudio (если синглтон уже в сцене; null — тихо).
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.weaponSlash_Instant != null ? audio.weaponSlash_Instant : audio.weaponSlash);
		}
		// Batch55: если DelusionPlayerWeapons знает экипированное оружие — бой ведёт она (стамины/урон).
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.currentWeapon != null)
		{
			weapons.AttackRoot();
			return;
		}
		if (Physics.Raycast(PlayerCam.transform.position, PlayerCam.transform.forward, out var hit, 2.8f))
		{
			var stats = hit.collider.GetComponentInParent<EnemyStats>();
			if (stats != null)
			{
				stats.EnemyTakesDamage(25, 0f, true, true, null);
				if (audio != null)
				{
					audio.PlayAudio(audio.swordFleshHits);
				}
				var ec = hit.collider.GetComponentInParent<EnemyController>();
				if (ec != null)
				{
					ec.Provoke();
				}
				if (stats.currentHealth <= 0)
				{
					if (audio != null)
					{
						audio.PlayAudio(audio.boneCrunch);
					}
					var qo = hit.collider.GetComponentInParent<QuestObject>();
					if (qo != null)
					{
						qo.CallKilled();
					}
				}
			}
			else
			{
				Debug.Log($"[PortBoot] SWING hit '{hit.collider.gameObject.name}' (no EnemyStats)");
			}
		}
	}

	private static void CycleWeapon()
	{
		weaponIndex = (weaponIndex + 1) % WeaponNames.Length;
		ApplyWeapon();
		// Batch41: звук смены оружия.
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.weaponSwitch);
		}
		Debug.Log($"[PortBoot] weapon cycled -> {WeaponNames[weaponIndex]}");
	}

	private static void InteractForward()
	{
		// Batch32: во время диалога Interact продвигает граф вместо рейкаста.
		var dctrl = FindObjectOfType<DelusionDialogueController>();
		if (dctrl != null && dctrl.DialogueActive)
		{
			dctrl.TransitionOnInput();
			return;
		}
		if (PlayerCam == null)
		{
			return;
		}
		// Ближайшее попадание, не принадлежащее самому игроку (триггеры допускаются: часть интерактивов — триггеры).
		RaycastHit hit = default(RaycastHit);
		bool gotHit = false;
		var rayHits = Physics.RaycastAll(PlayerCam.transform.position, PlayerCam.transform.forward, 3.5f, ~0, QueryTriggerInteraction.Collide);
		System.Array.Sort(rayHits, (a, b) => a.distance.CompareTo(b.distance));
		var selfPm = PlayerMove.instance;
		for (int ri = 0; ri < rayHits.Length; ri++)
		{
			if (selfPm != null && rayHits[ri].collider.transform.IsChildOf(selfPm.transform))
			{
				continue;
			}
			// Невидимые триггер-объёмы перед дверью не должны перехватывать нажатие:
			// берём первое попадание с UsableBase, дальше первой твёрдой преграды не смотрим.
			if (!gotHit)
			{
				hit = rayHits[ri];
				gotHit = true;
			}
			if (rayHits[ri].collider.GetComponentInParent<UsableBase>() != null)
			{
				hit = rayHits[ri];
				break;
			}
			if (!rayHits[ri].collider.isTrigger)
			{
				break;
			}
		}
		if (gotHit)
		{
			Debug.Log($"[PortBoot] INTERACT hit '{hit.collider.gameObject.name}' path={GetPath(hit.collider.transform)} dist={hit.distance:F1}");
			var qoHit = hit.collider.GetComponentInParent<QuestObject>();
			if (qoHit != null)
			{
				qoHit.CallUsed();
			}
			// Пробуем вызвать методы использования, если компонент их имеет (тела пока dummy — сработает, когда портируем).
			foreach (var comp in hit.collider.GetComponentsInParent<MonoBehaviour>(true))
			{
				foreach (var mname in new[] { "PlayerUse", "Interact", "OnUse", "TryUseDoor", "UseDoor", "Use" })
				{
					var m = comp.GetType().GetMethod(mname, BindingFlags.Public | BindingFlags.Instance);
					if (m != null && m.GetParameters().Length == 0)
					{
						try
						{
							m.Invoke(comp, null);
							Debug.Log($"[PortBoot] INTERACT invoked {comp.GetType().Name}.{mname}()");
						}
						catch (Exception ex)
						{
							Debug.LogWarning($"[PortBoot] INTERACT invoke failed {comp.GetType().Name}.{mname}: {ex.Message}");
						}
						break;
					}
				}
			}
		}
		else
		{
			Debug.Log("[PortBoot] INTERACT no hit within 3.5m");
		}
	}

	private static void EnsureSingleton<T>() where T : MonoSingleton<T>
	{
		var t = FindObjectOfType<T>();
		if (t == null)
		{
			Debug.LogWarning($"[PortBoot] {typeof(T).Name} not found in scene");
			return;
		}
		var f = typeof(MonoSingleton<T>).GetField("instance", BindingFlags.Public | BindingFlags.Static);
		if (f != null && f.GetValue(null) == null)
		{
			f.SetValue(null, t);
		}
		DontDestroyOnLoad(t.gameObject);
		Debug.Log($"[PortBoot] singleton ready: {typeof(T).Name} on '{t.gameObject.name}'");
	}
}

// Тач-UI на SimpleInput: два динамических джойстика + кнопки действий справа.
public static class PortTouchUI
{
	public static Canvas PortCanvas;

	// Явный список Boot-канвасов меню (AUDIT-002): свип больше не трогает игровой UI.
	private static readonly string[] BootCanvasNames =
	{
		"MenuCanvas", "PanelsCanvas", "Cinematics", "ConfirmCanvas", "GUIDES",
		"LoadingCanvas", "DialogueCinematics", "HUDCanvas"
	};

	public static bool IsBootCanvas(Canvas c)
	{
		if (c == null)
		{
			return false;
		}
		if (c.gameObject.scene.name == "DelusionBoot")
		{
			return true;
		}
		string n = c.gameObject.name;
		foreach (var b in BootCanvasNames)
		{
			if (n == b)
			{
				return true;
			}
		}
		return false;
	}

	// Уничтожает только Boot-канвасы меню (см. IsBootCanvas) + "Option"-объекты под ними.
	// Вызывается в Boot/Main и периодически (аддитивные сцены подгружают свои меню).
	private static int lastSweepCount = -1;

	public static void SweepForeignCanvases()
	{
		// FaithfulBoot: канвасы Boot-сцены (HUD/инвентарь/диалоги/пауза) — оригинальный UI; свип их бы глушил.
		if (PortFlags.FaithfulBoot)
		{
			return;
		}
		var all = UnityEngine.Object.FindObjectsOfType<Canvas>(true);
		// Лог со списком канвасов только при изменении их числа (раньше — строка и Debug.Log каждые 2 с).
		if (all.Length != lastSweepCount)
		{
			lastSweepCount = all.Length;
			var names = new System.Text.StringBuilder();
			foreach (var c in all)
			{
				if (names.Length > 0) names.Append(" | ");
				names.Append(c.gameObject.name).Append("(sort=").Append(c.sortingOrder)
					.Append(",en=").Append(c.enabled).Append(",scene=").Append(c.gameObject.scene.name).Append(")");
			}
			Debug.Log($"[PortBoot] sweep canvases found={all.Length}: {names}");
		}
		foreach (var c in all)
		{
			if (c == PortCanvas)
			{
				continue;
			}
			if (IsBootCanvas(c))
			{
				// Destroy, а не disable: вложенные канвасы (overrideSorting) переживают disable родителя.
				Debug.Log($"[PortBoot] destroying boot canvas '{c.gameObject.name}' sort={c.sortingOrder}");
				UnityEngine.Object.Destroy(c.gameObject);
			}
			else if (c.gameObject.activeSelf)
			{
				// Batch24: канвас с DelusionGUI не глушим — его панелями управляет Init/ToggleMenuCanvas.
				if (c.GetComponentInChildren<DelusionGUI>(true) != null)
				{
					continue;
				}
				// AUDIT-002 компромисс: игровой UI не уничтожаем, а глушим корень поддеревом
				// (SetActive(false) гасит и вложенные override-канвасы).
				Debug.Log($"[PortBoot] deactivating foreign canvas '{c.gameObject.name}' scene={c.gameObject.scene.name} sort={c.sortingOrder}");
				c.gameObject.SetActive(false);
			}
		}
		// Аудит perf: сканы Transform/Graphic по сцене каждые 2с убраны (давили FPS и спамили лог);
		// Option-объекты Boot-канвасов глушит BootRoutine один раз при загрузке Boot.
	}

	public static void Create()
	{
		if (GameObject.Find("PortTouchUI") != null)
		{
			return;
		}
		// Форсим свой EventSystem+StandaloneInputModule: сценный EventSystem игры
		// касания до джойстика не доводил.
		foreach (var es in UnityEngine.Object.FindObjectsOfType<EventSystem>())
		{
			es.enabled = false;
		}
		var esGo = new GameObject("PortEventSystem");
		UnityEngine.Object.DontDestroyOnLoad(esGo);
		esGo.AddComponent<EventSystem>();
		// AUDIT-010: StandaloneInputModule читает legacy UnityEngine.Input и бросает исключение каждый кадр,
		// если в плеере активен только новый Input System. Модуль выбираем по тому бэкенду, с которым
		// реально собран плеер (те же define'ы определяют, доступен ли Input в рантайме).
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
		var uiModule = esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
		uiModule.AssignDefaultActions();
#else
		esGo.AddComponent<StandaloneInputModule>();
#endif

		var canvasGo = new GameObject("PortTouchUI", typeof(RectTransform));
		UnityEngine.Object.DontDestroyOnLoad(canvasGo);
		var canvas = canvasGo.AddComponent<Canvas>();
		PortCanvas = canvas;
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 30000;
		var scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(2400f, 1080f);
		scaler.matchWidthOrHeight = 1f;
		canvasGo.AddComponent<GraphicRaycaster>();

		// AUDIT: вырезы/скруглённые углы — всё управление внутри Screen.safeArea.
		var safeGo = new GameObject("SafeArea", typeof(RectTransform));
		var safeRt = (RectTransform)safeGo.transform;
		safeRt.SetParent(canvasGo.transform, false);
		Rect sa = Screen.safeArea;
		if (Screen.width > 0 && Screen.height > 0 && sa.width > 0f && sa.height > 0f)
		{
			safeRt.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
			safeRt.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
		}
		else
		{
			safeRt.anchorMin = Vector2.zero;
			safeRt.anchorMax = Vector2.one;
		}
		safeRt.offsetMin = Vector2.zero;
		safeRt.offsetMax = Vector2.zero;
		Transform uiRoot = safeRt;

		// Схема как в nzportable-android: плавающий стик слева, камера свайпом (PortTouchLook), кнопки дугой справа.
		MakeDynamicJoystick(uiRoot, "MoveStick",
			new Vector2(0f, 0f), new Vector2(0.42f, 0.8f),
			"Horizontal", "Vertical", new Color(1f, 1f, 1f, 0.25f));

		var idle = new Color(0f, 0f, 0f, 0.38f);
		MakeButton(uiRoot, "Attack", new Vector2(-240f, 443f), 227f, new Color(0.6f, 0.08f, 0.05f, 0.5f), "Attack", "ATK");
		MakeButton(uiRoot, "Block", new Vector2(-520f, 470f), 160f, idle, "Block", "BLOCK");
		MakeButton(uiRoot, "Jump", new Vector2(-210f, 165f), 170f, idle, "Jump", "JUMP");
		MakeButton(uiRoot, "Dodge", new Vector2(-450f, 150f), 150f, idle, "Dodge", "DODGE");
		MakeButton(uiRoot, "Interact", new Vector2(-700f, 260f), 170f, idle, "Interact", "USE");
		MakeButton(uiRoot, "Crouch", new Vector2(-660f, 90f), 120f, idle, "Crouch", "DUCK");
		MakeButton(uiRoot, "CastSpell", new Vector2(-250f, 690f), 150f, new Color(0.3f, 0.1f, 0.5f, 0.5f), "CastSpell", "SPELL");
		MakeButton(uiRoot, "SwitchSpell", new Vector2(-430f, 720f), 100f, idle, "SwitchSpell", "SPL>");
		MakeButton(uiRoot, "Item", new Vector2(-600f, 690f), 120f, idle, "Item", "ITEM");
		MakeButton(uiRoot, "SwitchItem", new Vector2(-750f, 700f), 100f, idle, "SwitchItem", "ITM>");
		MakeButton(uiRoot, "SwitchWeapon", new Vector2(-700f, 470f), 125f, idle, "SwitchWeapon", "SWAP");
		MakeButton(uiRoot, "HolsterWeapon", new Vector2(-850f, 470f), 95f, idle, "HolsterWeapon", "HIDE");
		// RUN у большого пальца левой руки, как в образце
		MakeButton(uiRoot, "Sprint", new Vector2(-1500f, 190f), 130f, idle, "Sprint", "RUN");
		MakeTopButton(uiRoot, "Pause", new Vector2(-80f, -80f), 100f, idle, "Pause", "II");
		MakeTopButton(uiRoot, "Map", new Vector2(-200f, -80f), 100f, idle, "Map", "MAP");
		MakeTopButton(uiRoot, "Inventory", new Vector2(-320f, -80f), 100f, idle, "Inventory", "INV");

		// Контекстные группы: меню (карта UI) и дирижабль (карта Airship) — показываются по DelusionInput.actionMapState.
		uiMenuGroup = MakeGroup("UIMenuButtons", uiRoot);
		MakeButton(uiMenuGroup, "Cancel", new Vector2(-1000f, 120f), 110f, new Color(0.9f, 0.4f, 0.4f, 0.9f), "Cancel", "BACK");
		MakeButton(uiMenuGroup, "Confirm", new Vector2(-1130f, 120f), 110f, new Color(0.4f, 0.9f, 0.5f, 0.9f), "Confirm", "OK");
		MakeButton(uiMenuGroup, "PanelLeft", new Vector2(-1260f, 120f), 110f, new Color(0.8f, 0.8f, 0.5f, 0.9f), "PanelLeft", "<");
		MakeButton(uiMenuGroup, "PanelRight", new Vector2(-1390f, 120f), 110f, new Color(0.8f, 0.8f, 0.5f, 0.9f), "PanelRight", ">");
		MakeButton(uiMenuGroup, "PageLeft", new Vector2(-1520f, 120f), 110f, new Color(0.7f, 0.7f, 0.9f, 0.9f), "PageLeft", "<<");
		MakeButton(uiMenuGroup, "PageRight", new Vector2(-1650f, 120f), 110f, new Color(0.7f, 0.7f, 0.9f, 0.9f), "PageRight", ">>");
		MakeButton(uiMenuGroup, "ToggleLandmarks", new Vector2(-1780f, 120f), 110f, new Color(0.6f, 0.9f, 0.8f, 0.9f), "ToggleLandmarks", "LMK");
		uiMenuGroup.gameObject.SetActive(false);
		shipGroup = MakeGroup("ShipButtons", uiRoot);
		MakeButton(shipGroup, "ShipBoost", new Vector2(-1000f, 300f), 110f, new Color(0.95f, 0.6f, 0.3f, 0.9f), "ShipBoost", "BST");
		MakeButton(shipGroup, "ShipReverse", new Vector2(-1130f, 300f), 110f, new Color(0.8f, 0.5f, 0.5f, 0.9f), "ShipReverse", "REV");
		MakeButton(shipGroup, "ShipExit", new Vector2(-1260f, 300f), 110f, new Color(0.9f, 0.4f, 0.4f, 0.9f), "ShipExit", "EXIT");
		MakeButton(shipGroup, "ShipRecenterCamera", new Vector2(-1390f, 300f), 110f, new Color(0.6f, 0.8f, 0.9f, 0.9f), "ShipRecenterCamera", "CAM");
		MakeButton(shipGroup, "Ascend", new Vector2(-1000f, 430f), 110f, new Color(0.5f, 0.9f, 0.6f, 0.9f), "Ascend", "UP");
		MakeButton(shipGroup, "Descend", new Vector2(-1130f, 430f), 110f, new Color(0.5f, 0.7f, 0.9f, 0.9f), "Descend", "DN");
		MakeButton(shipGroup, "TiltUp", new Vector2(-1260f, 430f), 110f, new Color(0.8f, 0.9f, 0.5f, 0.9f), "TiltUp", "T+");
		MakeButton(shipGroup, "TiltDown", new Vector2(-1390f, 430f), 110f, new Color(0.8f, 0.9f, 0.5f, 0.9f), "TiltDown", "T-");
		shipGroup.gameObject.SetActive(false);

		canvasGo.AddComponent<PortStickDriver>();

		Debug.Log($"[PortBoot] touch UI created (dynamic sticks + buttons) canvasScale={canvas.scaleFactor} screen={Screen.width}x{Screen.height} canvasChildren={canvasGo.transform.childCount}");
	}

	// Аудит стиков: SimpleInput Joystick при потерянном PointerUp залипает held=true и opacity=1
	// (визуальные квадраты не гаснут). Сбрасываем приватное состояние, когда все оси в нуле.
	public static readonly System.Collections.Generic.List<Joystick> Sticks = new System.Collections.Generic.List<Joystick>();

	public static void ResetSticksIfIdle()
	{
		// Пока палец на экране, стик не сбрасываем (иначе гас удерживаемый, но неподвижный стик).
		var screen = UnityEngine.InputSystem.Touchscreen.current;
		if (screen != null && screen.primaryTouch.press.isPressed)
		{
			return;
		}
		if (System.Math.Abs(SimpleInput.GetAxis("Horizontal")) > 0.001f
			|| System.Math.Abs(SimpleInput.GetAxis("Vertical")) > 0.001f
			|| System.Math.Abs(SimpleInput.GetAxis("LookX")) > 0.001f
			|| System.Math.Abs(SimpleInput.GetAxis("LookY")) > 0.001f)
		{
			return;
		}
		foreach (var joy in Sticks)
		{
			if (joy == null)
			{
				continue;
			}
			SetPrivateField(joy, "joystickHeld", false);
			SetPrivateField(joy, "opacity", 0f);
			var thumbF = joy.GetType().GetField("thumb", BindingFlags.NonPublic | BindingFlags.Instance);
			var thumbImg = thumbF != null ? thumbF.GetValue(joy) as Image : null;
			if (thumbImg != null)
			{
				var c = thumbImg.color;
				c.a = 0f;
				thumbImg.color = c;
				thumbImg.rectTransform.localPosition = Vector3.zero;
			}
			var bg = joy.GetComponent<Image>();
			if (bg != null)
			{
				var c = bg.color;
				c.a = 0f;
				bg.color = c;
			}
		}
	}

	private static void MakeDynamicJoystick(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
		string axisXName, string axisYName, Color tint)
	{
		// Невидимая область приёма касаний.
		var areaGo = MakeUiObject(name + "Area", parent, false);
		var areaRt = (RectTransform)areaGo.transform;
		areaRt.anchorMin = anchorMin;
		areaRt.anchorMax = anchorMax;
		areaRt.offsetMin = Vector2.zero;
		areaRt.offsetMax = Vector2.zero;
		var areaImg = areaGo.AddComponent<Image>();
		areaImg.color = new Color(1f, 1f, 1f, 0f);
		areaImg.raycastTarget = true;

		// Визуальный джойстик в центре области (dynamic: уползает под палец, прозрачность по удержанию).
		var joyGo = MakeUiObject(name, parent, false);
		var joyRt = (RectTransform)joyGo.transform;
		var center = (anchorMin + anchorMax) * 0.5f;
		joyRt.anchorMin = center;
		joyRt.anchorMax = center;
		joyRt.pivot = new Vector2(0.5f, 0.5f);
		joyRt.anchoredPosition = Vector2.zero;
		joyRt.sizeDelta = new Vector2(220f, 220f);
		var joyBg = joyGo.AddComponent<Image>();
		joyBg.color = tint;
		joyBg.raycastTarget = false;

		var thumbGo = MakeUiObject("Thumb", joyGo.transform, true);
		var thumbRt = (RectTransform)thumbGo.transform;
		thumbRt.anchorMin = new Vector2(0.5f, 0.5f);
		thumbRt.anchorMax = new Vector2(0.5f, 0.5f);
		thumbRt.sizeDelta = new Vector2(130f, 130f);
		thumbRt.anchoredPosition = Vector2.zero;
		var thumbImg = thumbGo.AddComponent<Image>();
		thumbImg.color = new Color(1f, 1f, 1f, 0.95f);
		thumbImg.raycastTarget = false;

		var joystick = joyGo.AddComponent<Joystick>();
		Sticks.Add(joystick);
		SetPrivateField(joystick, "thumb", thumbImg);
		SetPrivateField(joystick, "movementAreaRadius", 95f);
		SetPrivateField(joystick, "isDynamicJoystick", true);
		SetPrivateField(joystick, "dynamicJoystickMovementArea", areaRt);
		joystick.xAxis = new SimpleInput.AxisInput(axisXName);
		joystick.yAxis = new SimpleInput.AxisInput(axisYName);

		areaGo.SetActive(true);
		joyGo.SetActive(true);
	}

	private static Transform uiMenuGroup;

	private static Transform shipGroup;

	private static Transform MakeGroup(string name, Transform parent)
	{
		var go = MakeUiObject(name, parent, true);
		var rt = (RectTransform)go.transform;
		rt.anchorMin = Vector2.zero;
		rt.anchorMax = Vector2.one;
		rt.offsetMin = Vector2.zero;
		rt.offsetMax = Vector2.zero;
		return rt;
	}

	// Показывает кнопки меню в карте UI и кнопки дирижабля в карте Airship (в Player обе группы скрыты).
	public static void UpdateContextButtons()
	{
		if (uiMenuGroup == null || shipGroup == null)
		{
			return;
		}
		var input = DelusionInput.Instance;
		var st = input != null ? input.actionMapState : DelusionInput.ActionMapState.Player;
		bool ui = st == DelusionInput.ActionMapState.UI;
		bool ship = st == DelusionInput.ActionMapState.Airship;
		// Джойстики занимают почти весь экран поверх игрового UI (sortingOrder 30000) и забирали все касания,
		// поэтому при открытой панели/меню игровое управление прячется.
		var gui = DelusionGUI.instance;
		var panel = gui != null ? gui.gamePanelState : DelusionGUI.GamePanelState.inactive;
		bool paused = gui != null && gui.menuState != DelusionGUI.MenuState.inactive;
		bool pauseMenu = gui != null && gui.menuState == DelusionGUI.MenuState.pause;
		bool blocked = paused || panel != DelusionGUI.GamePanelState.inactive || PortWorldLoading.Active;
		bool creating = panel == DelusionGUI.GamePanelState.activeCharCreation || panel == DelusionGUI.GamePanelState.activeQuestNote;
		LookEnabled = !blocked;
		var controls = uiMenuGroup.parent;
		for (int i = 0; i < controls.childCount; i++)
		{
			var child = controls.GetChild(i);
			if (child == uiMenuGroup || child == shipGroup)
			{
				continue;
			}
			bool show = !blocked;
			if (child.name == "Pause" || child.name == "Inventory")
			{
				// Нужны, чтобы закрыть журнал/инвентарь и паузу.
				show = !blocked || (child.name == "Pause" && pauseMenu)
					|| (!paused && panel == DelusionGUI.GamePanelState.activePanel);
			}
			else if (child.name == "Interact")
			{
				show = !blocked || panel == DelusionGUI.GamePanelState.activeSpeech;
			}
			if (child.gameObject.activeSelf != show)
			{
				child.gameObject.SetActive(show);
			}
		}
		ui &= !creating;
		ship &= !blocked;
		// стрелки вкладок и метки карты нужны только в журнале, OK только в диалоге
		bool journal = !paused && panel == DelusionGUI.GamePanelState.activePanel;
		bool talk = panel == DelusionGUI.GamePanelState.activeSpeech
			|| (gui != null && gui.menuState == DelusionGUI.MenuState.cinematic);
		for (int i = 0; i < uiMenuGroup.childCount; i++)
		{
			var b = uiMenuGroup.GetChild(i).gameObject;
			bool on = b.name == "Cancel" || (b.name == "Confirm" ? talk : journal);
			if (b.activeSelf != on) b.SetActive(on);
		}
		if (uiMenuGroup.gameObject.activeSelf != ui)
		{
			uiMenuGroup.gameObject.SetActive(ui);
		}
		if (shipGroup.gameObject.activeSelf != ship)
		{
			shipGroup.gameObject.SetActive(ship);
		}
	}

	private static void SetPrivateField(object target, string fieldName, object value)
	{
		var f = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
		if (f != null)
		{
			f.SetValue(target, value);
		}
		else
		{
			Debug.LogWarning($"[PortBoot] field '{fieldName}' not found on {target.GetType().Name}");
		}
	}

	private static Sprite circle;

	// Круг с ободком, чтобы не тащить текстуры в проект.
	private static Sprite CircleSprite()
	{
		if (circle != null) return circle;
		const int n = 128;
		var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
		var px = new Color32[n * n];
		for (int y = 0; y < n; y++)
		{
			for (int x = 0; x < n; x++)
			{
				float d = Vector2.Distance(new Vector2(x, y), new Vector2(63.5f, 63.5f));
				byte alpha = (byte)(255f * Mathf.Clamp01(63.5f - d));
				byte shade = (byte)(d > 58f ? 255 : 200);
				px[y * n + x] = new Color32(shade, shade, shade, alpha);
			}
		}
		tex.SetPixels32(px);
		tex.Apply(false, true);
		circle = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
		return circle;
	}

	// false, пока открыта панель или меню: свайп не крутит камеру.
	public static bool LookEnabled = true;

	private static GameObject MakeUiObject(string name, Transform parent, bool active)
	{
		var go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		if (!active)
		{
			go.SetActive(false);
		}
		return go;
	}

	private static void MakeTopButton(Transform parent, string name, Vector2 anchoredPos, float size, Color color, string simpleButtonName, string label)
	{
		var go = MakeUiObject(name, parent, false);
		var rt = (RectTransform)go.transform;
		rt.anchorMin = new Vector2(1f, 1f);
		rt.anchorMax = new Vector2(1f, 1f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.anchoredPosition = anchoredPos;
		rt.sizeDelta = new Vector2(size, size);
		var img = go.AddComponent<Image>();
		img.sprite = CircleSprite();
		img.color = color;
		img.raycastTarget = true;
		var btn = go.AddComponent<ButtonInputUI>();
		btn.button = new SimpleInput.ButtonInput(simpleButtonName);
		try
		{
			var textGo = MakeUiObject(name + "Label", go.transform, false);
			var trt = (RectTransform)textGo.transform;
			trt.anchorMin = Vector2.zero;
			trt.anchorMax = Vector2.one;
			trt.offsetMin = Vector2.zero;
			trt.offsetMax = Vector2.zero;
			var text = textGo.AddComponent<Text>();
			text.text = label;
			text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			text.fontSize = 36;
			text.alignment = TextAnchor.MiddleCenter;
			text.color = new Color(1f, 1f, 1f, 0.9f);
			text.raycastTarget = false;
			textGo.SetActive(true);
		}
		catch (System.Exception ex)
		{
			Debug.LogWarning("[PortBoot] button label failed: " + ex.Message);
		}
		go.SetActive(true);
	}

	private static void MakeButton(Transform parent, string name, Vector2 anchoredPos, float size, Color color, string simpleButtonName, string label = null)
	{
		var go = MakeUiObject(name, parent, false);
		var rt = (RectTransform)go.transform;
		rt.anchorMin = new Vector2(1f, 0f);
		rt.anchorMax = new Vector2(1f, 0f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.anchoredPosition = anchoredPos;
		rt.sizeDelta = new Vector2(size, size);
		var img = go.AddComponent<Image>();
		img.sprite = CircleSprite();
		img.color = color;
		img.raycastTarget = true;
		var btn = go.AddComponent<ButtonInputUI>();
		btn.button = new SimpleInput.ButtonInput(simpleButtonName);
		if (label != null)
		{
			try
			{
				var textGo = MakeUiObject(name + "Label", go.transform, false);
				var trt = (RectTransform)textGo.transform;
				trt.anchorMin = Vector2.zero;
				trt.anchorMax = Vector2.one;
				trt.offsetMin = Vector2.zero;
				trt.offsetMax = Vector2.zero;
				var text = textGo.AddComponent<Text>();
				text.text = label;
				text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
				text.fontSize = 32;
				text.alignment = TextAnchor.MiddleCenter;
				text.color = new Color(1f, 1f, 1f, 0.9f);
				text.raycastTarget = false;
				textGo.SetActive(true);
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning("[PortBoot] button label failed: " + ex.Message);
			}
		}
		go.SetActive(true);
	}
}
