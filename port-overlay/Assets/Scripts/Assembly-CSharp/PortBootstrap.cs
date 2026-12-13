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
// Тач — вендорная SimpleInput (MIT, yasirkula/UnitySimpleInput, embedded package).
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
	}

	private IEnumerator BootRoutine()
	{
		yield return new WaitForSeconds(1.5f);
		EnsureSingleton<DelusionManager>();
		EnsureSingleton<DelusionSceneControl>();
		EnsureSingleton<RegionSceneManager>();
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
		PortTouchUI.Create();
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

// Тач-UI на SimpleInput: джойстик слева, Touchpad справа (обзор), кнопки действий.
public static class PortTouchUI
{
	private static Sprite circleSprite;

	public static void Create()
	{
		if (GameObject.Find("PortTouchUI") != null)
		{
			return;
		}
		if (Object.FindObjectOfType<EventSystem>() == null)
		{
			var es = new GameObject("PortEventSystem");
			Object.DontDestroyOnLoad(es);
			es.AddComponent<EventSystem>();
			es.AddComponent<StandaloneInputModule>();
		}

		var canvasGo = new GameObject("PortTouchUI", typeof(RectTransform));
		Object.DontDestroyOnLoad(canvasGo);
		var canvas = canvasGo.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 1000;
		var scaler = canvasGo.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(2400f, 1080f);
		scaler.matchWidthOrHeight = 1f;
		canvasGo.AddComponent<GraphicRaycaster>();

		// Область обзора (правая часть экрана) — Touchpad поверх фона, под кнопками.
		var lookGo = MakeUiObject("LookPad", canvasGo.transform, false);
		var lookRt = (RectTransform)lookGo.transform;
		lookRt.anchorMin = new Vector2(0.35f, 0f);
		lookRt.anchorMax = Vector2.one;
		lookRt.offsetMin = Vector2.zero;
		lookRt.offsetMax = Vector2.zero;
		var lookImg = lookGo.AddComponent<Image>();
		lookImg.color = new Color(1f, 1f, 1f, 0f);
		lookImg.raycastTarget = true;
		var touchpad = lookGo.AddComponent<Touchpad>();
		touchpad.xAxis = new SimpleInput.AxisInput("LookX");
		touchpad.yAxis = new SimpleInput.AxisInput("LookY");
		touchpad.sensitivity = 0.2f;
		lookGo.SetActive(true);

		// Джойстик слева внизу.
		var joyGo = MakeUiObject("MoveStick", canvasGo.transform, false);
		var joyRt = (RectTransform)joyGo.transform;
		joyRt.anchorMin = new Vector2(0f, 0f);
		joyRt.anchorMax = new Vector2(0f, 0f);
		joyRt.pivot = new Vector2(0.5f, 0.5f);
		joyRt.anchoredPosition = new Vector2(220f, 200f);
		joyRt.sizeDelta = new Vector2(240f, 240f);
		var joyBg = joyGo.AddComponent<Image>();
		joyBg.color = new Color(1f, 1f, 1f, 0.55f);

		var thumbGo = MakeUiObject("Thumb", joyGo.transform, true);
		var thumbRt = (RectTransform)thumbGo.transform;
		thumbRt.anchorMin = new Vector2(0.5f, 0.5f);
		thumbRt.anchorMax = new Vector2(0.5f, 0.5f);
		thumbRt.sizeDelta = new Vector2(100f, 100f);
		thumbRt.anchoredPosition = Vector2.zero;
		var thumbImg = thumbGo.AddComponent<Image>();
		thumbImg.color = new Color(1f, 1f, 1f, 1f);

		var joystick = joyGo.AddComponent<Joystick>();
		var thumbField = typeof(Joystick).GetField("thumb", BindingFlags.NonPublic | BindingFlags.Instance);
		if (thumbField != null)
		{
			thumbField.SetValue(joystick, thumbImg);
		}
		var radiusField = typeof(Joystick).GetField("movementAreaRadius", BindingFlags.NonPublic | BindingFlags.Instance);
		if (radiusField != null)
		{
			radiusField.SetValue(joystick, 85f);
		}
		joystick.xAxis = new SimpleInput.AxisInput("Horizontal");
		joystick.yAxis = new SimpleInput.AxisInput("Vertical");
		joyGo.SetActive(true);
		// БЕЗ спрайта: runtime-Texture2D Sprite в этой сборке не рендерится (diag slice3/slice4).
		// Спрайт-less Image (белый квад × color) рендерится — проверено тест-квадратом.

		// Кнопки действий справа внизу.
		MakeButton(canvasGo.transform, "Jump", new Vector2(-170f, 190f), 130f, new Color(0.3f, 0.9f, 0.4f, 0.85f), "Jump");
		MakeButton(canvasGo.transform, "Attack", new Vector2(-360f, 330f), 100f, new Color(0.95f, 0.35f, 0.3f, 0.85f), "Attack");
		MakeButton(canvasGo.transform, "Interact", new Vector2(-170f, 380f), 100f, new Color(0.3f, 0.6f, 0.95f, 0.85f), "Interact");
		MakeButton(canvasGo.transform, "Crouch", new Vector2(-400f, 150f), 90f, new Color(0.95f, 0.85f, 0.3f, 0.85f), "Crouch");

		// Диагностика 2x2 вверху экрана: red=active+sprite, green=active+nosprite,
		// blue=inactive+sprite, yellow=inactive+nosprite.
		MakeDiagSquare(canvasGo.transform, "DiagActiveSprite", new Vector2(-330f, -120f), new Color(1f, 0f, 0f, 1f), true, true);
		MakeDiagSquare(canvasGo.transform, "DiagActiveNoSprite", new Vector2(-110f, -120f), new Color(0f, 1f, 0f, 1f), true, false);
		MakeDiagSquare(canvasGo.transform, "DiagInactiveSprite", new Vector2(110f, -120f), new Color(0f, 0f, 1f, 1f), false, true);
		MakeDiagSquare(canvasGo.transform, "DiagInactiveNoSprite", new Vector2(330f, -120f), new Color(1f, 1f, 0f, 1f), false, false);

		Debug.Log($"[PortBoot] touch UI created (SimpleInput joystick + touchpad + buttons) canvasScale={canvas.scaleFactor} screen={Screen.width}x{Screen.height} canvasChildren={canvasGo.transform.childCount} joyRect={joyRt.rect} joySprite={(joyBg.sprite != null ? "OK" : "NULL")}");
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

	private static void MakeDiagSquare(Transform parent, string name, Vector2 anchoredPos, Color color, bool createdActive, bool withSprite)
	{
		var go = MakeUiObject(name, parent, createdActive);
		var rt = (RectTransform)go.transform;
		rt.anchorMin = new Vector2(0.5f, 1f);
		rt.anchorMax = new Vector2(0.5f, 1f);
		rt.pivot = new Vector2(0.5f, 0.5f);
		rt.sizeDelta = new Vector2(120f, 120f);
		rt.anchoredPosition = anchoredPos;
		var img = go.AddComponent<Image>();
		img.color = color;
		img.raycastTarget = false;
		if (withSprite && createdActive)
		{
			img.sprite = CircleSprite();
		}
		go.SetActive(true);
		if (withSprite && !createdActive)
		{
			img.sprite = CircleSprite();
			img.SetAllDirty();
		}
	}

	private static Sprite CircleSprite()
	{
		if (circleSprite != null)
		{
			return circleSprite;
		}
		const int size = 128;
		var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dx = (x - size / 2f) / (size / 2f);
				float dy = (y - size / 2f) / (size / 2f);
				float d = Mathf.Sqrt(dx * dx + dy * dy);
				float a = Mathf.Clamp01(1f - Mathf.SmoothStep(0.85f, 1f, d));
				tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
			}
		}
		tex.Apply();
		circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
		return circleSprite;
	}
}
