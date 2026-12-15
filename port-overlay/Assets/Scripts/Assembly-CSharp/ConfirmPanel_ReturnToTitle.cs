// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_ReturnToTitle : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Return to title?";
	}

	public override void OnAccept()
	{
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.ReturnToTitle();
		}
	}
}
