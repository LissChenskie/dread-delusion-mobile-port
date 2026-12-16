public abstract class ConfirmPanelStates
{
	public string messageText;

	public virtual void OnStart()
	{
	messageText = DelusionTextFiles.Instance.GetText("CONFIRM_SURE");
	}

	public virtual void OnCancel()
	{
	DelusionMenu.Instance.DeactivateConfirmScreen();
	}

	public virtual void OnAccept()
	{
	DelusionMenu.Instance.DeactivateConfirmScreen();
	}
}
