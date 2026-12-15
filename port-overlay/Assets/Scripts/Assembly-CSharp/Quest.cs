using System.Collections.Generic;

public class Quest : QuestBase
{
	public bool Active;

	public QuestScenario MainScenario;

	public List<QuestScenario> BranchingScenarios;

	public Quest(QuestData i_data)
		: base(null)
	{
		m_data = i_data;
		SetQuestID(i_data != null ? i_data.ID : null);
		Active = false;
		BranchingScenarios = new List<QuestScenario>();
		if (i_data != null)
		{
			if (i_data.MainScenario != null)
			{
				MainScenario = new QuestScenario(i_data.MainScenario);
			}
			if (i_data.BranchingScenarios != null)
			{
				foreach (var branch in i_data.BranchingScenarios)
				{
					if (branch != null)
					{
						BranchingScenarios.Add(new QuestScenario(branch));
					}
				}
			}
		}
	}

	public override void CheckCompletion()
	{
		if (MainScenario != null)
				{
					MainScenario.CheckCompletion();
				}
				if (BranchingScenarios != null)
				{
					foreach (var branch in BranchingScenarios)
					{
						if (branch != null)
						{
							branch.CheckCompletion();
						}
					}
				}
				if (MainScenario != null && MainScenario.Completed)
				{
					Complete();
				}
	}

	public new QuestData GetData()
	{
		return m_data as QuestData;
	}

	public QuestInfo GetCurrentInfo()
	{
		var data = GetData();
				var info = new QuestInfo();
				info.Completed = Completed;
				info.Title = data != null ? data.Title : "";
				info.Description = data != null ? data.Description : "";
				info.SpriteRefStr = data != null ? data.SpriteRefStr : "";
				if (MainScenario != null)
				{
					info.MainScenario = MainScenario.GetCurrentInfo();
				}
				info.BranchingScenarios = new List<QuestScenarioInfo>();
				if (BranchingScenarios != null)
				{
					foreach (var branch in BranchingScenarios)
					{
						if (branch != null)
						{
							info.BranchingScenarios.Add(branch.GetCurrentInfo());
						}
					}
				}
				return info;
	}
}
