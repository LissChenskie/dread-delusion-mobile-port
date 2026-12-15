using System;

[Serializable]
public class QuestTrigger
{
	public QuestObject GQuestObject;

	public EQuestType GQuestType;

	public QuestTrigger()
	{
		
	}

	public QuestTrigger(QuestTrigger copyFrom)
	{
		if (copyFrom != null)
				{
					GQuestObject = copyFrom.GQuestObject;
					GQuestType = copyFrom.GQuestType;
				}
	}
}
