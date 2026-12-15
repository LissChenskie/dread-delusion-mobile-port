// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_SellStackable : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Sell this many?";
	}

	public override void OnAccept()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.FinishSellItem(true);
		}
	}
}
