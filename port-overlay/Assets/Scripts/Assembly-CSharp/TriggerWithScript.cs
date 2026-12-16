using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TriggerWithScript : UsableBase, ISaveable
{
	public enum TriggerType
	{
		PlayerUse = 0,
		DialogueTrigger = 1,
		OtherScript = 2
	}

	public enum BoolOrTrigger
	{
		Bool = 0,
		Trigger = 1
	}

	[CompilerGenerated]
	private sealed class _003CToggleDelay_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TriggerWithScript _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CToggleDelay_003Ed__26(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	public TriggerType triggerType;

	[Tooltip("You don't need to check this if using activatedAnimOnLoad")]
	private bool instantNoSound;

	[Header("CAN TOGGLE: lets the player turn on / off.")]
	public bool canToggle;

	public bool disablesTagAfterTriggering;

	private bool toggleDelay;

	[Header("WHEN ACTIVATED: GameObjects.")]
	public GameObject[] objectsToTurnOn;

	public GameObject[] objectsToTurnOff;

	[Header("WHEN ACTIVATED: Audio Sources.")]
	public AudioSource[] audioSourcesToPlay;

	[Header("WHEN ACTIVATED: Animators.")]
	public Animator[] animatorsToSetBool;

	public BoolOrTrigger boolOrTrigger;

	public string animBoolOrTriggerString;

	[Header("Will override on load if active:")]
	public string activatedAnimOnLoad;

	public BoolOrTrigger onLoadTriggerType;

	[Header("WHEN ACTIVATED: Facts.")]
	public string setNormalFact;

	public bool setFactBool;

	[Header("WHEN ACTIVATED: Lore Challenges - will complete fully.")]
	public LoreMaster loreMaster;

	[Header("WHEN ACTIVATED: Door - will unlock.")]
	public DoorsDelusionStats doorStats;

	[Header("WHEN ACTIVATED: Notification.")]
	public string notificationID;

	public string notificationSprite;

	[Header("SAVING: if checked requires SaveableObject script.")]
	public bool activationSaves;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch79): универсальный триггер — объекты/аниматоры/факты/дверь/лор/нотификация по активации.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (ActivateOnLoad() && saveData.IsActive())
		{
			instantNoSound = true;
			Activate(true, true);
		}
	}

	public override void PlayerUse()
	{
		if (triggerType != TriggerType.PlayerUse)
		{
			return;
		}
		if (canToggle)
		{
			ActivateToggle();
		}
		else
		{
			Activate(false, false);
		}
	}

	public override void ActivateObject()
	{
		Activate(false, false);
	}

	private void ActivateToggle()
	{
		if (toggleDelay)
		{
			return;
		}
		toggleDelay = true;
		Invoke(nameof(ClearToggleDelay), 0.5f);
		if (saveData != null && saveData.IsActive())
		{
			Deactivate();
		}
		else
		{
			Activate(false, false);
		}
	}

	private void ClearToggleDelay()
	{
		toggleDelay = false;
	}

	[IteratorStateMachine(typeof(_003CToggleDelay_003Ed__26))]
	private IEnumerator ToggleDelay()
	{
	toggleDelay = true;
	yield return new UnityEngine.WaitForSeconds(0.5f);
	toggleDelay = false;
	}

	private void SetAnimatorValues(bool active)
	{
		if (animatorsToSetBool == null || string.IsNullOrEmpty(animBoolOrTriggerString))
		{
			return;
		}
		foreach (var animator in animatorsToSetBool)
		{
			if (animator == null || animator.runtimeAnimatorController == null)
			{
				continue;
			}
			foreach (var p in animator.parameters)
			{
				if (p.name != animBoolOrTriggerString)
				{
					continue;
				}
				if (boolOrTrigger == BoolOrTrigger.Bool && p.type == AnimatorControllerParameterType.Bool)
				{
					animator.SetBool(animBoolOrTriggerString, active);
				}
				else if (boolOrTrigger == BoolOrTrigger.Trigger && p.type == AnimatorControllerParameterType.Trigger && active)
				{
					animator.SetTrigger(animBoolOrTriggerString);
				}
				break;
			}
		}
	}

	public void Activate(bool objectsOnly, bool fromSave)
	{
		toggleDelay = true;
		Invoke(nameof(ClearToggleDelay), 0.5f);
		if (objectsToTurnOn != null)
		{
			foreach (var go in objectsToTurnOn)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (objectsToTurnOff != null)
		{
			foreach (var go in objectsToTurnOff)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (!objectsOnly && !instantNoSound && audioSourcesToPlay != null)
		{
			foreach (var src in audioSourcesToPlay)
			{
				if (src != null) src.Play();
			}
		}
		SetAnimatorValues(true);
		if (!string.IsNullOrEmpty(setNormalFact))
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				save.Facts.SetFact(setNormalFact, setFactBool);
				save.TriggerFactEvent();
			}
		}
		if (loreMaster != null)
		{
			loreMaster.LoreChallengeComplete();
		}
		if (doorStats != null)
		{
			doorStats.ToggleLock(DoorsDelusionStats.IsLocked.Unlocked);
		}
		if (!objectsOnly && !string.IsNullOrEmpty(notificationID))
		{
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.StartSimpleNote(notificationSprite, notificationID, false);
			}
		}
		if (activationSaves)
		{
			if (saveData == null) saveData = new SaveData();
			saveData.ToggleActivate(true);
		}
		if (disablesTagAfterTriggering && !string.IsNullOrEmpty(tag))
		{
			UnityEngine.Debug.Log($"[TriggerWithScript] tag '{tag}' disabled after triggering on '{name}'");
		}
		instantNoSound = false;
		UnityEngine.Debug.Log($"[TriggerWithScript] Activate '{name}' fromSave={fromSave}");
	}

	public void Deactivate()
	{
		if (objectsToTurnOn != null)
		{
			foreach (var go in objectsToTurnOn)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (objectsToTurnOff != null)
		{
			foreach (var go in objectsToTurnOff)
			{
				if (go != null) go.SetActive(true);
			}
		}
		SetAnimatorValues(false);
		if (!string.IsNullOrEmpty(setNormalFact))
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				save.Facts.SetFact(setNormalFact, !setFactBool);
				save.TriggerFactEvent();
			}
		}
		if (activationSaves && saveData != null)
		{
			saveData.ToggleActivate(false);
		}
	}

	private bool ActivateOnLoad()
	{
		return !string.IsNullOrEmpty(activatedAnimOnLoad);
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	var mgr = DelusionManager.Instance;
	if (mgr != null && mgr.debugMode) UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive())
	{
		instantNoSound = true;
		if (string.IsNullOrEmpty(activatedAnimOnLoad))
		{
			Activate(false, true);
			return;
		}
		if (onLoadTriggerType == BoolOrTrigger.Bool)
		{
			foreach (var anim in animatorsToSetBool) anim.SetBool(activatedAnimOnLoad, false);
		}
		else if (onLoadTriggerType == BoolOrTrigger.Trigger)
		{
			foreach (var anim in animatorsToSetBool) anim.SetTrigger(activatedAnimOnLoad);
		}
		Activate(true, true);
	}
	}
}
