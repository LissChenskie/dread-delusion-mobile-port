// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_HouseUpgrades : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Buy this upgrade?";
	}

	public override void OnAccept()
	{
		// Апгрейды дома игрока — дом-система позже (данные уже парсятся в DelusionItemDatabase).
		UnityEngine.Debug.Log("[ConfirmPanel_HouseUpgrades] accept (player house port pending)");
	}
}
