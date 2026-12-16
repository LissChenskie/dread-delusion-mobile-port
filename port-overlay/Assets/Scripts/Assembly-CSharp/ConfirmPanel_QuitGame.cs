// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_QuitGame : ConfirmPanelStates
{
	public override void OnStart()
	{
		messageText = "Quit game?";
	}

	public override void OnCancel()
	{
	DelusionMenu.Instance.DeactivateConfirmScreen();
	}

	public override void OnAccept()
	{
		UnityEngine.Application.Quit();
	}
}
