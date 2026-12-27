using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Раскладка тач-управления: значения по умолчанию, сохранение и вид плавающего стика (пропорции как в nzportable-android).
public static class PortLayout
{
	public class Button
	{
		public string name, label;
		public Vector2 pos;
		public float size;
		public bool top;
		public Color color;
		public Button(string name, string label, float x, float y, float size, Color color, bool top = false)
		{
			this.name = name; this.label = label; pos = new Vector2(x, y); this.size = size; this.color = color; this.top = top;
		}
	}

	private static readonly Color Idle = new Color(0f, 0f, 0f, 0.38f);
	private static readonly Color Red = new Color(0.6f, 0.08f, 0.05f, 0.5f);
	private static readonly Color Purple = new Color(0.3f, 0.1f, 0.5f, 0.5f);

	public static readonly Button[] Buttons =
	{
		new Button("Attack", "ATK", -240f, 443f, 227f, Red),
		new Button("Block", "BLOCK", -520f, 470f, 160f, Idle),
		new Button("Jump", "JUMP", -210f, 165f, 170f, Idle),
		new Button("Dodge", "DODGE", -450f, 150f, 150f, Idle),
		new Button("Interact", "USE", -700f, 260f, 170f, Idle),
		new Button("Crouch", "DUCK", -660f, 90f, 120f, Idle),
		new Button("CastSpell", "SPELL", -250f, 690f, 150f, Purple),
		new Button("SwitchSpell", "SPL>", -430f, 720f, 100f, Idle),
		new Button("Item", "ITEM", -600f, 690f, 120f, Idle),
		new Button("SwitchItem", "ITM>", -750f, 700f, 100f, Idle),
		new Button("SwitchWeapon", "SWAP", -700f, 470f, 125f, Idle),
		new Button("HolsterWeapon", "HIDE", -850f, 470f, 95f, Idle),
		new Button("Sprint", "RUN", -1500f, 190f, 130f, Idle),
		new Button("Pause", "II", -80f, -80f, 100f, Idle, true),
		new Button("Map", "MAP", -200f, -80f, 100f, Idle, true),
		new Button("Inventory", "INV", -320f, -80f, 100f, Idle, true),
	};

	[Serializable] public class Item { public string name; public float x, y, scale = 1f; }

	[Serializable]
	public class Data
	{
		// зона стика: левая часть экрана по ширине и отступ сверху (доли), размер стика
		public float zoneRight = 0.30f, zoneTop = 0.20f, stickScale = 1f;
		public List<Item> items = new List<Item>();

		public Item Get(Button b)
		{
			var item = items.Find(i => i.name == b.name);
			if (item == null) { item = new Item { name = b.name, x = b.pos.x, y = b.pos.y }; items.Add(item); }
			return item;
		}

		// 0.165 короткой стороны при эталонной высоте 1080
		public float StickRadius => 1080f * 0.165f * stickScale;
		public Vector2 HintAnchor => new Vector2(zoneRight * 0.5f, (1f - zoneTop) * 0.32f);
	}

	private const string Key = "PortTouchLayout";

	public static Data Load()
	{
		Data data = null;
		try { data = JsonUtility.FromJson<Data>(PlayerPrefs.GetString(Key, "")); }
		catch (Exception ex) { Debug.LogWarning("[PortLayout] bad saved layout: " + ex.Message); }
		if (data == null) data = new Data();
		data.zoneRight = Mathf.Clamp(data.zoneRight, 0.12f, 0.45f);
		data.zoneTop = Mathf.Clamp(data.zoneTop, 0.05f, 0.70f);
		data.stickScale = Mathf.Clamp(data.stickScale, 0.5f, 1.6f);
		return data;
	}

	public static void Save(Data data)
	{
		PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
		PlayerPrefs.Save();
	}

	// Круг с заливкой и кольцом; прозрачность зашита в текстуру, потому что Joystick сам меняет alpha у Image.
	public static Sprite Disc(byte fillAlpha, byte ringAlpha)
	{
		const int n = 256;
		var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
		var px = new Color32[n * n];
		float c = (n - 1) * 0.5f;
		for (int y = 0; y < n; y++)
		{
			for (int x = 0; x < n; x++)
			{
				float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
				float a = d > c - 4f ? ringAlpha : fillAlpha;
				px[y * n + x] = new Color32(255, 255, 255, (byte)(a * Mathf.Clamp01(c - d)));
			}
		}
		tex.SetPixels32(px);
		tex.Apply(false, true);
		return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
	}

	public static RectTransform Node(string name, Transform parent)
	{
		var go = new GameObject(name, typeof(RectTransform));
		go.transform.SetParent(parent, false);
		return (RectTransform)go.transform;
	}

	// Canvas поверх всего и корень внутри safeArea: одинаковые координаты у игры и редактора.
	public static RectTransform MakeCanvas(string name, int order, out Canvas canvas)
	{
		var go = new GameObject(name, typeof(RectTransform));
		UnityEngine.Object.DontDestroyOnLoad(go);
		canvas = go.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = order;
		var scaler = go.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(2400f, 1080f);
		scaler.matchWidthOrHeight = 1f;
		go.AddComponent<GraphicRaycaster>();
		var safe = Node("SafeArea", go.transform);
		Rect sa = Screen.safeArea;
		bool ok = Screen.width > 0 && Screen.height > 0 && sa.width > 0f && sa.height > 0f;
		safe.anchorMin = ok ? new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height) : Vector2.zero;
		safe.anchorMax = ok ? new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height) : Vector2.one;
		safe.offsetMin = safe.offsetMax = Vector2.zero;
		return safe;
	}
}

// Редактор раскладки: открывается из Options -> Controls вместо ПК-экрана привязок.
public class PortLayoutEditor : MonoBehaviour
{
	private class Drag : MonoBehaviour, IPointerDownHandler, IDragHandler
	{
		public Action down;
		public Action<Vector2> moved;
		public void OnPointerDown(PointerEventData e) { down?.Invoke(); }
		public void OnDrag(PointerEventData e) { moved?.Invoke(e.delta); }
	}

	private static PortLayoutEditor open;
	private PortLayout.Data data;
	private Canvas canvas;
	private RectTransform root, zone, stick, right, top, corner;
	private readonly Dictionary<string, RectTransform> views = new Dictionary<string, RectTransform>();
	private PortLayout.Item selected; // null = выбран стик
	private Text title;

	public static void Open()
	{
		if (open != null) return;
		var root = PortLayout.MakeCanvas("PortLayoutEditor", 32000, out var canvas);
		open = canvas.gameObject.AddComponent<PortLayoutEditor>();
		open.canvas = canvas;
		open.root = root;
		open.Build();
	}

	private void Build()
	{
		data = PortLayout.Load();
		// затемнение на весь экран, заодно не пропускает касания в меню под ним
		var dim = Box("Dim", canvas.transform, new Color(0f, 0f, 0f, 0.82f));
		dim.anchorMin = Vector2.zero; dim.anchorMax = Vector2.one; dim.offsetMin = dim.offsetMax = Vector2.zero;
		dim.SetAsFirstSibling();

		zone = Box("Zone", root, new Color(0.25f, 0.63f, 1f, 0.27f));
		zone.GetComponent<Image>().raycastTarget = false;
		stick = Box("Stick", root, Color.white);
		stick.GetComponent<Image>().sprite = PortLayout.Disc(0x33, 0x99);
		OnDrag(stick, () => selected = null, null);

		foreach (var b in PortLayout.Buttons)
		{
			var item = data.Get(b);
			var rt = Box(b.name, root, b.color);
			rt.GetComponent<Image>().sprite = PortLayout.Disc(200, 255);
			rt.anchorMin = rt.anchorMax = new Vector2(1f, b.top ? 1f : 0f);
			Label(rt, b.label, 32);
			views[b.name] = rt;
			OnDrag(rt, () => selected = item, d => { item.x += d.x; item.y += d.y; Clamp(item, b); });
		}

		right = Handle(d => data.zoneRight = Mathf.Clamp(data.zoneRight + d.x / root.rect.width, 0.12f, 0.45f));
		top = Handle(d => data.zoneTop = Mathf.Clamp(data.zoneTop - d.y / root.rect.height, 0.05f, 0.70f));
		corner = Handle(d =>
		{
			data.zoneRight = Mathf.Clamp(data.zoneRight + d.x / root.rect.width, 0.12f, 0.45f);
			data.zoneTop = Mathf.Clamp(data.zoneTop - d.y / root.rect.height, 0.05f, 0.70f);
		});

		Tool("SMALL", -440f, () => Resize(-0.1f));
		Tool("LARGE", -220f, () => Resize(0.1f));
		Tool("RESET", 0f, () => { Close(false); PortLayout.Save(new PortLayout.Data()); PortTouchUI.Rebuild(); Open(); });
		Tool("CANCEL", 220f, () => Close(false));
		Tool("DONE", 440f, () => Close(true));
		var caption = PortLayout.Node("Title", root);
		caption.anchorMin = caption.anchorMax = new Vector2(0.5f, 1f);
		caption.anchoredPosition = new Vector2(0f, -310f);
		caption.sizeDelta = new Vector2(1400f, 60f);
		title = Label(caption, "", 32);
	}

	private void Resize(float step)
	{
		if (selected == null) data.stickScale = Mathf.Clamp(data.stickScale + step, 0.5f, 1.6f);
		else selected.scale = Mathf.Clamp(selected.scale + step, 0.5f, 1.8f);
	}

	private void Clamp(PortLayout.Item item, PortLayout.Button b)
	{
		float w = root.rect.width, h = root.rect.height;
		item.x = Mathf.Clamp(item.x, -w + 40f, -40f);
		item.y = b.top ? Mathf.Clamp(item.y, -h + 40f, -40f) : Mathf.Clamp(item.y, 40f, h - 40f);
	}

	private void Close(bool save)
	{
		if (save) { PortLayout.Save(data); PortTouchUI.Rebuild(); }
		open = null;
		canvas.gameObject.SetActive(false);
		Destroy(canvas.gameObject);
	}

	private void LateUpdate()
	{
		zone.anchorMin = Vector2.zero;
		zone.anchorMax = new Vector2(data.zoneRight, 1f - data.zoneTop);
		zone.offsetMin = zone.offsetMax = Vector2.zero;
		stick.anchorMin = stick.anchorMax = data.HintAnchor;
		stick.sizeDelta = Vector2.one * data.StickRadius * 2f;
		right.anchorMin = right.anchorMax = new Vector2(data.zoneRight, (1f - data.zoneTop) * 0.5f);
		top.anchorMin = top.anchorMax = new Vector2(data.zoneRight * 0.5f, 1f - data.zoneTop);
		corner.anchorMin = corner.anchorMax = new Vector2(data.zoneRight, 1f - data.zoneTop);
		foreach (var b in PortLayout.Buttons)
		{
			var item = data.Get(b);
			var rt = views[b.name];
			rt.anchoredPosition = new Vector2(item.x, item.y);
			rt.sizeDelta = Vector2.one * b.size * item.scale;
			rt.GetComponent<Image>().color = item == selected ? new Color(0.35f, 0.55f, 1f, 0.9f) : b.color;
		}
		float scale = selected == null ? data.stickScale : selected.scale;
		title.text = (selected == null ? "STICK" : selected.name) + "  " + Mathf.RoundToInt(scale * 100f) + "%   drag buttons and zone handles";
	}

	private static RectTransform Box(string name, Transform parent, Color color)
	{
		var rt = PortLayout.Node(name, parent);
		rt.gameObject.AddComponent<Image>().color = color;
		return rt;
	}

	private static void OnDrag(RectTransform rt, Action down, Action<Vector2> moved)
	{
		var drag = rt.gameObject.AddComponent<Drag>();
		drag.down = down;
		var canvas = rt.GetComponentInParent<Canvas>();
		if (moved != null) drag.moved = d => moved(d / canvas.scaleFactor);
	}

	private RectTransform Handle(Action<Vector2> moved)
	{
		var rt = Box("Handle", root, new Color(1f, 0.82f, 0.38f, 1f));
		rt.GetComponent<Image>().sprite = PortLayout.Disc(255, 255);
		rt.sizeDelta = new Vector2(70f, 70f);
		OnDrag(rt, null, moved);
		return rt;
	}

	private void Tool(string label, float x, UnityEngine.Events.UnityAction action)
	{
		var rt = Box(label, root, new Color(0.13f, 0.16f, 0.22f, 0.95f));
		rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
		rt.anchoredPosition = new Vector2(x, -220f);
		rt.sizeDelta = new Vector2(200f, 100f);
		rt.gameObject.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(action);
		Label(rt, label, 34);
	}

	private static Text Label(RectTransform parent, string value, int size)
	{
		var rt = PortLayout.Node("Label", parent);
		rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
		var text = rt.gameObject.AddComponent<Text>();
		text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		text.fontSize = size;
		text.alignment = TextAnchor.MiddleCenter;
		text.color = Color.white;
		text.text = value;
		text.raycastTarget = false;
		return text;
	}
}
