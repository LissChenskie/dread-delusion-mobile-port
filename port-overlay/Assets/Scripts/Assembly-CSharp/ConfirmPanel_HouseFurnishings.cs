// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_HouseFurnishings : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Buy these furnishings?";
	}

	public override void OnAccept()
	{
		// Мебель дома игрока — дом-система позже.
		UnityEngine.Debug.Log("[ConfirmPanel_HouseFurnishings] accept (player house port pending)");
	}
}
