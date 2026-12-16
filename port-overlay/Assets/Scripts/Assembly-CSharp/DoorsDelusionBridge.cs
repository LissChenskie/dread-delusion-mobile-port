using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DoorsDelusionBridge : UsableBase, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CDelayedOpen_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DoorsDelusionBridge _003C_003E4__this;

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
		public _003CDelayedOpen_003Ed__20(int _003C_003E1__state)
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

	public Animator doorAnim;

	public GameObject silverLocks;

	public GameObject goldLocks;

	public GameObject itemLock;

	public AudioSource doorAudio;

	[Header("Looktarget determines the FORWARD pos")]
	public Transform lookTarget;

	[Header("Bridge Specific")]
	public GameObject EnemyNavMeshObj;

	public GameObject EnemyNavMeshObstacle;

	// Порт (batch85): мостовая дверь — замок по предмету/пику, навмеш-путь врагов при открытии.
	private bool m_unlockedByItem;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		CalculateLock();
		if (doorStats != null && doorStats.isLocked == DoorsDelusionStats.IsLocked.Unlocked)
		{
			OpenInstant();
		}
	}

	public override void PlayerUse()
	{
		if (CheckIsAnimating())
		{
			return;
		}
		if (isOpen)
		{
			return;
		}
		if (doorStats != null && (doorStats.isLocked == DoorsDelusionStats.IsLocked.Locked || doorStats.isLocked == DoorsDelusionStats.IsLocked.needItem))
		{
			TryUseItem();
			if (m_unlockedByItem)
			{
				UnlockDoor();
				return;
			}
			StartUnlock();
			return;
		}
		OpenDoor();
	}

	private bool CheckIsAnimating()
	{
		return isAnimating;
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	public void UnlockDoor()
	{
		if (doorStats != null)
		{
			doorStats.ToggleLock(DoorsDelusionStats.IsLocked.Unlocked);
		}
		CalculateLock();
		OpenDoor();
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
	}

	private void CalculateLock()
	{
		bool locked = doorStats != null && (doorStats.isLocked == DoorsDelusionStats.IsLocked.Locked || doorStats.isLocked == DoorsDelusionStats.IsLocked.needItem);
		SetLockObject(silverLocks, locked);
		SetLockObject(goldLocks, locked && doorStats != null && !string.IsNullOrEmpty(doorStats.itemNeededID));
		SetLockObject(itemLock, locked && doorStats != null && !string.IsNullOrEmpty(doorStats.itemNeededID));
		if (EnemyNavMeshObstacle != null)
		{
			var obstacle = EnemyNavMeshObstacle.GetComponent<UnityEngine.AI.NavMeshObstacle>();
			if (obstacle != null)
			{
				obstacle.enabled = locked;
			}
		}
	}

	private void SetLockObject(GameObject lockObj, bool isActive)
	{
		if (lockObj != null)
		{
			lockObj.SetActive(isActive);
		}
	}

	private void TryUseItem()
	{
		m_unlockedByItem = false;
		if (doorStats == null || string.IsNullOrEmpty(doorStats.itemNeededID))
		{
			return;
		}
		var inv = DelusionInventory.Instance;
		if (inv == null)
		{
			return;
		}
		var owned = doorStats.usesRarity
			? inv.GetItemFromInventory(doorStats.itemNeededID, doorStats.itemNeededRarity)
			: inv.GetItemFromInvAnyRarity(doorStats.itemNeededID);
		if (owned == null)
		{
			return;
		}
		if (doorStats.destroyItemOnUse)
		{
			inv.RemoveItem(owned, 1, false);
		}
		m_unlockedByItem = true;
	}

	private void StartUnlock()
	{
		var ds = DelusionStats.Instance;
		int lockpick = ds != null && ds.characterStats != null && ds.characterStats.lockpick != null ? ds.characterStats.lockpick.GetValue() : 0;
		int threshold = ds != null && doorStats != null ? ds.CheckLoreManaNeeded(doorStats.skillDifficulty) : 10;
		bool success = lockpick * 2 >= threshold;
		OnRollComplete(success);
	}

	private void OnRollComplete(bool isSuccess)
	{
		if (isSuccess)
		{
			UnlockDoor();
		}
		else
		{
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.StartSimpleNote(null, "LOCKPICK_FAIL", false);
			}
			UnityEngine.Debug.LogWarning($"[DoorsDelusionBridge] lockpick failed on '{name}'");
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedOpen_003Ed__20))]
	private IEnumerator DelayedOpen()
	{
	yield return new UnityEngine.WaitForSeconds(0.1f);
	OpenDoor();
	}

	private void OpenDoor()
	{
		StartOpen();
	}

	private void StartOpen()
	{
		if (isAnimating || isOpen)
		{
			return;
		}
		isAnimating = true;
		if (doorAnim != null)
		{
			doorAnim.enabled = true;
			if (doorAnim.runtimeAnimatorController != null)
			{
				foreach (var p in doorAnim.parameters)
				{
					if (p.name == "Open" && p.type == AnimatorControllerParameterType.Trigger)
					{
						doorAnim.SetTrigger("Open");
						break;
					}
				}
			}
		}
		if (doorAudio != null)
		{
			doorAudio.Play();
		}
		if (lookTarget != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.PlayerForcedLook(lookTarget);
			}
		}
		DoorOpen();
	}

	private void OpenInstant()
	{
		isOpen = true;
		isAnimating = false;
		CalculateLock();
		if (EnemyNavMeshObj != null)
		{
			EnemyNavMeshObj.SetActive(true);
		}
		if (EnemyNavMeshObstacle != null)
		{
			var obstacle = EnemyNavMeshObstacle.GetComponent<UnityEngine.AI.NavMeshObstacle>();
			if (obstacle != null) obstacle.enabled = false;
		}
	}

	public void DoorClosed()
	{
		isAnimating = false;
		isOpen = false;
		CalculateLock();
	}

	public void DoorOpen()
	{
		isAnimating = false;
		isOpen = true;
		CalculateLock();
		if (EnemyNavMeshObj != null)
		{
			EnemyNavMeshObj.SetActive(true);
		}
		if (EnemyNavMeshObstacle != null)
		{
			var obstacle = EnemyNavMeshObstacle.GetComponent<UnityEngine.AI.NavMeshObstacle>();
			if (obstacle != null) obstacle.enabled = false;
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.CancelPlayerForcedLook();
		}
	}

	object ISaveable.CaptureState()
	{
	if (doorStats != null) return doorStats.isLocked;
	UnityEngine.Debug.LogWarning("DOOR " + gameObject.name + " is messed up", gameObject);
	return default(DoorsDelusionStats.IsLocked);
	}

	void ISaveable.RestoreState(object state)
	{
	if (doorStats == null) return;
	doorStats.isLocked = (DoorsDelusionStats.IsLocked)state;
	CalculateLock();
	if (doorStats.isLocked == DoorsDelusionStats.IsLocked.Unlocked)
	{
		doorAnim.SetBool("open", true);
		doorAnim.Play("open");
		isAnimating = false;
		isOpen = true;
		EnemyNavMeshObstacle.SetActive(false);
	}
	}
}
