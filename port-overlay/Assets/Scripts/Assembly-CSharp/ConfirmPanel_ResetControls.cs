// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_ResetControls : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Reset controls to default?";
	}

	public override void OnCancel()
	{
	DelusionMenu.Instance.DeactivateConfirmScreen();
	}

	public override void OnAccept()
	{
		var input = DelusionInput.Instance;
		if (input != null)
		{
			input.ResetAllOverrides();
		}
	}
}
