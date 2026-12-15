using UnityEngine;

[RequireComponent(typeof(LoreStats))]
public class LoreTrigger : UsableBase
{
	[Header("This Trigger's Master Script")]
	public LoreMaster loreMaster;

	[Tooltip("if using a DoorUltimate (multi-purpose door) instead of a lore master, use this field instead.")]
	public DoorsUltimate doorMaster;

	[Header("Skill Required")]
	public LoreStats loreStats;

	[Header("Object Graphics")]
	public Animator loreObjAnim;

	public AudioSource loreObjAudio;

	public Transform lookTarget;

	public GameObject loreSpecsEffect;

	// Порт (batch86): лор-триггер — челлендж через DelusionPlayerActions.StartLore.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (loreMaster == null)
		{
			loreMaster = GetComponentInParent<LoreMaster>();
		}
	}

	public override void PlayerUse()
	{
		StartLoreChallenge();
	}

	private void StartLoreChallenge()
	{
		var actions = DelusionPlayerActions.Instance;
		int manaCost = loreStats != null ? loreStats.CheckMana() : 10;
		bool started = actions != null && actions.StartLore(manaCost, this);
		if (!started)
		{
			UnityEngine.Debug.LogWarning($"[LoreTrigger] '{name}': could not start lore challenge (no player actions / not enough mana)");
		}
		else if (lookTarget != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.PlayerForcedLook(lookTarget);
			}
		}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	public void Activation(bool fromSave)
	{
		if (loreMaster != null)
		{
			loreMaster.LoreChallengeComplete();
		}
		else if (doorMaster != null)
		{
			doorMaster.UnlockDoor(true, fromSave);
		}
		if (loreObjAudio != null)
		{
			loreObjAudio.Play();
		}
		if (loreObjAnim != null && loreObjAnim.runtimeAnimatorController != null)
		{
			foreach (var p in loreObjAnim.parameters)
			{
				if (p.name == "Activate" && p.type == AnimatorControllerParameterType.Trigger)
				{
					loreObjAnim.SetTrigger("Activate");
					break;
				}
			}
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
	}
}
