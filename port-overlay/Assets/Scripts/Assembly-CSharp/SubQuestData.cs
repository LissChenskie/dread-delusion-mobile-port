using System;

[Serializable]
public class SubQuestData : QuestBaseData
{
	public bool Mandatory;

	public EQuestType QuestType;

	public QuestObject QuestObjectiveByRef;

	public string QuestObjectiveByFact;

	public EQuestObjectiveCondition QuestCondition;

	public string QuestConditionValue;

	public SubQuestData()
	{
		
	}

	public SubQuestData(SubQuestData copyFrom)
	{
		if (copyFrom != null)
				{
					ID = copyFrom.ID;
					Description = copyFrom.Description;
					ObjectsChangedOnCompleted = copyFrom.ObjectsChangedOnCompleted != null ? new System.Collections.Generic.List<QuestObjectState>(copyFrom.ObjectsChangedOnCompleted) : null;
					Mandatory = copyFrom.Mandatory;
					QuestType = copyFrom.QuestType;
					QuestObjectiveByRef = copyFrom.QuestObjectiveByRef;
					QuestObjectiveByFact = copyFrom.QuestObjectiveByFact;
					QuestCondition = copyFrom.QuestCondition;
					QuestConditionValue = copyFrom.QuestConditionValue;
				}
	}
}
