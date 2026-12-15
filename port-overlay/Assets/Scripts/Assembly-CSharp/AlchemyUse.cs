public class AlchemyUse : UsableBase
{
	public override void PlayerUse()
	{
		var panels = DelusionCharPanels.Instance;
				if (panels != null)
				{
					panels.ActivateAlchemy(true);
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[AlchemyUse] '{name}': no CharPanels in scene");
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
