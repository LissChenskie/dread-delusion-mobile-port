using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Порт: экран загрузки мира. Держит игрока на точке старта, пока REGION_Starting не загружен и под ногами нет пола,
// и пишет на экране, на чём стоит загрузка (чтобы по одному скриншоту было видно причину). Без таймаута «отпустить в пустоту».
public class PortWorldLoading : MonoBehaviour
{
	private const string SceneName = "REGION_Starting";

	public static bool Active;

	private readonly List<string> problems = new List<string>();

	private Vector3 target;

	private bool hasTarget;

	private bool done;

	private float started;

	private float doneAt;

	private float lastRequest;

	private int groundFrames;

	private string ground = "ещё не проверялся";

	private GUIStyle big;

	private GUIStyle small;

	private void OnEnable()
	{
		Active = true;
		done = false;
		started = Time.realtimeSinceStartup;
		Application.logMessageReceived += OnLog;
	}

	private void OnDisable()
	{
		Active = false;
		Application.logMessageReceived -= OnLog;
	}

	private void OnLog(string message, string stack, LogType type)
	{
		bool error = type == LogType.Error || type == LogType.Exception;
		if (!error && !message.Contains("[RegionMgr]"))
		{
			return;
		}
		if (message.Length > 150)
		{
			message = message.Substring(0, 150);
		}
		problems.Add(message);
		if (problems.Count > 8)
		{
			problems.RemoveAt(0);
		}
	}

	private void Update()
	{
		var pm = PlayerMove.instance;
		if (pm == null || pm.controller == null || done)
		{
			return;
		}
		if (!hasTarget)
		{
			if (!PortPositionStore.TryLoad(out target))
			{
				var spawns = FindObjectOfType<SpawnPointManager>();
				if (spawns == null || spawns.gameStartSpawn == null)
				{
					return;
				}
				target = spawns.gameStartSpawn.position;
			}
			hasTarget = true;
		}
		pm.controller.enabled = false;
		pm.transform.position = target;

		bool loaded = SceneManager.GetSceneByName(SceneName).isLoaded;
		if (!loaded)
		{
			groundFrames = 0;
			// Повторный запрос раз в 15 с: LoadRegion не запускает вторую загрузку, если первая ещё идёт.
			if (Time.realtimeSinceStartup - started > 10f && Time.realtimeSinceStartup - lastRequest > 15f)
			{
				lastRequest = Time.realtimeSinceStartup;
				var rsm = RegionSceneManager.Instance;
				if (rsm != null)
				{
					rsm.AllowLoadingRegions(true);
					rsm.LoadRegion(DreadMasterRegions.Starting);
				}
			}
			return;
		}
		RaycastHit hit;
		if (Physics.Raycast(target + Vector3.up, Vector3.down, out hit, 40f, ~(1 << pm.gameObject.layer), QueryTriggerInteraction.Ignore))
		{
			ground = hit.collider.name + " (" + hit.distance.ToString("F1") + " м)";
			groundFrames++;
		}
		else
		{
			ground = "пола под точкой старта НЕТ";
			groundFrames = 0;
		}
		if (groundFrames > 5)
		{
			Release(pm);
		}
	}

	private void Release(PlayerMove pm)
	{
		pm.controller.enabled = true;
		done = true;
		Active = false;
		doneAt = Time.realtimeSinceStartup;
		Debug.Log("[PortBoot] world loaded, player released at " + target);
	}

	private void OnGUI()
	{
		var gui = DelusionGUI.instance;
		// Окна игры (пролог, создание персонажа) не закрываем: ими можно пользоваться, пока мир грузится.
		if (gui != null && (gui.gamePanelState != DelusionGUI.GamePanelState.inactive || gui.menuState != DelusionGUI.MenuState.inactive))
		{
			return;
		}
		// После загрузки сведения ещё минуту видны мелко сверху — на случай «загрузилось, но ничего не видно».
		if (done && Time.realtimeSinceStartup - doneAt > 60f)
		{
			return;
		}
		if (big == null)
		{
			big = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
			small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft, wordWrap = true };
		}
		big.fontSize = Screen.height / 14;
		small.fontSize = Screen.height / 36;
		GUI.depth = -1000;
		if (!done)
		{
			var old = GUI.color;
			GUI.color = Color.black;
			GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
			GUI.color = old;
			int seconds = (int)(Time.realtimeSinceStartup - started);
			GUI.Label(new Rect(0, Screen.height * 0.08f, Screen.width, Screen.height * 0.16f), "Загрузка мира… " + seconds + " с", big);
		}
		GUI.Label(new Rect(Screen.width * 0.04f, done ? 0f : Screen.height * 0.28f, Screen.width * (done ? 0.55f : 0.92f), Screen.height * 0.6f), Status(), small);
		if (!done && SceneManager.GetSceneByName(SceneName).isLoaded && Time.realtimeSinceStartup - started > 20f)
		{
			// Сохранённая позиция без пола (например, записанная во время падения): дать вернуться на старт.
			if (GUI.Button(new Rect(Screen.width * 0.3f, Screen.height * 0.86f, Screen.width * 0.4f, Screen.height * 0.1f), "Перенести на точку старта"))
			{
				PortPositionStore.Clear(DelusionSave.Instance.saveSlot);
				hasTarget = false;
			}
		}
	}

	private string Status()
	{
		var rsm = RegionSceneManager.Instance;
		var pm = PlayerMove.instance;
		string text = "регион: " + (rsm != null ? rsm.DebugStatus(DreadMasterRegions.Starting) : "нет RegionSceneManager");
		text += " | сцена загружена: " + (SceneManager.GetSceneByName(SceneName).isLoaded ? "да" : "нет");
		text += " | сцена в сборке: " + (Application.CanStreamedLevelBeLoaded(SceneName) ? "да" : "НЕТ");
		text += "\nигрок: " + (pm != null ? pm.transform.position.ToString("F0") : "нет") + " | пол: " + ground;
		text += " | память: " + (UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20) + " / " + SystemInfo.systemMemorySize + " МБ";
		foreach (var line in problems)
		{
			text += "\n" + line;
		}
		return text;
	}
}
