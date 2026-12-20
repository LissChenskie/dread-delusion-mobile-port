using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DelusionTasks : MonoSingleton<DelusionTasks>
{
	[Serializable]
	public class PersistentTaskDataList
	{
		public List<PersistentTaskData> list;
	}

	[Serializable]
	public struct PersistentTaskData
	{
		public string id;

		public int stage;
	}

	public readonly TaskData playerTasks;

	[CompilerGenerated]
	private Action m_OnTaskUpdated;

	private bool isAdding;

	private bool isRemoving;

	private bool usesQuestNoteScreen;

	[HideInInspector]
	public string completeString;

	private PersistentTaskDataList mysteriousBugHack;

	// Порт (batch45): рантайм-клоны задач. Поле playerTasks (readonly TaskData) в оригинале
	// заполнялось таблицей; в порту живые задачи держим отдельным списком, GetPlayerTask — публичный API.
	private readonly System.Collections.Generic.List<Task> m_runtimeTasks = new System.Collections.Generic.List<Task>();

	// Порт (batch45): рабочее событие подписчиков обновлений задач (база имела пустые add/remove).
	public event Action OnTaskUpdated
	{
		[CompilerGenerated]
		add { m_OnTaskUpdated += value; }
		[CompilerGenerated]
		remove { m_OnTaskUpdated -= value; }
	}

	private Task GetTableTask(string taskID)
	{
		var tf = DelusionTextFiles.Instance;
		if (tf == null)
		{
			return null;
		}
		if (!tf.GetIsReady())
		{
			tf.ParseAllData();
		}
		return tf.ReturnTask(taskID);
	}

	private void MirrorTaskFact(Task task)
	{
		var save = DelusionSave.Instance;
		if (save == null || task == null)
		{
			return;
		}
		int stageId = task.activeStage != null ? task.activeStage.stageID : (task.isComplete ? 9999 : -1);
		save.Facts.SetFact(task.taskID, stageId);
	}

	public override void Init()
	{
		if (UnityEngine.PlayerPrefs.HasKey(PortSaveSlots.Key("PortSaveTasks")))
		{
			LoadTasksFromPrefs();
		}
		UnityEngine.Debug.Log($"[DelusionTasks] Init (port): {m_runtimeTasks.Count} runtime tasks");
	}

	public void Restart()
	{
		m_runtimeTasks.Clear();
		UnityEngine.Debug.Log("[DelusionTasks] Restart (port): runtime tasks cleared");
	}

	public void MysteriousBugBackupTaskData()
	{
		var data = GetPersistentTaskData();
		mysteriousBugHack = new PersistentTaskDataList();
		mysteriousBugHack.list = new List<PersistentTaskData>(data.list);
	}

	public void MysteriousBugRevertTaskDisappearance()
	{
		if (mysteriousBugHack != null)
		{
			RestoreFromPersistentTaskData(mysteriousBugHack);
		}
	}

	public PersistentTaskDataList GetPersistentTaskData()
	{
		var result = new PersistentTaskDataList();
		result.list = new List<PersistentTaskData>();
		foreach (var task in m_runtimeTasks)
		{
			if (task == null || string.IsNullOrEmpty(task.taskID))
			{
				continue;
			}
			if (!task.isComplete && task.activeStage == null)
			{
				continue;
			}
			var entry = new PersistentTaskData();
			entry.id = task.taskID;
			entry.stage = task.isComplete ? 9999 : task.activeStage.stageID;
			result.list.Add(entry);
		}
		return result;
	}

	public void RestoreFromPersistentTaskData(PersistentTaskDataList dataList)
	{
		if (dataList == null || dataList.list == null)
		{
			return;
		}
		foreach (var item in dataList.list)
		{
			RestoreTask(item);
		}
	}

	private void RestoreTask(PersistentTaskData item)
	{
		if (string.IsNullOrEmpty(item.id))
		{
			return;
		}
		var task = GetPlayerTask(item.id);
		if (task == null)
		{
			var table = GetTableTask(item.id);
			if (table == null)
			{
				UnityEngine.Debug.LogWarning($"[DelusionTasks] Could not find taskID: {item.id}");
				return;
			}
			task = table.CloneTask();
			m_runtimeTasks.Add(task);
		}
		if (item.stage == 9999)
		{
			task.isComplete = true;
			TaskStage completing = null;
			foreach (var st in task.stages)
			{
				if (st != null && st.completesQuest)
				{
					completing = st;
				}
			}
			task.activeStage = completing;
		}
		else if (item.stage >= 0)
		{
			task.activeStage = GetStage(task, item.stage);
			task.isComplete = false;
		}
		if (task.activeStage != null)
		{
			SetTaskFacts(task.activeStage);
			CheckKeyItems(task.activeStage);
		}
		CheckStageCompletesTaskBugfix(task);
	}

	public void RefreshTasksFromDataCore()
	{
		foreach (var task in m_runtimeTasks)
		{
			if (task == null)
			{
				continue;
			}
			var fresh = GetTableTask(task.taskID);
			if (fresh == null)
			{
				continue;
			}
			int activeId = task.activeStage != null ? task.activeStage.stageID : -1;
			task.taskTitle = fresh.taskTitle;
			task.taskSpriteID = fresh.taskSpriteID;
			task.sortNum = fresh.sortNum;
			task.stages = fresh.CloneTaskStages();
			task.activeStage = activeId >= 0 ? GetStage(task, activeId) : null;
			if (task.activeStage != null)
			{
				CheckKeyItems(task.activeStage);
			}
		}
	}

	private void CheckStageCompletesTaskBugfix(Task task)
	{
		if (task != null && task.activeStage != null && task.activeStage.completesQuest && !task.isComplete)
		{
			CompleteTask(task, task.activeStage.stageID, true);
		}
	}

	public Task GetPlayerTask(string newTaskID)
	{
		if (string.IsNullOrEmpty(newTaskID))
		{
			return null;
		}
		foreach (var task in m_runtimeTasks)
		{
			if (task != null && task.taskID == newTaskID)
			{
				return task;
			}
		}
		return null;
	}

	public TaskStage GetStage(Task taskToSearch, int newStageID)
	{
		if (taskToSearch == null || taskToSearch.stages == null)
		{
			return null;
		}
		foreach (var st in taskToSearch.stages)
		{
			if (st != null && st.stageID == newStageID)
			{
				return st;
			}
		}
		return null;
	}

	public bool TaskStageTrigger(string newTaskID, int newStageID, bool hasPopup)
	{
		// Оригинал (batch107, декомпиляция): гейты по порядку — canStartTask/isComplete/needsItem/ignoresStageHeirarchy/requiresActiveStage/hierarchy.
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.DebugAndConsole("[QUEST] Task Triggered. Attempting to set " + newTaskID + " to " + newStageID);
		}
		usesQuestNoteScreen = hasPopup;
		var textFiles = DelusionTextFiles.Instance;
		var taskData = textFiles != null ? textFiles.ReturnTask(newTaskID) : null;
		var stage = taskData != null ? GetStage(taskData, newStageID) : null;
		if (stage == null || taskData == null)
		{
			return false;
		}
		var playerTask = GetPlayerTask(newTaskID);
		if (playerTask == null)
		{
			if (!stage.canStartTask)
			{
				UnityEngine.Debug.LogWarning("TASK NOT TRIGGERED: " + newTaskID + " stage " + newStageID + " is not active & stage is not set to start Tasks.");
				return false;
			}
			return StartTask(taskData, newStageID);
		}
		if (playerTask.isComplete)
		{
			UnityEngine.Debug.LogWarning("TASK NOT TRIGGERED: " + newTaskID + " stage " + newStageID + " bc the task is already complete");
			return false;
		}
		if (stage.needsItem && GetRequiredItem(stage) == null)
		{
			UnityEngine.Debug.LogWarning("TASK NOT TRIGGERED: " + newTaskID + " stage " + newStageID + " couldn't progress bc Required Item not found!");
			return false;
		}
		if (!stage.ignoresStageHeirarchy)
		{
			if (stage.requiresActiveStage != null && stage.requiresActiveStage.Count > 0)
			{
				if (playerTask.activeStage == null)
				{
					UnityEngine.Debug.LogWarning("TASK NOT TRIGGERED: " + newTaskID + " stage " + newStageID + " task requires a specific stage, but activeStage is null.");
					return false;
				}
				if (!stage.requiresActiveStage.Contains(playerTask.activeStage.stageID))
				{
					UnityEngine.Debug.LogWarning("TASK NOT TRIGGERED: " + newTaskID + " stage " + newStageID + " task requires specific stage, but activeStage does not match (active stage ID# = " + playerTask.activeStage.stageID + ")");
					return false;
				}
			}
			else if (playerTask.activeStage != null && newStageID <= playerTask.activeStage.stageID)
			{
				UnityEngine.Debug.LogWarning("TASK NOT TRIGGERED: " + newTaskID + " stage " + newStageID + " new stage is LOWER than active stage in heirarchy. (active stage ID# = " + playerTask.activeStage.stageID + ")");
				return false;
			}
		}
		return UpdateTask(playerTask, newStageID);
	}

	private bool StartTask(Task rootTask, int newStageID)
	{
		// Оригинал (batch107): клон -> activeStage -> в список -> TaskUpdated -> SetFact(taskID,true) -> лог -> SetFact(taskID,stageID) -> попап QUEST_STARTED.
		if (rootTask == null)
		{
			return false;
		}
		var clone = rootTask.CloneTask();
		var stage = GetStage(clone, newStageID);
		if (clone == null || stage == null)
		{
			return false;
		}
		clone.activeStage = stage;
		m_runtimeTasks.Add(clone);
		TaskUpdated(clone, clone.activeStage);
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(rootTask.taskID, true);
		}
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.DebugAndConsole("[NEW QUEST START] taskTitle: " + rootTask.taskID + " newStageID: " + newStageID);
		}
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(rootTask.taskID, newStageID);
		}
		var textFiles = DelusionTextFiles.Instance;
		string text = (textFiles != null ? textFiles.GetText("QUEST_STARTED") : "QUEST_STARTED") + " " + rootTask.taskTitle;
		var itemDb = DelusionItemDatabase.Instance;
		var sprite = itemDb != null ? itemDb.ReturnSprite(rootTask.taskSpriteID) : null;
		if (note != null)
		{
			note.StartNewNote(sprite, text, true);
		}
		return true;
	}

	private bool UpdateTask(Task playerTask, int newStageID)
	{
		// Оригинал (batch107): лог -> activeStage=GetStage -> completesQuest?CompleteTask:попап QUEST_UPDATED -> TaskUpdated -> Save если не debugMode.
		if (playerTask == null)
		{
			return false;
		}
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.DebugAndConsole("[QUEST ADVANCED] - Updating Task: " + playerTask.taskID + " to stage " + newStageID);
		}
		playerTask.activeStage = GetStage(playerTask, newStageID);
		if (playerTask.activeStage == null)
		{
			return false;
		}
		if (playerTask.activeStage.completesQuest)
		{
			CompleteTask(playerTask, newStageID, false);
		}
		else
		{
			var textFiles = DelusionTextFiles.Instance;
			string text = (textFiles != null ? textFiles.GetText("QUEST_UPDATED") : "QUEST_UPDATED") + " " + playerTask.taskTitle;
			var itemDb = DelusionItemDatabase.Instance;
			var sprite = itemDb != null ? itemDb.ReturnSprite(playerTask.taskSpriteID) : null;
			if (note != null)
			{
				note.StartNewNote(sprite, text, true);
			}
		}
		TaskUpdated(playerTask, playerTask.activeStage);
		var dm = DelusionManager.Instance;
		if (dm != null && !dm.debugMode)
		{
			var save = DelusionSave.Instance;
			if (save != null)
			{
				save.Save();
			}
		}
		return true;
	}

	private void CalculateItemsAndRewards(Task playerTask)
	{
		// Оригинал (batch107): itemsGiven -> glimmers -> coin -> QUEST_NOTE экран -> удаление предметов -> фракции.
		if (playerTask == null || playerTask.activeStage == null)
		{
			return;
		}
		var stage = playerTask.activeStage;
		if (stage.itemsGiven != null && stage.itemsGiven.Count > 0)
		{
			StoreItem(stage);
		}
		var ds = DelusionStats.Instance;
		if (ds != null && stage.glimmersGiven > 0)
		{
			ds.IncreaseGlimmers(stage.glimmersGiven, true, true);
		}
		if (ds != null && stage.coinGiven > 0)
		{
			ds.ChangeCoin(stage.coinGiven, true, false);
		}
		if (usesQuestNoteScreen)
		{
			var books = DelusionBooks.Instance;
			if (books != null)
			{
				books.StartQuestNote(playerTask.taskTitle, stage.stageDescription, false, null);
			}
		}
		if (stage.itemsToRemove != null)
		{
			UnityEngine.Debug.Log("[QUEST] Task '" + playerTask.taskID + "' stage #" + stage.stageID + " is attempting to remove " + stage.itemsToRemove.Count + " item(s)...");
			if (stage.itemsToRemove.Count > 1)
			{
				RemoveMultipleItems(stage);
			}
			else if (!string.IsNullOrEmpty(stage.itemRemoved))
			{
				RemoveItem(stage);
			}
		}
		if (stage.factionsToChange != null)
		{
			ChangeFactions(stage);
		}
	}

	private void CompleteTask(Task playerTask, int newStageID, bool discreetly = false)
	{
		// Оригинал (batch107): попап QUEST_FINISHED (если не discreetly) -> isComplete=true -> SetFact(taskID,false) -> SetFact(completeString+taskID,true).
		if (playerTask == null)
		{
			return;
		}
		if (!discreetly)
		{
			var textFiles = DelusionTextFiles.Instance;
			string text = (textFiles != null ? textFiles.GetText("QUEST_FINISHED") : "QUEST_FINISHED") + " " + playerTask.taskTitle;
			var itemDb = DelusionItemDatabase.Instance;
			var sprite = itemDb != null ? itemDb.ReturnSprite(playerTask.taskSpriteID) : null;
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.StartNewNote(sprite, text, true);
			}
		}
		playerTask.isComplete = true;
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(playerTask.taskID, false);
			if (!string.IsNullOrEmpty(completeString))
			{
				save.Facts.SetFact(completeString + playerTask.taskID, true);
			}
		}
	}

	public void AddTaskCompleteFacts()
	{
		// Оригинал (batch107): для каждого taskID из текстовой базы — если факта completeString+taskID нет, поставить false.
		var textFiles = DelusionTextFiles.Instance;
		if (textFiles == null)
		{
			return;
		}
		var ids = textFiles.ReturnAllTaskIDs();
		if (ids == null)
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return;
		}
		foreach (string id in ids)
		{
			if (string.IsNullOrEmpty(id))
			{
				continue;
			}
			string key = id + completeString;
			bool exists;
			if (!save.Facts.GetFact(key, out exists))
			{
				save.Facts.SetFact(key, false);
			}
		}
	}

	private void TaskUpdated(Task playerTask, TaskStage stage)
	{
		// Оригинал (batch107): SetTaskFacts -> SetFact(taskID, activeStageID) -> CalculateItemsAndRewards -> CheckIfTaskIsAchievement -> OnTaskUpdated.
		SetTaskFacts(stage);
		var save = DelusionSave.Instance;
		if (save != null && playerTask != null && playerTask.activeStage != null && save.Facts != null)
		{
			save.Facts.SetFact(playerTask.taskID, playerTask.activeStage.stageID);
		}
		CalculateItemsAndRewards(playerTask);
		CheckIfTaskIsAchievement(playerTask);
		if (m_OnTaskUpdated != null)
		{
			m_OnTaskUpdated.Invoke();
		}
	}

	public void TriggerTaskUpdate_NoQuest()
	{
		try
		{
			m_OnTaskUpdated?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionTasks] TriggerTaskUpdate_NoQuest failed: {ex.Message}");
		}
	}

	private void SetTaskFacts(TaskStage stage)
	{
		var save = DelusionSave.Instance;
		if (save == null || stage == null)
		{
			return;
		}
		if (stage.factsToSetTrue != null)
		{
			foreach (string fact in stage.factsToSetTrue)
			{
				if (!string.IsNullOrEmpty(fact))
				{
					save.Facts.SetFact(fact, true);
				}
			}
		}
		if (stage.factsToSetFalse != null)
		{
			foreach (string fact in stage.factsToSetFalse)
			{
				if (!string.IsNullOrEmpty(fact))
				{
					save.Facts.SetFact(fact, false);
				}
			}
		}
	}

	private void CheckKeyItems(TaskStage stage)
	{
		// Оригинал (batch107): недостающие keyItemsNeeded ВЫДАЮТСЯ игроку (CreateItem+StoreItem), а не проверяются.
		if (stage == null || stage.keyItemsNeeded == null || stage.keyItemsNeeded.Count == 0)
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		foreach (string rawId in stage.keyItemsNeeded)
		{
			if (string.IsNullOrEmpty(rawId))
			{
				continue;
			}
			string id = rawId.Trim();
			if (!inv.CheckItemInInventory(id, ItemRarity.Poor, false))
			{
				var inst = inv.CreateItem(id, ItemRarity.Poor, 1);
				if (inst != null)
				{
					inv.StoreItem(inst, ItemPopupMode.ForceNote, 1, false);
				}
			}
		}
	}

	private ItemInstance GetRequiredItem(TaskStage stage)
	{
		// Оригинал (batch107): по itemRemoved (+removedRarity если removeItemHasRarity), без создания предметов.
		if (stage == null)
		{
			return null;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return null;
		}
		if (stage.removeItemHasRarity)
		{
			return inv.GetItemFromInventory(stage.itemRemoved, stage.removedRarity);
		}
		return inv.GetItemFromInvAnyRarity(stage.itemRemoved);
	}

	private List<ItemInstance> GetMultipleReqdItems(TaskStage stage)
	{
		// Оригинал (batch107): резолвит каждый itemsToRemove в инстанс (null допустим в списке); пустой список -> null.
		var result = new List<ItemInstance>();
		if (stage == null || stage.itemsToRemove == null)
		{
			return null;
		}
		if (stage.itemsToRemove.Count < 1)
		{
			return null;
		}
		var inv = DelusionInventory.Instance;
		foreach (string itemID in stage.itemsToRemove)
		{
			UnityEngine.Debug.Log("[TRY REMOVE ITEM] - " + itemID);
			ItemInstance inst = null;
			if (inv != null)
			{
				inst = stage.removeItemHasRarity
					? inv.GetItemFromInventory(itemID, stage.removedRarity)
					: inv.GetItemFromInvAnyRarity(itemID);
			}
			result.Add(inst);
		}
		return result;
	}

	private void RemoveItem(TaskStage stage)
	{
		// Оригинал (batch107): тихие гарды; amount = вся пачка для KEY+isStackable, иначе 1.
		if (isRemoving)
		{
			return;
		}
		if (stage == null || string.IsNullOrEmpty(stage.itemRemoved))
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		isRemoving = true;
		var inst = stage.removeItemHasRarity
			? inv.GetItemFromInventory(stage.itemRemoved, stage.removedRarity)
			: inv.GetItemFromInvAnyRarity(stage.itemRemoved);
		if (inst == null)
		{
			UnityEngine.Debug.LogWarning("[QUEST] Error: Task system FAILED to remove item bc itemToRemove == null. Maybe the ItemID is mispelled in the task .csv? Or maybe DelusionTasks.GetRequiredItem failed bc of another error");
		}
		else
		{
			int amount = 1;
			if (inst.item != null && inst.item.itemCategory == ItemCategory.KEY && inst.item.isStackable)
			{
				amount = inst.amount;
			}
			inv.RemoveItem(inst, amount, true);
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.DebugAndConsole("[QUEST] An item has been removed successfully:" + inst.ReturnItemName());
			}
		}
		isRemoving = false;
	}

	private void RemoveMultipleItems(TaskStage stage)
	{
		// Оригинал (batch107).
		if (isRemoving)
		{
			return;
		}
		if (stage == null)
		{
			return;
		}
		if (stage.itemsToRemove == null)
		{
			UnityEngine.Debug.LogError("[QUEST] Error: Task system's attempt to remove items FAILED bc itemsToRemove is null");
			return;
		}
		isRemoving = true;
		var items = GetMultipleReqdItems(stage);
		if (items == null)
		{
			UnityEngine.Debug.LogError("[QUEST] Error: Task system FAILED to remove item bc itemsToRemove = null. Maybe DelusionTasks.GetMultipleReqdItems failed bc of another error?");
			isRemoving = false;
			return;
		}
		if (items.Count <= 0)
		{
			UnityEngine.Debug.LogError("[QUEST] Error: Task system FAILED to remove item bc itemsToRemove.Count = 0. Maybe DelusionTasks.GetMultipleReqdItems failed bc of another error?");
			isRemoving = false;
			return;
		}
		var inv = DelusionInventory.Instance;
		foreach (var inst in items)
		{
			if (inst == null)
			{
				continue;
			}
			int amount = 1;
			if (inst.item != null && inst.item.itemCategory == ItemCategory.KEY && inst.item.isStackable)
			{
				amount = inst.amount;
			}
			if (inv != null)
			{
				inv.RemoveItem(inst, amount, true);
			}
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.DebugAndConsole("[QUEST] An item has been removed successfully:" + inst.ReturnItemName());
			}
		}
		isRemoving = false;
	}

	private void StoreItem(TaskStage stage)
	{
		// Оригинал (batch107): isAdding гард; CreateItem(id, itemRarity, 1); лог награды; StoreItem ForceNote; deedAirship -> needsToWarpAirship.
		if (isAdding)
		{
			return;
		}
		if (stage == null || stage.itemsGiven == null || stage.itemsGiven.Count <= 0)
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		isAdding = true;
		foreach (string itemID in stage.itemsGiven)
		{
			var inst = inv.CreateItem(itemID, stage.itemRarity, 1);
			var note = DelusionNote.Instance;
			if (inst != null)
			{
				if (note != null)
				{
					note.DebugAndConsole("[QUEST] Player has been given a reward: " + inst.ReturnItemName());
				}
				inv.StoreItem(inst, ItemPopupMode.ForceNote, 0, true);
			}
			if (itemID == "deedAirship")
			{
				UnityEngine.Debug.Log("airship detected");
				var aus = AirshipUpgradeSystem.Instance;
				if (aus != null)
				{
					aus.needsToWarpAirship = true;
				}
			}
		}
		isAdding = false;
	}

	private void ChangeFactions(TaskStage stage)
	{
		// Оригинал (batch107): перебор словаря, парсинг ключа в Factions, DelusionRegions.ChangeFactionAllegiance; при ошибке парсинга — LogError.
		if (stage == null || stage.factionsToChange == null || stage.factionsToChange.Count == 0)
		{
			return;
		}
		var regions = DelusionRegions.Instance;
		foreach (var kv in stage.factionsToChange)
		{
			Factions faction;
			if (System.Enum.TryParse(kv.Key, out faction))
			{
				if (regions != null)
				{
					regions.ChangeFactionAllegiance(faction, kv.Value);
				}
			}
			else
			{
				UnityEngine.Debug.LogError("[QUEST] Error: faction '" + kv.Key + "' could not be parsed");
			}
		}
	}

	public bool CheckTask(TaskConditions taskCnd)
	{
		// Оригинал (batch107, декомпиляция): порядок проверок — null-task лог, playerTask null -> activeIfTaskNotStarted,
		// alwaysOffIfCompleted+isComplete -> false, alwaysOnIfActive -> true, inactive-список -> false, active-список -> true,
		// activeBeforeStage/activeOnAndAfterStage -> true, финал -> activeByDefault.
		if (taskCnd == null || string.IsNullOrEmpty(taskCnd.taskToCheck))
		{
			UnityEngine.Debug.LogError(gameObject.name + " is checking a task, but has no task entered");
			if (taskCnd == null)
			{
				return false;
			}
		}
		var playerTask = GetPlayerTask(taskCnd.taskToCheck);
		if (playerTask == null)
		{
			return taskCnd.activeIfTaskNotStarted;
		}
		if (taskCnd.alwaysOffIfCompleted && playerTask.isComplete)
		{
			return false;
		}
		if (taskCnd.alwaysOnIfActive)
		{
			return true;
		}
		if (playerTask.activeStage != null)
		{
			int stageId = playerTask.activeStage.stageID;
			if (taskCnd.stagesWhenInactive != null && System.Array.IndexOf(taskCnd.stagesWhenInactive, stageId) >= 0)
			{
				return false;
			}
			if (taskCnd.stagesWhenActive != null && System.Array.IndexOf(taskCnd.stagesWhenActive, stageId) >= 0)
			{
				return true;
			}
		}
		if (playerTask.activeStage != null && taskCnd.activeBeforeStage > 0 && playerTask.activeStage.stageID < taskCnd.activeBeforeStage)
		{
			return true;
		}
		if (playerTask.activeStage != null && taskCnd.activeOnAndAfterStage > 0 && playerTask.activeStage.stageID >= taskCnd.activeOnAndAfterStage)
		{
			return true;
		}
		return taskCnd.activeByDefault;
	}

	public bool CheckActiveStage(int[] intArray, Task taskToCheck)
	{
		if (intArray == null || taskToCheck == null || taskToCheck.activeStage == null)
		{
			return false;
		}
		return Array.IndexOf(intArray, taskToCheck.activeStage.stageID) >= 0;
	}

	private void CheckIfTaskIsAchievement(Task playerTask)
	{
		if (playerTask != null && playerTask.isComplete)
		{
			UnityEngine.Debug.Log($"[DelusionTasks] achievement check '{playerTask.taskID}' (Steam no-op on Android)");
		}
	}

	// Порт (batch45): персистентность задач в PlayerPrefs ("PortSaveTasks"), хук в DelusionSave.
	public void SaveTasksToPrefs()
	{
		var data = GetPersistentTaskData();
		UnityEngine.PlayerPrefs.SetString(PortSaveSlots.Key("PortSaveTasks"), UnityEngine.JsonUtility.ToJson(data));
		UnityEngine.PlayerPrefs.Save();
	}

	public void LoadTasksFromPrefs()
	{
		string json = UnityEngine.PlayerPrefs.GetString(PortSaveSlots.Key("PortSaveTasks"), null);
		if (string.IsNullOrEmpty(json))
		{
			UnityEngine.Debug.Log("[DelusionTasks] LoadTasks (port): no saved tasks");
			return;
		}
		try
		{
			var data = UnityEngine.JsonUtility.FromJson<PersistentTaskDataList>(json);
			RestoreFromPersistentTaskData(data);
			UnityEngine.Debug.Log($"[DelusionTasks] LoadTasks (port): restored {(data != null && data.list != null ? data.list.Count : 0)} tasks");
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionTasks] LoadTasks (port) failed: {ex.Message}");
		}
	}
}
