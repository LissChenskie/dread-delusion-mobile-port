using UnityEngine;

// Порт (batch29): тело восстановлено по полям дампа.
public class ProximityDialogueTrigger : MonoBehaviour
{
	public NPCBase conversationToTrigger;

	[Header("Will only trigger once, but will reset on load. Other variables override this.")]
	public bool softTrigger;

	private bool hasBeenTriggered;

	[Header("Will only trigger if this fact is true (and not null)")]
	public bool onlyTriggersOnFact;

	public string factMustBeTrue;

	[Header("Will only once, and sets the following fact.")]
	public bool onlyTriggersOnce;

	public string factToCheck;

	private bool CheckFactIsFalse()
	{
		if (string.IsNullOrEmpty(factToCheck))
		{
			return false;
		}
		var save = DelusionSave.Instance;
		if (save == null)
		{
			return false;
		}
		bool val;
		return save.Facts.GetFact(factToCheck, out val) && val;
	}

	private bool CheckVariables()
	{
		if (hasBeenTriggered && (softTrigger || onlyTriggersOnce))
		{
			return false;
		}
		if (onlyTriggersOnce && CheckFactIsFalse())
		{
			return false;
		}
		if (onlyTriggersOnFact && !string.IsNullOrEmpty(factMustBeTrue))
		{
			var save = DelusionSave.Instance;
			if (save == null)
			{
				return false;
			}
			bool val;
			if (!save.Facts.GetFact(factMustBeTrue, out val) || !val)
			{
				return false;
			}
		}
		return true;
	}

	private void SetFactTrue()
	{
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(factToCheck))
		{
			save.Facts.SetFact(factToCheck, true);
			save.TriggerFactEvent();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null || other.GetComponentInParent<PlayerMove>() == null)
		{
			return;
		}
		if (!CheckVariables())
		{
			return;
		}
		Activate();
	}

	private void Activate()
	{
		hasBeenTriggered = true;
		SetFactTrue();
		if (conversationToTrigger != null)
		{
			Debug.Log($"[ProximityDialogue] triggering '{conversationToTrigger.NPCTag}' dialogue='{conversationToTrigger.dialogueTitle}'");
			conversationToTrigger.StartTalking();
		}
	}
}
