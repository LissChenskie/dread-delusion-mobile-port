using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(LockStats))]
public class ItemChest : UsableBase, ISaveable
{
	[CompilerGenerated]
	private sealed class _003CNullifyChest_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ItemChest _003C_003E4__this;

		public bool instant;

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
		public _003CNullifyChest_003Ed__15(int _003C_003E1__state)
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
	private sealed class _003COpenChest_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ItemChest _003C_003E4__this;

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
		public _003COpenChest_003Ed__20(int _003C_003E1__state)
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

	[Header("Will randomly select one item.")]
	public ItemInstance[] randomItemInstances;

	public bool longOpenAnim;

	[Header("locked?")]
	public LockStats lockStats;

	[Header("Assign:")]
	public AudioSource chestOpenSound;

	public Animator chestAnim;

	public Transform lookTarget;

	private BoxCollider trigger;

	private GameObject player;

	public GameObject[] chestEffects;

	private bool isOpening;

	private float chestOpenTime;

	private bool isAdding;

	private const float CHEST_OPEN_TIME = 3f;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch86): сундук — замок по пику, открытие, выдача randomItemInstances один раз.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (trigger == null)
		{
			trigger = GetComponent<BoxCollider>();
		}
		if (saveData.IsActive())
		{
			NullifyChestInstant();
		}
	}

	private void OnEnable()
	{
	}

	private void NullifyChestInstant()
	{
	if (chestAnim != null)
	{
		chestAnim.enabled = true;
		chestAnim.SetBool("isOpen", true);
	}
	if (saveData != null) saveData.ToggleActivate(true);
	if (trigger != null) trigger.enabled = false;
	if (chestEffects != null)
	{
		foreach (var go in chestEffects)
		{
			if (go != null) go.SetActive(false);
		}
	}
	}

	[IteratorStateMachine(typeof(_003CNullifyChest_003Ed__15))]
	private IEnumerator NullifyChest(bool instant)
	{
		return null;
	}

	public override void PlayerUse()
	{
		if (isOpening)
		{
			return;
		}
		if (saveData != null && saveData.IsActive())
		{
			UnityEngine.Debug.Log($"[ItemChest] '{name}' already looted");
			return;
		}
		if (lockStats != null && lockStats.isLocked)
		{
			StartUnlock();
			return;
		}
		StartOpenChest();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void StartUnlock()
	{
		var ds = DelusionStats.Instance;
		int lockpick = ds != null && ds.characterStats != null && ds.characterStats.lockpick != null ? ds.characterStats.lockpick.GetValue() : 0;
		int threshold = ds != null ? ds.CheckLoreManaNeeded(lockStats.skillDifficulty) : 10;
		bool success = lockpick * 2 >= threshold;
		OnRollComplete(success);
	}

	private void OnRollComplete(bool isSuccess)
	{
		if (isSuccess)
		{
			if (lockStats != null)
			{
				lockStats.isLocked = false;
			}
			StartOpenChest();
		}
		else
		{
			var note = DelusionNote.Instance;
			if (note != null)
			{
				note.StartSimpleNote(null, "LOCKPICK_FAIL", false);
			}
			UnityEngine.Debug.LogWarning($"[ItemChest] lockpick failed on '{name}'");
		}
	}

	private void StartOpenChest()
	{
		isOpening = true;
		chestOpenTime = longOpenAnim ? CHEST_OPEN_TIME * 1.5f : CHEST_OPEN_TIME;
		if (chestAnim != null && chestAnim.runtimeAnimatorController != null)
		{
			foreach (var p in chestAnim.parameters)
			{
				if (p.name == "Open" && p.type == AnimatorControllerParameterType.Trigger)
				{
					chestAnim.SetTrigger("Open");
					break;
				}
			}
		}
		if (chestOpenSound != null)
		{
			chestOpenSound.Play();
		}
		if (chestEffects != null)
		{
			foreach (var go in chestEffects)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (lookTarget != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.PlayerForcedLook(lookTarget);
			}
		}
		Invoke(nameof(CollectItem), chestOpenTime);
	}

	[IteratorStateMachine(typeof(_003COpenChest_003Ed__20))]
	private IEnumerator OpenChest()
	{
		return null;
	}

	private void CollectItem()
	{
		var inv = DelusionInventory.Instance;
		if (randomItemInstances != null)
		{
			foreach (var template in randomItemInstances)
			{
				if (template == null || template.item == null)
				{
					continue;
				}
				if (inv != null)
				{
					inv.StoreItem(template.CloneItem(), ItemPopupMode.PopupIfNew, template.amount, true);
				}
				else
				{
					UnityEngine.Debug.Log($"[ItemChest] collected '{template.ReturnItemName()}' x{template.amount} (no inventory instance)");
				}
			}
		}
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		if (trigger != null)
		{
			trigger.enabled = false;
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.CancelPlayerForcedLook();
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		isOpening = false;
		UnityEngine.Debug.Log($"[ItemChest] '{name}' looted");
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) StartCoroutine(NullifyChest(true));
	}
}
