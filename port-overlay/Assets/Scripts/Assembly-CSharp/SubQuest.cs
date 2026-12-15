public class SubQuest : QuestBase
{
	public SubQuest(SubQuestData i_data)
		: base(null)
	{
		m_data = i_data;
		m_questID = i_data != null ? i_data.ID : null;
		m_completed = false;
	}

	public new SubQuestData GetData()
	{
		return m_data as SubQuestData;
	}

	private void CheckBoolStatus(string factKey, bool value)
	{
		bool factValue = false;
				bool hasFact = false;
				var save = DelusionSave.Instance;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
				{
					hasFact = save.Facts.GetFact(factKey, out factValue);
				}
				bool nowCompleted = hasFact && factValue == value;
				SetCompleted(nowCompleted);
	}

	private void CheckIntStatus(string factKey, int value)
	{
		int factValue = 0;
				bool hasFact = false;
				var save = DelusionSave.Instance;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
				{
					hasFact = save.Facts.GetFact(factKey, out factValue);
				}
				var data = GetData();
				var condition = data != null ? data.QuestCondition : EQuestObjectiveCondition.Equal;
				bool nowCompleted = false;
				if (hasFact)
				{
					switch (condition)
					{
						case EQuestObjectiveCondition.More:
							nowCompleted = factValue > value;
							break;
						case EQuestObjectiveCondition.Less:
							nowCompleted = factValue < value;
							break;
						default:
							nowCompleted = factValue == value;
							break;
					}
				}
				SetCompleted(nowCompleted);
	}

	private void CheckAddedStatus(string factKey)
	{
		var save = DelusionSave.Instance;
				bool added = false;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
				{
					bool boolValue = false;
					int intValue = 0;
					added = (save.Facts.GetFact(factKey, out boolValue) && boolValue)
						|| (save.Facts.GetFact(factKey, out intValue) && intValue != 0);
				}
				SetCompleted(added);
	}

	private void CheckRemovedStatus(string factKey)
	{
		var save = DelusionSave.Instance;
				bool removed = true;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
				{
					bool boolValue = false;
					int intValue = 0;
					if (save.Facts.GetFact(factKey, out boolValue) && boolValue)
					{
						removed = false;
					}
					if (save.Facts.GetFact(factKey, out intValue) && intValue != 0)
					{
						removed = false;
					}
				}
				SetCompleted(removed);
	}

	public SubQuestInfo GetCurrentInfo()
	{
		var data = GetData();
				var info = new SubQuestInfo();
				info.Completed = Completed;
				info.Mandatory = data != null && data.Mandatory;
				info.Description = data != null ? data.Description : "";
				return info;
	}
	public void EvaluateFromData()
	{
		var data = GetData();
		if (data == null)
		{
			return;
		}
		string factKey = data.QuestObjectiveByFact;
		if (string.IsNullOrEmpty(factKey))
		{
			UnityEngine.Debug.Log("[SubQuest] ref-based objective not evaluated in port (fact path only)");
			return;
		}
		switch (data.QuestCondition)
		{
			case EQuestObjectiveCondition.Add:
				CheckAddedStatus(factKey);
				break;
			case EQuestObjectiveCondition.Remove:
				CheckRemovedStatus(factKey);
				break;
			case EQuestObjectiveCondition.More:
			case EQuestObjectiveCondition.Less:
				int threshold = ParseConditionInt(data.QuestConditionValue);
				CheckIntStatus(factKey, threshold);
				break;
			default:
				if (int.TryParse(data.QuestConditionValue, out int intValue))
				{
					CheckIntStatus(factKey, intValue);
				}
				else
				{
					bool boolValue = true;
					if (!string.IsNullOrEmpty(data.QuestConditionValue) && !bool.TryParse(data.QuestConditionValue, out boolValue))
					{
						boolValue = true;
					}
					CheckBoolStatus(factKey, boolValue);
				}
				break;
		}
	}

	private int ParseConditionInt(string value)
	{
		return int.TryParse(value, out int parsed) ? parsed : 0;
	}
}
