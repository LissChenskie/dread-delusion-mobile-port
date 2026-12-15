using System;
using System.Collections.Generic;

[Serializable]
public class QuestScenarioData : QuestBaseData
{
	public List<SubQuestData> SubQuests;

	public QuestScenarioData()
	{
		
	}

	public QuestScenarioData(QuestScenarioData copyFrom)
	{
		if (copyFrom != null)
				{
					ID = copyFrom.ID;
					Description = copyFrom.Description;
					ObjectsChangedOnCompleted = copyFrom.ObjectsChangedOnCompleted != null ? new List<QuestObjectState>(copyFrom.ObjectsChangedOnCompleted) : null;
					SubQuests = copyFrom.SubQuests != null ? new List<SubQuestData>(copyFrom.SubQuests) : null;
				}
	}
}
