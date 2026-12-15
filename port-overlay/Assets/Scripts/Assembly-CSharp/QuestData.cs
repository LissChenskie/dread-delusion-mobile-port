using System;
using System.Collections.Generic;

[Serializable]
public class QuestData : QuestBaseData
{
	public string Title;

	public string SpriteRefStr;

	public List<QuestTrigger> QuestTriggers;

	public QuestScenarioData MainScenario;

	public List<QuestScenarioData> BranchingScenarios;

	public QuestData()
	{
		
	}

	public QuestData(QuestData copyFrom)
	{
		if (copyFrom != null)
				{
					ID = copyFrom.ID;
					Description = copyFrom.Description;
					ObjectsChangedOnCompleted = copyFrom.ObjectsChangedOnCompleted != null ? new List<QuestObjectState>(copyFrom.ObjectsChangedOnCompleted) : null;
					Title = copyFrom.Title;
					SpriteRefStr = copyFrom.SpriteRefStr;
					QuestTriggers = copyFrom.QuestTriggers != null ? new List<QuestTrigger>(copyFrom.QuestTriggers) : null;
					MainScenario = copyFrom.MainScenario;
					BranchingScenarios = copyFrom.BranchingScenarios != null ? new List<QuestScenarioData>(copyFrom.BranchingScenarios) : null;
				}
	}
}
