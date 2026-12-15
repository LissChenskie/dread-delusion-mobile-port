using System.Collections.Generic;

public class QuestScenario : QuestBase
{
	public List<SubQuest> SubQuests;

	public QuestScenario(QuestScenarioData i_data)
		: base(null)
	{
		m_data = i_data;
		m_questID = i_data != null ? i_data.ID : null;
		SubQuests = new List<SubQuest>();
		if (i_data != null && i_data.SubQuests != null)
		{
			foreach (var subData in i_data.SubQuests)
			{
				if (subData != null)
				{
					SubQuests.Add(new SubQuest(subData));
				}
			}
		}
	}

	public override void CheckCompletion()
	{
		if (SubQuests == null)
				{
					return;
				}
				bool allMandatory = true;
				bool any = false;
				foreach (var sub in SubQuests)
				{
					if (sub == null)
					{
						continue;
					}
					sub.EvaluateFromData();
					var subData = sub.GetData();
					bool mandatory = subData == null || subData.Mandatory;
					any = true;
					if (mandatory && !sub.Completed)
					{
						allMandatory = false;
					}
				}
				if (any && allMandatory)
				{
					Complete();
				}
	}

	public new QuestScenarioData GetData()
	{
		return m_data as QuestScenarioData;
	}

	public QuestScenarioInfo GetCurrentInfo()
	{
		var data = GetData();
				var info = new QuestScenarioInfo();
				info.Completed = Completed;
				info.Description = data != null ? data.Description : "";
				info.subQuests = new List<SubQuestInfo>();
				if (SubQuests != null)
				{
					foreach (var sub in SubQuests)
					{
						if (sub != null)
						{
							info.subQuests.Add(sub.GetCurrentInfo());
						}
					}
				}
				return info;
	}
}
