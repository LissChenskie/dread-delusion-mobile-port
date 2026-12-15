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
		try { m_OnKilled?.Invoke(); } catch (System.Exception ex) { Debug.LogWarning($"[QuestObject] OnKilled failed: {ex.Message}"); }
	}

	public void CallApproached()
	{
		try { m_OnApproached?.Invoke(); } catch (System.Exception ex) { Debug.LogWarning($"[QuestObject] OnApproached failed: {ex.Message}"); }
	}

	public void CallUsed()
	{
		try { m_OnUsed?.Invoke(); } catch (System.Exception ex) { Debug.LogWarning($"[QuestObject] OnUsed failed: {ex.Message}"); }
	}

	public void CallTalked()
	{
		try { m_OnTalked?.Invoke(); } catch (System.Exception ex) { Debug.LogWarning($"[QuestObject] OnTalked failed: {ex.Message}"); }
	}
}
