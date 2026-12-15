using System;
using System.Collections.Generic;

[Serializable]
public class TaskStage
{
	public int stageID;

	public string stageDescription;

	public bool canStartTask;

	public bool ignoresStageHeirarchy;

	public List<int> requiresActiveStage;

	public bool completesQuest;

	public List<string> factsToSetTrue;

	public List<string> factsToSetFalse;

	public int glimmersGiven;

	public List<string> keyItemsNeeded;

	public List<string> itemsGiven;

	public ItemRarity itemRarity;

	public int coinGiven;

	public bool needsItem;

	public string itemRemoved;

	public List<string> itemsToRemove;

	public bool removeItemHasRarity;

	public ItemRarity removedRarity;

	public Dictionary<string, int> factionsToChange;

	// Порт (batch45): глубокая копия стадии задачи.
	public TaskStage CloneTaskStage()
	{
		var copy = new TaskStage();
		copy.stageID = stageID;
		copy.stageDescription = stageDescription;
		copy.canStartTask = canStartTask;
		copy.ignoresStageHeirarchy = ignoresStageHeirarchy;
		copy.requiresActiveStage = requiresActiveStage != null ? new List<int>(requiresActiveStage) : null;
		copy.completesQuest = completesQuest;
		copy.factsToSetTrue = factsToSetTrue != null ? new List<string>(factsToSetTrue) : null;
		copy.factsToSetFalse = factsToSetFalse != null ? new List<string>(factsToSetFalse) : null;
		copy.glimmersGiven = glimmersGiven;
		copy.keyItemsNeeded = keyItemsNeeded != null ? new List<string>(keyItemsNeeded) : null;
		copy.itemsGiven = itemsGiven != null ? new List<string>(itemsGiven) : null;
		copy.itemRarity = itemRarity;
		copy.coinGiven = coinGiven;
		copy.needsItem = needsItem;
		copy.itemRemoved = itemRemoved;
		copy.itemsToRemove = itemsToRemove != null ? new List<string>(itemsToRemove) : null;
		copy.removeItemHasRarity = removeItemHasRarity;
		copy.removedRarity = removedRarity;
		copy.factionsToChange = factionsToChange != null ? new Dictionary<string, int>(factionsToChange) : null;
		return copy;
	}
}
