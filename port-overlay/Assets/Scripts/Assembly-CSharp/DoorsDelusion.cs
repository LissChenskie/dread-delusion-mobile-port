using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DoorsDelusion : UsableBase, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CDelayedOpen_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorsDelusion _003C_003E4__this;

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
		public _003CDelayedOpen_003Ed__31(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CDisableAnimAfterDelay_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorsDelusion _003C_003E4__this;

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
		public _003CDisableAnimAfterDelay_003Ed__47(int _003C_003E1__state)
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

	[Header("Door Variables")]
	private bool isAnimating;

	private bool isOpen;

	public DoorsDelusionStats doorStats;

	public GameObject silverLocks;

	public GameObject goldLocks;

	public GameObject bar;

	public GameObject itemLock;

	public AudioSource doorAudio;

	[Header("Looktarget determines the FORWARD pos")]
	public Transform lookTarget;

	[Header("Stays Open?")]
	public bool staysOpen;

	[Header("Animation")]
	public Animator doorAnim;

	[SerializeField]
	private AnimatorIdleStateListener animIdleStateListener;

	private bool animEventsSubscribed;

	private bool animDisablePending;

	private void Awake()
	{
		if (doorAnim == null)
		{
			doorAnim = GetComponentInChildren<Animator>(true);
		}
		if (doorAnim != null)
		{
			var names = new System.Text.StringBuilder();
			foreach (var p in doorAnim.parameters)
			{
				names.Append(p.name).Append(':').Append(p.type).Append(' ');
			}
			UnityEngine.Debug.Log($"[Doors] '{name}' animator params: {names}");
		}
		// Оригинал (batch292, ISIL Awake): подписка на idle-стейт аниматора двери.
		if (animIdleStateListener != null)
		{
			animIdleStateListener.IdleStateEntered += AnimIdleStateListener_IdleStateEntered;
			animEventsSubscribed = true;
		}
	}

	public override void OnStart()
	{
		CalculateLock();
		if (doorStats == null) UnityEngine.Debug.LogError(gameObject.name + " is missing a DoorsDelusionStats script");
	}

	private void OnEnable()
	{
	StopAllCoroutines();
	isAnimating = false;
	animDisablePending = false;
	doorAnim.enabled = true;
	doorAnim.Play("Closed");
	}

	private void OnDestroy()
	{
	if (animEventsSubscribed)
	{
		animIdleStateListener.IdleStateEntered -= AnimIdleStateListener_IdleStateEntered;
	}
	}

	public override void PlayerUse()
	{
		if (CheckIsAnimating()) return;
		if (doorStats == null) return;
		switch (doorStats.isLocked)
	{
			case DoorsDelusionStats.IsLocked.Locked:
				StartUnlock();
				break;
			case DoorsDelusionStats.IsLocked.Barred:
				TryUnbarDoor();
				break;
			case DoorsDelusionStats.IsLocked.needItem:
				TryUseItem();
				break;
			default:
				OpenDoor(null);
				break;
		}
	}

	private void SetDoorColliders(bool enabled)
	{
		foreach (var col in GetComponentsInChildren<Collider>(true))
		{
			if (col != null && !col.isTrigger)
			{
				col.enabled = enabled;
			}
		}
	}

	private void FireAnim(string[] candidates, bool boolValue)
	{
		if (doorAnim == null)
		{
			return;
		}
		doorAnim.enabled = true;
		foreach (var cand in candidates)
		{
			foreach (var p in doorAnim.parameters)
			{
				if (string.Equals(p.name, cand, System.StringComparison.OrdinalIgnoreCase))
				{
					if (p.type == UnityEngine.AnimatorControllerParameterType.Trigger)
					{
						doorAnim.SetTrigger(p.name);
						return;
					}
					if (p.type == UnityEngine.AnimatorControllerParameterType.Bool)
					{
						doorAnim.SetBool(p.name, boolValue);
						return;
					}
				}
			}
		}
		UnityEngine.Debug.LogWarning($"[Doors] '{name}' no animator param from [{string.Join(",", candidates)}]");
	}

	private bool CheckIsAnimating()
	{
		if (doorAnim == null) return isAnimating;
		var clips = doorAnim.GetCurrentAnimatorClipInfo(0);
		if (clips == null || clips.Length == 0) return isAnimating;
		string clipName = clips[0].clip != null ? clips[0].clip.name : "";
		UnityEngine.Debug.Log("[DOOR] CheckIsAnimating clip name: " + clipName, gameObject);
		bool animPlaying = clipName.Contains("openFront") || clipName.Contains("openBack") || clipName.Contains("barrierClosed") || clipName.Contains("Closed") || clipName.Contains("EmbDoor_Closed") || clipName.Contains("EmbDoor_OpenIdle") || clipName.Contains("EmbDoor_Unbar");
		var dm = DelusionManager.Instance;
		if (animPlaying)
	{
			if (!isAnimating) UnityEngine.Debug.LogError("[DOOR BUG] - isAnimating bool is false, but door IS animating.", gameObject);
			if (dm != null && dm.debugMode) UnityEngine.Debug.Log("[DOOR 1] - Anim playing, cancelling.");
			return true;
		}
		if (isAnimating) UnityEngine.Debug.LogError("[DOOR BUG] - isAnimating bool is true, but door is not animating.", gameObject);
		if (dm != null && dm.debugMode) UnityEngine.Debug.Log("[DOOR 1] - Anim not playing.");
		return false;
	}

	private bool CheckAnimString(string stringToCheck)
	{
	if (stringToCheck == "openFront") return true;
	if (stringToCheck == "openBack") return true;
	if (stringToCheck == "barrierClosed") return true;
	if (stringToCheck == "Closed") return true;
	if (stringToCheck == "EmbDoor_Closed") return true;
	if (stringToCheck == "EmbDoor_OpenIdle") return true;
	return stringToCheck == "EmbDoor_Unbar";
	}

	public override void ActivateObject()
	{
		if (!isOpen)
		{
			OpenDoor(PlayerMove.instance != null ? PlayerMove.instance.transform : null);
		}
	}

	public void UnlockDoor()
	{
		var dm = DelusionManager.Instance;
		if (dm != null) dm.CancelPlayerForcedLook();
		if (doorStats != null)
	{
			doorStats.isLocked = DoorsDelusionStats.IsLocked.Unlocked;
			doorStats.isChangedFromDefault = true;
			doorStats.RefreshNavLink();
		}
		CalculateLock();
		OpenDoor(null);
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.unlock);
	}

	public void CalculateLock()
	{
		if (silverLocks != null) silverLocks.SetActive(false);
		if (goldLocks != null) goldLocks.SetActive(false);
		if (bar != null) bar.SetActive(false);
		if (itemLock != null) itemLock.SetActive(false);
		if (doorStats == null) return;
		switch (doorStats.isLocked)
	{
			case DoorsDelusionStats.IsLocked.Locked:
				if (doorStats.enemyCanOpen == DoorsDelusionStats.EnemyCanOpen.Always || doorStats.enemyCanOpen == DoorsDelusionStats.EnemyCanOpen.Never)
				{
					if (goldLocks != null) goldLocks.SetActive(true);
				}
				else if (silverLocks != null) silverLocks.SetActive(true);
				break;
			case DoorsDelusionStats.IsLocked.Barred:
				if (bar != null) bar.SetActive(true);
				animDisablePending = false;
				if (doorAnim != null)
				{
					doorAnim.enabled = true;
					doorAnim.Play("barrierClosed");
				}
				break;
			case DoorsDelusionStats.IsLocked.Unbarred:
				if (bar != null) bar.SetActive(true);
				animDisablePending = false;
				if (doorAnim != null)
				{
					doorAnim.enabled = true;
					doorAnim.Play("Closed");
				}
				break;
			case DoorsDelusionStats.IsLocked.needItem:
				if (itemLock != null) itemLock.SetActive(true);
				break;
		}
	}

	private void TryUseItem()
	{
		var dm = DelusionManager.Instance;
		if (dm != null && dm.debugMode) UnityEngine.Debug.Log("[DOOR 2] - TryUseItem");
		if (doorStats == null) return;
		if (string.IsNullOrEmpty(doorStats.itemNeededID))
	{
			UnityEngine.Debug.Log("There is no item assigned to this ItemDoor- it must be activated through script.");
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null) return;
		ItemInstance found;
		if (!doorStats.usesRarity) found = inv.GetItemFromInvAnyRarity(doorStats.itemNeededID);
		else found = inv.GetItemFromInventory(doorStats.itemNeededID, doorStats.itemNeededRarity);
		if (found != null)
	{
			UnityEngine.Debug.Log("Door unlocked with item: " + found.ReturnItemName());
			if (doorStats.destroyItemOnUse) inv.RemoveItem(found, 1, true);
			UnlockDoor();
			return;
		}
		var note = DelusionNote.Instance;
		if (note != null) note.StartSimpleNote("EmblemLock", "DOOR_NEED_KEY", false);
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.locked);
	}

	private void StartUnlock()
	{
		var dm = DelusionManager.Instance;
		if (dm != null && dm.debugMode) UnityEngine.Debug.Log("[DOOR 2] - StartUnlock");
		var dice = DelusionDiceRoll.Instance;
		if (dice == null || doorStats == null) return;
		if (!dice.StartLockpickRoll(doorStats.skillDifficulty)) return;
		StopAllCoroutines();
		if (dm != null) dm.PlayerForcedLook(lookTarget);
		dice.OnDiceRollComplete.AddListener(OnRollComplete);
	}

	private void OnRollComplete(bool isSuccess)
	{
		var dice = DelusionDiceRoll.Instance;
		if (dice != null && dice.OnDiceRollComplete != null) dice.OnDiceRollComplete.RemoveAllListeners();
		StopAllCoroutines();
		if (!isSuccess)
	{
			var dm = DelusionManager.Instance;
			if (dm != null) dm.CancelPlayerForcedLook();
			return;
		}
		UnlockDoor();
	}

	private void TryUnbarDoor()
	{
		var dm = DelusionManager.Instance;
		if (dm != null && dm.debugMode) UnityEngine.Debug.Log("[DOOR 2] - TryUnbarDoor");
		if (IsPlayerInFront())
	{
			CantUnbar();
			return;
		}
		StartUnbarDoor();
	}

	private void CantUnbar()
	{
		var note = DelusionNote.Instance;
		if (note != null) note.StartSimpleNote("EmblemLock", "DOOR_BARRED", false);
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.locked);
	}

	private void StartUnbarDoor()
	{
		animDisablePending = false;
		if (doorAnim != null)
	{
			doorAnim.enabled = true;
			doorAnim.SetTrigger("unbar");
			doorAnim.Play("barrierOpening");
		}
		isAnimating = true;
		var audio = DelusionAudio.Instance;
		if (audio != null) audio.PlayAudio(audio.unlock);
	}

	internal void DoorUnbarred()
	{
		if (doorStats != null)
	{
			doorStats.isLocked = DoorsDelusionStats.IsLocked.Unbarred;
			doorStats.isChangedFromDefault = true;
			doorStats.RefreshNavLink();
		}
		StartCoroutine(DelayedOpen());
	}

	[IteratorStateMachine(typeof(_003CDelayedOpen_003Ed__31))]
	private IEnumerator DelayedOpen()
	{
		// Длительность [0x181DAFC6C] не разрешена; принята 0.5f.
		yield return new WaitForSeconds(0.5f);
		OpenDoor(null);
	}

	public void OpenDoor(Transform user = null)
	{
		if (isOpen)
		{
			if (!staysOpen)
			{
				if (doorAnim != null)
				{
					doorAnim.enabled = true;
					doorAnim.SetTrigger("open");
					isOpen = false;
					animDisablePending = false;
					SetDoorColliders(true);
				}
				else StartClose();
			}
			return;
		}
		isOpen = true;
		UnityEngine.Debug.Log($"[Doors] '{name}' OPEN");
		if (silverLocks != null) silverLocks.SetActive(false);
		if (goldLocks != null) goldLocks.SetActive(false);
		if (bar != null) bar.SetActive(false);
		SetDoorColliders(false);
		if (doorAnim == null)
		{
			FireAnim(new[] { "Open", "OpenDoor", "Opening", "IsOpen" }, true);
		}
		else if (user != null ? IsInFront(user) : IsPlayerInFront())
		{
			StartOpenFront();
		}
		else
		{
			StartOpenBack();
		}
		var qo = GetComponent<QuestObject>();
		if (qo != null)
		{
			qo.CallUsed();
		}
	}

	private void ResetDoor()
	{
	StopAllCoroutines();
	isAnimating = false;
	animDisablePending = false;
	if (doorAnim != null)
	{
		doorAnim.enabled = true;
		doorAnim.Play("Closed");
	}
	}

	private bool IsInFront(Transform t)
	{
		if (lookTarget == null) return true;
		if (t == null) return true;
		// Порог [0x181DAFCC0] не разрешён; принят 0.
		return Vector3.Dot(t.position - lookTarget.position, lookTarget.forward) < 90f;
	}

	private bool IsPlayerInFront()
	{
		var dm = DelusionManager.Instance;
		if (dm == null) return false;
		var player = dm.GetPlayer(false);
		if (player == null) return false;
		return IsInFront(player.transform);
	}

	private void StartOpenFront()
	{
	animDisablePending = false;
	if (doorAnim == null) return;
	doorAnim.enabled = true;
	doorAnim.SetTrigger("open");
	doorAnim.Play("openingFront");
	isAnimating = true;
	}

	private void StartOpenBack()
	{
	animDisablePending = false;
	if (doorAnim == null) return;
	doorAnim.enabled = true;
	doorAnim.SetTrigger("open");
	doorAnim.Play("openingBack");
	isAnimating = true;
	}

	private void StartClose()
	{
		isOpen = false;
		UnityEngine.Debug.Log($"[Doors] '{name}' CLOSE");
		SetDoorColliders(true);
		FireAnim(new[] { "Close", "Closed", "CloseDoor", "IsOpen" }, false);
	}

	public void DoorClosed()
	{
		isOpen = false;
		SetDoorColliders(true);
	}

	public bool IsClosed()
	{
		return !isOpen;
	}

	public void DoorOpenFront()
	{
	isAnimating = false;
	isOpen = true;
	}

	public void DoorOpenBack()
	{
	isAnimating = false;
	isOpen = true;
	}

	object ISaveable.CaptureState()
	{
	if (doorStats != null) return doorStats.isLocked;
	UnityEngine.Debug.LogWarning("[DOOR] Door " + gameObject.name + " is messed up", gameObject);
	return default(DoorsDelusionStats.IsLocked);
	}

	void ISaveable.RestoreState(object state)
	{
	if (doorStats == null) return;
	doorStats.isLocked = (DoorsDelusionStats.IsLocked)state;
	CalculateLock();
	}

	private void EnableAnimator()
	{
	animDisablePending = false;
	if (doorAnim != null) doorAnim.enabled = true;
	}

	private void AnimIdleStateListener_IdleStateEntered(Animator arg1, AnimatorStateInfo arg2, int arg3)
	{
	animDisablePending = true;
	StartCoroutine(DisableAnimAfterDelay());
	}

	[IteratorStateMachine(typeof(_003CDisableAnimAfterDelay_003Ed__47))]
	private IEnumerator DisableAnimAfterDelay()
	{
	if (CheckIsAnimating()) yield return new WaitForSeconds(1f);
	if (!animDisablePending) yield break;
	animDisablePending = false;
	if (doorAnim != null) doorAnim.enabled = false;
	}
}
