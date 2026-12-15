public class ResetGlimmers : UsableBase
{
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		var ds = DelusionStats.Instance;
				if (ds != null)
				{
					ds.RespecGlimmers();
				}
				if (QuestObjectRef != null)
				{
					QuestObjectRef.CallUsed();
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
