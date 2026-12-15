using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DelusionQuest : MonoSingleton<DelusionQuest>
{
	[CompilerGenerated]
	private QuestEvent m_OnQuestStarted;

	[CompilerGenerated]
	private QuestEvent m_OnQuestFinished;

	public QuestSystemDB QuestDatabase;

	public List<Quest> ActiveQuests;

	internal FactUpdatedEvent FactUpdated;

	internal FactUpdatedEvent FactItemAdded;

	internal FactUpdatedEvent FactItemRemoved;

	internal FactIntStateEvent FactIntState;

	internal FactBoolStateEvent FactBoolState;

	public event QuestEvent OnQuestStarted
	{
		[CompilerGenerated]
		add
		{
			m_OnQuestStarted += value;
		}
		[CompilerGenerated]
		remove
		{
			m_OnQuestStarted -= value;
		}
	}

	public event QuestEvent OnQuestFinished
	{
		[CompilerGenerated]
		add
		{
			m_OnQuestFinished += value;
		}
		[CompilerGenerated]
		remove
		{
			m_OnQuestFinished -= value;
		}
	}

	public override void Init()
	{
		if (ActiveQuests == null)
				{
					ActiveQuests = new List<Quest>();
				}
				if (QuestDatabase == null)
				{
					UnityEngine.Debug.LogWarning("[DelusionQuest] Init: no QuestDatabase assigned");
				}
				var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += RefreshQuestCompletions;
				}
	}

	public void ActivateQuest(string ID)
	{
		var data = QuestDatabase != null ? QuestDatabase.GetQuestData(ID) : null;
				if (data == null)
				{
					UnityEngine.Debug.LogWarning($"[DelusionQuest] ActivateQuest: quest '{ID}' not found in database");
					return;
				}
				ActivateQuestData(data);
	}

	public void ActivateQuestByTitle(string QuestTitle)
	{
		var data = QuestDatabase != null ? QuestDatabase.GetQuestDataByTitle(QuestTitle) : null;
				if (data == null)
				{
					UnityEngine.Debug.LogWarning($"[DelusionQuest] ActivateQuestByTitle: quest '{QuestTitle}' not found");
					return;
				}
				ActivateQuestData(data);
	}

	private void OnQuestCompleted()
	{
		if (ActiveQuests == null)
				{
					return;
				}
				foreach (var quest in ActiveQuests)
				{
					if (quest == null || !quest.Completed)
					{
						continue;
					}
					string id = quest.QuestID;
					if (string.IsNullOrEmpty(id) || m_notifiedFinished.Contains(id))
					{
						continue;
					}
					m_notifiedFinished.Add(id);
					NotifyQuestFinished(id);
				}
	}

	public QuestInfo GetLatestQuestInfo()
	{
		if (ActiveQuests == null || ActiveQuests.Count == 0)
				{
					return default(QuestInfo);
				}
				var latest = ActiveQuests[ActiveQuests.Count - 1];
				return latest != null ? latest.GetCurrentInfo() : default(QuestInfo);
	}

	public List<QuestInfo> GetAllQuestInfos()
	{
		var result = new List<QuestInfo>();
				if (ActiveQuests != null)
				{
					foreach (var quest in ActiveQuests)
					{
						if (quest != null)
						{
							result.Add(quest.GetCurrentInfo());
						}
					}
				}
				return result;
	}

	public void NotifyQuestStarted(string ID)
	{
		if (m_OnQuestStarted != null)
				{
					m_OnQuestStarted.Invoke(ID);
				}
				if (FactUpdated != null)
				{
					FactUpdated.Invoke(ID);
				}
				UnityEngine.Debug.Log($"[DelusionQuest] quest started '{ID}'");
	}

	public void NotifyQuestUpdated(string ID)
	{
		if (FactUpdated != null)
				{
					FactUpdated.Invoke(ID);
				}
				UnityEngine.Debug.Log($"[DelusionQuest] quest updated '{ID}'");
	}

	public void NotifyQuestFinished(string ID)
	{
		if (m_OnQuestFinished != null)
				{
					m_OnQuestFinished.Invoke(ID);
				}
				if (FactUpdated != null)
				{
					FactUpdated.Invoke(ID);
				}
				UnityEngine.Debug.Log($"[DelusionQuest] quest finished '{ID}'");
	}
	private readonly HashSet<string> m_notifiedFinished = new HashSet<string>();

	private void ActivateQuestData(QuestData data)
	{
		if (ActiveQuests == null)
		{
			ActiveQuests = new List<Quest>();
		}
		foreach (var existing in ActiveQuests)
		{
			if (existing != null && existing.QuestID == data.ID)
			{
				UnityEngine.Debug.Log($"[DelusionQuest] quest '{data.ID}' already active");
				return;
			}
		}
		var quest = new Quest(data);
		quest.Active = true;
		ActiveQuests.Add(quest);
		NotifyQuestStarted(data.ID);
		quest.CheckCompletion();
		OnQuestCompleted();
	}

	private void RefreshQuestCompletions()
	{
		if (ActiveQuests == null)
		{
			return;
		}
		foreach (var quest in ActiveQuests)
		{
			if (quest != null)
			{
				quest.CheckCompletion();
			}
		}
		OnQuestCompleted();
	}
}
