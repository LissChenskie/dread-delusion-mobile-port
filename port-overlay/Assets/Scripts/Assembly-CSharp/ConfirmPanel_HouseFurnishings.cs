// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_HouseFurnishings : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Buy these furnishings?";
	}

	public override void OnAccept()
	{
		// Batch64: мебель через панель дома.
		var panel = UnityEngine.Object.FindObjectOfType<PlayerHousePanel>();
		if (panel != null)
		{
			panel.UpgradeFurniture();
		}
	}
}
