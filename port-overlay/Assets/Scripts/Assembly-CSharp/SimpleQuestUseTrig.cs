public class SimpleQuestUseTrig : UsableBase
{
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		if (QuestObjectRef != null)
				{
					QuestObjectRef.CallUsed();
				}
				UnityEngine.Debug.Log($"[SimpleQuestUseTrig] '{name}': used");
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
