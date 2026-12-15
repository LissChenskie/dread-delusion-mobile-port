// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_HouseUpgrades : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Buy this upgrade?";
	}

	public override void OnAccept()
	{
		// Batch64: апгрейд секции через панель дома.
		var panel = UnityEngine.Object.FindObjectOfType<PlayerHousePanel>();
		if (panel != null)
		{
			panel.UpgradeHouseSection();
		}
	}
}
