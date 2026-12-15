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

	public static event Action PlayerRepositionCompleted
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void Init()
	{
		// Порт (batch25): старт RUNNING (PortBootstrap уже ведёт цепочку PreBoot->Boot->Main->Starting).
		currentGameState = GameState.RUNNING;
		UnityEngine.Debug.Log("[DelusionManager] Init (port): state=RUNNING");
	}

	private void Update()
	{
	}

	public override void OnDestroy()
	{
	}

	public void ReturnToTitle()
	{
	}

	public void GameReset()
	{
	}

	public void DisableDemoTimer()
	{
	}

	public void ToggleCheatMode()
	{
	}

	public void ToggleDebugMode()
	{
	}

	public void ToggleAltStart()
	{
	}

	public void ResetCheatModes()
	{
	}

	private void ResetAllAchievements()
	{
	}

	public void FramerateTestLocation()
	{
	}

	public void PassTime()
	{
	}

	public void GodMode()
	{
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
		return false;
	}

	public void NewGameStarted()
	{
	}

	public void DisablePlayerDamageTrig()
	{
	}

	public void EnablePlayerDamageTrig()
	{
	}

	public void RepositionPlayer(Transform newPos, bool lockPlayerDuringLoad = false)
	{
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
	}

	public CharWorldState GetWorldState()
	{
		return m_worldState;
	}

	public GameObject GetPlayer(bool getCamera)
	{
		return null;
	}

	public void RefreshPlayer()
	{
	}

	public void PlayerForcedLook(Transform lookAt)
	{
	}

	public void CancelPlayerForcedLook()
	{
	}

	public void EnableWorldCinematics(bool cinemaIsActive, bool gameSpeedFull, bool blocksRegionLoading)
	{
	}

	public void ChangeCameraFOV()
	{
	}

	public void PlayerCameraZoom(float multiplier, bool returnToDefault, bool overTime)
	{
	}

	public void ReturnFOVToDefault()
	{
	}

	public void SetPlayerFOV(float fov)
	{
	}

	public Camera ReturnSceneryCamera()
	{
		return null;
	}

	public void UpdateState(GameState state)
	{
		currentGameState = state;
		UnityEngine.Debug.Log($"[DelusionManager] UpdateState -> {state}");
	}

	public bool CheckHardMode()
	{
		return false;
	}

	public void SetHardMode(DifficultyMode difficulty)
	{
	}

	public void CheckSteamAchievement(string achievementId)
	{
	}

	public bool TriggerSteamAchievement(string achievementId)
	{
		return false;
	}

	public void ClearSteamAchievements()
	{
	}

	public void CheckItemIsAchievement(ItemInstance itemToCheck)
	{
	}

	public void CheckUpgradeIsAchievement(ItemInstance itemToCheck)
	{
	}

	public void TriggerSteamAchievement_OnceOnly(string achieveID, string correspondingFact)
	{
	}

	public void TriggerSteamAchievement_AndFact(string achieveID, string correspondingFact)
	{
	}

	public bool TriggerSteamAchievement_IfFact(string achieveID, string factToCheck, bool factValueNeeded)
	{
		return false;
	}

	public void TriggerAchievement(string achieveID)
	{
	}

	public void AchieveHardMode()
	{
	}

	private void UpdateFOVZoomOverTime()
	{
	}

	public void DemoComplete()
	{
	}

	[IteratorStateMachine(typeof(_003CDemoCompleteTimer_003Ed__112))]
	private IEnumerator DemoCompleteTimer()
	{
		return null;
	}

	public void ToggleObjectArray(GameObject[] array, bool isOn)
	{
	}
}
