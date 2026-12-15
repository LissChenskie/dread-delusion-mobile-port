// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_Sell : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Sell this item?";
	}

	public override void OnAccept()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.FinishSellItem(false);
		}
	}
}
