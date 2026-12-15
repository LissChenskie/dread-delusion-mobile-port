using System.Runtime.CompilerServices;
using UnityEngine;

public class QuestBase
{
	[SerializeField]
	protected bool m_completed;

	protected QuestBaseData m_data;

	[CompilerGenerated]
	private QuestAction m_NotifyCompleted;

	[CompilerGenerated]
	private QuestEvent m_OnQuestUpdated;

	private string m_questID;

	public bool Completed => m_completed;

	public string QuestID => m_questID;

	public event QuestAction NotifyCompleted
	{
		[CompilerGenerated]
		add
		{
			m_NotifyCompleted += value;
		}
		[CompilerGenerated]
		remove
		{
			m_NotifyCompleted -= value;
		}
	}

	public event QuestEvent OnQuestUpdated
	{
		[CompilerGenerated]
		add
		{
			m_OnQuestUpdated += value;
		}
		[CompilerGenerated]
		remove
		{
			m_OnQuestUpdated -= value;
		}
	}

	public QuestBase(QuestBaseData i_data)
	{
		m_data = i_data;
				m_questID = i_data != null ? i_data.ID : null;
				m_completed = false;
	}

	public virtual QuestBaseData GetData()
	{
		return m_data;
	}

	public void SetQuestID(string ID)
	{
		m_questID = ID;
	}

	public virtual void CheckCompletion()
	{
		if (m_completed)
				{
					return;
				}
	}

	public void SetCompleted(bool isCompleted)
	{
		bool changed = m_completed != isCompleted;
				m_completed = isCompleted;
				if (isCompleted)
				{
					ApplyCompletedObjects();
					if (changed && m_NotifyCompleted != null)
					{
						m_NotifyCompleted.Invoke();
					}
				}
				if (changed)
				{
					NotifyUpdated();
				}
	}

	public void Complete()
	{
		SetCompleted(true);
	}
	protected void NotifyUpdated()
	{
		if (m_OnQuestUpdated != null)
		{
			m_OnQuestUpdated.Invoke(m_questID);
		}
	}

	private void ApplyCompletedObjects()
	{
		if (m_data == null || m_data.ObjectsChangedOnCompleted == null)
		{
			return;
		}
		foreach (var entry in m_data.ObjectsChangedOnCompleted)
		{
			if (entry != null && entry.GObject != null)
			{
				entry.GObject.SetActive(entry.GObjectStateChange == EQuestObjectState.Activate);
			}
		}
	}
}
