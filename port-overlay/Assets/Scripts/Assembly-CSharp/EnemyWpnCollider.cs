using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnemyWpnCollider : MonoBehaviour
{
	public enum weaponSoundEffect
	{
		Blunt = 0,
		Sword = 1
	}

	[CompilerGenerated]
	private sealed class _003CDisableAfterTime_003Ed__16 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EnemyWpnCollider _003C_003E4__this;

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
		public _003CDisableAfterTime_003Ed__16(int _003C_003E1__state)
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

	public EnemyController myController;

	private MeshCollider col;

	public int staggerLevel;

	public int damage;

	public float disableTimer;

	public List<GameObject> objectsHit;

	public float chanceOfPoisonDecimal;

	public int poisonTimer;

	public Transform handCheckTransform;

	public weaponSoundEffect wpnSFX;

	private bool isObstructed;

	private static int handCheckMask;

	// Порт (batch51): хитбокс оружия врага — урон игроку по триггеру, список уже задетых за взмах.
	private void Start()
	{
		col = GetComponent<MeshCollider>();
		if (objectsHit == null)
		{
			objectsHit = new List<GameObject>();
		}
		if (myController == null)
		{
			myController = GetComponentInParent<EnemyController>();
		}
	}

	private void OnEnable()
	{
	StopAllCoroutines();
	StartCoroutine(DisableAfterTime());
	ClearHitList();
	}

	public void ClearHitList()
	{
		if (objectsHit == null)
		{
			objectsHit = new List<GameObject>();
		}
		else
		{
			objectsHit.Clear();
		}
	}

	[IteratorStateMachine(typeof(_003CDisableAfterTime_003Ed__16))]
	private IEnumerator DisableAfterTime()
	{
	yield return new UnityEngine.WaitForSeconds(disableTimer);
	gameObject.SetActive(false);
	}

	public bool RandomPoisonChance()
	{
		return chanceOfPoisonDecimal > 0f && UnityEngine.Random.value < chanceOfPoisonDecimal;
	}

	private void OnCollisionEnter(Collision collision)
	{
		// Оружие работает триггерами; коллизии мира игнорируем.
	}

	private void FixedUpdate()
	{
		if (handCheckTransform == null)
		{
			return;
		}
		int mask = handCheckMask != 0 ? handCheckMask : ~0;
		isObstructed = Physics.CheckSphere(handCheckTransform.position, 0.25f, mask, QueryTriggerInteraction.Collide);
	}

	private void OnTriggerEnter(Collider other)
	{
		CalculateHit(other);
	}

	private void OnTriggerStay(Collider other)
	{
		CalculateHit(other);
	}

	private void CalculateHit(Collider other)
	{
	if (objectsHit == null) objectsHit = new List<GameObject>();
	if (other.CompareTag("PlayerDamage") && !objectsHit.Contains(other.gameObject)) PlayerHit(other);
	if (other.CompareTag("Combatant") && !objectsHit.Contains(other.gameObject)) EnemyHit(other);
	if (!objectsHit.Contains(other.gameObject)) objectsHit.Add(other.gameObject);
	}

	private void PlayerHit(Collider other)
	{
		// ISIL: не враждебный игроку боец его не ранит (кроме случая маскировки под его фракцию).
		if (myController != null && myController.IsHostileToPlayer() != EnemyController.HostileType.Aggressive)
		{
			var regions = DelusionRegions.Instance;
			if (regions == null || !regions.PlayerIsDisguisedAsFaction(myController.myFaction)) return;
		}
		// ISIL: блок и парирование действуют только на врага в поле зрения.
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.IsBlocking && !weapons.CheckEnemyInView(myController != null ? myController.gameObject : gameObject))
		{
			DamagePlayer(damage, false);
			return;
		}
		TryPlayerBlock();
	}

	private void TryPlayerBlock()
	{
	var weapons = DelusionPlayerWeapons.Instance;
	if (weapons == null) return;
	if (weapons.CheckCanParry())
	{
		if (weapons.TryBlockEnemy(true))
		{
			var note = DelusionNote.Instance;
			if (note != null) note.ConsoleLine("[PARRY] Success");
			if (myController != null) myController.AttackParried();
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.ParriedEnemy();
		}
		else DamagePlayer(damage, false);
		return;
	}
	if (weapons.TryBlockEnemy(false))
	{
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("[BLOCK] Success");
		DamagePlayer(weapons.ReduceBlockDamage(damage), true);
	}
	else DamagePlayer(damage, false);
	}

	private void DamagePlayer(int newDamage, bool isBlocked)
	{
	var ds = DelusionStats.Instance;
	if (ds != null) ds.TakeDamage(newDamage, !isBlocked, true, false);
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(wpnSFX == weaponSoundEffect.Sword ? audio.swordFleshHits : audio.bluntFleshHits);
	if (chanceOfPoisonDecimal > 0f && UnityEngine.Random.value < chanceOfPoisonDecimal && !isBlocked)
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && !buffs.CheckItemBuffs("ringPoisonResist") && buffs.buffData != null) buffs.buffData.ApplyPoison(1, poisonTimer, false);
	}
	}

	private void OnDrawGizmos()
	{
	}

	private void EnemyHit(Collider other)
	{
	if (other == null) return;
	var trigger = other.gameObject.GetComponent<EnemyDamageTrigger>();
	if (trigger == null)
	{
		UnityEngine.Debug.LogError("[ERROR - missing component] EnemyWpnCollider '" + name + "' hit the object '" + other.name + "', which has the 'combatant' tag but doesn't have the required EnemyDamageTrigger component attached.");
		return;
	}
	if (trigger.myController == null || myController == null || myController.myDetector == null) return;
	if (!myController.myDetector.CheckControllerIsEnemy(trigger.myController)) return;
	if (trigger.myController == myController) return;
	int poison = RandomPoisonChance() ? poisonTimer : 0;
	// myFaction==1 в оригинале передаётся как isPlayer (sete по полю 0x8C).
	trigger.ApplyDamage(damage, poison, 0, 0, 0f, true, myController.myFaction == (Factions)1, myController, staggerLevel);
	}
}
