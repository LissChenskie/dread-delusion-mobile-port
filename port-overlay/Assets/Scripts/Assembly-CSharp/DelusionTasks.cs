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
		if (UnityEngine.PlayerPrefs.HasKey("PortSaveTasks"))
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
		MirrorTaskFact(task);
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
		if (string.IsNullOrEmpty(newTaskID))
		{
			return false;
		}
		var task = GetPlayerTask(newTaskID);
		bool triggered;
		if (task == null)
		{
			var table = GetTableTask(newTaskID);
			if (table == null)
			{
				UnityEngine.Debug.LogWarning($"[DelusionTasks] TaskStageTrigger: Could not find task in root task data: {newTaskID}");
				return false;
			}
			triggered = StartTask(table, newStageID);
			task = GetPlayerTask(newTaskID);
		}
		else
		{
			triggered = UpdateTask(task, newStageID);
		}
		// Batch74: квест-попап через очередь уведомлений.
		if (triggered && hasPopup && task != null && task.activeStage != null)
		{
			var note = DelusionNote.Instance;
			if (note != null)
			{
				string title = !string.IsNullOrEmpty(task.taskTitle) ? task.taskTitle : task.taskID;
				note.StartNewNote(null, title + ": " + (task.activeStage.stageDescription ?? ""), false);
			}
		}
		return triggered;
	}

	private bool StartTask(Task rootTask, int newStageID)
	{
		if (rootTask == null)
		{
			return false;
		}
		var clone = rootTask.CloneTask();
		var stage = GetStage(clone, newStageID);
		if (stage == null)
		{
			UnityEngine.Debug.LogWarning($"[DelusionTasks] StartTask: stage {newStageID} not found in task '{rootTask.taskID}'");
			return false;
		}
		clone.activeStage = stage;
		m_runtimeTasks.Add(clone);
		UnityEngine.Debug.Log($"[DelusionTasks] task started '{clone.taskID}' stage {newStageID}");
		TaskUpdated(clone, stage);
		return true;
	}

	private bool UpdateTask(Task playerTask, int newStageID)
	{
		if (playerTask == null)
		{
			return false;
		}
		var stage = GetStage(playerTask, newStageID);
		if (stage == null)
		{
			UnityEngine.Debug.LogWarning($"[DelusionTasks] UpdateTask: stage {newStageID} not found in task '{playerTask.taskID}'");
			return false;
		}
		// Иерархия стадий: предупреждаем, но применяем (диалог уже поставил факт; блокировка ломала бы сюжет при рассинхроне).
		if (playerTask.activeStage != null && !stage.ignoresStageHeirarchy && !stage.canStartTask
			&& stage.requiresActiveStage != null && stage.requiresActiveStage.Count > 0
			&& !stage.requiresActiveStage.Contains(playerTask.activeStage.stageID))
		{
			UnityEngine.Debug.LogWarning($"[DelusionTasks] task '{playerTask.taskID}' requires specific stage {string.Join(",", stage.requiresActiveStage)}, but activeStage is {playerTask.activeStage.stageID} (applying anyway)");
		}
		playerTask.activeStage = stage;
		playerTask.isComplete = false;
		TaskUpdated(playerTask, stage);
		return true;
	}

	private void CalculateItemsAndRewards(Task playerTask)
	{
		if (playerTask == null || playerTask.activeStage == null)
		{
			return;
		}
		var stage = playerTask.activeStage;
		var save = DelusionSave.Instance;
		if (save == null)
		{
			return;
		}
		if (stage.coinGiven != 0)
		{
			int coin;
			save.Facts.GetFact("coin", out coin);
			coin += stage.coinGiven;
			if (coin < 0)
			{
				coin = 0;
			}
			save.Facts.SetFact("coin", coin);
			UnityEngine.Debug.Log($"[DelusionTasks] '{playerTask.taskID}' stage {stage.stageID}: coin {stage.coinGiven:+#;-#;0} -> {coin}");
		}
		if (stage.glimmersGiven != 0)
		{
			int glimmers;
			save.Facts.GetFact("glimmers", out glimmers);
			glimmers += stage.glimmersGiven;
			save.Facts.SetFact("glimmers", glimmers);
			save.Facts.SetFact("totalGlimmersGained", glimmers);
			UnityEngine.Debug.Log($"[DelusionTasks] '{playerTask.taskID}' stage {stage.stageID}: glimmers +{stage.glimmersGiven} -> {glimmers}");
		}
	}

	private void CompleteTask(Task playerTask, int newStageID, bool discreetly = false)
	{
		if (playerTask == null)
		{
			return;
		}
		playerTask.isComplete = true;
		AddTaskCompleteFacts();
		CheckIfTaskIsAchievement(playerTask);
		UnityEngine.Debug.Log($"[DelusionTasks] task COMPLETE '{playerTask.taskID}' at stage {newStageID} discreetly={discreetly} (popup UI pending)");
	}

	public void AddTaskCompleteFacts()
	{
		var save = DelusionSave.Instance;
		if (save == null)
		{
			return;
		}
		foreach (var task in m_runtimeTasks)
		{
			if (task != null && task.isComplete)
			{
				int stageId = task.activeStage != null ? task.activeStage.stageID : 9999;
				save.Facts.SetFact(task.taskID, stageId);
			}
		}
	}

	private void TaskUpdated(Task playerTask, TaskStage stage)
	{
		if (playerTask == null || stage == null)
		{
			return;
		}
		SetTaskFacts(stage);
		CheckKeyItems(stage);
		CalculateItemsAndRewards(playerTask);
		if (stage.needsItem)
		{
			if (stage.itemsToRemove != null && stage.itemsToRemove.Count > 1)
			{
				RemoveMultipleItems(stage);
			}
			else
			{
				RemoveItem(stage);
			}
		}
		StoreItem(stage);
		ChangeFactions(stage);
		if (stage.completesQuest && !playerTask.isComplete)
		{
			CompleteTask(playerTask, stage.stageID, false);
		}
		MirrorTaskFact(playerTask);
		var save = DelusionSave.Instance;
		if (save != null)
		{
			save.TriggerFactEvent();
		}
		string desc = stage.stageDescription ?? "";
		if (desc.Length > 70)
		{
			desc = desc.Substring(0, 70) + "...";
		}
		UnityEngine.Debug.Log($"[DelusionTasks] task '{playerTask.taskID}' -> stage {stage.stageID} '{desc}' complete={playerTask.isComplete}");
		try
		{
			m_OnTaskUpdated?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionTasks] OnTaskUpdated failed: {ex.Message}");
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
					save.Facts.SetFact(fact.Trim(), true);
				}
			}
		}
		if (stage.factsToSetFalse != null)
		{
			foreach (string fact in stage.factsToSetFalse)
			{
				if (!string.IsNullOrEmpty(fact))
				{
					save.Facts.SetFact(fact.Trim(), false);
				}
			}
		}
	}

	private void CheckKeyItems(TaskStage stage)
	{
		if (stage == null || stage.keyItemsNeeded == null || stage.keyItemsNeeded.Count == 0)
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		foreach (string itemID in stage.keyItemsNeeded)
		{
			if (string.IsNullOrEmpty(itemID))
			{
				continue;
			}
			if (inv == null || !inv.CheckItemInInventory(itemID, ItemRarity.Poor, false))
			{
				UnityEngine.Debug.LogWarning($"[DelusionTasks] CheckKeyItems: missing key item '{itemID}' for stage {stage.stageID} (proceeding)");
			}
		}
	}

	private ItemInstance GetRequiredItem(TaskStage stage)
	{
		if (stage == null || stage.keyItemsNeeded == null || stage.keyItemsNeeded.Count == 0)
		{
			return null;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return null;
		}
		var owned = inv.GetItemFromInvAnyRarity(stage.keyItemsNeeded[0]);
		return owned != null ? owned : inv.CreateItem(stage.keyItemsNeeded[0], stage.itemRarity, 1);
	}

	private List<ItemInstance> GetMultipleReqdItems(TaskStage stage)
	{
		var result = new List<ItemInstance>();
		if (stage == null || stage.itemsToRemove == null)
		{
			return result;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return result;
		}
		foreach (string itemID in stage.itemsToRemove)
		{
			if (string.IsNullOrEmpty(itemID))
			{
				continue;
			}
			var inst = inv.GetItemFromInvAnyRarity(itemID);
			if (inst == null)
			{
				inst = inv.CreateItem(itemID, stage.removedRarity, 1);
			}
			if (inst != null)
			{
				result.Add(inst);
			}
		}
		return result;
	}

	private void RemoveItem(TaskStage stage)
	{
		if (stage == null || string.IsNullOrEmpty(stage.itemRemoved))
		{
			UnityEngine.Debug.LogWarning("[DelusionTasks] [QUEST] Error: Task system FAILED to remove item bc itemToRemove == null. Maybe the ItemID is mispelled in the task .csv? Or maybe DelusionTasks.GetRequiredItem failed bc of another error");
			return;
		}
		if (isRemoving)
		{
			UnityEngine.Debug.LogWarning("[DelusionTasks] [QUEST] Error: Task system's attempt to remove items FAILED: DelusionTasks.isRemoving is already true");
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		isRemoving = true;
		inv.RemoveItemByID(stage.itemRemoved, stage.removedRarity, stage.removeItemHasRarity, 1, false);
		isRemoving = false;
	}

	private void RemoveMultipleItems(TaskStage stage)
	{
		if (stage == null || stage.itemsToRemove == null || stage.itemsToRemove.Count == 0)
		{
			UnityEngine.Debug.LogWarning("[DelusionTasks] [QUEST] Error: Task system FAILED to remove item bc itemsToRemove = null. Maybe DelusionTasks.GetMultipleReqdItems failed bc of another error?");
			return;
		}
		if (isRemoving)
		{
			UnityEngine.Debug.LogWarning("[DelusionTasks] [QUEST] Error: DelusionTasks.isRemoving is already true");
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		isRemoving = true;
		foreach (string itemID in stage.itemsToRemove)
		{
			if (!string.IsNullOrEmpty(itemID))
			{
				inv.RemoveItemByID(itemID, stage.removedRarity, stage.removeItemHasRarity, 1, false);
			}
		}
		isRemoving = false;
	}

	private void StoreItem(TaskStage stage)
	{
		if (stage == null || stage.itemsGiven == null || stage.itemsGiven.Count == 0)
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		foreach (string itemID in stage.itemsGiven)
		{
			if (string.IsNullOrEmpty(itemID))
			{
				continue;
			}
			var inst = inv.CreateItem(itemID, stage.itemRarity, 1);
			if (inst == null)
			{
				UnityEngine.Debug.LogWarning($"[DelusionTasks] StoreItem: CreateItem failed for '{itemID}' stage {stage.stageID}");
				continue;
			}
			inv.StoreItem(inst, ItemPopupMode.PopupIfNew, 0, true);
		}
	}

	private void ChangeFactions(TaskStage stage)
	{
		if (stage == null || stage.factionsToChange == null || stage.factionsToChange.Count == 0)
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save == null)
		{
			return;
		}
		foreach (var kv in stage.factionsToChange)
		{
			string key = "faction_" + kv.Key;
			int current;
			save.Facts.GetFact(key, out current);
			save.Facts.SetFact(key, current + kv.Value);
			UnityEngine.Debug.Log($"[DelusionTasks] faction '{kv.Key}' {kv.Value:+#;-#;0} -> {current + kv.Value}");
		}
	}

	public bool CheckTask(TaskConditions taskCnd)
	{
		if (taskCnd == null || string.IsNullOrEmpty(taskCnd.taskToCheck))
		{
			return taskCnd != null && taskCnd.activeByDefault;
		}
		var task = GetPlayerTask(taskCnd.taskToCheck);
		if (task == null || task.activeStage == null)
		{
			return taskCnd.activeIfTaskNotStarted;
		}
		if (task.isComplete && taskCnd.alwaysOffIfCompleted)
		{
			return false;
		}
		if (taskCnd.alwaysOnIfActive && !task.isComplete)
		{
			return true;
		}
		int stageId = task.activeStage.stageID;
		if (taskCnd.stagesWhenActive != null && Array.IndexOf(taskCnd.stagesWhenActive, stageId) >= 0)
		{
			return true;
		}
		if (taskCnd.stagesWhenInactive != null && Array.IndexOf(taskCnd.stagesWhenInactive, stageId) >= 0)
		{
			return false;
		}
		if (taskCnd.activeBeforeStage > 0 && stageId < taskCnd.activeBeforeStage)
		{
			return true;
		}
		if (taskCnd.activeOnAndAfterStage > 0 && stageId >= taskCnd.activeOnAndAfterStage)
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
		UnityEngine.PlayerPrefs.SetString("PortSaveTasks", UnityEngine.JsonUtility.ToJson(data));
		UnityEngine.PlayerPrefs.Save();
	}

	public void LoadTasksFromPrefs()
	{
		string json = UnityEngine.PlayerPrefs.GetString("PortSaveTasks", null);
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
