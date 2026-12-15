// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_Buy : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Buy this item?";
	}

	public override void OnAccept()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.FinishBuyItem(false);
		}
	}
}
