using System;
using System.Collections.Generic;

[Serializable]
public class Task
{
	public string taskID;

	public string taskTitle;

	public List<TaskStage> stages;

	public string taskSpriteID;

	public bool isComplete;

	public TaskStage activeStage;

	public int sortNum;

	// Порт (batch45): глубокие клоны (рантайм-задачи не должны мутировать табличные данные).
	public Task CloneTask()
	{
		var copy = new Task();
		copy.taskID = taskID;
		copy.taskTitle = taskTitle;
		copy.taskSpriteID = taskSpriteID;
		copy.isComplete = isComplete;
		copy.sortNum = sortNum;
		copy.stages = CloneTaskStages();
		copy.activeStage = null;
		if (activeStage != null)
		{
			foreach (var st in copy.stages)
			{
				if (st != null && st.stageID == activeStage.stageID)
				{
					copy.activeStage = st;
					break;
				}
			}
		}
		return copy;
	}

	public List<TaskStage> CloneTaskStages()
	{
		var result = new List<TaskStage>();
		if (stages != null)
		{
			foreach (var st in stages)
			{
				result.Add(st != null ? st.CloneTaskStage() : null);
			}
		}
		return result;
	}

	public TaskStage CloneActiveStage(int stageID)
	{
		if (stages == null)
		{
			return null;
		}
		foreach (var st in stages)
		{
			if (st != null && st.stageID == stageID)
			{
				return st.CloneTaskStage();
			}
		}
		return null;
	}
}
