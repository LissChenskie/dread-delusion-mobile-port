using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionTextFiles : MonoSingleton<DelusionTextFiles>
{
	[Header("General")]
	public TextAsset generalTextData_allLanguages;

	[Header("Dialogue")]
	public TextAsset testDialogue;

	[Header("Books")]
	public TextAsset bookData_allLanguages;

	[Header("Tasks")]
	public TextAsset taskData_allLanguages;

	public string defaultTextToLoad;

	private Dictionary<string, string> menuTextData;

	private Dictionary<string, BookTextData> bookTextData;

	private Dictionary<string, Task> taskTextData;

	private bool isReady;

	private static string charmString;

	private static string successString;

	private static string failString;

	[Header("Text Data", order = 0)]
	public TextDatabase TextDB;

	public static Dictionary<string, string> ParsedTagToText;

	public static Dictionary<string, Dictionary<string, string>> parsedTags;

	[CompilerGenerated]
	private Action m_RefreshMenuText;

	public event Action RefreshMenuText
	{
		[CompilerGenerated]
		add
		{
			m_RefreshMenuText = (Action)System.Delegate.Combine(m_RefreshMenuText, value);
		}
		[CompilerGenerated]
		remove
		{
			m_RefreshMenuText = (Action)System.Delegate.Remove(m_RefreshMenuText, value);
		}
	}

	// Порт (batch280): оригинал в TitleScreenScene.DelayedRefresh напрямую инвоцирует backing-field события RefreshMenuText; здесь — публичный путь к тому же инвоуку.
	public void InvokeRefreshMenuText()
	{
		m_RefreshMenuText?.Invoke();
	}

	// Порт (batch45): парсинг текстовых таблиц. Задачи (delusionTasks_allLanguages.txt, 25 колонок):
	// parent==ID — корневая задача (40 шт.), иначе стадия (350 шт.). General/Book — позже, пока лог.
	public override void Init()
	{
		ParseAllData();
	}

	public void ParseAllData()
	{
		if (menuTextData == null)
		{
			menuTextData = new Dictionary<string, string>();
		}
		if (bookTextData == null)
		{
			bookTextData = new Dictionary<string, BookTextData>();
		}
		if (generalTextData_allLanguages != null)
		{
			StartParsingGeneral(generalTextData_allLanguages);
		}
		if (taskData_allLanguages != null)
		{
			StartParsingTasks(taskData_allLanguages);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[DelusionTextFiles] ParseAllData (port): taskData_allLanguages not assigned, tasks unavailable");
		}
		if (bookData_allLanguages != null)
		{
			StartParsingBook(bookData_allLanguages);
		}
		isReady = true;
		UnityEngine.Debug.Log($"[DelusionTextFiles] ParseAllData (port): tasks={(taskTextData != null ? taskTextData.Count : 0)} ready={isReady}");
	}

	private void LoadTextDBAsset(TagToTextSet txtAsset)
	{
	string[] lines = txtAsset.TxtAsset.text.Split('\n');
	if (lines.Length < 3)
	{
		UnityEngine.Debug.LogError("Improper text file structure in: " + txtAsset.TxtAsset.name);
		return;
	}
	for (int i = 2; i < lines.Length; i++)
	{
		string[] cells = lines[i].Split('|');
		string prefix = string.Concat("<", txtAsset.Tag, ">") + string.Concat("<", cells[0], ">");
		for (int j = 1; j < cells.Length; j++)
		{
			string key = prefix + "<" + ((DelusionLanguage)(j - 1)).ToString() + ">";
			string value = GenerateTMPTags(cells[j]);
			ParsedTagToText.Add(key, value);
		}
	}
	}

	public string GenerateTMPTags(string textString)
	{
		return textString ?? "";
	}

	// Порт: ключи диалогов вида "<тег><id>" (например "<cwk><Reza20>") резолвятся через TextDB.TaggedAssets
	// (тег -> TextAsset с таблицей "ID|English|..."). Раньше метод возвращал сырой ключ, и весь диалоговый
	// текст игры (~10 800 реплик) показывался как "<cwk><...>". Чистая логика разбора — PortStoryCore.
	public string GetTextByTags(string tags)
	{
		string tag;
		string id;
		if (!PortStoryCore.TryParseKey(tags, out tag, out id))
		{
			return PortStoryCore.FormatText(tags);
		}
		string text;
		if (TryGetTagged(tag, id, out text))
		{
			return PortStoryCore.FormatText(text);
		}
		return tags;
	}

	private Dictionary<string, Dictionary<string, string>> taggedTables;

	private HashSet<string> warnedTaggedKeys;

	private bool TryGetTagged(string tag, string id, out string text)
	{
		text = null;
		if (taggedTables == null)
		{
			taggedTables = new Dictionary<string, Dictionary<string, string>>(StringComparer.Ordinal);
		}
		Dictionary<string, string> table;
		if (!taggedTables.TryGetValue(tag, out table))
		{
			TextAsset asset = FindTaggedAsset(tag);
			table = asset != null ? PortStoryCore.ParseTable(asset.text) : null;
			taggedTables[tag] = table;
			UnityEngine.Debug.Log($"[DelusionTextFiles] dialogue table '{tag}': {(table != null ? table.Count + " rows" : "NOT FOUND")}");
		}
		if (table != null && table.TryGetValue(id, out text) && text != null)
		{
			return true;
		}
		if (warnedTaggedKeys == null)
		{
			warnedTaggedKeys = new HashSet<string>(StringComparer.Ordinal);
		}
		if (warnedTaggedKeys.Add(tag + "/" + id))
		{
			UnityEngine.Debug.LogWarning($"[DelusionTextFiles] text key <{tag}><{id}> not found");
		}
		return false;
	}

	private TextAsset FindTaggedAsset(string tag)
	{
		if (TextDB != null && TextDB.TaggedAssets != null)
		{
			foreach (TagToTextSet set in TextDB.TaggedAssets)
			{
				if (set != null && set.Tag == tag && set.TxtAsset != null)
				{
					return set.TxtAsset;
				}
			}
		}
		// Запасной путь, если TextDB не назначен: те же таблицы лежат в Resources.
		string path;
		if (PortStoryCore.TablePaths.TryGetValue(tag, out path))
		{
			return Resources.Load<TextAsset>(path);
		}
		return null;
	}

	public static string GetTextByTagsStatic(string tags, Dictionary<string, Dictionary<string, string>> dict)
	{
		Dictionary<string, string> inner;
		string text;
		if (dict != null && tags != null && dict.TryGetValue(tags, out inner) && inner != null && inner.TryGetValue("text", out text))
		{
			return text;
		}
		return tags ?? "";
	}

	public string GetTextByTags(string npcTag, string textTag, string languageTag = null, string styleTag = null)
	{
		string text;
		if (!string.IsNullOrEmpty(npcTag) && !string.IsNullOrEmpty(textTag) && TryGetTagged(npcTag, textTag, out text))
		{
			return PortStoryCore.FormatText(text);
		}
		return !string.IsNullOrEmpty(textTag) ? textTag : (npcTag ?? "");
	}

	public string GetText(string key)
	{
		// Подписи меню могут спросить текст раньше Init: без этого на кнопках остаются ключи вида START_GAME.
		if (!isReady) ParseAllData();
		string text;
		if (menuTextData != null && key != null && menuTextData.TryGetValue(key, out text))
		{
			return text;
		}
		return key ?? "";
	}

	public string GenerateStringForStackables(string startStringKey, int value, string singleKey, string pluralKey)
	{
		string key = value == 1 ? singleKey : pluralKey;
		return GetText(key).Replace("{0}", value.ToString());
	}

	public string GenerateStringForStackablesFormat(int value, string singleKey, string pluralKey)
	{
		string key = value == 1 ? singleKey : pluralKey;
		return GetText(key).Replace("{0}", value.ToString());
	}

	private void PullDataFromLanguageRow(string[] data, int rowNumber)
	{
	for (int i = 1; i < data.Length - 1; i++)
	{
		string[] cells = data[i].Split('|');
		string id = cells[0];
		string value = cells[rowNumber].Trim();
		menuTextData.Add(id, value);
	}
	}

	public void RefreshText()
	{
		ParseAllData();
		try
		{
			m_RefreshMenuText?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionTextFiles] RefreshText event failed: {ex.Message}");
		}
	}

	public void StartParsingGeneral(TextAsset textAsset)
	{
		// Общие тексты (generalData_AllLanguages): строки "KEY|English|French|...". Берём английскую колонку.
		if (textAsset == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionTextFiles] StartParsingGeneral (port): null TextAsset");
			return;
		}
		if (menuTextData == null)
		{
			menuTextData = new Dictionary<string, string>();
		}
		Dictionary<string, string> rows = PortStoryCore.ParseTable(textAsset.text);
		foreach (KeyValuePair<string, string> row in rows)
		{
			menuTextData[row.Key] = row.Value;
		}
		UnityEngine.Debug.Log($"[DelusionTextFiles] StartParsingGeneral (port): {rows.Count} general texts");
	}

	private static string Col(string[] row, int i)
	{
		return row != null && i >= 0 && i < row.Length ? row[i] : "";
	}

	private static List<string> SplitCsv(string csv)
	{
		var result = new List<string>();
		if (string.IsNullOrWhiteSpace(csv))
		{
			return result;
		}
		foreach (var part in csv.Split(','))
		{
			string t = part.Trim();
			if (t.Length > 0)
			{
				result.Add(t);
			}
		}
		return result;
	}

	private static int ParseIntOr(string text, int fallback)
	{
		int v;
		return int.TryParse(text != null ? text.Trim() : "", out v) ? v : fallback;
	}

	private static bool IsYes(string text)
	{
		return string.Equals(text != null ? text.Trim() : "", "Yes", StringComparison.OrdinalIgnoreCase);
	}

	private static ItemRarity ParseRarityOr(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return ItemRarity.Poor;
		}
		int n;
		if (int.TryParse(text.Trim(), out n))
		{
			if (n < 0)
			{
				return ItemRarity.Poor;
			}
			if (n > (int)ItemRarity.Emberian)
			{
				return ItemRarity.Emberian;
			}
			return (ItemRarity)n;
		}
		ItemRarity parsed;
		return Enum.TryParse<ItemRarity>(text.Trim(), true, out parsed) ? parsed : ItemRarity.Poor;
	}

	public void StartParsingTasks(TextAsset textAsset)
	{
		if (textAsset == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionTextFiles] StartParsingTasks (port): null TextAsset");
			return;
		}
		// Колонка описаний EN = 20 (20 English..24 Italian); другие языки — тем же индексом при смене локали.
		PullDataFromTasks(textAsset.text.Split('\n'), 20);
		isReady = true;
	}

	private void PullDataFromTasks(string[] taskData, int descriptionLanguage)
	{
		if (taskData == null)
		{
			return;
		}
		if (taskTextData == null)
		{
			taskTextData = new Dictionary<string, Task>();
		}
		foreach (string rawLine in taskData)
		{
			string line = rawLine.TrimEnd('\r');
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			string[] row = line.Split('|');
			if (row.Length < 21)
			{
				continue;
			}
			string id = Col(row, 0).Trim();
			string parent = Col(row, 1).Trim();
			if (string.IsNullOrEmpty(id) || id == "0: ID" || string.IsNullOrEmpty(parent))
			{
				continue;
			}
			string description = Col(row, descriptionLanguage);
			if (string.IsNullOrEmpty(description) && descriptionLanguage != 20)
			{
				description = Col(row, 20);
			}
			if (parent == id)
			{
				var task = new Task();
				task.taskID = id;
				task.taskTitle = description;
				task.taskSpriteID = Col(row, 2).Trim();
				task.sortNum = ParseIntOr(Col(row, 19), 0);
				task.stages = new List<TaskStage>();
				task.isComplete = false;
				task.activeStage = null;
				taskTextData[id] = task;
				continue;
			}
			Task parentTask;
			if (!taskTextData.TryGetValue(parent, out parentTask) || parentTask == null)
			{
				UnityEngine.Debug.LogWarning($"[DelusionTextFiles] Could not find parent task for stage: {id} (parent '{parent}')");
				continue;
			}
			var stage = new TaskStage();
			stage.stageID = ParseIntOr(id, 0);
			stage.stageDescription = description;
			stage.canStartTask = IsYes(Col(row, 3));
			stage.completesQuest = IsYes(Col(row, 4));
			stage.ignoresStageHeirarchy = IsYes(Col(row, 5));
			stage.requiresActiveStage = new List<int>();
			foreach (string req in SplitCsv(Col(row, 6)))
			{
				int reqId;
				if (int.TryParse(req, out reqId))
				{
					stage.requiresActiveStage.Add(reqId);
				}
			}
			stage.factsToSetTrue = SplitCsv(Col(row, 7));
			stage.factsToSetFalse = SplitCsv(Col(row, 8));
			stage.keyItemsNeeded = SplitCsv(Col(row, 9));
			stage.itemsGiven = SplitCsv(Col(row, 10));
			stage.itemRarity = ParseRarityOr(Col(row, 11));
			stage.coinGiven = ParseIntOr(Col(row, 12), 0);
			stage.glimmersGiven = ParseIntOr(Col(row, 13), 0);
			stage.needsItem = IsYes(Col(row, 14));
			stage.itemsToRemove = SplitCsv(Col(row, 15));
			stage.itemRemoved = stage.itemsToRemove.Count > 0 ? stage.itemsToRemove[0] : "";
			stage.removeItemHasRarity = false;
			stage.removedRarity = ParseRarityOr(Col(row, 16));
			stage.factionsToChange = new Dictionary<string, int>();
			var factionNames = SplitCsv(Col(row, 17));
			var factionInts = SplitCsv(Col(row, 18));
			if (factionNames.Count != factionInts.Count && (factionNames.Count > 0 || factionInts.Count > 0))
			{
				UnityEngine.Debug.LogWarning($"[DelusionTextFiles] Trying to parse Task Factions for {id}: names={factionNames.Count} ints={factionInts.Count}");
			}
			for (int i = 0; i < factionNames.Count && i < factionInts.Count; i++)
			{
				stage.factionsToChange[factionNames[i]] = ParseIntOr(factionInts[i], 0);
			}
			parentTask.stages.Add(stage);
		}
	}

	public void StartParsingBook(TextAsset textAsset)
	{
		// Порт (batch58): bookData_AllLanguages.txt — 0:id 1:imageID 2:EN-заголовок 3:EN-текст, далее FR/DE/ES/IT.
		if (textAsset == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionTextFiles] StartParsingBook (port): null TextAsset");
			return;
		}
		PullDataFromBook(textAsset.text.Split('\n'), 2, 3);
		UnityEngine.Debug.Log($"[DelusionTextFiles] books parsed: {(bookTextData != null ? bookTextData.Count : 0)}");
	}

	private void PullDataFromBook(string[] bookData, int titleColumn, int textColumn)
	{
		if (bookData == null)
		{
			return;
		}
		if (bookTextData == null)
		{
			bookTextData = new Dictionary<string, BookTextData>();
		}
		foreach (string rawLine in bookData)
		{
			string line = rawLine.TrimEnd('\r');
			if (string.IsNullOrWhiteSpace(line))
			{
				continue;
			}
			string[] row = line.Split('|');
			if (row.Length < 4)
			{
				continue;
			}
			string id = Col(row, 0).Trim();
			if (string.IsNullOrEmpty(id) || id == "0: stringID")
			{
				continue;
			}
			var book = new BookTextData();
			book.bookID = id;
			book.bookSpriteID = Col(row, 1).Trim();
			book.hasSprite = !string.IsNullOrEmpty(book.bookSpriteID);
			book.bookTitle = Col(row, titleColumn);
			// '#' в текстах книг = перенос строки (как в описаниях предметов).
			book.bookText = Col(row, textColumn).Replace("#", "\n");
			bookTextData[id] = book;
		}
	}

	public BookTextData ReturnBook(string bookID)
	{
		BookTextData book;
		if (bookTextData != null && bookID != null && bookTextData.TryGetValue(bookID, out book))
		{
			return book;
		}
		return null;
	}

	public Task ReturnTask(string taskID)
	{
		Task task;
		if (taskTextData != null && taskID != null && taskTextData.TryGetValue(taskID, out task))
		{
			return task;
		}
		return null;
	}

	public List<string> ReturnAllTaskIDs()
	{
		if (taskTextData == null)
		{
			return new List<string>();
		}
		return new List<string>(taskTextData.Keys);
	}

	public bool GetIsReady()
	{
		return isReady;
	}
}
