using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DelusionBooks : MonoSingleton<DelusionBooks>
{
	public enum CharStoryStage
	{
		Inactive = 0,
		Youth = 1,
		Career = 2,
		Downfall = 3,
		Prelude = 4
	}

	[CompilerGenerated]
	private sealed class _003CDelayedPageCheck_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionBooks _003C_003E4__this;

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
		public _003CDelayedPageCheck_003Ed__63(int _003C_003E1__state)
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
	private sealed class _003CQuickCharLogic_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CQuickCharLogic_003Ed__88(int _003C_003E1__state)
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

	[Header("Book State")]
	public BookState currentBookState;

	public int currentBookPage;

	public int currentPagesTotal;

	private int nextBookPage;

	[Header("TMP GUI Assignments")]
	public TextMeshProUGUI titleText;

	public TextMeshProUGUI page1_Text;

	public TextMeshProUGUI page2_Text;

	public TextMeshProUGUI page1_Num;

	public TextMeshProUGUI page2_Num;

	public TextMeshProUGUI questNote_Title;

	public TextMeshProUGUI questNote_Text;

	[Header("General GUI Assignments")]
	public GameObject doublePageBackImgs;

	public GameObject titleAndImagePage;

	public Image bookImage;

	public GameObject page1;

	public GameObject page2;

	public Button btn_Exit;

	public Button btn_Left;

	public Button btn_Right;

	public RectTransform QuestNotePanel_Inner;

	public GameObject QuestNotePanel_Words;

	public GameObject QuestNotePanel_Sprite;

	private BookTextData currentBookData;

	private bool doublePages;

	private bool hasImage;

	private BookState startingBookState;

	private bool bookHasLoaded;

	[CompilerGenerated]
	private Action m_RefreshLibrary;

	[Header("Map Stuff")]
	public MapUserInterface mapUI;

	[Header("Character Creation")]
	public ButtonCharCreation charStoryBtn_1;

	public ButtonCharCreation charStoryBtn_2;

	public ButtonCharCreation charStoryBtn_3;

	public ButtonCharCreation charStoryBtn_4;

	public TextMeshProUGUI headerText;

	public GameObject charCreateBackBtn;

	private string statMod;

	private string skillMod;

	[HideInInspector]
	public bool demoFinalNoteActive;

	public CharStoryStage currentCharStoryStage;

	// Порт (batch68): рабочее событие обновления библиотеки.
	public event Action RefreshLibrary
	{
		[CompilerGenerated]
		add { m_RefreshLibrary += value; }
		[CompilerGenerated]
		remove { m_RefreshLibrary -= value; }
	}

	// Порт (batch68): книга/заметки/карты/создание персонажа. Пагинация по словам (~900/700 симв).
	private readonly System.Collections.Generic.List<string> m_pages = new System.Collections.Generic.List<string>();
	private CharBackstoryStat m_chosenYouth = CharBackstoryStat.None;
	private CharBackstoryStat m_chosenCareer = CharBackstoryStat.None;
	private CharBackstoryStat m_chosenDownfall = CharBackstoryStat.None;

	public override void Init()
	{
	base.Init();
	page1_Text.overflowMode = TextOverflowModes.Page;
	page2_Text.overflowMode = TextOverflowModes.Page;
	currentCharStoryStage = CharStoryStage.Inactive;
	DelusionInput.Instance.PageLeft += BookButtonLeft;
	DelusionInput.Instance.PanelLeft += BookButtonLeft;
	DelusionInput.Instance.UILeftInstant += BookButtonLeft;
	DelusionInput.Instance.PageRight += BookButtonRight;
	DelusionInput.Instance.PanelRight += BookButtonRight;
	DelusionInput.Instance.UIRightInstant += BookButtonRight;
	DelusionInput.Instance.Inventory += BookButtonExit;
	DelusionInput.Instance.Menu += BookButtonExit;
	mapUI.CreateMapCompleteLists();
	}

	public override void OnDestroy()
	{
	if (DelusionInput.Instance != null)
	{
		DelusionInput.Instance.PageLeft -= BookButtonLeft;
		DelusionInput.Instance.PanelLeft -= BookButtonLeft;
		DelusionInput.Instance.UILeftInstant -= BookButtonLeft;
		DelusionInput.Instance.PageRight -= BookButtonRight;
		DelusionInput.Instance.PanelRight -= BookButtonRight;
		DelusionInput.Instance.UIRightInstant -= BookButtonRight;
		DelusionInput.Instance.Inventory -= BookButtonExit;
		DelusionInput.Instance.Menu -= BookButtonExit;
	}
	}

	public bool StartSimpleQuestNote(string titleREF, string contentREF, bool isLarge, string spriteID)
	{
		var tf = DelusionTextFiles.Instance;
		string title = tf != null ? tf.GetText(titleREF) : titleREF;
		string content = tf != null ? tf.GetText(contentREF) : contentREF;
		return StartQuestNote(title, content, isLarge, spriteID);
	}

	public bool StartQuestNote(string titleString, string contentString, bool isLarge, string spriteID)
	{
		currentBookState = BookState.QuestNote;
		if (questNote_Title != null) questNote_Title.text = titleString ?? "";
		if (questNote_Text != null) questNote_Text.text = contentString ?? "";
		if (QuestNotePanel_Words != null) QuestNotePanel_Words.SetActive(true);
		if (QuestNotePanel_Sprite != null)
		{
			var img = QuestNotePanel_Sprite.GetComponent<Image>();
			var db = DelusionItemDatabase.Instance;
			if (img != null)
			{
				img.sprite = db != null ? db.ReturnSprite(spriteID) : null;
				img.enabled = img.sprite != null;
			}
			QuestNotePanel_Sprite.SetActive(img != null && img.sprite != null);
		}
		if (QuestNotePanel_Inner != null)
		{
			var size = QuestNotePanel_Inner.sizeDelta;
			size.y = isLarge ? 900f : 600f;
			QuestNotePanel_Inner.sizeDelta = size;
		}
		var panels = DelusionCharPanels.Instance;
		if (panels != null)
		{
			panels.ActivatePanel(DelusionCharPanels.ActiveCharacterPanel.quest);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ActivateQuestNote();
		}
		return true;
	}

	private int FactInt(string key)
	{
		var save = DelusionSave.Instance;
		int v = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact(key, out v);
		}
		return v;
	}

	private void SetFactInt(string key, int value)
	{
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(key, value);
			save.TriggerFactEvent();
		}
	}

	public bool AddMapMarker()
	{
	if (DelusionRegions.Instance.playerNearMapLandmark)
	{
		string landmark = DelusionRegions.Instance.currentMapLandmark;
		if (!DelusionStats.Instance.CheckMapList(landmark))
		{
			DelusionStats.Instance.AddToMapList(landmark);
			DelusionNote.Instance.StartSimpleNote("IconMap", "NOTE_MAP_UPDATED", true);
			AddChartItem(DelusionRegions.Instance.mapIsLandmark);
			mapUI.RefreshData();
			CheckHallowCharts();
			DelusionManager.Instance.TriggerSteamAchievement_AndFact("33_MAP_1", "FirstMapMarker");
			return true;
		}
	}
	DelusionNote.Instance.StartSimpleNote("EmblemCross", "NOTE_MAP_NO", false);
	return false;
	}

	private void AddChartItem(bool isLandmark)
	{
	string itemID = isLandmark ? "mapLandmark" : "mapChart";
	var item = DelusionInventory.Instance.CreateItem(itemID, ItemRarity.Poor, 1);
	DelusionInventory.Instance.StoreItem(item, ItemPopupMode.PopupIfNew, 1, false);
	}

	public bool CheckMapIDs(List<string> mapsToCheck)
	{
		if (mapsToCheck == null || mapsToCheck.Count == 0)
		{
			return false;
		}
		foreach (var id in mapsToCheck)
		{
			if (!CheckIndividualID(id))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckIndividualID(string mapID)
	{
		var ds = DelusionStats.Instance;
		return ds != null && ds.CheckMapList(mapID);
	}

	private List<string> ReturnHallowMapList()
	{
	var result = new List<string>();
	result.Add("hallowMid");
	result.Add("hallowWest");
	result.Add("hallowEast");
	return result;
	}

	private int ChartRewardCalculate(int amount, int goldPerChart)
	{
	return amount * goldPerChart;
	}

	public void ChartHandIn()
	{
	var chart = DelusionInventory.Instance.GetItemFromInvAnyRarity("mapChart");
	var landmark = DelusionInventory.Instance.GetItemFromInvAnyRarity("mapLandmark");
	if (chart == null && landmark == null) return;
	int chartValue = chart != null ? chart.amount << 3 : 0;
	int landmarkValue = landmark != null ? landmark.amount << 2 : 0;
	DelusionStats.Instance.ChangeCoin(chartValue + landmarkValue, true, true);
	if (chart != null) DelusionInventory.Instance.RemoveItem(chart, chart.amount, true);
	if (landmark != null) DelusionInventory.Instance.RemoveItem(landmark, landmark.amount, true);
	bool hallowComplete;
	DelusionSave.Instance.Facts.GetFact("ChartsHallowComplete", out hallowComplete);
	bool regionComplete = false;
	if (!hallowComplete && CheckHallowCharts())
	{
		DelusionTasks.Instance.TaskStageTrigger("mapHallow", 30, true);
		DelusionSave.Instance.Facts.SetFact("ChartsHallowComplete", true);
		regionComplete = true;
	}
	DelusionSave.Instance.Facts.SetFact("ChartsRegionComplete", regionComplete);
	bool chartsForAcademy = false;
	var academyTask = DelusionTasks.Instance.GetPlayerTask("academyEntry");
	if (academyTask == null || academyTask.activeStage.stageID < 40)
	{
		if (DelusionStats.Instance.CheckMapCount() > 3)
		{
			DelusionTasks.Instance.TaskStageTrigger("academyEntry", 40, true);
			chartsForAcademy = true;
		}
	}
	DelusionSave.Instance.Facts.SetFact("ChartsForAcademy", chartsForAcademy);
	DelusionSave.Instance.Facts.SetFact("GotChartOrLandmark", false);
	}

	private void CheckRegionCharts()
	{
	bool hallowComplete;
	DelusionSave.Instance.Facts.GetFact("ChartsHallowComplete", out hallowComplete);
	bool regionComplete = false;
	if (!hallowComplete && CheckHallowCharts())
	{
		DelusionTasks.Instance.TaskStageTrigger("mapHallow", 30, true);
		DelusionSave.Instance.Facts.SetFact("ChartsHallowComplete", true);
		regionComplete = true;
	}
	DelusionSave.Instance.Facts.SetFact("ChartsRegionComplete", regionComplete);
	}

	private bool CheckHallowCharts()
	{
	var list = ReturnHallowMapList();
	if (list == null || list.Count < 1) return false;
	bool allFound = true;
	foreach (var entry in list)
	{
		bool found = entry == null || DelusionStats.Instance.CheckMapList(entry);
		if (!found) allFound = false;
	}
	if (!allFound) return false;
	DelusionTasks.Instance.TaskStageTrigger("mapHallow", 20, true);
	return true;
	}

	private bool CheckEndlessCharts()
	{
	return false;
	}

	private bool CheckClockworkCharts()
	{
	return false;
	}

	private void CheckSpecialCharts()
	{
	}

	private void CheckAcademyReccomendation()
	{
	bool chartsForAcademy = false;
	var academyTask = DelusionTasks.Instance.GetPlayerTask("academyEntry");
	if (academyTask == null || academyTask.activeStage.stageID < 40)
	{
		if (DelusionStats.Instance.CheckMapCount() > 3)
		{
			DelusionTasks.Instance.TaskStageTrigger("academyEntry", 40, true);
			chartsForAcademy = true;
		}
	}
	DelusionSave.Instance.Facts.SetFact("ChartsForAcademy", chartsForAcademy);
	}

	public void RefreshMap()
	{
		if (mapUI != null)
		{
			mapUI.RefreshData();
		}
	}

	public void ResetMap()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null && ds.characterStats.mapMarkersList != null)
		{
			ds.characterStats.mapMarkersList.Clear();
		}
		RefreshMap();
	}

	public bool StartBook(string bookID, BookState newBookState, bool needsIdle)
	{
	if (needsIdle && !DelusionPlayerActions.Instance.CheckIfPlayerIdle()) return false;
	startingBookState = newBookState;
	currentBookState = newBookState;
	currentBookData = DelusionTextFiles.Instance.ReturnBook(bookID);
	if (currentBookData == null) return false;
	CalculateBookData();
	switch (newBookState)
	{
		case BookState.DoubleImage:
			StartDoubleImage();
			break;
		case BookState.DoubleText:
			StartDoubleText();
			break;
		case BookState.SingleImage:
			StartSingleImage();
			break;
		case BookState.SingleText:
			StartSingleText();
			break;
	}
	RefreshBook();
	DelusionGUI.Instance.ActivateBook();
	var charStats = DelusionStats.Instance.characterStats;
	if (!charStats.booksReadList.Contains(bookID)) charStats.booksReadList.Add(bookID);
	bookHasLoaded = true;
	if (m_RefreshLibrary != null) m_RefreshLibrary();
	return true;
	}

	private void CalculateBookData()
	{
	switch (currentBookState)
	{
		case BookState.SingleText:
			doublePages = false;
			hasImage = false;
			break;
		case BookState.SingleImage:
			doublePages = false;
			hasImage = true;
			break;
		case BookState.DoubleText:
			doublePages = true;
			hasImage = false;
			break;
		case BookState.DoubleImage:
			doublePages = true;
			hasImage = true;
			break;
	}
	currentBookPage = hasImage ? 0 : 1;
	string text = currentBookData.bookText;
	if (text == null && !string.IsNullOrEmpty(currentBookData.bookTitle))
	{
		text = "<b>" + currentBookData.bookTitle + "</b><br><br>" + currentBookData.bookText;
	}
	UnityEngine.Debug.Log("book state: " + currentBookState.ToString());
	UnityEngine.Debug.Log("SETTING BOOK CURRENT PAGE TO: " + currentBookPage.ToString());
	if (currentBookData.hasSprite)
	{
		bookImage.sprite = DelusionItemDatabase.Instance.ReturnSprite(currentBookData.bookSpriteID);
	}
	titleText.text = currentBookData.bookTitle;
	titleAndImagePage.SetActive(true);
	page1_Text.text = text;
	page2_Text.text = text;
	StartCoroutine(DelayedPageCheck());
	}

	[IteratorStateMachine(typeof(_003CDelayedPageCheck_003Ed__63))]
	private IEnumerator DelayedPageCheck()
	{
	yield return null;
	var txt = (int)currentBookState == 3 ? page2_Text : page1_Text;
	if (txt == null) yield break;
	txt.ForceMeshUpdate();
	currentPagesTotal = txt.textInfo.pageCount;
	UnityEngine.Debug.Log("currentPagesTotal = pageX_Text.textInfo.pageCount = " + currentPagesTotal);
	CalculateBookButtons();
	}

	private void SetSingleLayout()
	{
	doublePageBackImgs.SetActive(false);
	page2.SetActive(false);
	}

	private void SetDoubleLayout()
	{
	doublePageBackImgs.SetActive(true);
	doublePages = true;
	page2.SetActive(true);
	}

	private void StartSingleText()
	{
	currentBookState = BookState.SingleText;
	doublePageBackImgs.SetActive(false);
	page2.SetActive(false);
	titleAndImagePage.SetActive(false);
	page1_Text.gameObject.SetActive(true);
	}

	private void StartSingleImage()
	{
	if (currentBookData != null && currentBookData.bookSpriteID == null)
	{
		UnityEngine.Debug.LogWarning(currentBookData.bookTitle + " does not have a book sprite!");
	}
	currentBookState = BookState.SingleImage;
	doublePageBackImgs.SetActive(false);
	page2.SetActive(false);
	titleAndImagePage.SetActive(true);
	page1_Text.gameObject.SetActive(false);
	}

	private void StartDoubleText()
	{
	currentBookState = BookState.DoubleText;
	doublePageBackImgs.SetActive(true);
	doublePages = true;
	page2.SetActive(true);
	titleAndImagePage.SetActive(false);
	page1_Text.gameObject.SetActive(true);
	}

	private void StartDoubleImage()
	{
	if (currentBookData != null && currentBookData.bookSpriteID == null)
	{
		UnityEngine.Debug.LogWarning(currentBookData.bookTitle + " does not have a book sprite!");
	}
	currentBookState = BookState.DoubleImage;
	doublePageBackImgs.SetActive(true);
	doublePages = true;
	page2.SetActive(true);
	titleAndImagePage.SetActive(true);
	page1_Text.gameObject.SetActive(false);
	}

	private void RefreshBook()
	{
	page1.SetActive(true);
	if (currentBookPage > 1)
	{
		if (currentBookState == BookState.SingleImage) StartSingleText();
		else if (currentBookState == BookState.DoubleImage) StartDoubleText();
	}
	else if (currentBookState == BookState.SingleText && startingBookState == BookState.SingleImage) StartSingleImage();
	else if (currentBookState == BookState.DoubleText && startingBookState == BookState.DoubleImage) StartDoubleImage();
	page1_Text.pageToDisplay = currentBookPage;
	page1_Num.text = currentBookPage.ToString();
	page1_Num.gameObject.SetActive(currentBookPage != 0);
	nextBookPage = currentBookPage + 1;
	if (nextBookPage > currentPagesTotal)
	{
		page2_Text.text = "";
	}
	else
	{
		page2_Text.text = page1_Text.text;
		page2_Text.pageToDisplay = nextBookPage;
	}
	page2_Num.text = nextBookPage.ToString();
	CalculateBookButtons();
	}

	private void CalculateBookButtons()
	{
	UnityEngine.Debug.Log("CHECKING BUTTONS");
	if (currentBookState == BookState.SingleImage)
	{
		btn_Left.gameObject.SetActive(false);
		btn_Right.gameObject.SetActive(false);
	}
	else
	{
		btn_Left.gameObject.SetActive(true);
		btn_Right.gameObject.SetActive(true);
	}
	btn_Left.interactable = currentBookPage >= 2;
	int limit = doublePages ? currentPagesTotal : currentPagesTotal - 1;
	btn_Right.interactable = currentBookPage < limit;
	}

	public void BookButtonLeft()
	{
	if (DelusionCharPanels.Instance.activeCharPanel == DelusionCharPanels.ActiveCharacterPanel.book && btn_Left.interactable)
	{
		currentBookPage = Mathf.Clamp(currentBookPage - (doublePages ? 2 : 1), 0, 99);
		RefreshBook();
	}
	}

	public void BookButtonRight()
	{
	if (DelusionCharPanels.Instance.activeCharPanel == DelusionCharPanels.ActiveCharacterPanel.book && btn_Right.interactable)
	{
		currentBookPage = Mathf.Clamp(currentBookPage + (doublePages ? 2 : 1), 0, 99);
		RefreshBook();
	}
	}

	public void BookButtonExit()
	{
		// Оригинал действует только в режиме книги (иначе лишь предупреждение). Метод подписан на Inventory/Menu,
		// поэтому без проверки он срабатывал на каждое нажатие инвентаря/паузы.
		// Условие порта (значение проверки в ISIL не опознано): открыта книга/записка.
		var guiMode = DelusionGUI.instance;
		if (guiMode != null && !bookHasLoaded
			&& guiMode.gamePanelState != DelusionGUI.GamePanelState.activeBook
			&& guiMode.gamePanelState != DelusionGUI.GamePanelState.activeQuestNote)
		{
			return;
		}
		bookHasLoaded = false;
		var pm = PlayerMove.instance;
		if (pm != null)
		{
			pm.SetFreezeAllMovement(false);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCharPanelCanvas(DelusionGUI.GamePanelState.inactive);
			gui.UpdateMainGameState();
		}
		try
		{
			m_RefreshLibrary?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionBooks] RefreshLibrary failed: {ex.Message}");
		}
		// ISIL BookButtonExit: закрытие пролога ведёт к выбору юности, иначе стадия сбрасывается; затем финал демо.
		if (currentCharStoryStage == CharStoryStage.Prelude)
		{
			CharacterCreateYouth();
		}
		else
		{
			currentCharStoryStage = CharStoryStage.Inactive;
		}
		if (demoFinalNoteActive)
		{
			var dmDemo = DelusionManager.Instance;
			if (dmDemo != null)
			{
				dmDemo.DemoComplete();
			}
			demoFinalNoteActive = false;
		}
	}

	public void CharCreateNoteClosed()
	{
	if (currentCharStoryStage == CharStoryStage.Prelude) CharacterCreateYouth();
	else currentCharStoryStage = CharStoryStage.Inactive;
	}

	private bool CheckIfStoryComplete()
	{
	var stats = DelusionStats.Instance.characterStats;
	return stats.charStoryYouth != CharBackstoryStat.None && stats.charStoryCareer != CharBackstoryStat.None && stats.charStoryDownfall != CharBackstoryStat.None;
	}

	public void StartDemo()
	{
		demoFinalNoteActive = true;
		StartSimpleQuestNote("DEMO", "DEMO_COMPLETE", true, null);
	}

	public void StartCharCreation()
	{
	var stats = DelusionStats.Instance.characterStats;
	if (stats.charStoryYouth != CharBackstoryStat.None && stats.charStoryCareer != CharBackstoryStat.None && stats.charStoryDownfall != CharBackstoryStat.None)
	{
		UnityEngine.Debug.Log("Character creation already completed; skipping character creation.");
		currentCharStoryStage = CharStoryStage.Inactive;
		return;
	}
	currentCharStoryStage = CharStoryStage.Prelude;
	var title = DelusionTextFiles.Instance.GetText("CHAR_PRELUDE_TITLE");
	var body = DelusionTextFiles.Instance.GetText("CHAR_PRELUDE");
	StartQuestNote(title, body, false, null);
	DelusionAudio.Instance.voiceOverAudio.Stop();
	DelusionAudio.Instance.vo_GameStart.Play(DelusionAudio.Instance.voiceOverAudio);
	}

	public void CharacterCreateYouth()
	{
	headerText.text = DelusionTextFiles.Instance.GetText("CHAR_YOUTH");
	currentCharStoryStage = CharStoryStage.Youth;
	DelusionGUI.Instance.ActivateCharCreation();
	GenerateCoreButtons();
	charCreateBackBtn.SetActive(false);
	DelusionAudio.Instance.voiceOverAudio.Stop();
	DelusionAudio.Instance.vo_Youth.Play(DelusionAudio.Instance.voiceOverAudio);
	}

	public void CharacterCreateCareer()
	{
	headerText.text = DelusionTextFiles.Instance.GetText("CHAR_CAREER");
	currentCharStoryStage = CharStoryStage.Career;
	GenerateActiveButtons();
	charCreateBackBtn.SetActive(true);
	DelusionAudio.Instance.voiceOverAudio.Stop();
	DelusionAudio.Instance.vo_Career.Play(DelusionAudio.Instance.voiceOverAudio);
	}

	public void CharacterCreateDownfall()
	{
	headerText.text = DelusionTextFiles.Instance.GetText("CHAR_DOWNFALL");
	currentCharStoryStage = CharStoryStage.Downfall;
	GeneratePassiveButtons();
	charCreateBackBtn.SetActive(true);
	DelusionAudio.Instance.voiceOverAudio.Stop();
	DelusionAudio.Instance.vo_Downfall.Play(DelusionAudio.Instance.voiceOverAudio);
	}

	public void EndCharacterCreation()
	{
	DelusionStats.Instance.ApplyCharCreationDelusions();
	DelusionStats.Instance.RefreshStoryModifiers();
	currentCharStoryStage = CharStoryStage.Inactive;
	DelusionGUI.Instance.DeactivateGUI();
	SetCharacterFacts();
	}

	public void SetCharacterFacts()
	{
	var stats = DelusionStats.Instance.characterStats;
	switch (stats.charStoryYouth)
	{
		case CharBackstoryStat.Might:
			DelusionSave.Instance.Facts.SetFact("charBrawler", true);
			break;
		case CharBackstoryStat.Guile:
			DelusionSave.Instance.Facts.SetFact("charUrchin", true);
			break;
		case CharBackstoryStat.Wisdom:
			DelusionSave.Instance.Facts.SetFact("charApprentice", true);
			break;
		case CharBackstoryStat.Persona:
			DelusionSave.Instance.Facts.SetFact("charNoble", true);
			break;
	}
	switch (stats.charStoryCareer)
	{
		case CharBackstoryStat.Might:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charSoldier", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charMerc", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charInquisitor", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charAssassin", true); break;
			}
			break;
		case CharBackstoryStat.Guile:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charMuscle", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charThief", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charLoreBroker", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charFixer", true); break;
			}
			break;
		case CharBackstoryStat.Wisdom:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charAdventurer", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charAetherist", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charScholar", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charPolitician", true); break;
			}
			break;
		case CharBackstoryStat.Persona:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charBattleCo", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charNobleThief", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charOccultist", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charSocialite", true); break;
			}
			break;
	}
	switch (stats.charStoryDownfall)
	{
		case CharBackstoryStat.Might:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charTraumatised", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charDeserter", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charMiscast", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charDealer", true); break;
			}
			break;
		case CharBackstoryStat.Guile:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charBetrayed", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charParanoid", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charOutlawCaster", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charCrimeLord", true); break;
			}
			break;
		case CharBackstoryStat.Wisdom:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charRaider", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charHunted", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charAmbitious", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charBookseller", true); break;
			}
			break;
		case CharBackstoryStat.Persona:
			switch (stats.charStoryYouth)
			{
				case CharBackstoryStat.Might: DelusionSave.Instance.Facts.SetFact("charRigger", true); break;
				case CharBackstoryStat.Guile: DelusionSave.Instance.Facts.SetFact("charDisgraced", true); break;
				case CharBackstoryStat.Wisdom: DelusionSave.Instance.Facts.SetFact("charSkilledCaster", true); break;
				case CharBackstoryStat.Persona: DelusionSave.Instance.Facts.SetFact("charMerchant", true); break;
			}
			break;
	}
	}

	private static void ApplyBackstoryStat(StatCore core, bool chosen)
	{
		if (core != null && chosen)
		{
			core.IncreaseCoreStat();
		}
	}

	public void SetDeathFacts()
	{
	int total;
	DelusionSave.Instance.Facts.GetFact("totalPlayerDeaths", out total);
	DelusionSave.Instance.Facts.SetFact("PlayerNoDeaths", false);
	DelusionSave.Instance.Facts.SetFact("PlayerFewDeaths", false);
	DelusionSave.Instance.Facts.SetFact("PlayerModerateDeaths", false);
	DelusionSave.Instance.Facts.SetFact("PlayerLotsaDeaths", false);
	if (total <= 0) DelusionSave.Instance.Facts.SetFact("PlayerNoDeaths", true);
	else if (total <= 10) DelusionSave.Instance.Facts.SetFact("PlayerFewDeaths", true);
	else if (total <= 40) DelusionSave.Instance.Facts.SetFact("PlayerModerateDeaths", true);
	else DelusionSave.Instance.Facts.SetFact("PlayerLotsaDeaths", true);
	}

	public void SetEnticeFact()
	{
		var spellSys = DelusionPlayerSpell.Instance;
		int power = spellSys != null ? spellSys.EnticePower() : 0;
		SetFactInt("enticePower", power);
	}

	public void SetKillFacts()
	{
		SetFactInt("playerKills", FactInt("playerKills") + 1);
	}

	public void QuickCreateCharacter(CharBackstoryStat youth, CharBackstoryStat career, CharBackstoryStat downfall)
	{
		m_chosenYouth = youth;
		m_chosenCareer = career;
		m_chosenDownfall = downfall;
		SetCharacterFacts();
		UnityEngine.Debug.Log($"[DelusionBooks] QuickCreateCharacter youth={youth} career={career} downfall={downfall}");
	}

	private IEnumerator QuickCharLogic()
	{
	yield return null;
	var ds = DelusionStats.Instance;
	if (ds != null)
	{
		ds.ApplyCharCreationDelusions();
		ds.RefreshStoryModifiers();
	}
	}

	private void FillCreationButton(ButtonCharCreation btn, CharStoryStage stage, CharBackstoryStat stat)
	{
		if (btn == null)
		{
			return;
		}
		var db = DelusionItemDatabase.Instance;
		btn.UpdateText(GetStatTitle(stage, stat), GetStatDescription(stage, stat), stat.ToString(), "+1 " + stat);
		btn.UpdateImage(db != null ? db.ReturnSprite(GetStatImage(stage, stat)) : null);
	}

	public void GenerateCoreButtons()
	{
	CreateButton(charStoryBtn_1, GetCoreStatStory(CharBackstoryStat.Might, true), GetCoreStatStory(CharBackstoryStat.Might, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Might), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Might), GetStatImage(currentCharStoryStage, CharBackstoryStat.Might));
	CreateButton(charStoryBtn_2, GetCoreStatStory(CharBackstoryStat.Guile, true), GetCoreStatStory(CharBackstoryStat.Guile, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Guile), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Guile), GetStatImage(currentCharStoryStage, CharBackstoryStat.Guile));
	CreateButton(charStoryBtn_3, GetCoreStatStory(CharBackstoryStat.Wisdom, true), GetCoreStatStory(CharBackstoryStat.Wisdom, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Wisdom), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Wisdom), GetStatImage(currentCharStoryStage, CharBackstoryStat.Wisdom));
	CreateButton(charStoryBtn_4, GetCoreStatStory(CharBackstoryStat.Persona, true), GetCoreStatStory(CharBackstoryStat.Persona, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Persona), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Persona), GetStatImage(currentCharStoryStage, CharBackstoryStat.Persona));
	}

	public void GenerateActiveButtons()
	{
	CreateButton(charStoryBtn_1, GetActiveSkillStory(CharBackstoryStat.Might, true), GetActiveSkillStory(CharBackstoryStat.Might, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Might), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Might), GetStatImage(currentCharStoryStage, CharBackstoryStat.Might));
	CreateButton(charStoryBtn_2, GetActiveSkillStory(CharBackstoryStat.Guile, true), GetActiveSkillStory(CharBackstoryStat.Guile, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Guile), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Guile), GetStatImage(currentCharStoryStage, CharBackstoryStat.Guile));
	CreateButton(charStoryBtn_3, GetActiveSkillStory(CharBackstoryStat.Wisdom, true), GetActiveSkillStory(CharBackstoryStat.Wisdom, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Wisdom), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Wisdom), GetStatImage(currentCharStoryStage, CharBackstoryStat.Wisdom));
	CreateButton(charStoryBtn_4, GetActiveSkillStory(CharBackstoryStat.Persona, true), GetActiveSkillStory(CharBackstoryStat.Persona, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Persona), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Persona), GetStatImage(currentCharStoryStage, CharBackstoryStat.Persona));
	}

	public void GeneratePassiveButtons()
	{
	CreateButton(charStoryBtn_1, GetPassiveSkillStory(CharBackstoryStat.Might, true), GetPassiveSkillStory(CharBackstoryStat.Might, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Might), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Might), GetStatImage(currentCharStoryStage, CharBackstoryStat.Might));
	CreateButton(charStoryBtn_2, GetPassiveSkillStory(CharBackstoryStat.Guile, true), GetPassiveSkillStory(CharBackstoryStat.Guile, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Guile), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Guile), GetStatImage(currentCharStoryStage, CharBackstoryStat.Guile));
	CreateButton(charStoryBtn_3, GetPassiveSkillStory(CharBackstoryStat.Wisdom, true), GetPassiveSkillStory(CharBackstoryStat.Wisdom, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Wisdom), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Wisdom), GetStatImage(currentCharStoryStage, CharBackstoryStat.Wisdom));
	CreateButton(charStoryBtn_4, GetPassiveSkillStory(CharBackstoryStat.Persona, true), GetPassiveSkillStory(CharBackstoryStat.Persona, false), GetStatTitle(currentCharStoryStage, CharBackstoryStat.Persona), GetStatDescription(currentCharStoryStage, CharBackstoryStat.Persona), GetStatImage(currentCharStoryStage, CharBackstoryStat.Persona));
	}

	public string GetStatImage(CharStoryStage storyStage, CharBackstoryStat statType)
	{
	string[] arr = new string[3] { "", "", "" };
	switch (statType)
	{
		case CharBackstoryStat.Might:
			arr[0] = "IconMight";
			arr[1] = "IconDamage";
			arr[2] = "IconArmour";
			break;
		case CharBackstoryStat.Guile:
			arr[0] = "IconGuile";
			arr[1] = "IconLockpicks";
			arr[2] = "IconAgility";
			break;
		case CharBackstoryStat.Wisdom:
			arr[0] = "IconMind";
			arr[1] = "IconLore";
			arr[2] = "IconCasting";
			break;
		case CharBackstoryStat.Persona:
			arr[0] = "IconPersona";
			arr[1] = "IconCharm";
			arr[2] = "IconBuy";
			break;
		default:
			break;
	}
	switch (storyStage)
	{
		case CharStoryStage.Youth: return arr[0];
		case CharStoryStage.Career: return arr[1];
		case CharStoryStage.Downfall: return arr[2];
		default: return "";
	}
	}

	public string GetStatTitle(CharStoryStage storyStage, CharBackstoryStat statType)
	{
	string[] arr = new string[3] { "", "", "" };
	switch (statType)
	{
		case CharBackstoryStat.Might:
			arr[0] = "MIGHT";
			arr[1] = "ATTACK";
			arr[2] = "DEFENCE";
			break;
		case CharBackstoryStat.Guile:
			arr[0] = "GUILE";
			arr[1] = "LOCKPICK";
			arr[2] = "AGILITY";
			break;
		case CharBackstoryStat.Wisdom:
			arr[0] = "WISDOM";
			arr[1] = "LORE";
			arr[2] = "SPELLCAST";
			break;
		case CharBackstoryStat.Persona:
			arr[0] = "PERSONA";
			arr[1] = "CHARM";
			arr[2] = "BARTER";
			break;
		default:
			break;
	}
	switch (storyStage)
	{
		case CharStoryStage.Youth: return statMod + DelusionTextFiles.Instance.GetText(arr[0]);
		case CharStoryStage.Career: return skillMod + DelusionTextFiles.Instance.GetText(arr[1]);
		case CharStoryStage.Downfall: return skillMod + DelusionTextFiles.Instance.GetText(arr[2]);
		default: return "";
	}
	}

	public string GetStatDescription(CharStoryStage storyStage, CharBackstoryStat statType)
	{
	string[] arr = new string[3] { "", "", "" };
	switch (statType)
	{
		case CharBackstoryStat.Might:
			arr[0] = "STAT_MIGHT";
			arr[1] = "SKILL_ATTACK";
			arr[2] = "SKILL_DEFENCE";
			break;
		case CharBackstoryStat.Guile:
			arr[0] = "STAT_GUILE";
			arr[1] = "SKILL_LOCKPICK";
			arr[2] = "SKILL_AGILITY";
			break;
		case CharBackstoryStat.Wisdom:
			arr[0] = "STAT_WISDOM";
			arr[1] = "SKILL_LORE";
			arr[2] = "SKILL_SPELLCAST";
			break;
		case CharBackstoryStat.Persona:
			arr[0] = "STAT_PERSONA";
			arr[1] = "SKILL_CHARM";
			arr[2] = "SKILL_BARTER";
			break;
		default:
			arr[0] = "CHAR_YOUTH_NULL";
			arr[1] = "CHAR_CAREER_NULL";
			arr[2] = "CHAR_DOWNFALL_NULL";
			break;
	}
	switch (storyStage)
	{
		case CharStoryStage.Youth: return arr[0];
		case CharStoryStage.Career: return arr[1];
		case CharStoryStage.Downfall: return arr[2];
		default: return "";
	}
	}

	public string GetCoreStatStory(CharBackstoryStat typeToReturn, bool isTitle)
	{
		return isTitle ? GetStatTitle(currentCharStoryStage, typeToReturn) : GetStatDescription(currentCharStoryStage, typeToReturn);
	}

	public string GetActiveSkillStory(CharBackstoryStat typeToReturn, bool isTitle)
	{
	string[] arr = new string[4];
	switch (DelusionStats.Instance.characterStats.charStoryYouth)
	{
		case CharBackstoryStat.Might:
			arr[0] = "CHAR_Might_DAM";
			arr[1] = "CHAR_Might_PICK";
			arr[2] = "CHAR_Might_LORE";
			arr[3] = "CHAR_Might_CHARM";
			break;
		case CharBackstoryStat.Guile:
			arr[0] = "CHAR_Guile_DAM";
			arr[1] = "CHAR_Guile_PICK";
			arr[2] = "CHAR_Guile_LORE";
			arr[3] = "CHAR_Guile_CHARM";
			break;
		case CharBackstoryStat.Wisdom:
			arr[0] = "CHAR_Wisdom_DAM";
			arr[1] = "CHAR_Wisdom_PICK";
			arr[2] = "CHAR_Wisdom_LORE";
			arr[3] = "CHAR_Wisdom_CHARM";
			break;
		case CharBackstoryStat.Persona:
			arr[0] = "CHAR_Persona_DAM";
			arr[1] = "CHAR_Persona_PICK";
			arr[2] = "CHAR_Persona_LORE";
			arr[3] = "CHAR_Persona_CHARM";
			break;
		default:
			arr[0] = "CHAR_YOUTH_NULL";
			break;
	}
	if (isTitle)
	{
		for (int i = 0; i < arr.Length; i++) arr[i] += "_T";
	}
	switch (typeToReturn)
	{
		case CharBackstoryStat.Guile: return arr[1];
		case CharBackstoryStat.Wisdom: return arr[2];
		case CharBackstoryStat.Persona: return arr[3];
		default: return arr[0];
	}
	}

	public string GetPassiveSkillStory(CharBackstoryStat typeToReturn, bool isTitle)
	{
	string[] arr = new string[4];
	switch (DelusionStats.Instance.characterStats.charStoryYouth)
	{
		case CharBackstoryStat.Might:
			arr[0] = "CHAR_Might_DEF";
			arr[1] = "CHAR_Might_AGI";
			arr[2] = "CHAR_Might_CAST";
			arr[3] = "CHAR_Might_BARTER";
			break;
		case CharBackstoryStat.Guile:
			arr[0] = "CHAR_Guile_DEF";
			arr[1] = "CHAR_Guile_AGI";
			arr[2] = "CHAR_Guile_CAST";
			arr[3] = "CHAR_Guile_BARTER";
			break;
		case CharBackstoryStat.Wisdom:
			arr[0] = "CHAR_Wisdom_DEF";
			arr[1] = "CHAR_Wisdom_AGI";
			arr[2] = "CHAR_Wisdom_CAST";
			arr[3] = "CHAR_Wisdom_BARTER";
			break;
		case CharBackstoryStat.Persona:
			arr[0] = "CHAR_Persona_DEF";
			arr[1] = "CHAR_Persona_AGI";
			arr[2] = "CHAR_Persona_CAST";
			arr[3] = "CHAR_Persona_BARTER";
			break;
		default:
			arr[0] = "CHAR_YOUTH_NULL";
			arr[1] = "CHAR_YOUTH_NULL";
			arr[2] = "CHAR_YOUTH_NULL";
			arr[3] = "CHAR_YOUTH_NULL";
			break;
	}
	if (isTitle)
	{
		for (int i = 0; i < arr.Length; i++) arr[i] += "_T";
	}
	switch (typeToReturn)
	{
		case CharBackstoryStat.Guile: return arr[1];
		case CharBackstoryStat.Wisdom: return arr[2];
		case CharBackstoryStat.Persona: return arr[3];
		default: return arr[0];
	}
	}

	private void CreateButton(ButtonCharCreation button, string storyTitle, string storyText, string statTitle, string statText, string spriteRef)
	{
	var titleText = DelusionTextFiles.Instance.GetText(storyTitle);
	var storyTextLocalized = DelusionTextFiles.Instance.GetText(storyText);
	var statTitleText = DelusionTextFiles.Instance.GetText(statTitle);
	var sprite = DelusionItemDatabase.Instance.ReturnSprite(spriteRef);
	button.UpdateImage(sprite);
	button.UpdateText(titleText, storyTextLocalized, statTitleText, statText);
	}

	// ISIL: Career -> юность, Downfall -> карьера, на остальных стадиях ничего.
	public void CharStoryBackBtn()
	{
		switch (currentCharStoryStage)
		{
			case CharStoryStage.Career:
				CharacterCreateYouth();
				break;
			case CharStoryStage.Downfall:
				CharacterCreateCareer();
				break;
		}
	}

	public void CharCreateBtn_One()
	{
		ProgressCharacterStoryLogic(CharBackstoryStat.Might);
	}

	public void CharCreateBtn_Two()
	{
		ProgressCharacterStoryLogic(CharBackstoryStat.Guile);
	}

	public void CharCreateBtn_Three()
	{
		ProgressCharacterStoryLogic(CharBackstoryStat.Wisdom);
	}

	public void CharCreateBtn_Four()
	{
		ProgressCharacterStoryLogic(CharBackstoryStat.Persona);
	}

	private void ProgressCharacterStoryLogic(CharBackstoryStat statToChoose)
	{
	DelusionAudio.Instance.pageTurn.Play(DelusionAudio.Instance.GetFirstAvailableAudioSource());
	switch (currentCharStoryStage)
	{
		case CharStoryStage.Youth:
			DelusionStats.Instance.characterStats.charStoryYouth = statToChoose;
			CharacterCreateCareer();
			break;
		case CharStoryStage.Career:
			DelusionStats.Instance.characterStats.charStoryCareer = statToChoose;
			headerText.text = DelusionTextFiles.Instance.GetText("CHAR_DOWNFALL");
			currentCharStoryStage = CharStoryStage.Downfall;
			GeneratePassiveButtons();
			charCreateBackBtn.SetActive(true);
			DelusionAudio.Instance.voiceOverAudio.Stop();
			DelusionAudio.Instance.vo_Downfall.Play(DelusionAudio.Instance.voiceOverAudio);
			break;
		case CharStoryStage.Downfall:
			DelusionStats.Instance.characterStats.charStoryDownfall = statToChoose;
			DelusionStats.Instance.ApplyCharCreationDelusions();
			DelusionStats.Instance.RefreshStoryModifiers();
			currentCharStoryStage = CharStoryStage.Inactive;
			DelusionGUI.Instance.DeactivateGUI();
			SetCharacterFacts();
			break;
	}
	}
}
