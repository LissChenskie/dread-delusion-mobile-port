using UnityEngine;

// Порт (batch31): события квестов + установка факта задачи.
public class QuestObject : MonoBehaviour
{
	private QuestAction m_OnKilled;

	private QuestAction m_OnApproached;

	private QuestAction m_OnUsed;

	private QuestAction m_OnTalked;

	public string taskString;

	public int taskStage;

	public bool hasTaskPopup;

	public event QuestAction OnKilled
	{
		add { m_OnKilled += value; }
		remove { m_OnKilled -= value; }
	}

	public event QuestAction OnApproached
	{
		add { m_OnApproached += value; }
		remove { m_OnApproached -= value; }
	}

	public event QuestAction OnUsed
	{
		add { m_OnUsed += value; }
		remove { m_OnUsed -= value; }
	}

	public event QuestAction OnTalked
	{
		add { m_OnTalked += value; }
		remove { m_OnTalked -= value; }
	}

	public void TriggerTask()
	{
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(taskString))
		{
			save.Facts.SetFact(taskString, taskStage);
			save.TriggerFactEvent();
		}
		Debug.Log($"[QuestObject] TriggerTask '{taskString}' stage={taskStage} popup={hasTaskPopup} on '{name}'");
	}

	public void CallKilled()
	{
	if (m_OnKilled != null) m_OnKilled();
	}

	public void CallApproached()
	{
	if (m_OnApproached != null) m_OnApproached();
	}

	public void CallUsed()
	{
	if (m_OnUsed != null) m_OnUsed();
	}

	public void CallTalked()
	{
	if (m_OnTalked != null) m_OnTalked();
	}
}
