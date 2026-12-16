// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_UseItem : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Use this item?";
	}

	public override void OnCancel()
	{
	DelusionMenu.Instance.DeactivateConfirmScreen();
	}

	public override void OnAccept()
	{
		var inv = DelusionInventory.Instance;
		if (inv != null)
		{
			inv.ConfirmJournalItem();
		}
	}
}
