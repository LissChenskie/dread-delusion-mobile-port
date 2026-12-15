// Порт (batch58): confirm-подтверждение меню/магазина.
public class ConfirmPanel_EraseData : ConfirmPanelStates
{
	private SaveSlot eraseSlot;

	public ConfirmPanel_EraseData(SaveSlot slot)
	{
		eraseSlot = slot;
	}

	public override void OnStart()
	{
		messageText = "Erase this save data?";
	}

	public override void OnAccept()
	{
		var save = DelusionSave.Instance;
		if (save != null)
		{
			save.EraseData(eraseSlot);
		}
		var menu = DelusionMenu.Instance;
		if (menu != null)
		{
			menu.RefreshSaveButtons();
		}
		UnityEngine.Debug.Log($"[ConfirmPanel_EraseData] erased slot {eraseSlot}");
	}
}
