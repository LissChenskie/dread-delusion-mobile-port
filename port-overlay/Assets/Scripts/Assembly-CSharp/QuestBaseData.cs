using System;
using System.Collections.Generic;

[Serializable]
public class QuestBaseData
{
	[ReadOnlySO]
	public string ID;

	public string Description;

	public List<QuestObjectState> ObjectsChangedOnCompleted;

	public QuestBaseData()
	{
		
	}

	public QuestBaseData(QuestBaseData copyFrom)
	{
		if (copyFrom != null)
				{
					ID = copyFrom.ID;
					Description = copyFrom.Description;
					ObjectsChangedOnCompleted = copyFrom.ObjectsChangedOnCompleted != null ? new List<QuestObjectState>(copyFrom.ObjectsChangedOnCompleted) : null;
				}
	}
}
