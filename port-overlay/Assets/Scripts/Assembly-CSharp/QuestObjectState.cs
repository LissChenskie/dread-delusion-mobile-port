using System;
using UnityEngine;

[Serializable]
public class QuestObjectState
{
	public GameObject GObject;

	public EQuestObjectState GObjectStateChange;

	public QuestObjectState()
	{
		
	}

	public QuestObjectState(QuestObjectState copyFrom)
	{
		if (copyFrom != null)
				{
					GObject = copyFrom.GObject;
					GObjectStateChange = copyFrom.GObjectStateChange;
				}
	}
}
