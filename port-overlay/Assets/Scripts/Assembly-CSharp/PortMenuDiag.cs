using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

// Временная диагностика заглавного меню: текст на экране, пока не загружена DelusionMain. Удалить после починки.
public class PortMenuDiag : MonoBehaviour
{
	private readonly List<string> errors = new List<string>();
	private string report = "";
	private float next;
	private bool inGame;
	private DelusionGUI cachedGui;
	private GUIStyle style;
	private readonly Dictionary<Camera, int> frames = new Dictionary<Camera, int>();

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Create()
	{
		var go = new GameObject("PortMenuDiag");
		DontDestroyOnLoad(go);
		go.AddComponent<PortMenuDiag>();
	}

	private void OnEnable()
	{
		Application.logMessageReceived += OnLog;
		UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += OnRendered;
	}

	private void OnDisable()
	{
		Application.logMessageReceived -= OnLog;
		UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= OnRendered;
	}

	private void OnRendered(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam)
	{
		frames.TryGetValue(cam, out int n);
		frames[cam] = n + 1;
	}

	// Первые ошибки важнее последних: обычно они и есть причина.
	private void OnLog(string msg, string stack, LogType type)
	{
		if (type == LogType.Log || errors.Count >= 8) return;
		if (type == LogType.Warning && !msg.Contains("Dialogue")) return;
		// известный шум, чтобы не вытеснял настоящие ошибки
		if (msg.Contains("Glimmers") || (stack != null && stack.Contains("PostProcess"))) return;
		string at = string.IsNullOrEmpty(stack) ? "" : " @ " + stack.Split('\n')[0];
		string line = msg + at;
		errors.Add(line.Length > 160 ? line.Substring(0, 160) : line);
	}

	private void Update()
	{
		// В игре диагностика не нужна и стоит кадров (перебор всех объектов): выключается вместе с OnGUI.
		var game = SceneManager.GetSceneByName("DelusionMain");
		if (Time.unscaledTime < next) return;
		inGame = game.IsValid() && game.isLoaded;
		if (inGame)
		{
			next = Time.unscaledTime + 0.5f;
			report = DialogueReport();
			return;
		}
		next = Time.unscaledTime + 1f;
		var sb = new StringBuilder();
		sb.Append("DIAG faithful=").Append(PortFlags.FaithfulBoot).Append(" t=").Append((int)Time.unscaledTime)
			.Append(" scale=").Append(Time.timeScale).Append("\nscenes:");
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			var s = SceneManager.GetSceneAt(i);
			sb.Append(' ').Append(s.name).Append(s.isLoaded ? "" : "(loading)");
		}
		sb.Append(" | active=").Append(SceneManager.GetActiveScene().name);
		var gui = FindObjectOfType<DelusionGUI>(true);
		var menu = FindObjectOfType<DelusionMenu>(true);
		sb.Append("\ngui=").Append(gui != null ? gui.menuState.ToString() : "NULL")
			.Append(" menus=").Append(FindObjectsOfType<DelusionMenu>(true).Length);
		if (menu != null)
		{
			sb.Append(" title=").Append(On(menu.titleScreen)).Append(" options=").Append(On(menu.optionsScreen));
		}
		sb.Append("\ncanvas:");
		foreach (var c in FindObjectsOfType<Canvas>())
		{
			if (c.isRootCanvas) sb.Append(' ').Append(c.name).Append('/').Append(c.sortingOrder);
		}
		sb.Append("\ncameras:");
		foreach (var c in FindObjectsOfType<Camera>())
		{
			sb.Append(' ').Append(c.name).Append('(').Append(c.gameObject.scene.name).Append(",d=").Append(c.depth).Append(",on=").Append(c.enabled);
			frames.TryGetValue(c, out int n);
			sb.Append(",frames=").Append(n).Append(",rt=").Append(c.targetTexture != null).Append(')');
		}
		foreach (var c in FindObjectsOfType<Camera>())
		{
			if (c.cullingMask == 0) continue;
			sb.Append("\ncam pos=").Append(c.transform.position.ToString("F1")).Append(" fwd=").Append(c.transform.forward.ToString("F1"))
				.Append(" fov=").Append((int)c.fieldOfView).Append(" clear=").Append(c.clearFlags).Append(" mask=").Append(c.cullingMask);
		}
		int total = 0, visible = 0, shown = 0;
		var samples = new StringBuilder();
		foreach (var r in FindObjectsOfType<Renderer>())
		{
			total++;
			if (!r.isVisible) continue;
			visible++;
			var m = r.sharedMaterial;
			if (shown++ < 4)
			{
				samples.Append("\n  ").Append(r.name).Append(": ").Append(m == null ? "NO MATERIAL" :
					m.shader.name + " ok=" + m.shader.isSupported + (m.HasProperty("_Color") ? " col=" + m.GetColor("_Color").ToString("F1") : ""));
			}
		}
		sb.Append("\nrenderers=").Append(total).Append(" visible=").Append(visible).Append(samples)
			.Append("\nambient=").Append(RenderSettings.ambientLight.ToString("F1")).Append(" fog=").Append(RenderSettings.fog)
			.Append(' ').Append((int)RenderSettings.fogStartDistance).Append('-').Append((int)RenderSettings.fogEndDistance)
			.Append(" sky=").Append(RenderSettings.skybox != null ? RenderSettings.skybox.shader.name : "NULL");
		var rp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
		sb.Append("\npipeline=").Append(rp != null ? rp.name : "NULL");
		foreach (var e in errors) sb.Append("\n! ").Append(e);
		report = sb.ToString();
	}

	// Временно: что реально показывает окно разговора.
	private string DialogueReport()
	{
		if (cachedGui == null) cachedGui = FindObjectOfType<DelusionGUI>(true);
		if (cachedGui == null) return "";
		var state = cachedGui.gamePanelState;
		if (state != DelusionGUI.GamePanelState.activeSpeech && state != DelusionGUI.GamePanelState.activeChoice) return "";
		var sb = new StringBuilder("DIALOG ").Append(state);
		var dn = DelusionDialogueNEW.Instance;
		var ctrl = dn != null ? dn.GetComponent<DelusionDialogueController>() : null;
		var panel = FindObjectOfType<DialoguePanelController>(true);
		if (ctrl != null)
		{
			sb.Append("\ntext=").Append(Cut(ctrl.GetCurrentNodeText())).Append("\nchoices=").Append(ctrl.CurrentChoicesNum);
			var list = ctrl.GetCurrentChoicesText();
			if (list != null) foreach (var c in list) sb.Append("\n  [").Append(Cut(c)).Append(']');
		}
		else sb.Append("\nno controller");
		if (panel != null)
		{
			sb.Append("\nDialogueText=").Append(panel.DialogueText == null ? "NULL" : On(panel.DialogueText.gameObject) + " '" + Cut(panel.DialogueText.text) + "'")
				.Append("\nbtn1=").Append(panel.DialogueChoice1_Btn == null ? "NULL" : On(panel.DialogueChoice1_Btn.gameObject))
				.Append(" txt1=").Append(panel.DialogueChoice1_Txt == null ? "NULL" : "'" + Cut(panel.DialogueChoice1_Txt.text) + "'");
		}
		foreach (var e in errors) sb.Append("\n! ").Append(e);
		return sb.ToString();
	}

	private static string Cut(string s) { return s == null ? "null" : s.Length > 60 ? s.Substring(0, 60) : s; }

	private static string On(GameObject go)
	{
		return go == null ? "NULL" : go.activeInHierarchy ? "on" : "off";
	}

	private void OnGUI()
	{
		// в меню жёлтый текст больше не нужен, в игре показывается только во время разговора
		if (!inGame || string.IsNullOrEmpty(report)) return;
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft, wordWrap = true };
			style.normal.textColor = Color.yellow;
		}
		style.fontSize = Mathf.Max(14, Screen.height / 45);
		float w = Screen.width * 0.6f;
		GUI.Box(new Rect(0, 0, w, style.CalcHeight(new GUIContent(report), w)), report, style);
	}
}
