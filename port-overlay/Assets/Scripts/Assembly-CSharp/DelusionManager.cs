using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionManager : MonoSingleton<DelusionManager>
{
	public enum GameState
	{
		PREGAME = 0,
		SCENE_SWITCH = 1,
		RUNNING = 2,
		CHARPANELS = 3,
		SPEECH = 4,
		PAUSED = 5,
		ROLL = 6,
		REST = 7,
		BOOK = 8,
		PLAYER_DISABLED = 9,
		FORCED_LOOK = 10,
		CINEMATIC = 11,
		CINEMATIC_FULLSPEED = 12
	}

	public enum DemoLevel
	{
		OpenWorldDemo = 0,
		PlayerHouseDemo = 1
	}

	[CompilerGenerated]
	private sealed class _003CDelayedRespawn_003Ed__83 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionManager _003C_003E4__this;

		public Transform newPos;

		public bool lockPlayerDuringLoad;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedRespawn_003Ed__83(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDemoCompleteTimer_003Ed__112 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDemoCompleteTimer_003Ed__112(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private GameState currentGameState;

	// Порт (batch44): хранение world state (база возвращала константу NewGame).
	private CharWorldState m_worldState = CharWorldState.NewGame;

	public Events.EventGameState OnGameStateChanged;

	public Action OnWorldStateChange;

	public Action OnNewGame;

	public Action OnGameReset;

	public Action OnDemoTimerDisabled;

	[Header("Game Speed")]
	public float gameSpeedWhenPaused;

	public float gameSpeedCharPanels;

	[Header("InputEnabled")]
	private bool gameInputEnabled;

	[Header("Player")]
	private GameObject player;

	private GameObject playerCameraObj;

	private Camera playerCamera;

	private CharacterController cc;

	private PlayerMove playerMove;

	private PlayerLook playerLook;

	public CanvasGroup screenshotCanvas;

	[Header("Debug Cheats.")]
	public bool debugCheatMode;

	[HideInInspector]
	public bool noGravityCheat;

	[HideInInspector]
	public bool godMode;

	[HideInInspector]
	public bool quickStartingGame;

	private bool screenshotMode;

	[Header("Disable Default Spawn.")]
	public bool debugMode;

	[Header("Demo Mode.")]
	public bool demoMode;

	[Header("Hard Mode.")]
	public bool hardMode;

	[Header("Evil Darkness")]
	public bool simulateLowFramerate;

	public int minFramerate;

	public int maxFramerate;

	[Header("Alternate Start.")]
	public bool altStart;

	public DemoLevel demoLevel;

	private float defaultFogDistance;

	private bool waitingForGameToStart;

	private bool savingDisabled;

	private Camera sceneryCamera;

	private GameObject sceneryCameraObj;

	private bool zoomOverTime;

	private float zoomOverTimeTgt;

	private float zoomVel;

	public static bool TestingFrameRate;

	[CompilerGenerated]
	private static Action m_PlayerRepositionCompleted;

	public GameState CurrentGameState
	{
		get
		{
			return currentGameState;
		}
		private set
		{
			currentGameState = value;
		}
	}

	// Порт (batch47): рабочее событие перестановки игрока (в базе аксессоры были пусты).
	public static event Action PlayerRepositionCompleted
	{
		[CompilerGenerated]
		add { m_PlayerRepositionCompleted += value; }
		[CompilerGenerated]
		remove { m_PlayerRepositionCompleted -= value; }
	}

	// Порт (batch47): дефолтный FOV камеры игрока, снимается при первом RefreshPlayer.
	private float m_defaultFov = 60f;
	private bool m_defaultFovCaptured;

	public override void Init()
	{
		// Порт (batch25): старт RUNNING (PortBootstrap уже ведёт цепочку PreBoot->Boot->Main->Starting).
		currentGameState = GameState.RUNNING;
		RefreshPlayer();
		UnityEngine.Debug.Log("[DelusionManager] Init (port): state=RUNNING");
	}

	private void Update()
	{
		UpdateFOVZoomOverTime();
	}

	public override void OnDestroy()
	{
	}

	public void ReturnToTitle()
	{
		// Порт (batch47): возврат на титульную сцену Boot (цепочку ведёт PortBootstrap/BootGame).
		UpdateState(GameState.PREGAME);
		var sc = DelusionSceneControl.Instance;
		string boot = sc != null && !string.IsNullOrEmpty(sc.bootScene) ? sc.bootScene : "DelusionBoot";
		UnityEngine.SceneManagement.SceneManager.LoadScene(boot);
		UnityEngine.Debug.Log($"[DelusionManager] ReturnToTitle -> {boot}");
	}

	public void GameReset()
	{
		var save = DelusionSave.Instance;
		if (save != null)
		{
			save.ResetGameSave();
		}
		try
		{
			OnGameReset?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionManager] OnGameReset failed: {ex.Message}");
		}
		UpdateState(GameState.PREGAME);
		UnityEngine.Debug.Log("[DelusionManager] GameReset (port)");
	}

	public void DisableDemoTimer()
	{
		try
		{
			OnDemoTimerDisabled?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionManager] OnDemoTimerDisabled failed: {ex.Message}");
		}
	}

	public void ToggleCheatMode()
	{
		debugCheatMode = !debugCheatMode;
		UnityEngine.Debug.Log($"[DelusionManager] cheatMode={debugCheatMode}");
	}

	public void ToggleDebugMode()
	{
		debugMode = !debugMode;
		UnityEngine.Debug.Log($"[DelusionManager] debugMode={debugMode}");
	}

	public void ToggleAltStart()
	{
		altStart = !altStart;
		UnityEngine.Debug.Log($"[DelusionManager] altStart={altStart}");
	}

	public void ResetCheatModes()
	{
		debugCheatMode = false;
		noGravityCheat = false;
		godMode = false;
	}

	private void ResetAllAchievements()
	{
		UnityEngine.Debug.Log("[DelusionManager] ResetAllAchievements (port): Steam no-op on Android");
	}

	public void FramerateTestLocation()
	{
		UnityEngine.Debug.Log("[DelusionManager] FramerateTestLocation (port): test location pending");
	}

	public void PassTime()
	{
		// Порт (batch50): +1 игровой час через DelusionDayNight (если в сцене).
		var dn = DelusionDayNight.Instance;
		if (dn != null)
		{
			dn.PassTime(120f);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[DelusionManager] PassTime (port): no DelusionDayNight in scene");
		}
	}

	public void GodMode()
	{
		godMode = !godMode;
		UnityEngine.Debug.Log($"[DelusionManager] godMode={godMode}");
	}

	public void DebugTestKeysSFX()
	{
	}

	public void DebugRefreshStats()
	{
	}

	public void DebugNoGravity()
	{
	}

	public void DebugLowFramerate()
	{
	}

	public void DebugSpawn()
	{
	}

	public void DebugConsole()
	{
	}

	public void ScreenshotDebugMode()
	{
	}

	public void DebugGlimmer()
	{
	}

	public void GiveQuestCheat()
	{
	}

	private void GiveAllItemCheats()
	{
	}

	private void GiveItemCheat(string itemID, ItemRarity rarity, int amt, bool rarityMatters)
	{
	}

	public void DebugCharCreate()
	{
	}

	public void DebugSave()
	{
		var save = DelusionSave.Instance;
		if (save != null)
		{
			save.Save();
		}
	}

	public void CheckFactsInLog()
	{
	}

	public void SetBasicFact()
	{
	}

	public void StartGame(string sceneName)
	{
		// Порт: PortBootstrap уже загрузил цепочку сцен; фиксируем RUNNING.
		currentGameState = GameState.RUNNING;
		UnityEngine.Debug.Log($"[DelusionManager] StartGame (port) scene='{sceneName}' state=RUNNING");
	}

	public void StartGame_AfterLoad()
	{
		currentGameState = GameState.RUNNING;
	}

	private void DelayedDataRefresh()
	{
	}

	public bool ReturnSavingDisabled()
	{
		return savingDisabled;
	}

	public void NewGameStarted()
	{
		try
		{
			OnNewGame?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionManager] OnNewGame failed: {ex.Message}");
		}
		currentGameState = GameState.RUNNING;
	}

	public void DisablePlayerDamageTrig()
	{
		UnityEngine.Debug.Log("[DelusionManager] player damage triggers disabled (port)");
	}

	public void EnablePlayerDamageTrig()
	{
		UnityEngine.Debug.Log("[DelusionManager] player damage triggers enabled (port)");
	}

	public void RepositionPlayer(Transform newPos, bool lockPlayerDuringLoad = false)
	{
		// Порт (batch47): прямая перестановка (DelayedRespawn-корутина базы — заглушка-итератор).
		RefreshPlayer();
		if (newPos == null || playerMove == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionManager] RepositionPlayer (port): no newPos or no player");
			return;
		}
		PortPositionStore.Teleport(playerMove, newPos.position);
		UnityEngine.Debug.Log($"[DelusionManager] RepositionPlayer -> {newPos.position} lock={lockPlayerDuringLoad}");
		try
		{
			m_PlayerRepositionCompleted?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionManager] PlayerRepositionCompleted failed: {ex.Message}");
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedRespawn_003Ed__83))]
	private IEnumerator DelayedRespawn(Transform newPos, bool lockPlayerDuringLoad = false)
	{
		return null;
	}

	public void ChangeWorldState(CharWorldState newState)
	{
		m_worldState = newState;
		UnityEngine.Debug.Log($"[DelusionManager] ChangeWorldState -> {newState}");
		try
		{
			OnWorldStateChange?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionManager] OnWorldStateChange failed: {ex.Message}");
		}
	}

	public void SetPlayTestStats(CharacterStats stats)
	{
		var ds = DelusionStats.Instance;
		if (ds != null && stats != null)
		{
			ds.characterStats = stats;
			ds.RefreshStats();
		}
	}

	public CharWorldState GetWorldState()
	{
		return m_worldState;
	}

	public GameObject GetPlayer(bool getCamera)
	{
		RefreshPlayer();
		return getCamera ? playerCameraObj : player;
	}

	public void RefreshPlayer()
	{
		playerMove = PlayerMove.instance;
		if (playerMove == null)
		{
			var found = FindObjectOfType<PlayerMove>();
			if (found != null)
			{
				playerMove = found;
			}
		}
		if (playerMove != null)
		{
			player = playerMove.gameObject;
			cc = playerMove.controller;
			playerLook = playerMove.playerLook;
		}
		if (playerCamera == null)
		{
			playerCamera = PortBootstrap.PlayerCam;
		}
		if (playerCamera != null)
		{
			playerCameraObj = playerCamera.gameObject;
			if (!m_defaultFovCaptured)
			{
				m_defaultFov = playerCamera.fieldOfView;
				m_defaultFovCaptured = true;
			}
		}
	}

	public void PlayerForcedLook(Transform lookAt)
	{
		RefreshPlayer();
		if (playerLook != null && lookAt != null)
		{
			playerLook.EnterForcedLook(lookAt);
		}
	}

	public void CancelPlayerForcedLook()
	{
		RefreshPlayer();
		if (playerLook != null)
		{
			playerLook.ExitForcedLook();
		}
	}

	public void EnableWorldCinematics(bool cinemaIsActive, bool gameSpeedFull, bool blocksRegionLoading)
	{
		if (cinemaIsActive)
		{
			UpdateState(gameSpeedFull ? GameState.CINEMATIC_FULLSPEED : GameState.CINEMATIC);
		}
		else
		{
			UpdateState(GameState.RUNNING);
		}
		UnityEngine.Debug.Log($"[DelusionManager] cinematics active={cinemaIsActive} fullSpeed={gameSpeedFull} blocksLoading={blocksRegionLoading}");
	}

	public void ChangeCameraFOV()
	{
		ReturnFOVToDefault();
	}

	public void PlayerCameraZoom(float multiplier, bool returnToDefault, bool overTime)
	{
		RefreshPlayer();
		if (playerCamera == null)
		{
			return;
		}
		zoomOverTimeTgt = returnToDefault ? m_defaultFov : playerCamera.fieldOfView * multiplier;
		if (overTime)
		{
			zoomOverTime = true;
		}
		else
		{
			zoomOverTime = false;
			playerCamera.fieldOfView = zoomOverTimeTgt;
		}
	}

	public void ReturnFOVToDefault()
	{
		RefreshPlayer();
		zoomOverTimeTgt = m_defaultFov;
		zoomOverTime = false;
		if (playerCamera != null)
		{
			playerCamera.fieldOfView = m_defaultFov;
		}
	}

	public void SetPlayerFOV(float fov)
	{
		RefreshPlayer();
		if (playerCamera != null)
		{
			playerCamera.fieldOfView = fov;
		}
	}

	public Camera ReturnSceneryCamera()
	{
		if (sceneryCamera != null)
		{
			return sceneryCamera;
		}
		foreach (var cam in FindObjectsOfType<Camera>(true))
		{
			if (cam.gameObject.name.IndexOf("Scenery", StringComparison.OrdinalIgnoreCase) >= 0
				|| cam.gameObject.name.IndexOf("Airship", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				sceneryCamera = cam;
				sceneryCameraObj = cam.gameObject;
				break;
			}
		}
		return sceneryCamera;
	}

	public void UpdateState(GameState state)
	{
		GameState previousState = currentGameState;
		currentGameState = state;
		// Порт (batch47): скорость мира по состояниям (поля сцены Boot); RUNNING/CINEMATIC_FULLSPEED = 1.
		switch (state)
		{
			case GameState.PAUSED:
				UnityEngine.Time.timeScale = gameSpeedWhenPaused;
				break;
			case GameState.CHARPANELS:
				UnityEngine.Time.timeScale = gameSpeedCharPanels > 0f ? gameSpeedCharPanels : 1f;
				break;
			case GameState.CINEMATIC:
				UnityEngine.Time.timeScale = gameSpeedWhenPaused;
				break;
			default:
				UnityEngine.Time.timeScale = 1f;
				break;
		}
		UnityEngine.Debug.Log($"[DelusionManager] UpdateState -> {state} timeScale={UnityEngine.Time.timeScale}");
		try
		{
			if (OnGameStateChanged != null)
			{
				OnGameStateChanged.Invoke(state, previousState);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionManager] OnGameStateChanged failed: {ex.Message}");
		}
	}

	public bool CheckHardMode()
	{
		return hardMode;
	}

	public void SetHardMode(DifficultyMode difficulty)
	{
		hardMode = difficulty == DifficultyMode.HardMode;
		if (characterStatsPlaceholderHardMode() != null)
		{
			characterStatsPlaceholderHardMode().charHardMode = hardMode;
		}
		UnityEngine.Debug.Log($"[DelusionManager] hardMode={hardMode}");
	}

	private CharacterStats characterStatsPlaceholderHardMode()
	{
		var ds = DelusionStats.Instance;
		return ds != null ? ds.characterStats : null;
	}

	public void CheckSteamAchievement(string achievementId)
	{
		UnityEngine.Debug.Log($"[DelusionManager] CheckSteamAchievement '{achievementId}' (Steam no-op on Android)");
	}

	public bool TriggerSteamAchievement(string achievementId)
	{
		UnityEngine.Debug.Log($"[DelusionManager] TriggerSteamAchievement '{achievementId}' (Steam no-op on Android)");
		return false;
	}

	public void ClearSteamAchievements()
	{
		UnityEngine.Debug.Log("[DelusionManager] ClearSteamAchievements (Steam no-op on Android)");
	}

	public void CheckItemIsAchievement(ItemInstance itemToCheck)
	{
		if (itemToCheck != null)
		{
			UnityEngine.Debug.Log($"[DelusionManager] CheckItemIsAchievement '{itemToCheck.itemInstanceID}' (Steam no-op)");
		}
	}

	public void CheckUpgradeIsAchievement(ItemInstance itemToCheck)
	{
		if (itemToCheck != null)
		{
			UnityEngine.Debug.Log($"[DelusionManager] CheckUpgradeIsAchievement '{itemToCheck.itemInstanceID}' (Steam no-op)");
		}
	}

	public void TriggerSteamAchievement_OnceOnly(string achieveID, string correspondingFact)
	{
		var save = DelusionSave.Instance;
		if (save == null || string.IsNullOrEmpty(correspondingFact))
		{
			TriggerSteamAchievement(achieveID);
			return;
		}
		bool already;
		if (save.Facts.GetFact(correspondingFact, out already) && already)
		{
			return;
		}
		save.Facts.SetFact(correspondingFact, true);
		save.TriggerFactEvent();
		TriggerSteamAchievement(achieveID);
	}

	public void TriggerSteamAchievement_AndFact(string achieveID, string correspondingFact)
	{
		TriggerSteamAchievement(achieveID);
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(correspondingFact))
		{
			save.Facts.SetFact(correspondingFact, true);
			save.TriggerFactEvent();
		}
	}

	public bool TriggerSteamAchievement_IfFact(string achieveID, string factToCheck, bool factValueNeeded)
	{
		bool condition = FactDB.ValidateFactCondition(factToCheck, factValueNeeded ? "true" : "false", EFactValueCondition.Equal, false);
		if (!condition)
		{
			return false;
		}
		TriggerSteamAchievement(achieveID);
		return true;
	}

	public void TriggerAchievement(string achieveID)
	{
		// Порт (batch47): ачивка = факт ACHIEVEMENT_<id> (Steam-вызов — no-op).
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(achieveID))
		{
			save.Facts.SetFact("ACHIEVEMENT_" + achieveID, true);
		}
		TriggerSteamAchievement(achieveID);
	}

	public void AchieveHardMode()
	{
		if (hardMode)
		{
			TriggerAchievement("HardMode");
		}
	}

	private void UpdateFOVZoomOverTime()
	{
		if (!zoomOverTime || playerCamera == null)
		{
			return;
		}
		float current = playerCamera.fieldOfView;
		float next = Mathf.SmoothDamp(current, zoomOverTimeTgt, ref zoomVel, 0.25f, Mathf.Infinity, UnityEngine.Time.unscaledDeltaTime);
		playerCamera.fieldOfView = next;
		if (Mathf.Abs(next - zoomOverTimeTgt) < 0.05f)
		{
			playerCamera.fieldOfView = zoomOverTimeTgt;
			zoomOverTime = false;
			zoomVel = 0f;
		}
	}

	public void DemoComplete()
	{
		UnityEngine.Debug.Log("[DelusionManager] DemoComplete (port): demo end screen pending");
	}

	[IteratorStateMachine(typeof(_003CDemoCompleteTimer_003Ed__112))]
	private IEnumerator DemoCompleteTimer()
	{
		return null;
	}

	public void ToggleObjectArray(GameObject[] array, bool isOn)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null)
			{
				go.SetActive(isOn);
			}
		}
	}
}
