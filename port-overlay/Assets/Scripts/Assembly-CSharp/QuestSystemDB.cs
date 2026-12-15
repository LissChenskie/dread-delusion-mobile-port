using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "QuestDatabase", menuName = "ScriptableObjects/QuestDatabase", order = 1)]
public class QuestSystemDB : ScriptableObject
{
	public List<QuestData> Quests;

	public QuestData GetQuestData(string ID)
	{
		if (Quests == null || string.IsNullOrEmpty(ID))
				{
					return null;
				}
				foreach (var quest in Quests)
				{
					if (quest != null && quest.ID == ID)
					{
						return quest;
					}
				}
				return null;
	}

	public QuestData GetQuestDataByTitle(string Title)
	{
		if (Quests == null || string.IsNullOrEmpty(Title))
				{
					return null;
				}
				foreach (var quest in Quests)
				{
					if (quest != null && quest.Title == Title)
					{
						return quest;
					}
				}
				return null;
	}
}
