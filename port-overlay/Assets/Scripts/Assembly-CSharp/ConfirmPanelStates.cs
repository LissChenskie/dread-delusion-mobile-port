public abstract class ConfirmPanelStates
{
	public string messageText;

	public virtual void OnStart()
	{
		UnityEngine.Debug.Log($"[ConfirmPanelStates] panel started message='{messageText}'");
	}

	public virtual void OnCancel()
	{
		UnityEngine.Debug.Log("[ConfirmPanelStates] cancelled");
	}

	public virtual void OnAccept()
	{
		UnityEngine.Debug.Log("[ConfirmPanelStates] accepted");
	}
}
