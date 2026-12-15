using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

// Порт: минимальная инициализация GUI (batch24). Поля/сигнатуры — как в дампе;
// Init прячет авторские панели меню/игровую панель сцены и показывает HUD (в оригинале
// это делали тела методов, у нас они были пустые — отсюда висящая панель OPTIONS).
public class DelusionGUI : MonoSingleton<DelusionGUI>
{
	public enum MenuState
	{
		inactive = 0,
		pause = 1,
		title = 2,
		cinematic = 3
	}

	public enum GamePanelState
	{
		inactive = 0,
		activePanel = 1,
		activeSpeech = 2,
		activeChoice = 3,
		activeRoll = 4,
		activeRest = 5,
		activeShop = 6,
		activeCraft = 7,
		activeBook = 8,
		activeQuestNote = 9,
		activeCharCreation = 10,
		cinematic = 11,
		playerHouse = 12,
		debugSpawn = 13
	}

	[CompilerGenerated]
	private sealed class _003CDelayedGUIChange_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int delayFrames;

		public DelusionGUI _003C_003E4__this;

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
		public _003CDelayedGUIChange_003Ed__47(int _003C_003E1__state)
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

	public MenuState menuState;

	public bool hideUseIcon;

	public GamePanelState gamePanelState;

	[Header("Managers")]
	public DelusionCinematics delusionCinematics;

	[Header("GUI Canvases")]
	public GameObject menuCanvas;

	public GameObject gamePanelCanvas;

	public GameObject hudCanvas;

	public GameObject hudToggle;

	[Header("HUD objects")]
	public HUDFlashScript flashScript;

	public EnemyHealthBar enemyHealthBar;

	public GameObject scopeScreen;

	public FadeCanvas fadeCanvasScript;

	public GameObject[] hideWhileOnAirship;

	private DelusionInputAsset controls;

	[CompilerGenerated]
	private Action m_OnGUIExit;

	[CompilerGenerated]
	private Action m_OnScreenFadeComplete;

	[CompilerGenerated]
	private Action m_OnGUIChange;

	public new static DelusionGUI instance;

	private bool cursorEnabled;

	public static readonly bool UseConsoleLayout;

	public event Action OnGUIExit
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

	public event Action OnScreenFadeComplete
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

	public event Action OnGUIChange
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

	private void OnEnable()
	{
	}

	public override void OnDestroy()
	{
	}

	public override void Init()
	{
		instance = this;
		menuState = MenuState.inactive;
		gamePanelState = GamePanelState.inactive;
		if (menuCanvas != null)
		{
			menuCanvas.SetActive(false);
		}
		if (gamePanelCanvas != null)
		{
			gamePanelCanvas.SetActive(false);
		}
		if (hudCanvas != null)
		{
			hudCanvas.SetActive(true);
		}
		if (hudToggle != null)
		{
			hudToggle.SetActive(true);
		}
		UnityEngine.Debug.Log("[DelusionGUI] Init (port): menu/panel hidden, HUD shown");
	}

	public void Restart()
	{
	}

	public void ScreenFadeCompleted()
	{
	}

	private void CancelInput()
	{
	}

	private bool TryCloseConfirmScreen()
	{
		return false;
	}

	private void MenuInput(bool fromSystem = false)
	{
	}

	public void TriggerInventory()
	{
	}

	private bool InventoryIsActive()
	{
		return false;
	}

	private void InventoryInput()
	{
	}

	private void PlayAudioJournalOpen()
	{
	}

	private void PlayAudioJournalClose()
	{
	}

	public void ToggleCinematics(bool isActive, MenuState nextMenuState)
	{
	}

	public void ToggleMenuCanvas(MenuState newMenuState, bool hasSound)
	{
		menuState = newMenuState;
		bool menuOn = newMenuState != MenuState.inactive;
		if (menuCanvas != null)
		{
			menuCanvas.SetActive(menuOn);
		}
		if (hudCanvas != null)
		{
			hudCanvas.SetActive(!menuOn);
		}
		UnityEngine.Debug.Log($"[DelusionGUI] ToggleMenuCanvas -> {newMenuState}");
	}

	public void ShowHUDWhileOnAirship(bool show)
	{
	}

	public void ToggleCharPanelCanvas(GamePanelState newGamePanelState)
	{
		gamePanelState = newGamePanelState;
		if (gamePanelCanvas != null)
		{
			gamePanelCanvas.SetActive(newGamePanelState != GamePanelState.inactive);
		}
		UnityEngine.Debug.Log($"[DelusionGUI] ToggleCharPanelCanvas -> {newGamePanelState}");
	}

	public void GUIChangeEvent()
	{
	}

	public void DelayedGUIChangeEvent()
	{
	}

	[IteratorStateMachine(typeof(_003CDelayedGUIChange_003Ed__47))]
	private IEnumerator DelayedGUIChange(int delayFrames)
	{
		return null;
	}

	public void DeactivateGUI()
	{
		menuState = MenuState.inactive;
		gamePanelState = GamePanelState.inactive;
		if (menuCanvas != null)
		{
			menuCanvas.SetActive(false);
		}
		if (gamePanelCanvas != null)
		{
			gamePanelCanvas.SetActive(false);
		}
		if (hudCanvas != null)
		{
			hudCanvas.SetActive(true);
		}
	}

	public void OpenMap()
	{
	}

	public void ActivateDialogueSpeech()
	{
		ToggleCharPanelCanvas(GamePanelState.activeSpeech);
	}

	public void ActivateDialogueChoice()
	{
		ToggleCharPanelCanvas(GamePanelState.activeChoice);
	}

	public void ActivateItem()
	{
	}

	public void ActivateShopCanvas(List<ItemInstance> buyList, SellCategory[] sellCats)
	{
	}

	internal void ActivateCraftingCanvas()
	{
	}

	internal void ActivateAlchemyCanvas()
	{
	}

	internal void ActivateAirshipCanvas()
	{
	}

	internal void ActivateBook()
	{
	}

	internal void ActivateDebugSpawn()
	{
	}

	internal void ActivateCharCreation()
	{
	}

	internal void ActivateQuestNote()
	{
	}

	public void ActivatePlayerHousePanel(PlayerHouse playerHouseScript)
	{
	}

	public void ActivateLibraryPanel()
	{
	}

	private void UpdateStates()
	{
	}

	public void AcceptItem()
	{
	}

	public void CloseCharacterPanels()
	{
	}

	public void ClearSelectedObject()
	{
	}

	public void ChangeControlInput()
	{
	}

	private void MouseDeactivate()
	{
	}

	private void MouseActivate()
	{
	}

	private void Update()
	{
	}

	public void UpdateMainGameState()
	{
	}

	public void ToggleScopeScreen(bool isActive)
	{
	}

	public void FlashRedScreen()
	{
		// Batch44: вспышка урона через HUDFlashScript (если назначена в сцене).
		if (flashScript != null)
		{
			flashScript.EnableRedFlash();
		}
	}

	public void FlashWhiteScreen()
	{
		if (flashScript != null)
		{
			flashScript.EnableWhiteFlash();
		}
	}

	public void DisplayEnemyHealth(EnemyStats enemyStats)
	{
	}

	public void DisplayEnemyHealth_BuffDamage(EnemyStats enemyStats)
	{
	}

	public void DisplayEnemyHealth_BuffRecover(EnemyStats enemyStats)
	{
	}

	public void GeneralScreenFade(float timer, bool hasArtwork)
	{
	}

	public void GeneralScreenFadeWhile(float timer, Func<bool> condition, bool hasArtwork, bool showRotatingIcon)
	{
	}

	private void FadeCanvas(float timer, bool hasArtwork)
	{
	}

	private void FadeCanvasWhile(float timer, Func<bool> condition, bool hasArtwork, bool showRotatingIcon)
	{
	}

	private void FadeCanvasComplete()
	{
	}
}
