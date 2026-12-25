using System;
using UnityEngine;
using UnityEngine.UI;

public class DelusionMenu : MonoSingleton<DelusionMenu>
{
	public enum ActiveMenuPanel
	{
		root = 0,
		load = 1,
		options = 2,
		controls = 3,
		resolution = 4,
		difficulty = 5
	}

	public enum ActiveBindingPanel
	{
		menus = 0,
		movement = 1,
		actions = 2,
		selection = 3,
		airship1 = 4,
		airship2 = 5
	}

	[Header("Menu States")]
	public bool confirmScreenActive;

	public ActiveMenuPanel activeMenuPanel;

	public ActiveBindingPanel activeBindingPanel;

	[Header("GUI Panels")]
	public GameObject titleScreen;

	public GameObject loadScreen;

	public GameObject difficultyScreen;

	public GameObject demoLoadScreen;

	public GameObject pauseScreen;

	public GameObject optionsScreen;

	public GameObject optionsRoot;

	public GameObject optionsResolution;

	public GameObject controlScreen;

	public GameObject confirmScreen;

	public GameObject confirmAmtScreen;

	public GameObject confirmCanvas;

	public GameObject blackPanel;

	public GameObject messagePanel;

	public GameObject xboxGamertag;

	[Header("Binding Panels")]
	public RebindMenuPanel menusBindingPanel;

	public RebindMenuPanel movementBindingPanel;

	public RebindMenuPanel actionsBindingPanel;

	public RebindMenuPanel selectionBindingPanel;

	public RebindMenuPanel airshipBindingPanel_1;

	public RebindMenuPanel airshipBindingPanel_2;

	[Header("Binding Menu Objects")]
	public GameObject bindingMenuDeviceLabels;

	public Button bindingButtonPrev;

	public Button bindingButtonNext;

	public Image bindingPromptLB;

	public Image bindingPromptRB;

	[Header("Save Slots")]
	public Text[] saveSlotText;

	public GameObject[] eraseSaveButtons;

	public GameObject[] quickStartButtons;

	[Header("Title Menu Buttons")]
	public GameObject titleMenuQuitButton;

	public GameObject titleMenuCreditsButton;

	[Header("Pause Menu Buttons")]
	public GameObject pauseMenuQuitButton;

	[Header("Initial Selections")]
	public GameObject difficultyScreenInitialSelection;

	[Header("Variables")]
	public Text confirmScreenText;

	public Text confirmAmtScreenText;

	public Text confirmAmtText;

	public Text confirmAmtPriceText;

	public Slider confirmAmtSlider;

	private DelusionInputAsset controls;

	private const string SlotOneKey = "SLOT_ONE";

	private const string SlotTwoKey = "SLOT_TWO";

	private const string SlotThreeKey = "SLOT_THREE";

	private const string ModeKeyNormal = "NORMAL_MODE_SHORT";

	private const string ModeKeyHard = "HARD_MODE_SHORT";

	protected ConfirmPanelStates confirmState;

	// Порт (batch58): панели главного/пауза-меню, слоты сейвов, confirm-экраны, биндинги.
	private bool m_subscribed;

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
		if (save != null && !m_subscribed)
		{
			save.OnFactChange += RefreshSaveButtons;
			m_subscribed = true;
		}
	}

	private void OnDisable()
	{
		var save = DelusionSave.Instance;
		if (save != null && m_subscribed)
		{
			save.OnFactChange -= RefreshSaveButtons;
			m_subscribed = false;
		}
	}

	public override void Init()
	{
	controls = new DelusionInputAsset();
	var menuInput = DelusionInput.Instance;
	if (menuInput != null)
	{
		menuInput.PageLeft += CheckScrollType_Left;
		menuInput.PageRight += CheckScrollType_Right;
	}
	InitLayout();
	UnityEngine.Debug.Log("Delusion Menu Init!");
	}

	private void InitLayout()
	{
	bool guiPresent = DelusionGUI.Instance != null;
	if (titleMenuQuitButton != null) titleMenuQuitButton.SetActive(guiPresent);
	if (titleMenuCreditsButton != null) titleMenuCreditsButton.SetActive(guiPresent);
	if (pauseMenuQuitButton != null) pauseMenuQuitButton.SetActive(guiPresent);
	if (messagePanel != null) messagePanel.SetActive(guiPresent);
	if (bindingMenuDeviceLabels != null) bindingMenuDeviceLabels.SetActive(guiPresent);
	if (menusBindingPanel != null) menusBindingPanel.SetLayout(guiPresent);
	if (movementBindingPanel != null) movementBindingPanel.SetLayout(guiPresent);
	if (actionsBindingPanel != null) actionsBindingPanel.SetLayout(guiPresent);
	if (selectionBindingPanel != null) selectionBindingPanel.SetLayout(guiPresent);
	if (airshipBindingPanel_1 != null) airshipBindingPanel_1.SetLayout(guiPresent);
	if (airshipBindingPanel_2 != null) airshipBindingPanel_2.SetLayout(guiPresent);
	}

	// ISIL CheckScrollType_Left/Right: не привязано к геймпаду. На панели controls (и при активном меню) листает панели привязок
	// по кругу (menus->movement->actions->selection->airship1->airship2) со звуком; на остальных панелях при открытом экране выбора количества
	// двигает слайдер на 10 (OverrideAmountSlider(value -/+ 10)).
	private void CheckScrollType_Left()
	{
		ScrollType(-1);
	}

	private void CheckScrollType_Right()
	{
		ScrollType(1);
	}

	private void ScrollType(int dir)
	{
		if (activeMenuPanel != ActiveMenuPanel.controls)
		{
			if (confirmAmtScreen != null && confirmAmtScreen.activeInHierarchy && confirmAmtSlider != null)
			{
				OverrideAmountSlider((int)confirmAmtSlider.value + dir * 10);
			}
			return;
		}
		var gui = DelusionGUI.Instance;
		if (gui == null || gui.menuState == DelusionGUI.MenuState.inactive)
		{
			return;
		}
		if (dir < 0)
		{
			ScrollControlsLeft();
		}
		else
		{
			ScrollControlsRight();
		}
		var audio = DelusionAudio.Instance;
		if (audio != null)
		{
			audio.PlayAudio(audio.contextUpdate);
		}
	}

	// ISIL CancelMenuInput: работает только при активном вводе и открытом меню; при открытом confirm — DeactivateConfirmScreen;
	// root закрывает меню ТОЛЬКО в паузе (на титульном экране «назад» ничего не делает — раньше прятало заглавное меню);
	// load/options/controls/difficulty -> ActivateMenu(true); resolution -> назад в options со звуком.
	public void CancelMenuInput()
	{
		var input = DelusionInput.Instance;
		if (input != null && !input.CheckInputActive())
		{
			return;
		}
		var gui = DelusionGUI.Instance;
		if (gui == null || gui.menuState == DelusionGUI.MenuState.inactive)
		{
			return;
		}
		if (confirmScreenActive)
		{
			DeactivateConfirmScreen();
			return;
		}
		switch (activeMenuPanel)
		{
			case ActiveMenuPanel.root:
				if (gui.menuState == DelusionGUI.MenuState.pause)
				{
					DeactivateMenu();
				}
				break;
			case ActiveMenuPanel.resolution:
				DisableAllPanels();
				activeMenuPanel = ActiveMenuPanel.options;
				if (optionsScreen != null) optionsScreen.SetActive(true);
				if (optionsRoot != null) optionsRoot.SetActive(true);
				var settings = DelusionSettings.Instance;
				if (settings != null) settings.OnMenuEnabled();
				gui.GUIChangeEvent();
				var audio = DelusionAudio.Instance;
				if (audio != null) audio.PlayAudio(audio.menuSelect);
				break;
			default:
				ActivateMenu(true);
				break;
		}
	}

	public void DisableDebugMode()
	{
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.ResetCheatModes();
		}
	}

	public void ActivateMenu(bool hasSound)
	{
	DisableAllPanels();
	activeMenuPanel = ActiveMenuPanel.root;
	var gui = DelusionGUI.Instance;
	if (gui != null)
	{
		if (gui.menuState == DelusionGUI.MenuState.pause)
		{
			if (pauseScreen != null) pauseScreen.SetActive(true);
			if (blackPanel != null) blackPanel.SetActive(true);
		}
		else if (gui.menuState == DelusionGUI.MenuState.title)
		{
			if (titleScreen != null) titleScreen.SetActive(true);
		}
	}
	if (hasSound)
	{
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.menuBack);
	}
	if (gui != null) gui.GUIChangeEvent();
	}

	public void DeactivateMenu()
	{
	UnityEngine.Debug.Log("DeactivatingMenu");
	DisableAllPanels();
	activeMenuPanel = ActiveMenuPanel.root;
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ToggleMenuCanvas(DelusionGUI.MenuState.inactive, true);
	if (blackPanel != null) blackPanel.SetActive(false);
	}

	public void ActivateLoadScreen()
	{
	DisableAllPanels();
	activeMenuPanel = ActiveMenuPanel.load;
	RefreshSaveButtons();
	var dm = DelusionManager.Instance;
	var screen = dm != null && dm.demoMode ? demoLoadScreen : loadScreen;
	if (screen != null) screen.SetActive(true);
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.GUIChangeEvent();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuClick);
	}

	public void ActivateDifficultyScreen()
	{
	DisableAllPanels();
	activeMenuPanel = ActiveMenuPanel.difficulty;
	if (difficultyScreen != null) difficultyScreen.SetActive(true);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuClick);
	var input = DelusionInput.Instance;
	if (input != null && input.IsControllerOn())
	{
		var es = UnityEngine.EventSystems.EventSystem.current;
		if (es != null) es.SetSelectedGameObject(difficultyScreenInitialSelection);
	}
	}

	public void AfterRefreshSaveButtons()
	{
	// Порт: экран загрузки открывает только ActivateLoadScreen. RefreshSaveButtons подписан на OnFactChange и
	// вызывается при любом изменении фактов — раньше это принудительно показывало экран загрузки поверх игры/паузы.
	bool loadOpen = (loadScreen != null && loadScreen.activeInHierarchy) || (demoLoadScreen != null && demoLoadScreen.activeInHierarchy);
	if (!loadOpen)
	{
		return;
	}
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.GUIChangeEvent();
	}

	public void ActivateOptionsScreen()
	{
	DisableAllPanels();
	activeMenuPanel = ActiveMenuPanel.options;
	if (optionsScreen != null) optionsScreen.SetActive(true);
	if (optionsRoot != null) optionsRoot.SetActive(true);
	var settings = DelusionSettings.Instance;
	if (settings != null) settings.OnMenuEnabled();
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.GUIChangeEvent();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuClick);
	}

	public void ActivateResolutionScreen()
	{
		DisableAllPanels();
		activeMenuPanel = ActiveMenuPanel.resolution;
		if (optionsResolution != null)
		{
			optionsResolution.SetActive(true);
		}
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.FillResolutionPanel();
		}
	}

	public void ActivateControlScreen()
	{
		DisableAllPanels();
		activeMenuPanel = ActiveMenuPanel.controls;
		if (controlScreen != null)
		{
			controlScreen.SetActive(true);
		}
		DisableAllBindingPanels();
		EnableBindingPanel(activeBindingPanel);
	}

	private void DisableAllBindingPanels()
	{
		RebindMenuPanel[] panels = new[] { menusBindingPanel, movementBindingPanel, actionsBindingPanel, selectionBindingPanel, airshipBindingPanel_1, airshipBindingPanel_2 };
		foreach (var p in panels)
		{
			if (p != null)
			{
				p.gameObject.SetActive(false);
			}
		}
	}

	private void EnableBindingPanel(ActiveBindingPanel panel)
	{
		activeBindingPanel = panel;
		RebindMenuPanel target = null;
		switch (panel)
		{
			case ActiveBindingPanel.menus: target = menusBindingPanel; break;
			case ActiveBindingPanel.movement: target = movementBindingPanel; break;
			case ActiveBindingPanel.actions: target = actionsBindingPanel; break;
			case ActiveBindingPanel.selection: target = selectionBindingPanel; break;
			case ActiveBindingPanel.airship1: target = airshipBindingPanel_1; break;
			case ActiveBindingPanel.airship2: target = airshipBindingPanel_2; break;
		}
		DisableAllBindingPanels();
		if (target != null)
		{
			target.gameObject.SetActive(true);
		}
		BindingNextPrevState(false);
	}

	private void BindingNextPrevState(bool isGamepad)
	{
		if (bindingMenuDeviceLabels != null)
		{
			bindingMenuDeviceLabels.SetActive(!isGamepad);
		}
		if (bindingPromptLB != null)
		{
			bindingPromptLB.gameObject.SetActive(isGamepad);
		}
		if (bindingPromptRB != null)
		{
			bindingPromptRB.gameObject.SetActive(isGamepad);
		}
	}

	public void ScrollControlsRight()
	{
		int next = (int)activeBindingPanel + 1;
		int max = Enum.GetValues(typeof(ActiveBindingPanel)).Length - 1;
		if (next > max) next = 0;
		EnableBindingPanel((ActiveBindingPanel)next);
	}

	public void ScrollControlsLeft()
	{
		int next = (int)activeBindingPanel - 1;
		int max = Enum.GetValues(typeof(ActiveBindingPanel)).Length - 1;
		if (next < 0) next = max;
		EnableBindingPanel((ActiveBindingPanel)next);
	}

	public void DisableAllPanels()
	{
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ClearSelectedObject();
	GameObject[] panels = new[] { titleScreen, loadScreen, difficultyScreen, demoLoadScreen, pauseScreen, optionsScreen, optionsRoot, optionsResolution, controlScreen, confirmScreen, confirmAmtScreen, messagePanel };
	foreach (var p in panels)
	{
		if (p != null) p.SetActive(false);
	}
	DeactivateConfirmScreen();
	}

	public void ActivateConfirm_Quit()
	{
		ActivateConfirmScreen(new ConfirmPanel_QuitGame(), false);
	}

	public void ActivateConfirm_ResetControls()
	{
		ActivateConfirmScreen(new ConfirmPanel_ResetControls(), false);
	}

	public void ActivateConfirm_ReturnTitle()
	{
		ActivateConfirmScreen(new ConfirmPanel_ReturnToTitle(), false);
	}

	public void ActivateConfirm_EraseSlot1()
	{
		ActivateConfirmScreen(new ConfirmPanel_EraseData(SaveSlot.Save1), false);
	}

	public void ActivateConfirm_EraseSlot2()
	{
		ActivateConfirmScreen(new ConfirmPanel_EraseData(SaveSlot.Save2), false);
	}

	public void ActivateConfirm_EraseSlot3()
	{
		ActivateConfirmScreen(new ConfirmPanel_EraseData(SaveSlot.Save3), false);
	}

	public void ActivateConfirm_ChangeResolution()
	{
		ActivateConfirmScreen(new ConfirmPanel_ChangeResolution(), false);
	}

	public void ActivateConfirm_UseItem()
	{
		ActivateConfirmScreen(new ConfirmPanel_UseItem(), false);
	}

	public void ActivateConfirm_NewFurnishings()
	{
		ActivateConfirmScreen(new ConfirmPanel_HouseFurnishings(), false);
	}

	public void ActivateConfirm_NewHouseUpgrade()
	{
		ActivateConfirmScreen(new ConfirmPanel_HouseUpgrades(), false);
	}

	public void ActivateConfirmScreen(ConfirmPanelStates state, bool isAmtScreen)
	{
	confirmState = state;
	if (confirmCanvas != null) confirmCanvas.SetActive(true);
	if (confirmScreen != null) confirmScreen.SetActive(!isAmtScreen);
	if (confirmAmtScreen != null) confirmAmtScreen.SetActive(isAmtScreen);
	OverrideAmountSlider(1);
	confirmScreenActive = true;
	var gui0 = DelusionGUI.Instance;
	if (gui0 != null) gui0.ClearSelectedObject();
	if (state != null) state.OnStart();
	if (isAmtScreen)
	{
		var inv = DelusionInventory.Instance;
		if (inv != null && confirmAmtSlider != null) confirmAmtSlider.maxValue = inv.maxStackableAmt;
		if (confirmAmtScreenText != null && state != null) confirmAmtScreenText.text = state.messageText;
	}
	else if (confirmScreenText != null && state != null) confirmScreenText.text = state.messageText;
	if (gui0 != null) gui0.GUIChangeEvent();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuSelect);
	}

	public void IterateAmountSlider(int value)
	{
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		inv.tradeAmount = Mathf.Max(1, value);
		if (confirmAmtText != null)
		{
			confirmAmtText.text = "x" + inv.tradeAmount;
		}
		if (confirmAmtPriceText != null)
		{
			confirmAmtPriceText.text = inv.ReturnTotalStackablePrice(inv.tradeAmount).ToString();
		}
		if (confirmAmtSlider != null)
		{
			confirmAmtSlider.value = inv.tradeAmount;
		}
		inv.CanAffordStackableAmount();
	}

	public void OverrideAmountSlider(int newValue)
	{
		if (confirmAmtSlider != null)
		{
			confirmAmtSlider.value = newValue;
		}
		IterateAmountSlider(newValue);
	}

	public void ChangeAmountSlider()
	{
		if (confirmAmtSlider != null)
		{
			IterateAmountSlider(Mathf.RoundToInt(confirmAmtSlider.value));
		}
	}

	public void CancelConfirmScreen()
	{
	if (confirmState != null) confirmState.OnCancel();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuBack);
	// Порт: панели сами не деактивируют экран — вызываем как раньше (в оригинале это делает OnCancel панели).
	DeactivateConfirmScreen();
	}

	public void AcceptConfirmScreen()
	{
	if (confirmState != null) confirmState.OnAccept();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuClick);
	// Порт: панели сами не деактивируют экран — вызываем как раньше (в оригинале это делает OnAccept панели).
	DeactivateConfirmScreen();
	}

	public void DeactivateConfirmScreen()
	{
	confirmState = null;
	if (confirmScreen != null) confirmScreen.SetActive(false);
	if (confirmAmtScreen != null) confirmAmtScreen.SetActive(false);
	confirmScreenActive = false;
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ClearSelectedObject();
	}

	public void RefreshSaveButtons()
	{
		var save = DelusionSave.Instance;
		var slots = new[] { SaveSlot.Save1, SaveSlot.Save2, SaveSlot.Save3 };
		string[] keys = new[] { SlotOneKey, SlotTwoKey, SlotThreeKey };
		for (int i = 0; i < slots.Length; i++)
		{
			bool exists = save != null && save.CheckFile(slots[i]);
			bool corrupt = save != null && exists && save.CheckDataIsCorrupt_Error(slots[i]);
			ToggleSaveButtons(slots[i], i, keys[i], exists, corrupt);
		}
		AfterRefreshSaveButtons();
	}

	// Восстановлено по ISIL ToggleSaveButtons: подпись слота "<имя> - <делюзии> <DELUSIONS>\n<режим>",
	// пустой слот — EMPTY_SLOT, повреждённый — CORRUPT_DATA; кнопка стирания у занятого и повреждённого слота,
	// быстрый старт (quickStartButtons) всегда выключен.
	public void ToggleSaveButtons(SaveSlot slot, int arrayNum, string slotNum, bool saveDataExists, bool corruptData)
	{
		var tf = DelusionTextFiles.Instance;
		string label;
		bool eraseVisible;
		if (corruptData)
		{
			label = tf != null ? tf.GetText("CORRUPT_DATA") : "CORRUPT_DATA";
			eraseVisible = true;
		}
		else if (!saveDataExists)
		{
			label = tf != null ? tf.GetText("EMPTY_SLOT") : "EMPTY_SLOT";
			eraseVisible = false;
		}
		else
		{
			var save = DelusionSave.Instance;
			var done = save != null ? save.CheckComplete(slot) : (0, false);
			string name = tf != null ? tf.GetText(slotNum) : slotNum;
			string delusions = tf != null ? tf.GetText("DELUSIONS") : "DELUSIONS";
			string mode = tf != null ? tf.GetText(done.Item2 ? "HARD_MODE_SHORT" : "NORMAL_MODE_SHORT") : "";
			label = string.Concat(name, " - ", done.Item1.ToString(), " ", delusions, "\n", mode);
			eraseVisible = true;
		}
		if (saveSlotText != null && arrayNum >= 0 && arrayNum < saveSlotText.Length && saveSlotText[arrayNum] != null)
		{
			saveSlotText[arrayNum].text = label;
		}
		if (eraseSaveButtons != null && arrayNum >= 0 && arrayNum < eraseSaveButtons.Length && eraseSaveButtons[arrayNum] != null)
		{
			eraseSaveButtons[arrayNum].SetActive(eraseVisible);
		}
		if (quickStartButtons != null && arrayNum >= 0 && arrayNum < quickStartButtons.Length && quickStartButtons[arrayNum] != null)
		{
			quickStartButtons[arrayNum].SetActive(false);
		}
	}
}
