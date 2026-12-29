using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class DelusionCharPanels : MonoSingleton<DelusionCharPanels>
{
	public enum ActiveCharacterPanel
	{
		inventory = 0,
		character = 1,
		equipment = 2,
		quest = 3,
		speech = 4,
		choice = 5,
		item = 6,
		roll = 7,
		rest = 8,
		shop = 9,
		craft = 10,
		alchemy = 11,
		book = 12,
		charCreate = 13,
		playerHouse = 14,
		airship = 15
	}

	public enum SubCatType
	{
		tab1 = 0,
		tab2 = 1,
		tab3 = 2,
		tab4 = 3,
		tab5 = 4
	}

	[CompilerGenerated]
	private sealed class _003CDelayedItemOpen_003Ed__87 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCharPanels _003C_003E4__this;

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
		public _003CDelayedItemOpen_003Ed__87(int _003C_003E1__state)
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
	private sealed class _003CDelayedRefreshMap_003Ed__99 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDelayedRefreshMap_003Ed__99(int _003C_003E1__state)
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

	public ActiveCharacterPanel activeCharPanel;

	public ActiveCharacterPanel lastActiveCharPanel;

	public SubCatType inventorySubCat;

	public SubCatType equipmentSubCat;

	public SubCatType characterSubCat;

	public SubCatType questSubCat;

	[Header("Playables Animation")]
	public PlayableDirector charPanelsDirector;

	[Header("GUI Panels")]
	public GameObject[] requiredParents;

	public GameObject subcatBotParent;

	public GameObject journalContainer;

	public GameObject mainTabs;

	public GameObject closePanelsTab;

	public GameObject mainPanel;

	public GameObject sidePanel;

	public GameObject inventoryPanel;

	public GameObject itemPanel;

	public GameObject itemAcceptButton;

	public GameObject statsNotesPanel;

	public GameObject characterPanel;

	public GameObject equipmentPanel;

	public GameObject rollPanel;

	public GameObject speechPanel;

	public GameObject choicePanel;

	public GameObject itemPanelSeperate;

	public GameObject restPanel;

	public GameObject alchemyPanel;

	public GameObject airshipPanel;

	public GameObject booksPanel;

	public GameObject questNotePanel;

	public GameObject charCreatePanel;

	public GameObject mapPanel;

	public DebugSpawnPanel debugSpawnPanel;

	public CoinDisplaySeperate coinDisplay;

	public PlayerHousePanel playerHousePanel;

	public LibraryBookPanel libraryBookPanel;

	[Header("Speech Panels")]
	public GameObject dialogueText;

	public GameObject dialogueChoices;

	public GameObject choiceArrows;

	public GameObject dialogueOptions;

	[Header("SubCat Panels")]
	public GameObject[] equipmentTabs;

	public GameObject[] characterTabs;

	[Header("Main Tabs")]
	public Button[] mainTabButtons;

	[Header("SubCat Tabs")]
	public GameObject[] subCat_Bot;

	public Image[] subCat_BotImage;

	public GameObject[] subCat_Top;

	public Image[] subCat_TopImage;

	private Sprite[] newTabSprites;

	private bool[] activeTabs;

	[Header("GUI Elements")]
	[SerializeField]
	private GameObject libraryPanelExitButton;

	[SerializeField]
	private GameObject bookPanelExitButton;

	[SerializeField]
	private GameObject questNotePanelExitButton;

	private DelusionInputAsset controls;

	// Порт (batch53): панели журнала — активация авторских GO из сцены, подписка на факты для рефреша.
	private bool m_subscribedToFacts;

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
		if (save != null && !m_subscribedToFacts)
		{
			save.OnFactChange += RefreshStats;
			m_subscribedToFacts = true;
		}
	}

	private void OnDisable()
	{
		var save = DelusionSave.Instance;
		if (save != null && m_subscribedToFacts)
		{
			save.OnFactChange -= RefreshStats;
			m_subscribedToFacts = false;
		}
	}

	public override void Init()
	{
	controls = new DelusionInputAsset();
	DelusionInput.Instance.PanelLeft += ScrollPanelLeft;
	DelusionInput.Instance.PanelRight += ScrollPanelRight;
	DelusionInput.Instance.PageLeft += ScrollPageLeft;
	DelusionInput.Instance.PageRight += ScrollPageRight;
	activeCharPanel = ActiveCharacterPanel.inventory;
	}

	public override void OnDestroy()
	{
		var save = DelusionSave.Instance;
		if (save != null && m_subscribedToFacts)
		{
			save.OnFactChange -= RefreshStats;
			m_subscribedToFacts = false;
		}
	}

	private void ScrollPanelLeft()
	{
	if (!CheckCanScrollPage()) return;
	switch (activeCharPanel)
	{
		case ActiveCharacterPanel.character:
			PlayAudioStainGlassButtons();
			ActivateEquipment();
			break;
		case ActiveCharacterPanel.equipment:
			PlayAudioStainGlassButtons();
			ActivateInventory();
			break;
		case ActiveCharacterPanel.quest:
			PlayAudioStainGlassButtons();
			ActivateCharacter();
			break;
		default:
			UnityEngine.Debug.LogError("Wrong Character Panel: " + activeCharPanel.ToString());
			break;
	}
	}

	private void ScrollPanelRight()
	{
	if (!CheckCanScrollPage()) return;
	switch (activeCharPanel)
	{
		case ActiveCharacterPanel.inventory:
			PlayAudioStainGlassButtons();
			ActivateEquipment();
			break;
		case ActiveCharacterPanel.character:
			PlayAudioStainGlassButtons();
			ActivateQuest();
			break;
		case ActiveCharacterPanel.equipment:
			PlayAudioStainGlassButtons();
			ActivateCharacter();
			break;
		case ActiveCharacterPanel.quest:
			break;
		default:
			UnityEngine.Debug.LogError("Wrong Character Panel: " + activeCharPanel.ToString());
			break;
	}
	}

	public void ActivateCharPanels()
	{
	if (requiredParents != null)
	{
		foreach (var go in requiredParents)
		{
			if (go != null) go.SetActive(true);
		}
	}
	switch (lastActiveCharPanel)
	{
		case ActiveCharacterPanel.character:
			DisableAllPanels();
			PlayAudioJournalOpen();
			ActivateCharacter();
			break;
		case ActiveCharacterPanel.equipment:
			DisableAllPanels();
			PlayAudioJournalOpen();
			ActivateEquipment();
			break;
		case ActiveCharacterPanel.quest:
			DisableAllPanels();
			PlayAudioJournalOpen();
			ActivateQuest();
			break;
		default:
			DisableAllPanels();
			PlayAudioJournalOpen();
			ActivateInventory();
			break;
	}
	if (charPanelsDirector != null) charPanelsDirector.Play();
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.GUIChangeEvent();
	CancelInvoke();
	}

	private void RefreshStats()
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RefreshStats();
		}
		UpdateCoinDisplay();
	}

	public void ActivatePanel(ActiveCharacterPanel newPanel)
	{
	DisableAllPanels();
	// вкладки журнала не должны торчать за окном разговора
	if (mainTabs != null) mainTabs.SetActive(newPanel != ActiveCharacterPanel.speech && newPanel != ActiveCharacterPanel.choice);
	switch (newPanel)
	{
		case ActiveCharacterPanel.character:
			PlayAudioJournalOpen();
			ActivateCharacter();
			charPanelsDirector.Play();
			break;
		case ActiveCharacterPanel.equipment:
			PlayAudioJournalOpen();
			ActivateEquipment();
			charPanelsDirector.Play();
			break;
		case ActiveCharacterPanel.quest:
			PlayAudioJournalOpen();
			ActivateQuest();
			charPanelsDirector.Play();
			break;
		case ActiveCharacterPanel.speech:
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.speech;
			speechPanel.SetActive(true);
			break;
		case ActiveCharacterPanel.choice:
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.choice;
			speechPanel.SetActive(true);
			break;
		case ActiveCharacterPanel.item:
			PlayAudioJournalOpen();
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.item;
			itemPanelSeperate.SetActive(true);
			StartCoroutine(DelayedItemOpen());
			break;
		case ActiveCharacterPanel.roll:
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.roll;
			mainTabs.SetActive(false);
			rollPanel.SetActive(true);
			break;
		case ActiveCharacterPanel.rest:
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.rest;
			mainTabs.SetActive(false);
			restPanel.SetActive(true);
			break;
		case ActiveCharacterPanel.craft:
			PlayAudioJournalOpen();
			ActivateCraft(ActiveCharacterPanel.craft, true);
			break;
		case ActiveCharacterPanel.alchemy:
			PlayAudioJournalOpen();
			ActivateCraft(ActiveCharacterPanel.alchemy, true);
			break;
		case ActiveCharacterPanel.book:
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.book;
			mainTabs.SetActive(false);
			bookPanelExitButton.SetActive(!DelusionGUI.UseConsoleLayout);
			booksPanel.SetActive(true);
			break;
		case ActiveCharacterPanel.charCreate:
			DisableAllPanels();
			activeCharPanel = ActiveCharacterPanel.charCreate;
			mainTabs.SetActive(false);
			charCreatePanel.SetActive(true);
			break;
		case ActiveCharacterPanel.playerHouse:
			PlayAudioJournalOpen();
			break;
		case ActiveCharacterPanel.airship:
			PlayAudioJournalOpen();
			ActivateCraft(ActiveCharacterPanel.airship, true);
			break;
		default:
			PlayAudioJournalOpen();
			ActivateInventory();
			charPanelsDirector.Play();
			break;
	}
	DelusionGUI.Instance.GUIChangeEvent();
	}

	public void UpdateCoinDisplay()
	{
		if (coinDisplay != null)
		{
			coinDisplay.RefreshText();
		}
	}

	public void ActivateCoinDisplay(bool isActive)
	{
		if (coinDisplay != null)
		{
			coinDisplay.gameObject.SetActive(isActive);
		}
	}

	internal void ActivateBook()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.book;
	if (mainTabs != null) mainTabs.SetActive(false);
	if (bookPanelExitButton != null) bookPanelExitButton.SetActive(!DelusionGUI.UseConsoleLayout);
	if (booksPanel != null) booksPanel.SetActive(true);
	}

	internal void ActivateQuestNote()
	{
	DisableAllPanels();
	// Оригинал выставляет activeCharPanel=12 и здесь (буквально по ISIL).
	activeCharPanel = (ActiveCharacterPanel)12;
	if (mainTabs != null) mainTabs.SetActive(false);
	if (questNotePanelExitButton != null) questNotePanelExitButton.SetActive(!DelusionGUI.UseConsoleLayout);
	if (questNotePanel != null) questNotePanel.SetActive(true);
	}

	internal void ActivateCharCreation()
	{
	DisableAllPanels();
	activeCharPanel = (ActiveCharacterPanel)13;
	if (mainTabs != null) mainTabs.SetActive(false);
	if (charCreatePanel != null) charCreatePanel.SetActive(true);
	}

	public void ActivateRoll()
	{
		ActivatePanel(ActiveCharacterPanel.roll);
	}

	public void ActivateRest()
	{
		ActivatePanel(ActiveCharacterPanel.rest);
	}

	public void ActivateDebugSpawn()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.speech;
	mainTabs.SetActive(false);
	debugSpawnPanel.gameObject.SetActive(true);
	}

	private void PlayAudioSpeechOpen()
	{
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.speechOpen);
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

	private void PlayAudioStainGlassButtons()
	{
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.stainGlassButtons);
	}

	private void PlayAudioPageTurn()
	{
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.pageTurn);
	}

	public void ActivateInventoryButton()
	{
	ActivateInventory();
	PlayAudioStainGlassButtons();
	}

	public void ActivateInventory()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.inventory;
	journalContainer.SetActive(true);
	inventoryPanel.SetActive(true);
	itemPanel.SetActive(true);
	mainPanel.SetActive(true);
	itemAcceptButton.SetActive(false);
	DelusionInventory.Instance.StartInventoryDisplay();
	EnableSubCategories(true);
	SetSelectedMainTab(ActiveCharacterPanel.inventory);
	}

	public void ActivateShop(List<ItemInstance> buyList, SellCategory[] sellCats)
	{
	foreach (var go in requiredParents) go.SetActive(true);
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.shop;
	journalContainer.SetActive(true);
	inventoryPanel.SetActive(true);
	itemPanel.SetActive(true);
	mainPanel.SetActive(true);
	itemAcceptButton.SetActive(false);
	DelusionInventory.Instance.StartShop(buyList, sellCats);
	EnableSubCategories(false);
	closePanelsTab.SetActive(true);
	charPanelsDirector.Play();
	DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.stainGlassButtons);
	}

	public void ActivateAirship()
	{
	ActivateCraft(ActiveCharacterPanel.airship, true);
	}

	public void ActivateAlchemy(bool animates)
	{
	ActivateCraft(ActiveCharacterPanel.alchemy, animates);
	}

	public void ActivatePlayerHouse(PlayerHouse playerHouseScript)
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.playerHouse;
	playerHousePanel.gameObject.SetActive(true);
	coinDisplay.gameObject.SetActive(true);
	coinDisplay.RefreshText();
	mainTabs.SetActive(false);
	playerHousePanel.CalculateHousePanel(playerHouseScript);
	}

	public void ActivateLibraryPanel()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.book;
	libraryBookPanel.gameObject.SetActive(true);
	mainTabs.SetActive(false);
	libraryBookPanel.RefreshAllBookButtons();
	}

	public PlayerHousePanel GetPlayerHousePanelScript()
	{
	return playerHousePanel;
	}

	public void ActivateEquipCraft(bool animates)
	{
	ActivateCraft(ActiveCharacterPanel.craft, animates);
	}

	public void ActivateCraft(ActiveCharacterPanel craftType, bool animates)
	{
	foreach (var go in requiredParents) go.SetActive(true);
	DisableAllPanels();
	journalContainer.SetActive(true);
	itemPanel.SetActive(true);
	mainPanel.SetActive(true);
	itemAcceptButton.SetActive(false);
	if (craftType == ActiveCharacterPanel.alchemy)
	{
		alchemyPanel.SetActive(true);
		activeCharPanel = craftType;
		DelusionInventory.Instance.activeSelectionMode = DelusionInventory.SelectionMode.AlchemyRoot;
		DelusionAlchemy.Instance.RefreshAlchemy();
	}
	else if (craftType == ActiveCharacterPanel.airship)
	{
		airshipPanel.SetActive(true);
		activeCharPanel = craftType;
		AirshipUpgradeSystem.Instance.StartSelection();
	}
	else
	{
		inventoryPanel.SetActive(true);
		activeCharPanel = ActiveCharacterPanel.craft;
		DelusionInventory.Instance.StartCraft();
	}
	EnableSubCategories(false);
	closePanelsTab.SetActive(true);
	if (animates) charPanelsDirector.Play();
	}

	public void ActivateItem()
	{
		ActivatePanel(ActiveCharacterPanel.item);
		if (itemAcceptButton != null)
		{
			itemAcceptButton.SetActive(true);
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedItemOpen_003Ed__87))]
	private IEnumerator DelayedItemOpen()
	{
	yield return null;
	if (itemPanel != null) itemPanel.SetActive(false);
	}

	public void ActivateCharacterButton()
	{
		PlayAudioStainGlassButtons();
		ActivateCharacter();
	}

	public void ActivateCharacter()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.character;
	lastActiveCharPanel = ActiveCharacterPanel.character;
	journalContainer.SetActive(true);
	mainPanel.SetActive(true);
	characterPanel.SetActive(true);
	itemPanel.SetActive(true);
	EnableSubCategories(true);
	SetSelectedMainTab(ActiveCharacterPanel.character);
	DelusionStats.Instance.RefreshStats();
	}

	public void ActivateEquipmentButton()
	{
		PlayAudioStainGlassButtons();
		ActivateEquipment();
	}

	public void ActivateEquipment()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.equipment;
	lastActiveCharPanel = ActiveCharacterPanel.equipment;
	DelusionEquipment.Instance.RefreshEquipment();
	journalContainer.SetActive(true);
	mainPanel.SetActive(true);
	equipmentPanel.SetActive(true);
	statsNotesPanel.SetActive(true);
	EnableSubCategories(true);
	SetSelectedMainTab(ActiveCharacterPanel.equipment);
	}

	public void ActivateEquipmentSubCat()
	{
		ChangeSubCategory(equipmentSubCat, true);
	}

	public void ActivateUsablesSubCat()
	{
	ActivateEquipment();
	SelectSubCatTwo(true);
	DelusionStats.Instance.RefreshStats();
	DelusionGUI.Instance.GUIChangeEvent();
	DelusionGUI.Instance.GUIChangeEvent();
	}

	private void SetEquipmentTab(SubCatType tab)
	{
		equipmentSubCat = tab;
		if (equipmentTabs != null)
		{
			for (int i = 0; i < equipmentTabs.Length; i++)
			{
				if (equipmentTabs[i] != null)
				{
					equipmentTabs[i].SetActive(i == (int)tab);
				}
			}
		}
	}

	private void SetCharacterTab(SubCatType tab)
	{
		characterSubCat = tab;
		if (characterTabs != null)
		{
			for (int i = 0; i < characterTabs.Length; i++)
			{
				if (characterTabs[i] != null)
				{
					characterTabs[i].SetActive(i == (int)tab);
				}
			}
		}
	}

	public void ActivateQuestButton()
	{
		PlayAudioStainGlassButtons();
		ActivateQuest();
	}

	public void ActivateQuest()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.quest;
	lastActiveCharPanel = ActiveCharacterPanel.quest;
	journalContainer.SetActive(true);
	mainPanel.SetActive(true);
	itemAcceptButton.SetActive(false);
	inventoryPanel.SetActive(true);
	itemPanel.SetActive(true);
	DelusionInventory.Instance.StartActiveQuests();
	EnableSubCategories(true);
	SetSelectedMainTab(ActiveCharacterPanel.quest);
	}

	public void QuestMapToggle(bool isActive)
	{
		if (mapPanel != null)
		{
			mapPanel.SetActive(isActive);
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedRefreshMap_003Ed__99))]
	private IEnumerator DelayedRefreshMap()
	{
	yield return null;
	var books = DelusionBooks.Instance;
	if (books != null) books.RefreshMap();
	}

	private void SetSelectedMainTab(ActiveCharacterPanel tab)
	{
	mainTabButtons[0].interactable = true;
	mainTabButtons[1].interactable = true;
	mainTabButtons[2].interactable = true;
	mainTabButtons[3].interactable = true;
	switch (tab)
	{
		case ActiveCharacterPanel.character:
			mainTabButtons[2].interactable = false;
			break;
		case ActiveCharacterPanel.equipment:
			mainTabButtons[1].interactable = false;
			break;
		case ActiveCharacterPanel.quest:
			mainTabButtons[3].interactable = false;
			break;
		default:
			mainTabButtons[0].interactable = false;
			break;
	}
	DelusionGUI.Instance.GUIChangeEvent();
	}

	public void ActivateSpeech()
	{
		PlayAudioSpeechOpen();
		ActivatePanel(ActiveCharacterPanel.speech);
	}

	public void ActivateChoice()
	{
		ActivatePanel(ActiveCharacterPanel.choice);
	}

	public void ActivateEquipmentSelect()
	{
	DisableAllPanels();
	activeCharPanel = ActiveCharacterPanel.inventory;
	journalContainer.SetActive(true);
	mainPanel.SetActive(true);
	itemAcceptButton.SetActive(false);
	inventoryPanel.SetActive(true);
	itemPanel.SetActive(true);
	closePanelsTab.SetActive(true);
	}

	public void DisableAllPanels()
	{
		GameObject[] panels = new[]
		{
			inventoryPanel, itemPanel, statsNotesPanel, characterPanel, equipmentPanel,
			rollPanel, speechPanel, choicePanel, itemPanelSeperate, restPanel,
			alchemyPanel, airshipPanel, booksPanel, questNotePanel, charCreatePanel, mapPanel
		};
		foreach (var p in panels)
		{
			if (p != null)
			{
				p.SetActive(false);
			}
		}
		if (playerHousePanel != null)
		{
			playerHousePanel.gameObject.SetActive(false);
		}
		if (libraryBookPanel != null)
		{
			libraryBookPanel.gameObject.SetActive(false);
		}
		if (debugSpawnPanel != null)
		{
			debugSpawnPanel.gameObject.SetActive(false);
		}
	}

	private bool CheckCanScrollPage()
	{
	if (DelusionGUI.instance.menuState == DelusionGUI.MenuState.pause) return false;
	if (DelusionGUI.instance.gamePanelState == DelusionGUI.GamePanelState.inactive) return false;
	if (activeCharPanel == ActiveCharacterPanel.book) return false;
	if (DelusionInventory.Instance.activeSelectionMode == DelusionInventory.SelectionMode.UpgradeSelect) return false;
	if (DelusionInventory.Instance.activeSelectionMode == DelusionInventory.SelectionMode.EquipmentSelect) return false;
	if (DelusionInventory.Instance.activeSelectionMode == DelusionInventory.SelectionMode.AlchemySelect) return false;
	if (DelusionInventory.Instance.activeSelectionMode == DelusionInventory.SelectionMode.AirshipEquipSelect) return false;
	if (DelusionMenu.Instance.confirmScreenActive) return false;
	return true;
	}

	private void ScrollPageLeft()
	{
	if (!CheckCanScrollPage()) return;
	switch (activeCharPanel)
	{
		case ActiveCharacterPanel.inventory:
		{
			int sub = (int)inventorySubCat - 1;
			if (sub < 0) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.character:
		{
			int sub = (int)characterSubCat - 1;
			if (sub < 0) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.equipment:
		{
			int sub = (int)equipmentSubCat - 1;
			if (sub < 0) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.quest:
		{
			int sub = (int)questSubCat - 1;
			if (sub < 0) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.shop:
			if (DelusionInventory.Instance.activeSelectionMode != DelusionInventory.SelectionMode.Sell) return;
			PlayAudioPageTurn();
			DelusionInventory.Instance.SwitchToBuy();
			EnableSubcatSelected(SubCatType.tab1);
			break;
		case ActiveCharacterPanel.craft:
			if (DelusionInventory.Instance.lastUsedCraftMode != CraftType.Weave) return;
			PlayAudioPageTurn();
			DelusionInventory.Instance.StartCraft();
			EnableSubcatSelected(SubCatType.tab1);
			break;
		default:
			SelectSubCatOne(true);
			break;
	}
	}

	private void ScrollPageRight()
	{
	if (!CheckCanScrollPage()) return;
	switch (activeCharPanel)
	{
		case ActiveCharacterPanel.inventory:
		{
			int sub = (int)inventorySubCat + 1;
			if (sub >= 5) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.character:
		{
			int sub = (int)characterSubCat + 1;
			if (sub >= 4) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.equipment:
		{
			int sub = (int)equipmentSubCat + 1;
			if (sub >= 3) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.quest:
		{
			int sub = (int)questSubCat + 1;
			if (sub >= 3) return;
			PlayAudioPageTurn();
			ChangeSubCategory((SubCatType)sub, true);
			break;
		}
		case ActiveCharacterPanel.shop:
			if (DelusionInventory.Instance.activeSelectionMode != DelusionInventory.SelectionMode.Buy) return;
			PlayAudioPageTurn();
			DelusionInventory.Instance.SwitchToSell();
			EnableSubcatSelected(SubCatType.tab2);
			break;
		case ActiveCharacterPanel.craft:
			if (DelusionInventory.Instance.lastUsedCraftMode != CraftType.Craft) return;
			PlayAudioPageTurn();
			DelusionInventory.Instance.StartWeave();
			EnableSubcatSelected(SubCatType.tab2);
			break;
		default:
			SelectSubCatOne(true);
			break;
	}
	}

	private void AnimatePanels()
	{
		if (charPanelsDirector != null)
		{
			charPanelsDirector.Play();
		}
	}

	public void EnableSubCategories(bool isSwitching)
	{
	switch (activeCharPanel)
	{
		case ActiveCharacterPanel.inventory:
			SetSubCategories(
				DelusionItemDatabase.Instance.ReturnSprite("IconWeapons"),
				DelusionItemDatabase.Instance.ReturnSprite("IconRing"),
				DelusionItemDatabase.Instance.ReturnSprite("IconUsable"),
				DelusionItemDatabase.Instance.ReturnSprite("IconSpells"),
				DelusionItemDatabase.Instance.ReturnSprite("IconKeys"));
			break;
		case ActiveCharacterPanel.character:
			SetSubCategories(
				DelusionItemDatabase.Instance.ReturnSprite("IconChar"),
				DelusionItemDatabase.Instance.ReturnSprite("IconSkills"),
				DelusionItemDatabase.Instance.ReturnSprite("IconStatus"),
				DelusionItemDatabase.Instance.ReturnSprite("IconStats"),
				null);
			break;
		case ActiveCharacterPanel.equipment:
			SetSubCategories(
				DelusionItemDatabase.Instance.ReturnSprite("IconEquip"),
				DelusionItemDatabase.Instance.ReturnSprite("IconSpells"),
				DelusionItemDatabase.Instance.ReturnSprite("IconUsable"),
				null, null);
			break;
		case ActiveCharacterPanel.quest:
			SetSubCategories(
				DelusionItemDatabase.Instance.ReturnSprite("IconQuest"),
				DelusionItemDatabase.Instance.ReturnSprite("IconQuestComplete"),
				DelusionItemDatabase.Instance.ReturnSprite("IconMap"),
				null, null);
			break;
		case ActiveCharacterPanel.shop:
			SetSubCategories(
				DelusionItemDatabase.Instance.ReturnSprite("IconBuy"),
				DelusionItemDatabase.Instance.ReturnSprite("IconCoin"),
				null, null, null);
			break;
		case ActiveCharacterPanel.craft:
			SetSubCategories(
				DelusionItemDatabase.Instance.ReturnSprite("IconCraft"),
				DelusionItemDatabase.Instance.ReturnSprite("IconWeave"),
				null, null, null);
			break;
		case ActiveCharacterPanel.alchemy:
			SetSubCategories(DelusionItemDatabase.Instance.ReturnSprite("IconAlchemy"), null, null, null, null);
			break;
		case ActiveCharacterPanel.airship:
			SetSubCategories(DelusionItemDatabase.Instance.ReturnSprite("IconAirship"), null, null, null, null);
			break;
	}
	switch (activeCharPanel)
	{
		case ActiveCharacterPanel.inventory:
			ChangeSubCategory(inventorySubCat, isSwitching);
			break;
		case ActiveCharacterPanel.character:
			ChangeSubCategory(characterSubCat, isSwitching);
			break;
		case ActiveCharacterPanel.equipment:
			ChangeSubCategory(equipmentSubCat, isSwitching);
			break;
		case ActiveCharacterPanel.quest:
			ChangeSubCategory(questSubCat, isSwitching);
			break;
		default:
			SelectSubCatOne(isSwitching);
			break;
	}
	}

	public void ChangeSubCategory(SubCatType tab, bool isSwitching)
	{
		PlayAudioPageTurn();
		switch (activeCharPanel)
		{
			case ActiveCharacterPanel.equipment:
				equipmentSubCat = tab;
				SetEquipmentTab(tab);
				break;
			case ActiveCharacterPanel.character:
				characterSubCat = tab;
				SetCharacterTab(tab);
				break;
			case ActiveCharacterPanel.quest:
				questSubCat = tab;
				break;
			default:
				inventorySubCat = tab;
				break;
		}
		DisableAllSubcats();
		EnableSubcatSelected(tab);
	}

	public void SetSubCategories(Sprite spr0, Sprite spr1, Sprite spr2, Sprite spr3, Sprite spr4)
	{
		newTabSprites = new[] { spr0, spr1, spr2, spr3, spr4 };
		if (subCat_BotImage != null)
		{
			for (int i = 0; i < subCat_BotImage.Length && i < newTabSprites.Length; i++)
			{
				if (subCat_BotImage[i] != null && newTabSprites[i] != null)
				{
					subCat_BotImage[i].sprite = newTabSprites[i];
				}
			}
		}
		if (subCat_TopImage != null)
		{
			for (int i = 0; i < subCat_TopImage.Length && i < newTabSprites.Length; i++)
			{
				if (subCat_TopImage[i] != null && newTabSprites[i] != null)
				{
					subCat_TopImage[i].sprite = newTabSprites[i];
				}
			}
		}
	}

	private void DisableAllSubcats()
	{
		if (subCat_Bot != null)
		{
			foreach (var go in subCat_Bot)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (subCat_Top != null)
		{
			foreach (var go in subCat_Top)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (subCat_BotImage != null)
		{
			foreach (var img in subCat_BotImage)
			{
				if (img != null) img.color = new Color(0.65f, 0.65f, 0.65f, 1f);
			}
		}
		if (subCat_TopImage != null)
		{
			foreach (var img in subCat_TopImage)
			{
				if (img != null) img.color = new Color(0.65f, 0.65f, 0.65f, 1f);
			}
		}
	}

	private void EnableSubcatSelected(SubCatType tab)
	{
		int idx = (int)tab;
		if (subCat_Bot != null && idx >= 0 && idx < subCat_Bot.Length && subCat_Bot[idx] != null)
		{
			subCat_Bot[idx].SetActive(true);
		}
		if (subCat_Top != null && idx >= 0 && idx < subCat_Top.Length && subCat_Top[idx] != null)
		{
			subCat_Top[idx].SetActive(true);
		}
		if (subCat_BotImage != null && idx >= 0 && idx < subCat_BotImage.Length && subCat_BotImage[idx] != null)
		{
			subCat_BotImage[idx].color = Color.white;
		}
		if (subCat_TopImage != null && idx >= 0 && idx < subCat_TopImage.Length && subCat_TopImage[idx] != null)
		{
			subCat_TopImage[idx].color = Color.white;
		}
	}

	public void SelectSubcatOneButton()
	{
		SelectSubCatOne(true);
	}

	public void SelectSubCatOne(bool isSwitching)
	{
		ChangeSubCategory(SubCatType.tab1, isSwitching);
	}

	public void SelectSubcatTwoButton()
	{
		SelectSubCatTwo(true);
	}

	public void SelectSubCatTwo(bool isSwitching)
	{
		ChangeSubCategory(SubCatType.tab2, isSwitching);
	}

	public void SelectSubcatThreeButton()
	{
		SelectSubCatThree(true);
	}

	public void SelectSubCatThree(bool isSwitching)
	{
	if (isSwitching)
	{
		switch (activeCharPanel)
		{
			case ActiveCharacterPanel.character:
				SetCharacterTab((SubCatType)2);
				break;
			case ActiveCharacterPanel.equipment:
				SetEquipmentTab((SubCatType)2);
				break;
			case ActiveCharacterPanel.quest:
				QuestMapToggle(true);
				break;
			case ActiveCharacterPanel.inventory:
				DelusionInventory.Instance.SwitchToUseables();
				break;
			default:
				UnityEngine.Debug.LogError("Switching SubCats: TAB 3 does not exist for " + activeCharPanel.ToString());
				return;
		}
	}
	EnableSubcatSelected((SubCatType)2);
	}

	public void SelectSubCatFourButton()
	{
		SelectSubCatFour(true);
	}

	public void SelectSubCatFour(bool isSwitching)
	{
		ChangeSubCategory(SubCatType.tab4, isSwitching);
	}

	public void SelectSubCatFiveButton()
	{
		SelectSubCatFive(true);
	}

	public void SelectSubCatFive(bool isSwitching)
	{
		ChangeSubCategory(SubCatType.tab5, isSwitching);
	}

	public void ActivateDialogueChoice()
	{
		ActivateChoice();
		if (dialogueChoices != null)
		{
			dialogueChoices.SetActive(true);
		}
	}

	public void HideDialogueChoice()
	{
		if (dialogueChoices != null)
		{
			dialogueChoices.SetActive(false);
		}
	}

	public void ActivateDialogueChoiceArrows()
	{
		if (choiceArrows != null)
		{
			choiceArrows.SetActive(true);
		}
	}

	public void HideDialogueChoiceArrows()
	{
		if (choiceArrows != null)
		{
			choiceArrows.SetActive(false);
		}
	}

	public void ActivateDialogueSpeech()
	{
		ActivateSpeech();
		if (dialogueText != null)
		{
			dialogueText.SetActive(true);
		}
	}

	public void HideDialogueSpeech()
	{
		if (dialogueText != null)
		{
			dialogueText.SetActive(false);
		}
	}

	public void ActivateDialogueOptions()
	{
		if (dialogueOptions != null)
		{
			dialogueOptions.SetActive(true);
		}
	}

	public void HideDialogueOptions()
	{
		if (dialogueOptions != null)
		{
			dialogueOptions.SetActive(false);
		}
	}
}
