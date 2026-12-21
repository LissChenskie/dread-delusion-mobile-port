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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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

	// Порт: для AfterLoadAndFade (ожидание конца старта игры перед fade-in).
	public bool IsWaitingForGameToStart
	{
		get
		{
			return waitingForGameToStart;
		}
	}
	// Порт (batch114): флаг старта игры (оригинал: байт +184 в StartGame).
	private bool gameStartedPending;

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
	UnityEngine.Debug.Log("DeluionManager Init!");
	var input = DelusionInput.Instance;
	if (input != null) input.DebugSave += DebugSave;
	// Порт (batch25): старт RUNNING (PortBootstrap уже ведёт цепочку PreBoot->Boot->Main->Starting). Debug1-10/DebugPublic подписки оригинала не восстановлены (токены хендлеров не разрешены; на Android клавиш нет, F5/F9 — Inquisitor).
	currentGameState = GameState.RUNNING;
	RefreshPlayer();
	UnityEngine.Debug.Log("[DelusionManager] Init (port): state=RUNNING");
	}

	private void Update()
	{
		// Оригинал: SteamClient.RunCallbacks() пропущен (Steam на Android не инициализируется).
		if (simulateLowFramerate)
		{
			UnityEngine.Application.targetFrameRate = UnityEngine.Random.Range(minFramerate, maxFramerate);
		}
		UpdateFOVZoomOverTime();
	}

	public override void OnDestroy()
	{
	if (DelusionInput.Instance != null)
	{
		DelusionInput.Instance.DebugSave -= DebugSave;
	}
	}

	public void ReturnToTitle()
	{
		// ISIL ReturnToTitle: FadeAndLoadScene([sceneControl+72]) = menuScene (заглавная сцена), а не bootScene.
		// В оригинальном потоке Boot всегда загружен — повторная аддитивная загрузка дала бы дубли менеджеров/UI.
		var sc = DelusionSceneControl.Instance;
		sc.FadeAndLoadScene(PortFlags.FaithfulBoot ? sc.menuScene : sc.bootScene);
		GameReset();
	}

	public void GameReset()
	{
		// Оригинал (batch114): StopAllCoroutines -> ReturnFOVToDefault -> ResetGameSave -> ResetFacts -> ResetRegions(+scene manager) ->
		// Airship Reset -> Tasks.Restart -> Stats.ResetAllStats -> Books.ResetMap -> DrunkFilters(0) -> Note.CancelQueue ->
		// Alchemy.ClearAllSlots -> Buffs.Restart -> MusicMommy.ExitAirship -> DeleteAllDemoSaves. Все вызовы null-guarded.
		StopAllCoroutines();
		ReturnFOVToDefault();
		var save = DelusionSave.Instance;
		if (save != null)
		{
			save.ResetGameSave();
		}
		if (save != null && save.Facts != null)
		{
			save.Facts.ResetFacts();
		}
		var regions = DelusionRegions.Instance;
		if (regions != null)
		{
			regions.ResetRegions();
		}
		var rsm = RegionSceneManager.Instance;
		if (rsm != null)
		{
			rsm.ResetRegions();
			rsm.AllowLoadingRegions(true);
		}
		var invClear = DelusionInventory.Instance;
		if (invClear != null && invClear.inventoryData != null && invClear.inventoryData.inventoryDataList != null)
		{
			invClear.inventoryData.inventoryDataList.Clear();
		}
		var airship = AirshipUpgradeSystem.Instance;
		if (airship != null)
		{
			airship.Reset();
		}
		var tasks = DelusionTasks.Instance;
		if (tasks != null)
		{
			tasks.Restart();
		}
		var stats = DelusionStats.Instance;
		if (stats != null)
		{
			stats.ResetAllStats();
		}
		var books = DelusionBooks.Instance;
		if (books != null)
		{
			books.ResetMap();
		}
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.DrunkFilters(0);
		}
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.CancelQueue();
		}
		var alchemy = DelusionAlchemy.Instance;
		if (alchemy != null)
		{
			alchemy.ClearAllSlots();
		}
		var buffs = DelusionBuffs.Instance;
		if (buffs != null)
		{
			buffs.Restart();
		}
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.ExitAirship();
		}
		if (save != null)
		{
			save.DeleteAllDemoSaves();
		}
		debugCheatMode = false;
		godMode = false;
		screenshotMode = false;
		screenshotCanvas.alpha = 1f;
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
	UnityEngine.Debug.Log("Toggling cheat mode.");
	var note = DelusionNote.Instance;
	if (!debugCheatMode)
	{
		if (note != null) note.StartSimpleNote("EmblemMind", "CHEAT_MODE", false);
		debugCheatMode = true;
	}
	else
	{
		if (note != null) note.StartSimpleNote("EmblemCross", "CHEAT_OFF", false);
		debugCheatMode = false;
		godMode = false;
		screenshotMode = false;
		if (screenshotCanvas != null) screenshotCanvas.alpha = 1f;
	}
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

		public void ToggleDebugMode()
	{
	UnityEngine.Debug.Log("Toggling debug mode.");
	var note = DelusionNote.Instance;
	if (!debugMode)
	{
		if (note != null) note.StartSimpleNote("EmblemMind", "DEBUG_ON", false);
		debugMode = true;
	}
	else
	{
		if (note != null) note.StartSimpleNote("EmblemCross", "DEBUG_OFF", false);
		debugMode = false;
	}
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void ToggleAltStart()
	{
	UnityEngine.Debug.Log("Toggling alt start mode.");
	var note = DelusionNote.Instance;
	if (!altStart)
	{
		if (note != null) note.StartSimpleNote("EmblemMind", "ALTS_OFF", false);
		altStart = true;
	}
	else
	{
		if (note != null) note.StartSimpleNote("EmblemCross", "ALTS_ON", false);
		altStart = false;
	}
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void ResetCheatModes()
	{
	debugCheatMode = false;
	godMode = false;
	screenshotMode = false;
	if (screenshotCanvas != null) screenshotCanvas.alpha = 1f;
	}

	private void ResetAllAchievements()
	{
	var note = DelusionNote.Instance;
	if (note != null) note.StartSimpleNote("EmblemCross", "CHEAT_RESET_ACHIEVEMENTS", false);
	// Порт: SteamUserStats.ResetAll/StoreStats/RequestCurrentStats заменены сбросом PortAchievement_* (ачивки на Android — PlayerPrefs).
	AchievementsInterface.ResetAllPortAchievements();
	}

	public void FramerateTestLocation()
	{
	var dest = new UnityEngine.GameObject("Fake Teleport Dest");
	dest.transform.position = new UnityEngine.Vector3(538.12f, -15.44f, -1680.23f);
	RepositionPlayer(dest.transform);
	if (playerLook != null) playerLook.LookSetValues(0f, 0f);
	}

	public void PassTime()
	{
	var dn = DelusionDayNight.Instance;
	if (dn != null) dn.RootPassTime(false, false);
	}

		public void GodMode()
	{
	var note = DelusionNote.Instance;
	if (!godMode)
	{
		if (note != null) note.StartSimpleNote("EmblemArmour", "CHEAT_GOD", false);
		godMode = true;
	}
	else
	{
		if (note != null) note.StartSimpleNote("EmblemCross", "CHEAT_GOD_OFF", false);
		godMode = false;
	}
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void DebugTestKeysSFX()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void DebugRefreshStats()
	{
	var stats = DelusionStats.Instance;
	if (stats != null) stats.RefreshStats();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

		public void DebugNoGravity()
	{
	UnityEngine.Debug.Log("Toggling gravity cheat.");
	var note = DelusionNote.Instance;
	if (!noGravityCheat)
	{
		if (note != null) note.StartSimpleNote("EmblemGuile", "CHEAT_GRAVITY", false);
		noGravityCheat = true;
	}
	else
	{
		if (note != null) note.StartSimpleNote("EmblemCross", "CHEAT_GRAVITY_OFF", false);
		noGravityCheat = false;
	}
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void DebugLowFramerate()
	{
	var note = DelusionNote.Instance;
	if (!simulateLowFramerate)
	{
		if (note != null) note.StartNewNote(null, "Bad framerate enabled", false);
		simulateLowFramerate = true;
	}
	else
	{
		if (note != null) note.StartNewNote(null, "Framerate returns to normal", false);
		simulateLowFramerate = false;
	}
	}

	public void DebugSpawn()
	{
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ActivateDebugSpawn();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void DebugConsole()
	{
	var note = DelusionNote.Instance;
	if (note == null) return;
	UnityEngine.Debug.Log("Toggling console mode.");
	note.ConsoleVisible = !note.ConsoleVisible;
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void ScreenshotDebugMode()
	{
	UnityEngine.Debug.Log("Toggling screenshot mode.");
	if (!screenshotMode)
	{
		screenshotCanvas.alpha = 0f;
		screenshotMode = true;
	}
	else
	{
		screenshotCanvas.alpha = 1f;
		screenshotMode = false;
	}
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void DebugGlimmer()
	{
	UnityEngine.Debug.Log("Increasing Glimmers through cheat.");
	var stats = DelusionStats.Instance;
	if (stats != null) stats.IncreaseGlimmers(10, false, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	var note = DelusionNote.Instance;
	if (note != null) note.ConsoleLine("Glimmer cheat.");
	if (stats != null) stats.ChangeCoin(100, false, false);
	}

	public void GiveQuestCheat()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	var tasks = DelusionTasks.Instance;
	if (tasks == null) return;
	tasks.TaskStageTrigger("charEmberian", 10, false);
	tasks.TaskStageTrigger("charEndless", 10, false);
	tasks.TaskStageTrigger("cwkFrost", 10, false);
	tasks.TaskStageTrigger("charEmberian", 130, false);
	tasks.TaskStageTrigger("charEndless", 110, false);
	tasks.TaskStageTrigger("cwkFrost", 130, false);
	tasks.TaskStageTrigger("cradle", 10, false);
	var stats = DelusionStats.Instance;
	if (stats != null && stats.characterStats != null && stats.characterStats.simpleBuffs != null && !stats.characterStats.simpleBuffs.Contains("onPaeguth"))
	{
		stats.characterStats.simpleBuffs.Add("onPaeguth");
	}
	}

	private void GiveAllItemCheats()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	var stats = DelusionStats.Instance;
	if (stats != null) stats.ChangeCoin(9999, false, false);
	GiveItemCheat("ore", ItemRarity.Poor, 99, false);
	GiveItemCheat("ore", ItemRarity.Common, 99, false);
	GiveItemCheat("ore", ItemRarity.Fine, 99, false);
	GiveItemCheat("ore", ItemRarity.Clockwork, 20, false);
	GiveItemCheat("ore", ItemRarity.Void, 20, false);
	GiveItemCheat("ore", ItemRarity.Shroomweave, 20, false);
	GiveItemCheat("herbRed", ItemRarity.Poor, 33, false);
	GiveItemCheat("herbBlue", ItemRarity.Poor, 33, false);
	GiveItemCheat("herbYellow", ItemRarity.Poor, 33, false);
	GiveItemCheat("herbShroom", ItemRarity.Poor, 33, false);
	GiveItemCheat("ammo", ItemRarity.Poor, 999, false);
	GiveItemCheat("aqua", ItemRarity.Poor, 33, false);
	GiveItemCheat("aqua", ItemRarity.Common, 33, false);
	GiveItemCheat("aqua", ItemRarity.Fine, 33, false);
	GiveItemCheat("beer", ItemRarity.Poor, 33, false);
	GiveItemCheat("scryshroomTea", ItemRarity.Poor, 33, false);
	GiveItemCheat("cwkTea", ItemRarity.Poor, 33, false);
	GiveItemCheat("wine", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionHealth", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionMana", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionStamina", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionPoison", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionLuck", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionElixir", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionCast", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionRegen", ItemRarity.Poor, 33, false);
	GiveItemCheat("potionDef", ItemRarity.Poor, 33, false);
	GiveItemCheat("compass", ItemRarity.Poor, 1, false);
	GiveItemCheat("scope", ItemRarity.Poor, 1, false);
	GiveItemCheat("thread", ItemRarity.Poor, 33, false);
	GiveItemCheat("thread", ItemRarity.Common, 33, false);
	GiveItemCheat("writAirship", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellCharm", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellSpeed", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellHeal", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellTime", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellSlow", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellDispel", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellSummon", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellFade", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellSummonRanged", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellSummonCaster", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellSummonShield", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellBurn", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellMissile", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellFlechette", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellPoisonFlech", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellShield", ItemRarity.Poor, 1, false);
	GiveItemCheat("speedShoes", ItemRarity.Poor, 1, false);
	GiveItemCheat("superPick", ItemRarity.Poor, 1, false);
	GiveItemCheat("lockbug", ItemRarity.Poor, 1, false);
	GiveItemCheat("portalLocket", ItemRarity.Poor, 1, false);
	GiveItemCheat("parryBuckler", ItemRarity.Poor, 1, false);
	GiveItemCheat("gemGlove", ItemRarity.Poor, 1, false);
	GiveItemCheat("specs", ItemRarity.Poor, 1, false);
	GiveItemCheat("familiar", ItemRarity.Poor, 1, false);
	GiveItemCheat("vampiricAmulet", ItemRarity.Poor, 1, false);
	GiveItemCheat("guildMask", ItemRarity.Poor, 1, false);
	GiveItemCheat("perfume", ItemRarity.Poor, 1, false);
	GiveItemCheat("summonRing", ItemRarity.Poor, 1, false);
	GiveItemCheat("summonAccessory", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringRejuvinate", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringStaminaPlus", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringManaPlus", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringHealthPlus", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringStimulus", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringSpellcraft", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringStoneskin", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringFeather", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringBargain", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringPotion", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringPoisonResist", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringSturdy", ItemRarity.Poor, 1, false);
	GiveItemCheat("passport", ItemRarity.Poor, 10, false);
	GiveItemCheat("gasMask", ItemRarity.Poor, 1, false);
	GiveItemCheat("throwableKnife", ItemRarity.Poor, 33, false);
	GiveItemCheat("throwableStar", ItemRarity.Poor, 33, false);
	GiveItemCheat("visionsA", ItemRarity.Poor, 33, false);
	GiveItemCheat("loreBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("spectralFinger", ItemRarity.Poor, 1, false);
	GiveItemCheat("charmBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("barterBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("agilityBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellcastBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("crystalBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("bedBoost", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringBloodSyphon", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringMindSyphon", ItemRarity.Poor, 1, false);
	GiveItemCheat("paeguthParasite", ItemRarity.Poor, 1, false);
	GiveItemCheat("unionCharm", ItemRarity.Poor, 1, false);
	GiveItemCheat("summonSpider", ItemRarity.Poor, 1, false);
	GiveItemCheat("throwableBomb", ItemRarity.Poor, 999, false);
	GiveItemCheat("clothesWizard", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatWizard", ItemRarity.Poor, 1, false);
	GiveItemCheat("accessoryWizardLeft", ItemRarity.Poor, 1, false);
	GiveItemCheat("accessoryWizardRight", ItemRarity.Poor, 1, false);
	GiveItemCheat("spellUltima", ItemRarity.Poor, 1, false);
	GiveItemCheat("clothesEntice", ItemRarity.Poor, 1, false);
	GiveItemCheat("ringEntice", ItemRarity.Poor, 1, false);
	GiveItemCheat("hypnoticBrooch", ItemRarity.Poor, 1, false);
	GiveItemCheat("enticeAmp", ItemRarity.Poor, 1, false);
	GiveItemCheat("temporalPickaxe", ItemRarity.Poor, 1, false);
	GiveItemCheat("stealthCloak", ItemRarity.Poor, 1, false);
	GiveItemCheat("sword", ItemRarity.Poor, 1, false);
	GiveItemCheat("sword", ItemRarity.Shroomweave, 1, false);
	GiveItemCheat("dagger", ItemRarity.Poor, 1, false);
	GiveItemCheat("dagger", ItemRarity.Shroomweave, 1, false);
	GiveItemCheat("greatsword", ItemRarity.Poor, 1, false);
	GiveItemCheat("greatsword", ItemRarity.Shroomweave, 1, false);
	GiveItemCheat("bow", ItemRarity.Poor, 1, false);
	GiveItemCheat("bow", ItemRarity.Shroomweave, 1, false);
	GiveItemCheat("greatsword", ItemRarity.Clockwork, 1, false);
	GiveItemCheat("dagger", ItemRarity.Void, 1, false);
	GiveItemCheat("clothesMight", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatMight", ItemRarity.Poor, 1, false);
	GiveItemCheat("clothesDef", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatDef", ItemRarity.Poor, 1, false);
	GiveItemCheat("clothesPersona", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatPersona", ItemRarity.Poor, 1, false);
	GiveItemCheat("clothesWisdom", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatWisdom", ItemRarity.Poor, 1, false);
	GiveItemCheat("clothesGuile", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatGuile", ItemRarity.Poor, 1, false);
	GiveItemCheat("clothesEmberian", ItemRarity.Poor, 1, false);
	GiveItemCheat("hatEmberian", ItemRarity.Poor, 1, false);
	GiveItemCheat("bugSails", ItemRarity.Poor, 1, false);
	GiveItemCheat("bugHull", ItemRarity.Poor, 1, false);
	GiveItemCheat("bugCabin", ItemRarity.Poor, 1, false);
	GiveItemCheat("cwkSails", ItemRarity.Poor, 1, false);
	GiveItemCheat("cwkHull", ItemRarity.Poor, 1, false);
	GiveItemCheat("cwkCabin", ItemRarity.Poor, 1, false);
	var note = DelusionNote.Instance;
	if (note != null) note.StartSimpleNote("IconWeapons", "CHEAT_ITEMS", false);
	}

	private void GiveItemCheat(string itemID, ItemRarity rarity, int amt, bool rarityMatters)
	{
	var inv = DelusionInventory.Instance;
	if (inv == null) return;
	if (inv.GetItemFromInv(itemID, rarityMatters ? rarity : ItemRarity.Poor, rarityMatters) != null) return;
	var item = inv.CreateItem(itemID, rarity, amt);
	inv.StoreItem(item, ItemPopupMode.NoNote, 0, false);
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
	UnityEngine.Debug.Log("Listing all facts in log.");
	var save = DelusionSave.Instance;
	if (save != null && save.Facts != null) save.Facts.CheckAllFactsInDebugLog();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void SetBasicFact()
	{
	UnityEngine.Debug.Log("Setting basic fact: (DebugBool, true)");
	var save = DelusionSave.Instance;
	if (save != null && save.Facts != null) save.Facts.SetFact("DebugBool", true);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.coinJingle);
	}

	public void StartGame(string sceneName)
	{
	// ISIL StartGame: LoadSettings -> ToggleMenuCanvas(inactive) -> FadeAndLoadScene -> звук старта -> (debug) доп. сцена -> ToggleScopeScreen(false).
	// Порт: каждый вызов защищён от null, чтобы отсутствующий синглтон не обрывал запуск игры посреди цепочки.
	var startSettings = DelusionSettings.Instance;
	if (startSettings != null) startSettings.LoadSettings();
	var startGui = DelusionGUI.instance;
	if (startGui != null) startGui.ToggleMenuCanvas(DelusionGUI.MenuState.inactive, false);
	var startScenes = DelusionSceneControl.Instance;
	if (startScenes != null) startScenes.FadeAndLoadScene(sceneName);
	var startAudio = DelusionAudio.Instance;
	if (startAudio != null) startAudio.PlayAudio(startAudio.gameStart);
	if (debugMode && startScenes != null)
	{
		startScenes.LoadAdditiveScene(startScenes.additiveDebugScene);
	}
	if (startGui != null) startGui.ToggleScopeScreen(false);
	gameStartedPending = true;
	waitingForGameToStart = true;
	}

	public void StartGame_AfterLoad()
	{
		// Оригинал (batch114): если pending — лог, сброс флагов, AddTaskCompleteFacts + RefreshTasksFromDataCore, waiting=false.
		if (!gameStartedPending)
		{
			return;
		}
		UnityEngine.Debug.LogWarning("START GAME FUNCTIONS!");
		gameStartedPending = false;
		waitingForGameToStart = false;
		var tasks = DelusionTasks.Instance;
		if (tasks != null)
		{
			tasks.AddTaskCompleteFacts();
			tasks.RefreshTasksFromDataCore();
		}
	}

	private void DelayedDataRefresh()
	{
		// Оригинал (batch114): AddTaskCompleteFacts + RefreshTasksFromDataCore.
		var tasks = DelusionTasks.Instance;
		if (tasks != null)
		{
			tasks.AddTaskCompleteFacts();
			tasks.RefreshTasksFromDataCore();
		}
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
	if (player == null) player = GetPlayer(false);
	playerMove.TogglePlayerDamageTrig(false);
	}

	public void EnablePlayerDamageTrig()
	{
	if (player == null) player = GetPlayer(false);
	playerMove.TogglePlayerDamageTrig(true);
	}

	public void RepositionPlayer(Transform newPos, bool lockPlayerDuringLoad = false)
	{
	RefreshPlayer();
	if (newPos == null || player == null) return;
	player.transform.SetParent(null);
	if (playerMove != null) playerMove.NullifyPlayerMovement();
	if (playerLook != null) playerLook.ResetLook();
	if (cc != null) cc.enabled = false;
	StartCoroutine(DelayedRespawn(newPos, lockPlayerDuringLoad));
	}

	[IteratorStateMachine(typeof(_003CDelayedRespawn_003Ed__83))]
	private IEnumerator DelayedRespawn(Transform newPos, bool lockPlayerDuringLoad = false)
	{
	yield return null;
	player.transform.position = newPos.position;
	player.transform.rotation = newPos.rotation;
	playerMove.TogglePlayerDamageTrig(true);
	if (lockPlayerDuringLoad)
	{
		yield return new WaitForSecondsRealtime(0.5f);
		yield return new WaitWhile(() => RegionSceneManager.Instance.IsLoadingOrUnloading());
	}
	cc.enabled = true;
	yield return new WaitForSeconds(1f);
	yield return new WaitForEndOfFrame();
	try
	{
		m_PlayerRepositionCompleted?.Invoke();
	}
	catch (Exception ex)
	{
		UnityEngine.Debug.LogWarning($"[DelusionManager] PlayerRepositionCompleted failed: {ex.Message}");
	}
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
		// Оригинал (batch114): RefreshEquipment + RefreshInventory + лог.
		var equipment = DelusionEquipment.Instance;
		if (equipment != null)
		{
			equipment.RefreshEquipment();
		}
		var inventory = DelusionInventory.Instance;
		if (inventory != null)
		{
			inventory.RefreshInventory();
		}
		UnityEngine.Debug.LogWarning("Player Data Refreshed");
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
	if (player == null) player = UnityEngine.GameObject.Find("DreadPlayer");
	RegionSceneManager.Instance.AllowLoadingRegions(blocksRegionLoading == cinemaIsActive);
	player.SetActive(!cinemaIsActive);
	if (cinemaIsActive)
	{
		UpdateState(gameSpeedFull ? GameState.CINEMATIC_FULLSPEED : GameState.CINEMATIC);
		screenshotCanvas.alpha = 0f;
	}
	else
	{
		UpdateState(GameState.RUNNING);
		screenshotCanvas.alpha = 1f;
	}
	}

	public void ChangeCameraFOV()
	{
	if (playerCameraObj == null) playerCameraObj = GetPlayer(true);
	if (DelusionPlayerActions.Instance.equipmentItemUsed == DelusionPlayerActions.EquipmentItemUsed.scope) return;
	SetPlayerFOV(DelusionSettings.Instance.settings.defaultFieldOfView);
	}

	public void PlayerCameraZoom(float multiplier, bool returnToDefault, bool overTime)
	{
	if (playerCameraObj == null) playerCameraObj = GetPlayer(true);
	if (returnToDefault)
	{
		ReturnFOVToDefault();
		return;
	}
	DelusionSettings.Instance.RefreshSettings();
	float clamped = Mathf.Clamp(multiplier, 1f, 6f);
	float target = playerCamera.fieldOfView * clamped;
	if (!overTime)
	{
		DelusionDayNight.Instance.ScopeFog();
		SetPlayerFOV(target);
		return;
	}
	zoomOverTimeTgt = target;
	zoomVel = 0f;
	zoomOverTime = true;
	}

	public void ReturnFOVToDefault()
	{
	zoomOverTime = false;
	DelusionDayNight.Instance.ScopeFog_End();
	SetPlayerFOV(DelusionSettings.Instance.settings.defaultFieldOfView);
	}

	public void SetPlayerFOV(float fov)
	{
	fov = Mathf.Clamp(fov, 5f, 150f);
	if (playerCameraObj == null) playerCameraObj = GetPlayer(true);
	if (playerCamera != null) playerCamera.fieldOfView = fov;
	sceneryCameraObj = UnityEngine.GameObject.Find("/Far_Landscape/SceneryCamera");
	if (sceneryCameraObj != null)
	{
		sceneryCamera = sceneryCameraObj.GetComponent<Camera>();
	}
	if (sceneryCamera != null) sceneryCamera.fieldOfView = fov;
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
	bool state = AchievementsInterface.IsUnlocked(achievementId);
	DelusionNote.Instance.DebugAndConsole("[ACHIEVEMENT]: " + achievementId + " CheckStatus: " + state.ToString());
	}

	public bool TriggerSteamAchievement(string achievementId)
	{
	try
	{
		if (AchievementsInterface.IsUnlocked(achievementId))
		{
			return false;
		}
		AchievementsInterface.UnlockAchievement(achievementId);
		bool state = AchievementsInterface.IsUnlocked(achievementId);
		DelusionNote.Instance.DebugAndConsole("[ACHIEVEMENT]: " + achievementId + " UNLOCKED: " + state.ToString());
		return true;
	}
	catch (System.Exception ex)
	{
		UnityEngine.Debug.LogError(ex.ToString());
		return false;
	}
	}

	public void ClearSteamAchievements()
	{
		UnityEngine.Debug.Log("[DelusionManager] ClearSteamAchievements (Steam no-op on Android)");
	}

	public void CheckItemIsAchievement(ItemInstance itemToCheck)
	{
	if (itemToCheck.item.itemID == "deedManor") TriggerSteamAchievement("44_THORNWOOD");
	if (itemToCheck.item.itemID == "deedSepulchre") TriggerSteamAchievement("45_HOUSE_SEP");
	if (itemToCheck.item.itemID == "deedFerropolis") TriggerSteamAchievement("46_HOUSE_FER");
	if (itemToCheck.item.itemID == "deedAirship") TriggerSteamAchievement("08_MQ_AIRSHIP");
	}

	public void CheckUpgradeIsAchievement(ItemInstance itemToCheck)
	{
	if (itemToCheck.item.subItemCategory == SubItemCategory.Body || itemToCheck.item.subItemCategory == SubItemCategory.Head)
	{
		if ((int)itemToCheck.rarity == 2) TriggerSteamAchievement_AndFact("42_CLOTHES_2", "UpgradedClothingMax");
		if ((int)itemToCheck.rarity != 0) TriggerSteamAchievement_AndFact("42_CLOTHES_1", "UpgradedAnyClothing");
		if (itemToCheck.item.itemID == "clothesEmberian" || itemToCheck.item.itemID == "hatEmberian") TriggerSteamAchievement_AndFact("43_EMB_ARMOUR", "UpgradedEmberianArmour");
	}
	if (itemToCheck.item.subItemCategory == SubItemCategory.Weapon)
	{
		if ((int)itemToCheck.rarity != 0) TriggerSteamAchievement_AndFact("41_WEAPON_1", "UpgradedAnyWeapon");
		int rarityValue = (int)itemToCheck.rarity;
		if (rarityValue == 4 || rarityValue == 5 || rarityValue == 3) TriggerSteamAchievement_AndFact("41_WEAPON_2", "UpgradedWeaponMax");
	}
	}

	public void TriggerSteamAchievement_OnceOnly(string achieveID, string correspondingFact)
	{
	bool done;
	DelusionSave.Instance.Facts.GetFact(correspondingFact, out done);
	if (!done)
	{
		if (TriggerSteamAchievement(achieveID))
		{
			DelusionSave.Instance.Facts.SetFact(correspondingFact, true);
		}
	}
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
	bool fact;
	DelusionSave.Instance.Facts.GetFact(factToCheck, out fact);
	if (fact != factValueNeeded) return false;
	return TriggerSteamAchievement(achieveID);
	}

	public void TriggerAchievement(string achieveID)
	{
	if (achieveID == "NeverUsedDeathGod")
	{
		TriggerSteamAchievement_OnceOnly("80_IRONMAN", "NeverUsedDeathGod");
		return;
	}
	if (achieveID == "AngelAchievement_Merged")
	{
		TriggerSteamAchievement_OnceOnly("12_MQ_ANGEL_JOIN", "AngelEnd_Achievement");
		PS5ProgressActivity.Finish();
		if (DelusionStats.Instance.characterStats.charHardMode) AchieveHardMode();
		return;
	}
	if (achieveID == "AngelAchievement_Banished")
	{
		TriggerSteamAchievement_OnceOnly("13_MQ_ANGEL_BANISH", "AngelEnd_Achievement");
		PS5ProgressActivity.Finish();
		if (DelusionStats.Instance.characterStats.charHardMode) AchieveHardMode();
		return;
	}
	UnityEngine.Debug.LogError("[ACHIEVEMENT] - Not Found");
	}

	public void AchieveHardMode()
	{
	TriggerSteamAchievement_OnceOnly("81_HARDMODE", "HardMode_Achievement");
	}

	private void UpdateFOVZoomOverTime()
	{
	if (!zoomOverTime || playerCamera == null) return;
	float current = playerCamera.fieldOfView;
	playerCamera.fieldOfView = Mathf.SmoothDamp(current, zoomOverTimeTgt, ref zoomVel, 3f, 999f, UnityEngine.Time.unscaledDeltaTime);
	}

	public void DemoComplete()
	{
	screenshotCanvas.alpha = 0f;
	DelusionCinematics.Instance.StartDemoCTA();
	StartCoroutine(DemoCompleteTimer());
	}

	[IteratorStateMachine(typeof(_003CDemoCompleteTimer_003Ed__112))]
	private IEnumerator DemoCompleteTimer()
	{
	// Выдержка [0x181DAFD4C] не разрешена; принята 10f.
	yield return new WaitForSecondsRealtime(8f);
	var sc = DelusionSceneControl.Instance;
	if (sc != null) sc.FadeAndLoadScene(sc.menuScene);
	GameReset();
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
