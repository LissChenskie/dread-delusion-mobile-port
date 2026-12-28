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

	private int loadedFrames;

	private float loadedAt;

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
		if (problems.Contains(message))
		{
			return;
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
		if (pm == null || pm.controller == null)
		{
			return;
		}
		if (done)
		{
			RescueFromVoid(pm);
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
			loadedFrames = 0;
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
		// Включить регион/подрегион точки старта (без этого геометрия корабля остаётся выключенной).
		if (loadedFrames == 0)
		{
			loadedAt = Time.realtimeSinceStartup;
		}
		loadedFrames++;
		if (loadedFrames == 3 || loadedFrames % 120 == 0)
		{
			ActivateRegionsAt(target);
		}
		if (HasFloor(pm))
		{
			groundFrames++;
		}
		else
		{
			groundFrames = 0;
			// Сохранённая позиция без пола (записана во время падения) — автоматически на точку старта.
			var spawns = FindObjectOfType<SpawnPointManager>();
			if (Time.realtimeSinceStartup - loadedAt > 15f && spawns != null && spawns.gameStartSpawn != null)
			{
				Vector3 start = spawns.gameStartSpawn.position;
				float away = Vector3.Distance(start, target);
				if (away > 1f && away < 400f)
				{
					target = start;
					loadedFrames = 1;
					loadedAt = Time.realtimeSinceStartup;
				}
			}
		}
		if (groundFrames > 5)
		{
			Release(pm);
		}
	}

	private static void ActivateRegionsAt(Vector3 point)
	{
		var inside = new List<RegionTrigger>();
		foreach (var trigger in FindObjectsOfType<RegionTrigger>())
		{
			var col = trigger.GetComponent<Collider>();
			if (col != null && col.bounds.Contains(point))
			{
				inside.Add(trigger);
			}
		}
		// Сначала мастер-регионы, потом подрегионы.
		inside.Sort((x, y) => x.thisRegionType.CompareTo(y.thisRegionType));
		foreach (var trigger in inside)
		{
			trigger.ForceEnter();
		}
	}

	// Пол — любой твёрдый коллайдер под точкой, кроме коллайдеров самого игрока (их RegionTrigger обманывал проверку).
	private bool HasFloor(PlayerMove pm)
	{
		foreach (var hit in Physics.RaycastAll(target + Vector3.up, Vector3.down, 40f, ~0, QueryTriggerInteraction.Ignore))
		{
			if (hit.collider.transform.IsChildOf(pm.transform) || hit.collider.GetComponent<RegionTrigger>() != null)
			{
				continue;
			}
			ground = hit.collider.name + " (" + hit.distance.ToString("F1") + " м)";
			return true;
		}
		ground = "пола под точкой старта НЕТ";
		return false;
	}

	private Vector3 safePosition;

	private Vector3 previousPosition;

	private bool hasSafePosition;

	private float groundedTime;

	// Страховка: провалился сквозь пол (под игроком в 200 м вообще ничего нет) — вернуть на последнее твёрдое место.
	private void RescueFromVoid(PlayerMove pm)
	{
		Vector3 pos = pm.transform.position;
		// Скачок за один кадр — это телепорт/перемещение игрой, старое место забываем.
		if ((pos - previousPosition).sqrMagnitude > 100f)
		{
			hasSafePosition = false;
		}
		previousPosition = pos;
		var actions = DelusionPlayerActions.Instance;
		if (!pm.controller.enabled || (actions != null && actions.CheckAirshipActive()))
		{
			hasSafePosition = false;
			return;
		}
		if (pm.controller.isGrounded)
		{
			groundedTime += Time.deltaTime;
			if (groundedTime > 0.5f)
			{
				safePosition = pos;
				hasSafePosition = true;
			}
			return;
		}
		groundedTime = 0f;
		if (!hasSafePosition || pos.y > safePosition.y - 8f)
		{
			return;
		}
		foreach (var hit in Physics.RaycastAll(pos + Vector3.up, Vector3.down, 200f, ~0, QueryTriggerInteraction.Ignore))
		{
			if (!hit.collider.transform.IsChildOf(pm.transform))
			{
				return;
			}
		}
		Debug.LogWarning("[PortBoot] fell through the world at " + pos + ", restoring " + safePosition);
		ActivateRegionsAt(safePosition);
		pm.controller.enabled = false;
		pm.transform.position = safePosition + Vector3.up * 0.3f;
		previousPosition = pm.transform.position;
		pm.PortResetFall();
		pm.controller.enabled = true;
	}

	// После Update игрока: обнуляем накопленное падение каждый кадр удержания.
	private void LateUpdate()
	{
		var pm = PlayerMove.instance;
		if (!done && hasTarget && pm != null)
		{
			pm.PortResetFall();
		}
	}

	private void Release(PlayerMove pm)
	{
		pm.transform.position = target;
		pm.PortResetFall();
		pm.controller.enabled = true;
		done = true;
		Active = false;
		doneAt = Time.realtimeSinceStartup;
		Debug.Log("[PortBoot] world loaded, player released at " + target);
	}

	private void OnGUI()
	{
		useGUILayout = false;
		var gui = DelusionGUI.instance;
		// Окна игры (пролог, создание персонажа) не закрываем: ими можно пользоваться, пока мир грузится.
		if (gui != null && (gui.gamePanelState != DelusionGUI.GamePanelState.inactive || gui.menuState != DelusionGUI.MenuState.inactive))
		{
			return;
		}
		if (done)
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
		// Подробности — только если загрузка явно застряла.
		if (Time.realtimeSinceStartup - started > 180f)
		{
			GUI.Label(new Rect(Screen.width * 0.04f, Screen.height * 0.28f, Screen.width * 0.92f, Screen.height * 0.55f), Status(), small);
		}
		if (!done && SceneManager.GetSceneByName(SceneName).isLoaded && Time.realtimeSinceStartup - started > 90f)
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
		var regions = DelusionRegions.Instance;
		if (regions != null)
		{
			text += "\nзона: " + regions.currentMasterRegion + " / " + regions.currentSubRegion;
		}
		text += " | стики: " + SimpleInput.GetAxis("Horizontal").ToString("F1") + " " + SimpleInput.GetAxis("Vertical").ToString("F1")
			+ " / " + SimpleInput.GetAxis("LookX").ToString("F1") + " " + SimpleInput.GetAxis("LookY").ToString("F1");
		foreach (var line in problems)
		{
			text += "\n" + line;
		}
		return text;
	}
}
