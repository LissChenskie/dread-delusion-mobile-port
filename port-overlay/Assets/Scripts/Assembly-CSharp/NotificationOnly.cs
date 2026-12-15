public class NotificationOnly : UsableBase
{
	public string spriteID;

	public string textID;

	public bool isStackable;

	// Порт (batch74): триггер показа уведомления.
	public override void PlayerUse()
	{
		DisplayNote();
	}

	public override void ActivateObject()
	{
		DisplayNote();
	}

	public void DisplayNote()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(spriteID, textID, isStackable);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[NotificationOnly] DisplayNote: no DelusionNote in scene");
		}
	}
}
