using UnityEngine;

public class LoreMaster : UsableBase, ISaveable
{
	[Header("This Master's Child Triggers")]
	public LoreTrigger[] requiredTriggers;

	public bool needsInteraction;

	public LoreCompletion loreCompletion;

	public GameObject[] objectsToHide;

	public GameObject[] objectsToActivate;

	public Animator[] objectAnims;

	public AudioSource loreObjAudio;

	[Header("Sets Fact True:")]
	public string factToSet;

	[Header("Unlocks Door:")]
	public DoorsDelusion doorToUnlock;

	[Header("Triggers Quest (will only trigger once!)")]
	public string taskID;

	public int taskStage;

	public bool hasPopup;

	// Порт (batch86): лор-челлендж — все триггеры пройдены -> объекты/факты/дверь/таск.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		CheckTriggers();
	}

	public void CheckTriggers()
	{
		if (requiredTriggers == null || requiredTriggers.Length == 0)
		{
			LoreChallengeComplete();
			return;
		}
		foreach (var trigger in requiredTriggers)
		{
			if (trigger == null)
			{
				continue;
			}
			if (trigger.loreStats != null && !trigger.loreStats.CheckLore())
			{
				UnityEngine.Debug.Log($"[LoreMaster] '{name}': trigger '{trigger.name}' lore not met");
				return;
			}
		}
		LoreChallengeComplete();
	}

	public void LoreChallengeComplete()
	{
		if (objectsToActivate != null)
		{
			foreach (var go in objectsToActivate)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (objectsToHide != null)
		{
			foreach (var go in objectsToHide)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (objectAnims != null)
		{
			foreach (var animator in objectAnims)
			{
				if (animator == null || animator.runtimeAnimatorController == null)
				{
					continue;
				}
				foreach (var p in animator.parameters)
				{
					if (p.name == "Activate" && p.type == AnimatorControllerParameterType.Trigger)
					{
						animator.SetTrigger("Activate");
						break;
					}
				}
			}
		}
		if (loreObjAudio != null)
		{
			loreObjAudio.Play();
		}
		if (!string.IsNullOrEmpty(factToSet))
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				save.Facts.SetFact(factToSet, true);
				save.TriggerFactEvent();
			}
		}
		if (doorToUnlock != null)
		{
			doorToUnlock.UnlockDoor();
		}
		if (!string.IsNullOrEmpty(taskID))
		{
			var tasks = DelusionTasks.Instance;
			if (tasks != null)
			{
				tasks.TaskStageTrigger(taskID, taskStage, hasPopup);
			}
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		UnityEngine.Debug.Log($"[LoreMaster] '{name}' challenge complete");
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	object ISaveable.CaptureState()
	{
	if (loreCompletion == null) return null;
	if (loreCompletion.CheckDefaultChanged()) return loreCompletion;
	var mgr = DelusionManager.Instance;
	if (mgr != null && mgr.debugMode) UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is LoreCompletion restored) loreCompletion = restored;
	if (loreCompletion != null && loreCompletion.loreChallengeComplete) LoreChallengeComplete();
	}
}
