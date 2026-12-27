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
			throw new System.NotSupportedException();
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

	// Порт (batch48): рабочие аксессоры событий (в базе были пусты — подписчики терялись).
	public event Action OnGUIExit
	{
		[CompilerGenerated]
		add { m_OnGUIExit += value; }
		[CompilerGenerated]
		remove { m_OnGUIExit -= value; }
	}

	public event Action OnScreenFadeComplete
	{
		[CompilerGenerated]
		add { m_OnScreenFadeComplete += value; }
		[CompilerGenerated]
		remove { m_OnScreenFadeComplete -= value; }
	}

	public event Action OnGUIChange
	{
		[CompilerGenerated]
		add { m_OnGUIChange += value; }
		[CompilerGenerated]
		remove { m_OnGUIChange -= value; }
	}

	private void OnEnable()
	{
	instance = this;
	if (controls != null) controls.Disable();
	}

	public override void OnDestroy()
	{
	base.OnDestroy();
	if (DelusionInput.Instance != null)
	{
		DelusionInput.Instance.Map -= OpenMap;
	}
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
		if (DelusionInput.Instance != null)
		{
			DelusionInput.Instance.Map -= OpenMap;
			DelusionInput.Instance.Map += OpenMap;
		}
		UnityEngine.Debug.Log("[DelusionGUI] Init (port): menu/panel hidden, HUD shown");
	}

	public void Restart()
	{
		ToggleMenuCanvas(MenuState.title, false);
	}

	public void ScreenFadeCompleted()
	{
		try
		{
			m_OnScreenFadeComplete?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionGUI] OnScreenFadeComplete failed: {ex.Message}");
		}
	}

	private void CancelInput()
	{
		// BACK пропускает ролик
		if (menuState == MenuState.cinematic)
		{
			if (DelusionCinematics.Instance != null) DelusionCinematics.Instance.TrySkipCinematic();
			return;
		}
	if (DelusionMenu.Instance.confirmScreenActive)
	{
		DelusionMenu.Instance.CancelConfirmScreen();
		return;
	}
	if (menuState != MenuState.inactive)
	{
		DelusionMenu.Instance.CancelMenuInput();
		return;
	}
	var inv = DelusionInventory.Instance;
	if (inv.activeSelectionMode == DelusionInventory.SelectionMode.EquipmentSelect)
	{
		inv.ReturnToEquipmentScreen();
		return;
	}
	if (inv.activeSelectionMode == DelusionInventory.SelectionMode.UpgradeSelect)
	{
		inv.ReturnToCraftingScreen();
		return;
	}
	if (inv.activeSelectionMode == DelusionInventory.SelectionMode.AlchemySelect)
	{
		inv.ReturnToAlchemyScreen();
		return;
	}
	if (inv.activeSelectionMode == DelusionInventory.SelectionMode.AirshipEquipSelect)
	{
		inv.ReturnToAirshipScreen();
		return;
	}
	switch (gamePanelState)
	{
		case GamePanelState.activePanel:
		case GamePanelState.activeShop:
		case GamePanelState.activeCraft:
		case GamePanelState.playerHouse:
			PlayAudioJournalClose();
			DeactivateGUI();
			break;
		case GamePanelState.activeRest:
		case GamePanelState.activeBook:
			DeactivateGUI();
			break;
		case GamePanelState.activeQuestNote:
			DelusionBooks.Instance.BookButtonExit();
			break;
		case GamePanelState.activeCharCreation:
			DelusionBooks.Instance.CharStoryBackBtn();
			break;
	}
	}

	private bool TryCloseConfirmScreen()
	{
	if (!DelusionMenu.Instance.confirmScreenActive) return false;
	DelusionMenu.Instance.CancelConfirmScreen();
	return true;
	}

	// По ISIL MenuInput.
	private void MenuInput(bool fromSystem = false)
	{
		var input = DelusionInput.Instance;
		if (input != null && !input.CheckInputActive()) return;
		if (fromSystem && menuState != MenuState.inactive) return;
		var menu = DelusionMenu.Instance;
		if (menu != null && menu.confirmScreenActive)
		{
			menu.CancelConfirmScreen();
			return;
		}
		if (menuState == MenuState.cinematic)
		{
			if (DelusionCinematics.Instance != null) DelusionCinematics.Instance.TrySkipCinematic();
		}
		else if (menuState == MenuState.pause)
		{
			ToggleMenuCanvas(MenuState.inactive, true);
		}
		else if (menuState == MenuState.inactive)
		{
			if (gamePanelState == GamePanelState.activePanel)
			{
				CloseCharacterPanels();
			}
			else if (gamePanelState == GamePanelState.inactive && !PortWorldLoading.Active)
			{
				ToggleMenuCanvas(MenuState.pause, true);
			}
		}
	}

	public void TriggerInventory()
	{
		// Порт (batch48): открыть/закрыть журнал инвентаря (панель — авторская сцена, наполнение — DelusionCharPanels).
		if (InventoryIsActive())
		{
			CloseCharacterPanels();
			return;
		}
		ToggleCharPanelCanvas(GamePanelState.activePanel);
		UpdateMainGameState();
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.StartInventoryDisplay();
		}
		var charPanels = DelusionCharPanels.Instance;
		if (charPanels != null)
		{
			charPanels.ActivateInventory();
		}
		// Batch57: UI-карта ввода на время открытого журнала.
		var input = DelusionInput.Instance;
		if (input != null)
		{
			input.SpecialInventoryUIBind();
		}
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.journalOpen);
		}
	}

	private bool InventoryIsActive()
	{
		return gamePanelState == GamePanelState.activePanel;
	}

	private void InventoryInput()
	{
		TriggerInventory();
	}

	private void PlayAudioJournalOpen()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalOpen);
	}

	private void PlayAudioJournalClose()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalClose);
	}

	public void ToggleCinematics(bool isActive, MenuState nextMenuState)
	{
	if (menuState != MenuState.inactive)
	{
		ToggleMenuCanvas(MenuState.inactive, false);
		DeactivateGUI();
	}
	if (gamePanelState != GamePanelState.inactive)
	{
		ToggleCharPanelCanvas(GamePanelState.inactive);
	}
	if (!isActive)
	{
		ToggleMenuCanvas(nextMenuState, false);
		StartCoroutine(DelayedGUIChange(0));
	}
	else
	{
		ToggleCharPanelCanvas(GamePanelState.cinematic);
		menuState = MenuState.cinematic;
	}
	UpdateMainGameState();
	ChangeControlInput();
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
	}

	// ISIL ToggleMenuCanvas: состояние меню -> menuCanvas/ActivateMenu/hudCanvas -> UpdateMainGameState -> ChangeControlInput -> сброс выделения.
	// Порт: все обращения к синглтонам/канвасам защищены от null — иначе одно отсутствующее звено обрывало показ заглавного экрана.
	public void ToggleMenuCanvas(MenuState newMenuState, bool hasSound)
	{
	UnityEngine.Debug.Log(string.Format("ToggleMenuCanvas called : {0}", newMenuState));
	var menu = DelusionMenu.Instance;
	if (newMenuState == MenuState.inactive)
	{
		menuState = MenuState.inactive;
		if (menuCanvas != null) menuCanvas.SetActive(false);
		if (hudCanvas != null) hudCanvas.SetActive(true);
	}
	else if (newMenuState == MenuState.pause)
	{
		menuState = MenuState.pause;
		if (menuCanvas != null) menuCanvas.SetActive(true);
		if (menu != null) menu.ActivateMenu(hasSound);
		var actions = DelusionPlayerActions.Instance;
		if (hudCanvas != null && (actions == null || actions.equipmentItemUsed != (DelusionPlayerActions.EquipmentItemUsed)2)) hudCanvas.SetActive(false);
	}
	else if (newMenuState == MenuState.title)
	{
		menuState = MenuState.title;
		if (menuCanvas != null) menuCanvas.SetActive(true);
		if (menu != null) menu.ActivateMenu(hasSound);
		if (hudCanvas != null) hudCanvas.SetActive(false);
	}
	UpdateMainGameState();
	ChangeControlInput();
	ClearSelectedObject();
	}

	public void ShowHUDWhileOnAirship(bool show)
	{
		if (hudCanvas != null)
		{
			hudCanvas.SetActive(show && menuState == MenuState.inactive);
		}
		if (hideWhileOnAirship != null)
		{
			foreach (var go in hideWhileOnAirship)
			{
				if (go != null)
				{
					go.SetActive(!show);
				}
			}
		}
	}

	public void ToggleCharPanelCanvas(GamePanelState newGamePanelState)
	{
	UnityEngine.Debug.Log(string.Format("DelusionGUI.ToggleCharPanelCanvas called -- GUI Mode set to : {0}", newGamePanelState));
	switch (newGamePanelState)
	{
		case GamePanelState.inactive:
			gamePanelState = GamePanelState.inactive;
			gamePanelCanvas.SetActive(false);
			DelusionCharPanels.Instance.DisableAllPanels();
			hudToggle.SetActive(true);
			DelusionCharPanels.Instance.CancelInvoke();
			break;
		case GamePanelState.activePanel:
			gamePanelState = GamePanelState.activePanel;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateCharPanels();
			hudToggle.SetActive(false);
			break;
		case GamePanelState.activeSpeech:
			gamePanelState = GamePanelState.activeSpeech;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivatePanel(DelusionCharPanels.ActiveCharacterPanel.speech);
			hudToggle.SetActive(false);
			break;
		case GamePanelState.activeChoice:
			gamePanelState = GamePanelState.activeChoice;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivatePanel(DelusionCharPanels.ActiveCharacterPanel.choice);
			hudToggle.SetActive(false);
			break;
		case GamePanelState.activeRoll:
			gamePanelState = GamePanelState.activeRoll;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateRoll();
			hudToggle.SetActive(true);
			break;
		case GamePanelState.activeRest:
			gamePanelState = GamePanelState.activeRest;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateRest();
			hudToggle.SetActive(true);
			break;
		case GamePanelState.activeBook:
			gamePanelState = GamePanelState.activeBook;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateBook();
			hudToggle.SetActive(false);
			break;
		case GamePanelState.activeQuestNote:
			gamePanelState = GamePanelState.activeQuestNote;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateQuestNote();
			hudToggle.SetActive(false);
			break;
		case GamePanelState.activeCharCreation:
			gamePanelState = GamePanelState.activeCharCreation;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateCharCreation();
			hudToggle.SetActive(false);
			break;
		case GamePanelState.cinematic:
			gamePanelState = GamePanelState.cinematic;
			gamePanelCanvas.SetActive(false);
			DelusionCharPanels.Instance.DisableAllPanels();
			hudToggle.SetActive(false);
			DelusionCharPanels.Instance.CancelInvoke();
			break;
		case GamePanelState.debugSpawn:
			gamePanelState = GamePanelState.debugSpawn;
			gamePanelCanvas.SetActive(true);
			DelusionCharPanels.Instance.ActivateDebugSpawn();
			hudToggle.SetActive(false);
			break;
	}
	UpdateMainGameState();
	ChangeControlInput();
	ClearSelectedObject();
	}

	public void GUIChangeEvent()
	{
	if (m_OnGUIChange != null) m_OnGUIChange();
	}

	public void DelayedGUIChangeEvent()
	{
	StartCoroutine(DelayedGUIChange(5));
	}

	[IteratorStateMachine(typeof(_003CDelayedGUIChange_003Ed__47))]
	private IEnumerator DelayedGUIChange(int delayFrames)
	{
	yield return delayFrames;
	if (m_OnGUIChange != null) m_OnGUIChange();
	}

	public void DeactivateGUI()
	{
	if (m_OnGUIExit != null) m_OnGUIExit();
	DelusionManager.Instance.CancelPlayerForcedLook();
	if (gamePanelState != GamePanelState.cinematic) ToggleCharPanelCanvas(GamePanelState.inactive);
	}

	public void OpenMap()
	{
	if (DelusionPlayerActions.Instance.CheckIfPlayerIdle())
	{
		ToggleCharPanelCanvas(GamePanelState.activePanel);
		DelusionCharPanels.Instance.ActivateQuest();
		DelusionCharPanels.Instance.SelectSubCatThree(true);
		DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.journalOpen);
	}
	}

	public void ActivateDialogueSpeech()
	{
		ToggleCharPanelCanvas(GamePanelState.activeSpeech);
	}

	public void ActivateDialogueChoice()
	{
	UnityEngine.Debug.Log("activate dialogue choice!!");
	ToggleCharPanelCanvas(GamePanelState.activeChoice);
	}

	public void ActivateItem()
	{
	gamePanelState = GamePanelState.activePanel;
	gamePanelCanvas.SetActive(true);
	DelusionCharPanels.Instance.ActivateItem();
	UpdateMainGameState();
	ChangeControlInput();
	UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);
	}

	public void ActivateShopCanvas(List<ItemInstance> buyList, SellCategory[] sellCats)
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalOpen);
	gamePanelState = GamePanelState.activeShop;
	if (gamePanelCanvas != null) gamePanelCanvas.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null) panels.ActivateShop(buyList, sellCats);
	if (hudToggle != null) hudToggle.SetActive(false);
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	}

	internal void ActivateCraftingCanvas()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalOpen);
	gamePanelState = GamePanelState.activeCraft;
	if (gamePanelCanvas != null) gamePanelCanvas.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null) panels.ActivateEquipCraft(true);
	if (hudToggle != null) hudToggle.SetActive(false);
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	}

	internal void ActivateAlchemyCanvas()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalOpen);
	gamePanelState = GamePanelState.activeCraft;
	if (gamePanelCanvas != null) gamePanelCanvas.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null) panels.ActivateAlchemy(true);
	if (hudToggle != null) hudToggle.SetActive(false);
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	}

	internal void ActivateAirshipCanvas()
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalOpen);
	gamePanelState = GamePanelState.activeCraft;
	if (gamePanelCanvas != null) gamePanelCanvas.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null) panels.ActivateAirship();
	if (hudToggle != null) hudToggle.SetActive(false);
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	}

	internal void ActivateBook()
	{
	ToggleCharPanelCanvas(GamePanelState.activeBook);
	}

	internal void ActivateDebugSpawn()
	{
	ToggleCharPanelCanvas(GamePanelState.debugSpawn);
	}

	internal void ActivateCharCreation()
	{
	ToggleCharPanelCanvas(GamePanelState.activeCharCreation);
	}

	internal void ActivateQuestNote()
	{
	ToggleCharPanelCanvas(GamePanelState.activeQuestNote);
	}

	public void ActivatePlayerHousePanel(PlayerHouse playerHouseScript)
	{
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.journalOpen);
	gamePanelState = GamePanelState.playerHouse;
	if (gamePanelCanvas != null) gamePanelCanvas.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null) panels.ActivatePlayerHouse(playerHouseScript);
	if (hudToggle != null) hudToggle.SetActive(true);
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	if (m_OnGUIChange != null) m_OnGUIChange.Invoke();
	}

	public void ActivateLibraryPanel()
	{
	gamePanelState = GamePanelState.activeBook;
	if (gamePanelCanvas != null) gamePanelCanvas.SetActive(true);
	var panels = DelusionCharPanels.Instance;
	if (panels != null) panels.ActivateLibraryPanel();
	if (hudToggle != null) hudToggle.SetActive(true);
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	if (m_OnGUIChange != null) m_OnGUIChange.Invoke();
	}

	private void UpdateStates()
	{
	UpdateMainGameState();
	ChangeControlInput();
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	}

	public void AcceptItem()
	{
	ToggleCharPanelCanvas(GamePanelState.inactive);
	}

	public void CloseCharacterPanels()
	{
		ToggleCharPanelCanvas(GamePanelState.inactive);
		// Batch57: вернуть Player-карту ввода.
		var input = DelusionInput.Instance;
		if (input != null)
		{
			input.SpecialInventoryUIReset();
		}
		UpdateMainGameState();
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.journalClose);
		}
	}

	public void ClearSelectedObject()
	{
	// Порт: без EventSystem (например, во время загрузки) ClearSelectedObject роняло ActivateMenu/DisableAllPanels и заглавный экран не включался.
	var es = UnityEngine.EventSystems.EventSystem.current;
	if (es != null) es.SetSelectedGameObject(null);
	}

	public void ChangeControlInput()
	{
	if (DelusionInput.Instance == null) return;
	if (menuState == MenuState.inactive)
	{
		if (gamePanelState == GamePanelState.inactive)
		{
			if (DelusionInput.Instance != null)
			{
				var actionsForMap = DelusionPlayerActions.Instance;
				DelusionInput.ActionMapState map = actionsForMap != null && actionsForMap.CheckAirshipActive() ? DelusionInput.ActionMapState.Airship : DelusionInput.ActionMapState.Player;
				DelusionInput.Instance.SwitchActionMap(map);
			}
			var charPanelsForCursor = DelusionCharPanels.Instance;
			cursorEnabled = charPanelsForCursor != null && charPanelsForCursor.playerHousePanel != null && charPanelsForCursor.playerHousePanel.gameObject.activeInHierarchy;
		}
		else if (gamePanelState == GamePanelState.activeSpeech)
		{
			DelusionInput.Instance.SwitchActionMap(DelusionInput.ActionMapState.UI);
			cursorEnabled = false;
			return;
		}
		else
		{
			DelusionInput.Instance.SwitchActionMap(DelusionInput.ActionMapState.UI);
			cursorEnabled = true;
			return;
		}
	}
	else
	{
		DelusionInput.Instance.SwitchActionMap(DelusionInput.ActionMapState.UI);
		cursorEnabled = true;
	}
	}

	private void MouseDeactivate()
	{
		cursorEnabled = false;
		Cursor.visible = false;
		Cursor.lockState = CursorLockMode.Locked;
	}

	private void MouseActivate()
	{
		cursorEnabled = true;
		Cursor.visible = true;
		Cursor.lockState = CursorLockMode.None;
	}

	private void Update()
	{
    	// Оригинал (ISIL): курсор по isControllerOn/cursorEnabled; мобильный опрос ввода — порт ниже.
    	var input0 = DelusionInput.Instance;
    	if (input0 != null && input0.IsControllerOn())
    {
    		Cursor.lockState = CursorLockMode.Locked;
    		Cursor.visible = false;
    	}
    	else
    {
    		Cursor.lockState = cursorEnabled ? CursorLockMode.Confined : CursorLockMode.Locked;
    		Cursor.visible = cursorEnabled;
    	}
		// Порт (batch48): Pause/Inventory с SimpleInput (тач-кнопки появятся с CharPanels;
		// сейчас работает клавиатура эмулятора/редактора и авторские HUD-кнопки сцены).
		bool back = false;
		#if ENABLE_INPUT_SYSTEM
		// Системная кнопка «Назад» Android (Escape в Input System).
		var backKb = UnityEngine.InputSystem.Keyboard.current;
		back = backKb != null && backKb.escapeKey.wasPressedThisFrame;
		#endif
		// Одно действие за кадр. «Назад» — шаг назад в любом меню/панели, в игре открывает паузу.
		bool confirmOpen = DelusionMenu.Instance != null && DelusionMenu.Instance.confirmScreenActive;
		if (back || SimpleInput.GetButtonDown("Cancel"))
		{
			if (menuState == MenuState.inactive && gamePanelState == GamePanelState.inactive && !confirmOpen)
			{
				if (back) MenuInput();
			}
			else
			{
				CancelInput();
			}
		}
		else if (SimpleInput.GetButtonDown("Pause"))
		{
			MenuInput();
		}
		else if (SimpleInput.GetButtonDown("Inventory") && menuState == MenuState.inactive
			&& (gamePanelState == GamePanelState.inactive || gamePanelState == GamePanelState.activePanel))
		{
			InventoryInput();
		}
	}

	public void UpdateMainGameState()
	{
	if (DelusionManager.Instance == null) return;
	switch (menuState)
	{
		case MenuState.pause:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.PAUSED);
			return;
		case MenuState.title:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.PREGAME);
			return;
		case MenuState.cinematic:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.CINEMATIC);
			return;
	}
	// ISIL: таблица переходов по gamePanelState 0..10; cinematic/playerHouse состояние не меняют.
	switch (gamePanelState)
	{
		case GamePanelState.inactive:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.RUNNING);
			break;
		case GamePanelState.activePanel:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.CHARPANELS);
			break;
		case GamePanelState.activeSpeech:
		case GamePanelState.activeChoice:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.SPEECH);
			break;
		case GamePanelState.activeRoll:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.ROLL);
			break;
		case GamePanelState.activeRest:
		case GamePanelState.activeShop:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.REST);
			break;
		case GamePanelState.activeCraft:
		case GamePanelState.activeBook:
		case GamePanelState.activeQuestNote:
		case GamePanelState.activeCharCreation:
			DelusionManager.Instance.UpdateState(DelusionManager.GameState.BOOK);
			break;
	}
	}

	public void ToggleScopeScreen(bool isActive)
	{
		if (scopeScreen != null)
		{
			scopeScreen.SetActive(isActive);
		}
	}

	public void FlashRedScreen()
	{
		if (flashScript == null) return;
		flashScript.gameObject.SetActive(true);
		flashScript.EnableRedFlash();
	}

	public void FlashWhiteScreen()
	{
		if (flashScript == null) return;
		flashScript.gameObject.SetActive(true);
		flashScript.EnableWhiteFlash();
	}

	public void DisplayEnemyHealth(EnemyStats enemyStats)
	{
		if (enemyHealthBar == null) return;
		enemyHealthBar.gameObject.SetActive(true);
		enemyHealthBar.DisplayEnemyHealthBar(enemyStats);
	}

	public void DisplayEnemyHealth_BuffDamage(EnemyStats enemyStats)
	{
		if (enemyHealthBar != null)
		{
			enemyHealthBar.DisplayEnemyHealthBar_BuffDamage(enemyStats);
		}
	}

	public void DisplayEnemyHealth_BuffRecover(EnemyStats enemyStats)
	{
		if (enemyHealthBar != null)
		{
			enemyHealthBar.DisplayEnemyHealthBar_BuffRecover(enemyStats);
		}
	}

	public void GeneralScreenFade(float timer, bool hasArtwork)
	{
	DelusionManager.Instance.UpdateState(DelusionManager.GameState.PLAYER_DISABLED);
	DelusionPlayerActions.Instance.playerState = DelusionPlayerActions.PlayerState.ScreenFade;
	fadeCanvasScript.gameObject.SetActive(true);
	fadeCanvasScript.StartScreenFade(timer, hasArtwork);
	}

	public void GeneralScreenFadeWhile(float timer, Func<bool> condition, bool hasArtwork, bool showRotatingIcon)
	{
	DelusionManager.Instance.UpdateState(DelusionManager.GameState.PLAYER_DISABLED);
	DelusionPlayerActions.Instance.playerState = DelusionPlayerActions.PlayerState.ScreenFade;
	fadeCanvasScript.gameObject.SetActive(true);
	fadeCanvasScript.StartScreenFadeWhile(timer, condition, hasArtwork, showRotatingIcon);
	}

	private void FadeCanvas(float timer, bool hasArtwork)
	{
	fadeCanvasScript.gameObject.SetActive(true);
	fadeCanvasScript.StartScreenFade(timer, hasArtwork);
	}

	private void FadeCanvasWhile(float timer, Func<bool> condition, bool hasArtwork, bool showRotatingIcon)
	{
	fadeCanvasScript.gameObject.SetActive(true);
	fadeCanvasScript.StartScreenFadeWhile(timer, condition, hasArtwork, showRotatingIcon);
	}

	private void FadeCanvasComplete()
	{
	if (DelusionManager.Instance.CurrentGameState == DelusionManager.GameState.PLAYER_DISABLED)
	{
		DelusionManager.Instance.UpdateState(DelusionManager.GameState.RUNNING);
	}
	if (DelusionPlayerActions.Instance.playerState == DelusionPlayerActions.PlayerState.ScreenFade)
	{
		DelusionPlayerActions.Instance.playerState = DelusionPlayerActions.PlayerState.Idle;
	}
	}
}
