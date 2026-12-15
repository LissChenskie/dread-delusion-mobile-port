// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_ChangeResolution : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Keep this resolution?";
	}

	public override void OnCancel()
	{
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.RevertResolution();
		}
	}

	public override void OnAccept()
	{
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.KeepResolution();
		}
	}
}
