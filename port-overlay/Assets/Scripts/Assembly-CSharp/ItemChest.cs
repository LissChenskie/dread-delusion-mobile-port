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
	if (saveData.IsActive()) StartCoroutine(NullifyChest(true));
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
	chestAnim.enabled = true;
	chestAnim.SetBool("isOpen", true);
	lockStats.isLocked = false;
	saveData.ToggleActivate(true);
	if (trigger != null) trigger.enabled = false;
	foreach (var go in chestEffects) go.SetActive(false);
	if (!instant)
	{
		yield return new UnityEngine.WaitForSeconds(3f);
	}
	else
	{
		chestAnim.SetTrigger("instantOpen");
		chestAnim.Update(0.3f);
	}
	chestAnim.enabled = false;
	}

	public override void PlayerUse()
	{
	if (saveData.IsActive()) return;
	if (isOpening) return;
	if (!lockStats.isLocked)
	{
		StopAllCoroutines();
		StartCoroutine(OpenChest());
		return;
	}
	StartUnlock();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void StartUnlock()
	{
	var dice = DelusionDiceRoll.Instance;
	if (!dice.StartLockpickRoll(lockStats.skillDifficulty)) return;
	StopAllCoroutines();
	DelusionManager.Instance.PlayerForcedLook(lookTarget);
	dice.OnDiceRollComplete.AddListener(OnRollComplete);
	}

	private void OnRollComplete(bool isSuccess)
	{
	DelusionDiceRoll.Instance.OnDiceRollComplete.RemoveAllListeners();
	StopAllCoroutines();
	if (!isSuccess)
	{
		DelusionManager.Instance.CancelPlayerForcedLook();
		return;
	}
	StartCoroutine(OpenChest());
	}


	private void CollectItem()
	{
	}

	[IteratorStateMachine(typeof(_003COpenChest_003Ed__20))]
	private IEnumerator OpenChest()
	{
	UnityEngine.Debug.Log("OpenChest!");
	chestAnim.enabled = true;
	isOpening = true;
	if (!longOpenAnim)
	{
		chestAnim.SetTrigger("openShortTrig");
		chestOpenTime = 2.2f;
	}
	else
	{
		chestAnim.SetTrigger("openLongTrig");
		chestOpenTime = 2.5f;
	}
	chestAnim.SetBool("isOpen", true);
	chestOpenSound.PlayDelayed(0f);
	DelusionManager.Instance.UpdateState(DelusionManager.GameState.SPEECH);
	DelusionManager.Instance.PlayerForcedLook(lookTarget);
	yield return new UnityEngine.WaitForSecondsRealtime(chestOpenTime);
	DelusionManager.Instance.CancelPlayerForcedLook();
	DelusionManager.Instance.UpdateState(DelusionManager.GameState.RUNNING);
	QuestObjectRef.CallUsed();
	UnityEngine.Debug.Log("CollectItem!");
	if (!isAdding)
	{
		isAdding = true;
		int index = UnityEngine.Random.Range(0, randomItemInstances.Length);
		if (index < randomItemInstances.Length)
		{
			if (DelusionInventory.Instance.StoreItem(randomItemInstances[index], ItemPopupMode.ForcePopup, 0))
			{
				StartCoroutine(NullifyChest(false));
			}
		}
		isAdding = false;
	}
	yield return new UnityEngine.WaitForSeconds(0.2f);
	chestAnim.enabled = false;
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
