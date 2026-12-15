public class AirshipUpgradeStation : UsableBase
{
	public string associatedDock;

	public override void PlayerUse()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				var system = AirshipUpgradeSystem.Instance;
				if (system != null)
				{
					if (!string.IsNullOrEmpty(associatedDock))
					{
						system.currentDock = associatedDock;
					}
					system.StartSelection();
				}
				else
				{
					var panels = DelusionCharPanels.Instance;
					if (panels != null)
					{
						panels.ActivatePanel(DelusionCharPanels.ActiveCharacterPanel.airship);
					}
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
