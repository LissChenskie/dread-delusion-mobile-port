using UnityEngine;

public class MessageTrigger : UsableBase
{
	public string titleID;

	public string descriptionID;

	public string spriteID;

	public string factToSetTrue;

	public string factToSetTrue_2;

	public bool isLarge;

	[Header("Debug signs don't lookup localisation text.")]
	public bool debugSign;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		var books = DelusionBooks.Instance;
				bool shown = books != null && books.StartSimpleQuestNote(titleID, descriptionID, isLarge, spriteID);
				if (!shown)
				{
					UnityEngine.Debug.LogWarning($"[MessageTrigger] '{name}': could not show note title='{titleID}'");
				}
				SetFact(factToSetTrue);
				SetFact(factToSetTrue_2);
				if (QuestObjectRef != null)
				{
					QuestObjectRef.CallUsed();
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
	private void SetFact(string factKey)
	{
		if (string.IsNullOrEmpty(factKey))
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(factKey, true);
			save.TriggerFactEvent();
		}
	}
}
