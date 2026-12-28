using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlantPickup : UsableBase, ISaveable
{
	public enum ToggleGraphicsType
	{
		ToggleOnUse = 0,
		ToggleAfterAnim = 1,
		None = 2
	}

	[CompilerGenerated]
	private sealed class _003CDelayedRespawn_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CDelayedRespawn_003Ed__28(int _003C_003E1__state)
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

	[Header("Respawn Timer")]
	public RespawnTimer respawn;

	public bool canRespawn;

	public int maxDaysUntilRespawn;

	[Header("Force look target. Cancelled by anim complete.")]
	public Transform lookTarget;

	[Header("Variables")]
	public AudioClip itemPickupSound;

	public ItemInstance itemInstance;

	public Animator plantAnim;

	public GameObject itemModel;

	public GameObject[] flowerGraphics;

	public GameObject[] inactiveGraphics;

	public ToggleGraphicsType toggleGraphicsType;

	public bool isAdding;

	[Header("Passive Creatures")]
	public bool isCreature;

	private bool hasBeenInitialized;

	// Порт (batch80): собираемое растение — StoreItem в инвентарь, респавн по дням/отдыху.
	private bool m_subscribed;
	private bool m_picked;

	private void SubscribeDayNight()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && !m_subscribed)
		{
			dn.DayPassed += DayPassed;
			dn.OnRest += PlayerRest;
			m_subscribed = true;
		}
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		hasBeenInitialized = true;
		SubscribeDayNight();
		if (itemModel != null && !itemModel.activeSelf)
		{
			m_picked = true;
		}
	}

	private void OnEnable()
	{
		SubscribeDayNight();
		// ISIL: пока объект был выключен, срок мог пройти.
		CheckRespawn();
	}

	private void OnDisable()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribed)
		{
			dn.DayPassed -= DayPassed;
			dn.OnRest -= PlayerRest;
			m_subscribed = false;
		}
	}

	private void Update()
	{
	}

	private void PlayerRest()
	{
		CheckRespawn();
	}

	private void DayPassed()
	{
		if (respawn != null)
		{
			respawn.ReduceDaysUntilSpawn();
		}
		CheckRespawn();
	}

	public override void PlayerUse()
	{
		PickPlant();
	}

	public override void ActivateObject()
	{
		PickPlant();
	}

	private void PlantAlredyPicked()
	{
	UnityEngine.Debug.Log("item respawn time left: " + respawn.respawnTimer.ToString());
	var sprite = DelusionItemDatabase.Instance.ReturnSprite("IconAlchemy");
	string text;
	if (isCreature) text = DelusionTextFiles.Instance.GetText("NOTE_CREATURE_EMPTY");
	else text = DelusionTextFiles.Instance.GetText("NOTE_HERB_PICKED");
	DelusionNote.Instance.StartNewNote(sprite, text, false);
	}

	private void PickPlant()
	{
		if (isAdding)
		{
			return;
		}
		if (m_picked || (itemModel != null && !itemModel.activeSelf))
		{
			PlantAlredyPicked();
			return;
		}
		if (lookTarget != null)
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.PlayerForcedLook(lookTarget);
			}
		}
		if (plantAnim != null && plantAnim.runtimeAnimatorController != null)
		{
			foreach (var p in plantAnim.parameters)
			{
				if (p.name == "Pick" && p.type == AnimatorControllerParameterType.Trigger)
				{
					plantAnim.SetTrigger("Pick");
					break;
				}
			}
		}
		StoreItem();
	}

	private void StoreItem()
	{
		if (itemInstance == null || itemInstance.item == null)
		{
			UnityEngine.Debug.LogWarning($"[PlantPickup] '{name}': no itemInstance assigned");
			return;
		}
		isAdding = true;
		var inv = DelusionInventory.Instance;
		bool stored = false;
		if (itemInstance.instantUse != ItemInstance.InstantUse.None)
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null && !string.IsNullOrEmpty(itemInstance.itemInstanceID))
			{
				int current;
				save.Facts.GetFact(itemInstance.itemInstanceID, out current);
				save.Facts.SetFact(itemInstance.itemInstanceID, current + itemInstance.amount);
				save.TriggerFactEvent();
			}
			UnityEngine.Debug.Log($"[PlantPickup] instant use '{itemInstance.itemInstanceID}' x{itemInstance.amount}");
			stored = true;
		}
		else if (inv != null)
		{
			stored = inv.StoreItem(itemInstance, ItemPopupMode.PopupIfNew, 0, true);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[PlantPickup] StoreItem: no DelusionInventory instance");
		}
		if (!stored)
		{
			isAdding = false;
			return;
		}
		if (itemPickupSound != null)
		{
			var audio = DelusionAudio.Instance;
			if (audio != null) audio.PlayAudio(itemPickupSound);
			else UnityEngine.AudioSource.PlayClipAtPoint(itemPickupSound, transform.position);
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		m_picked = true;
		if (respawn != null)
		{
			respawn.ToggleActivate(false);
			respawn.OverrideDaysUntilSpawn(maxDaysUntilRespawn);
		}
		if (toggleGraphicsType == ToggleGraphicsType.ToggleOnUse)
		{
			ApplyPickedGraphics();
		}
		else if (toggleGraphicsType == ToggleGraphicsType.None)
		{
			NullifyItem();
		}
		isAdding = false;
	}

	private void ApplyPickedGraphics()
	{
		if (flowerGraphics != null)
		{
			foreach (var go in flowerGraphics)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (inactiveGraphics != null)
		{
			foreach (var go in inactiveGraphics)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (itemModel != null && toggleGraphicsType == ToggleGraphicsType.ToggleOnUse)
		{
			// Модель оставляем (inactive-графика её заменяет визуально).
		}
	}

	public void CheckRespawn()
	{
		if (!canRespawn || respawn == null || respawn.IsActive())
		{
			return;
		}
		if (respawn.CheckIfDaysPassed(maxDaysUntilRespawn))
		{
			RespawnItem();
		}
	}

	private void RespawnItem()
	{
		m_picked = false;
		if (itemModel != null)
		{
			itemModel.SetActive(true);
		}
		if (flowerGraphics != null)
		{
			foreach (var go in flowerGraphics)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (inactiveGraphics != null)
		{
			foreach (var go in inactiveGraphics)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (respawn != null)
		{
			respawn.ToggleActivate(true);
			respawn.OverrideDaysUntilSpawn(0);
		}
		UnityEngine.Debug.Log($"[PlantPickup] respawned '{name}'");
	}

	[IteratorStateMachine(typeof(_003CDelayedRespawn_003Ed__28))]
	private IEnumerator DelayedRespawn()
	{
	yield return null;
	}

	private void NullifyItem()
	{
		m_picked = true;
		if (respawn != null) respawn.ToggleActivate(false);
		if (itemModel != null)
		{
			itemModel.SetActive(false);
		}
	}

	public void AnimComplete()
	{
		if (toggleGraphicsType == ToggleGraphicsType.ToggleAfterAnim && m_picked)
		{
			ApplyPickedGraphics();
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.CancelPlayerForcedLook();
		}
	}

	object ISaveable.CaptureState()
	{
	if (respawn != null && respawn.CheckDefaultChanged()) return respawn;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is RespawnTimer restored) respawn = restored;
	if (respawn != null && !respawn.IsActive()) NullifyItem();
	}
}
