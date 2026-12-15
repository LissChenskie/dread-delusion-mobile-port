// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_BuyStackable : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Buy this many?";
	}

	public override void OnAccept()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.FinishBuyItem(true);
		}
	}
}
