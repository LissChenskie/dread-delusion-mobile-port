public class CraftUse : UsableBase
{
	public override void PlayerUse()
	{
		var panels = DelusionCharPanels.Instance;
				if (panels != null)
				{
					panels.ActivatePanel(DelusionCharPanels.ActiveCharacterPanel.craft);
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[CraftUse] '{name}': no CharPanels in scene");
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
