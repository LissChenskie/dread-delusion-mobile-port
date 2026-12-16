using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(LockStats))]
public class Trap : UsableBase
{
	[CompilerGenerated]
	private sealed class _003CDelayedDamage_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Trap _003C_003E4__this;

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
		public _003CDelayedDamage_003Ed__16(int _003C_003E1__state)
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

	[Header("Trap Stats")]
	public float damageDelayTime;

	public int trapDamage;

	[Header("Trap Variables")]
	public bool isReady;

	public LockStats lockStats;

	public Animator trapAnim;

	public GameObject weaponCollider;

	private EnemyWpnCollider wpnColliderScript;

	public Transform lookTarget;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				if (weaponCollider != null)
				{
					wpnColliderScript = weaponCollider.GetComponent<EnemyWpnCollider>();
					weaponCollider.SetActive(false);
				}
				isReady = true;
	}

	private void OnDisable()
	{
		DisableTrap();
	}

	public override void PlayerUse()
	{
		if (lockStats != null && lockStats.isLocked)
				{
					StartUnlock();
					return;
				}
				TriggerTrap();
	}

	private void StartUnlock()
	{
		var ds = DelusionStats.Instance;
				int lockpick = ds != null && ds.characterStats != null && ds.characterStats.lockpick != null ? ds.characterStats.lockpick.GetValue() : 0;
				int threshold = ds != null ? ds.CheckLoreManaNeeded(lockStats.skillDifficulty) : 10;
				OnRollComplete(lockpick * 2 >= threshold);
	}

	private void OnRollComplete(bool isSuccess)
	{
		if (isSuccess)
				{
					if (lockStats != null) lockStats.isLocked = false;
					TriggerTrap();
				}
				else
				{
					var note = DelusionNote.Instance;
					if (note != null) note.StartSimpleNote(null, "LOCKPICK_FAIL", false);
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void DisableTrap()
	{
		if (weaponCollider != null)
				{
					var col = weaponCollider.GetComponent<Collider>();
					if (col != null) col.enabled = false;
					weaponCollider.SetActive(false);
				}
				isReady = true;
	}

	internal void TriggerTrap()
	{
		if (!isReady)
				{
					return;
				}
				isReady = false;
				if (trapAnim != null && trapAnim.runtimeAnimatorController != null)
				{
					foreach (var p in trapAnim.parameters)
					{
						if (p.name == "Trigger" && p.type == AnimatorControllerParameterType.Trigger)
						{
							trapAnim.SetTrigger("Trigger");
							break;
						}
					}
				}
				if (weaponCollider != null)
				{
					weaponCollider.SetActive(true);
					if (wpnColliderScript == null) wpnColliderScript = weaponCollider.GetComponent<EnemyWpnCollider>();
					if (wpnColliderScript != null)
					{
						wpnColliderScript.damage = trapDamage;
						wpnColliderScript.ClearHitList();
					}
					var col = weaponCollider.GetComponent<Collider>();
					if (col != null) col.enabled = true;
				}
				if (lookTarget != null)
				{
					var dm = DelusionManager.Instance;
					if (dm != null) dm.PlayerForcedLook(lookTarget);
				}
				Invoke(nameof(TrapRetracted), damageDelayTime > 0f ? damageDelayTime : 1f);
				UnityEngine.Debug.Log($"[Trap] triggered '{name}' dmg={trapDamage}");
	}

	[IteratorStateMachine(typeof(_003CDelayedDamage_003Ed__16))]
	private IEnumerator DelayedDamage()
	{
	yield return new UnityEngine.WaitForSeconds(damageDelayTime);
	weaponCollider.SetActive(true);
	wpnColliderScript.damage = trapDamage;
	wpnColliderScript.ClearHitList();
	}

	public void TrapRetracted()
	{
		DisableTrap();
	}
}
