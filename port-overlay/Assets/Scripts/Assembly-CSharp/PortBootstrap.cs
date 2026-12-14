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
		var go = new GameObject("PortBootstrap");
		DontDestroyOnLoad(go);
		go.AddComponent<PortBootstrap>();
		Debug.Log("[PortBoot] initialized");
	}

	private float lastAxesLog;
	private float lastSweep;
	private int framesSinceLog;
	private float fpsTimer;

	// Периодический свип канвасов разрешён только после Main: до этого он сносил
	// LoadingCanvas с фейдером во время BootGame-перехода и убивал корутину загрузки.
	public static bool MainReady;

	private void Awake()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
		// Legacy Input отключён в проекте (только InputSystem) — не даём провайдеру спамить исключениями.
		SimpleInput.TrackUnityInput = false;
		if (GetComponent<SimpleInput>() == null)
		{
			gameObject.AddComponent<SimpleInput>();
		}
	}

	private void Update()
	{
		framesSinceLog++;
		fpsTimer += Time.unscaledDeltaTime;
		if (MainReady && Time.time - lastSweep > 2f)
		{
			lastSweep = Time.time;
			PortTouchUI.SweepForeignCanvases();
		}
		if (Time.time - lastAxesLog > 2f)
		{
			float fps = fpsTimer > 0f ? framesSinceLog / fpsTimer : 0f;
			var pm = PlayerMove.instance;
			string pos = pm != null
				? $"player=({pm.transform.position.x:F1},{pm.transform.position.y:F1},{pm.transform.position.z:F1}) grounded={(pm.controller != null && pm.controller.isGrounded)}"
				: "player=NULL";
			Debug.Log($"[PortBoot] axes H={SimpleInput.GetAxis("Horizontal"):F2} V={SimpleInput.GetAxis("Vertical"):F2} LX={SimpleInput.GetAxis("LookX"):F2} LY={SimpleInput.GetAxis("LookY"):F2} FPS={fps:F0} {pos}");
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
		}
		else if (scene.name == "DelusionMain")
		{
			StartCoroutine(MainRoutine());
		}
		else if (scene.name == "REGION_Starting")
		{
			StartCoroutine(StartingRoutine(scene));
		}
	}

	private IEnumerator BootRoutine()
	{
		yield return new WaitForSeconds(1.5f);
		EnsureSingleton<DelusionManager>();
		EnsureSingleton<DelusionSceneControl>();
		EnsureSingleton<RegionSceneManager>();
		// Меню Boot-сцены (options/title) после remap'а стало видимым и висит поверх Main —
		// глушим все канвасы Boot-сцены (fade при этом просто станет невидимым).
		foreach (var c in FindObjectsOfType<Canvas>(true))
		{
			if (c.gameObject.scene.name == "DelusionBoot")
			{
				c.enabled = false;
				Debug.Log($"[PortBoot] disabled Boot canvas '{c.gameObject.name}'");
			}
		}
		// Вложенные канвасы (Options) отключением родителя не глушатся — вырубаем корень меню целиком.
		var menu = FindObjectOfType<DelusionMenu>();
		if (menu != null)
		{
			Debug.Log($"[PortBoot] disabling menu root '{menu.gameObject.name}' path={GetPath(menu.transform)}");
			menu.gameObject.SetActive(false);
		}
		var settings = FindObjectOfType<DelusionSettings>();
		if (settings != null && (menu == null || settings.gameObject != menu.gameObject))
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
			if (tr.name.IndexOf("Option", System.StringComparison.OrdinalIgnoreCase) >= 0
				&& tr.GetComponentInParent<Canvas>() != null)
			{
				Debug.Log($"[PortBoot] disabling options object '{GetPath(tr)}'");
				tr.gameObject.SetActive(false);
			}
		}
		var sc = DelusionSceneControl.Instance;
		if (sc != null)
		{
			Debug.Log("[PortBoot] calling BootGame");
			sc.BootGame();
		}
		else
		{
			Debug.LogWarning("[PortBoot] DelusionSceneControl.Instance is null after ensure");
		}
	}

	private IEnumerator MainRoutine()
	{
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
				cam.depth = 10;
				Debug.Log($"[PortBoot] player camera kept: {path} pos={cam.transform.position}");
			}
			else if (cam.enabled)
			{
				cam.enabled = false;
				Debug.Log($"[PortBoot] disabled camera: {path}");
			}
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
					}
				}
			}
			int lights = 0;
			foreach (var l in FindObjectsOfType<Light>(true))
			{
				if (l.enabled) lights++;
			}
			Debug.Log($"[PortBoot] enabled Lights in Main: {lights}");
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
				int disabled = 0, kept = 0;
				foreach (Transform child in world.transform)
				{
					if (!child.gameObject.activeSelf)
					{
						continue;
					}
					var rends = child.GetComponentsInChildren<Renderer>(true);
					if (rends.Length == 0)
					{
						kept++;
						continue;
					}
					var bounds = rends[0].bounds;
					for (int i = 1; i < rends.Length; i++)
					{
						bounds.Encapsulate(rends[i].bounds);
					}
					float dist = Vector3.Distance(bounds.center, playerPos);
					if (dist > 250f)
					{
						child.gameObject.SetActive(false);
						disabled++;
						Debug.Log($"[PortBoot] world cull OFF '{child.name}' dist={dist:F0} renderers={rends.Length}");
					}
					else
					{
						kept++;
					}
				}
				Debug.Log($"[PortBoot] world cull done: disabled={disabled} kept={kept}");
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] world cull failed: {ex.Message}");
		}
		// Глушим все чужие канвасы (Boot-остатки DDOL + меню Main): панель опций жила
		// во вложенном канвасе и переживала отключение родителей.
		PortTouchUI.SweepForeignCanvases();
		// По-рендерерный калллинг дальних объектов Main (FPS на A51).
		try
		{
			var pmCull = PlayerMove.instance;
			if (pmCull != null)
			{
				int rcull = 0, rkeep = 0;
				foreach (var r in FindObjectsOfType<Renderer>(true))
				{
					if (!r.enabled)
					{
						continue;
					}
					float d = Vector3.Distance(r.bounds.ClosestPoint(pmCull.transform.position), pmCull.transform.position);
					if (d > 250f)
					{
						r.enabled = false;
						rcull++;
					}
					else
					{
						if (rkeep < 10)
						{
							Debug.Log($"[PortBoot] cull-keep sample '{r.gameObject.name}' dist={d:F0}");
						}
						rkeep++;
					}
				}
				Debug.Log($"[PortBoot] renderer cull: disabled={rcull} kept={rkeep}");
			}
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
			var pm = PlayerMove.instance;
			if (pm != null)
			{
				int rcull = 0, rkeep = 0;
				foreach (var r in FindObjectsOfType<Renderer>(true))
				{
					if (!r.enabled || r.gameObject.scene != scene)
					{
						continue;
					}
					float d = Vector3.Distance(r.bounds.ClosestPoint(pm.transform.position), pm.transform.position);
					if (d > 250f)
					{
						r.enabled = false;
						rcull++;
					}
					else
					{
						rkeep++;
					}
				}
				Debug.Log($"[PortBoot] Starting renderer cull: disabled={rcull} kept={rkeep}");
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning($"[PortBoot] Starting cull failed: {ex.Message}");
		}
		PortTouchUI.SweepForeignCanvases();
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

	// Отключает все канвасы, кроме нашего тач-UI, и объекты с "Option" в имени под канвасами.
	// Вызывается в Boot/Main и периодически (аддитивные сцены подгружают свои меню).
	public static void SweepForeignCanvases()
	{
		var all = UnityEngine.Object.FindObjectsOfType<Canvas>(true);
		var names = new System.Text.StringBuilder();
		foreach (var c in all)
		{
			if (names.Length > 0) names.Append(" | ");
			names.Append(c.gameObject.name).Append("(sort=").Append(c.sortingOrder)
				.Append(",en=").Append(c.enabled).Append(",scene=").Append(c.gameObject.scene.name).Append(")");
		}
		Debug.Log($"[PortBoot] sweep canvases found={all.Length}: {names}");
		foreach (var c in all)
		{
			if (c != PortCanvas)
			{
				// Destroy, а не disable: вложенные канвасы (overrideSorting) переживают disable родителя.
				Debug.Log($"[PortBoot] destroying foreign canvas '{c.gameObject.name}' sort={c.sortingOrder}");
				UnityEngine.Object.Destroy(c.gameObject);
			}
		}
		foreach (var tr in UnityEngine.Object.FindObjectsOfType<Transform>(true))
		{
			if (tr.gameObject.activeSelf
				&& tr.name.IndexOf("Option", System.StringComparison.OrdinalIgnoreCase) >= 0
				&& tr.GetComponentInParent<Canvas>() != null)
			{
				Debug.Log($"[PortBoot] destroying options object '{tr.name}'");
				UnityEngine.Object.Destroy(tr.gameObject);
			}
		}
		// Диагностика: кто рисует Options-панель, если канвасов кроме нашего нет.
		int shown = 0;
		foreach (var g in UnityEngine.Object.FindObjectsOfType<Graphic>(true))
		{
			var p = g.transform;
			string path = p.name;
			var par = p.parent;
			while (par != null)
			{
				path = par.name + "/" + path;
				par = par.parent;
			}
			if (path.IndexOf("Option", System.StringComparison.OrdinalIgnoreCase) >= 0 && shown++ < 8)
			{
				var cv = g.GetComponentInParent<Canvas>();
				Debug.Log($"[PortBoot] OPTION-GRAPHIC path={path} goActive={g.gameObject.activeInHierarchy} canvas={(cv != null ? cv.gameObject.name + " en=" + cv.enabled + " sort=" + cv.sortingOrder : "NONE")}");
			}
		}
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
		esGo.AddComponent<StandaloneInputModule>();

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

		// Динамические джойстики: появляются под пальцем в своей половине экрана.
		MakeDynamicJoystick(canvasGo.transform, "MoveStick",
			new Vector2(0f, 0f), new Vector2(0.45f, 1f),
			"Horizontal", "Vertical", new Color(1f, 1f, 1f, 0.55f));
		MakeDynamicJoystick(canvasGo.transform, "LookStick",
			new Vector2(0.55f, 0f), new Vector2(1f, 1f),
			"LookX", "LookY", new Color(0.6f, 0.85f, 1f, 0.55f));

		// Кнопки действий справа внизу.
		MakeButton(canvasGo.transform, "Jump", new Vector2(-170f, 190f), 150f, new Color(0.3f, 0.9f, 0.4f, 0.9f), "Jump");
		MakeButton(canvasGo.transform, "Attack", new Vector2(-400f, 360f), 120f, new Color(0.95f, 0.35f, 0.3f, 0.9f), "Attack");
		MakeButton(canvasGo.transform, "Interact", new Vector2(-170f, 420f), 120f, new Color(0.3f, 0.6f, 0.95f, 0.9f), "Interact");
		MakeButton(canvasGo.transform, "Crouch", new Vector2(-440f, 170f), 110f, new Color(0.95f, 0.85f, 0.3f, 0.9f), "Crouch");

		Debug.Log($"[PortBoot] touch UI created (dynamic sticks + buttons) canvasScale={canvas.scaleFactor} screen={Screen.width}x{Screen.height} canvasChildren={canvasGo.transform.childCount}");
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
		joyRt.sizeDelta = new Vector2(300f, 300f);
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
		SetPrivateField(joystick, "thumb", thumbImg);
		SetPrivateField(joystick, "movementAreaRadius", 95f);
		SetPrivateField(joystick, "isDynamicJoystick", true);
		SetPrivateField(joystick, "dynamicJoystickMovementArea", areaRt);
		joystick.xAxis = new SimpleInput.AxisInput(axisXName);
		joystick.yAxis = new SimpleInput.AxisInput(axisYName);

		areaGo.SetActive(true);
		joyGo.SetActive(true);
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

	private static void MakeButton(Transform parent, string name, Vector2 anchoredPos, float size, Color color, string simpleButtonName)
	{
		var go = MakeUiObject(name, parent, false);
		var rt = (RectTransform)go.transform;
		rt.anchorMin = new Vector2(1f, 0f);
		rt.anchorMax = new Vector2(1f, 0f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.anchoredPosition = anchoredPos;
		rt.sizeDelta = new Vector2(size, size);
		var img = go.AddComponent<Image>();
		img.color = color;
		img.raycastTarget = true;
		var btn = go.AddComponent<ButtonInputUI>();
		btn.button = new SimpleInput.ButtonInput(simpleButtonName);
		go.SetActive(true);
	}
}
