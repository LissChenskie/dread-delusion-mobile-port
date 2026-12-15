// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_Upgrade : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Upgrade this item?";
	}

	public override void OnAccept()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.FinishUpgradeSelection();
		}
	}
}
