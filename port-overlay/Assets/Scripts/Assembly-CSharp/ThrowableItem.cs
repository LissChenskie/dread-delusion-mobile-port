using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ThrowableItem : WeaponColliderBase
{
	[CompilerGenerated]
	private sealed class _003CDie_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ThrowableItem _003C_003E4__this;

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
		public _003CDie_003Ed__18(int _003C_003E1__state)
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
	private sealed class _003CPickup_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ThrowableItem _003C_003E4__this;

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
		public _003CPickup_003Ed__17(int _003C_003E1__state)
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
	private sealed class _003CWaitForAudio_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ThrowableItem _003C_003E4__this;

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
		public _003CWaitForAudio_003Ed__25(int _003C_003E1__state)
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

	public Rigidbody thisRigidBody;

	public AudioSource arrowSFX;

	public AudioClip explosionSfx;

	public GameObject explosionGfx;

	public WeaponCollider explosionCollider;

	public GameObject arrowGfx;

	public float timeToPickup;

	public float force;

	public float forcePerAgi;

	public float forcePerStr;

	public float forcePerCha;

	public float damagePerAgi;

	public float damagePerStr;

	public float damagePerCha;

	public EnemyController myController;

	// Порт (batch63): метательный предмет — баллистика Rigidbody, урон по владельцу, взрыв/подбор-таймер.
	private bool m_exploded;
	private float m_pickupTimer = -1f;

	public float ThrowForce()
	{
		float f = force > 0f ? force : 18f;
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null && weaponOwner == WeaponOwner.Player)
		{
			int str = ds.characterStats.might != null ? ds.characterStats.might.GetValue(true) : 0;
			int agi = ds.characterStats.agility != null ? ds.characterStats.agility.GetValue() : 0;
			int cha = ds.characterStats.persona != null ? ds.characterStats.persona.GetValue(true) : 0;
			f += forcePerStr * str + forcePerAgi * agi + forcePerCha * cha;
		}
		return f;
	}

	private void Start()
	{
		if (thisRigidBody == null)
		{
			thisRigidBody = GetComponent<Rigidbody>();
		}
		EnablePhysics(true);
	}

	private void Update()
	{
		if (m_pickupTimer > 0f)
		{
			m_pickupTimer -= Time.unscaledDeltaTime;
			if (m_pickupTimer <= 0f)
			{
				DieNow();
			}
		}
	}

	public void EnablePhysics(bool isEnabled)
	{
		if (thisRigidBody == null)
		{
			thisRigidBody = GetComponent<Rigidbody>();
		}
		if (thisRigidBody != null)
		{
			thisRigidBody.isKinematic = !isEnabled;
			if (!isEnabled)
			{
				thisRigidBody.velocity = Vector3.zero;
				thisRigidBody.angularVelocity = Vector3.zero;
			}
		}
	}

	[IteratorStateMachine(typeof(_003CPickup_003Ed__17))]
	private IEnumerator Pickup()
	{
	yield return new WaitForSeconds(timeToPickup);
	var child0 = transform.GetChild(0).gameObject;
	if (child0 != null) child0.SetActive(true);
	var child1 = transform.GetChild(1).gameObject;
	if (child1 != null) child1.SetActive(false);
	var col = GetComponent<Collider>();
	if (col != null) col.enabled = false;
	}

	[IteratorStateMachine(typeof(_003CDie_003Ed__18))]
	private IEnumerator Die()
	{
	// Выдержка [0x181DAFCA0] не разрешена; принята 0.5f.
	yield return new WaitForSeconds(0.5f);
	UnityEngine.Object.Destroy(gameObject);
	}

	private void DieNow()
	{
		EnablePhysics(false);
		gameObject.SetActive(false);
		m_exploded = false;
		m_pickupTimer = -1f;
	}

	public void ArrowHit(GameObject objectHit)
	{
		if (explosionCollider != null)
		{
			Explode();
			return;
		}
		EnablePhysics(false);
		if (timeToPickup > 0f)
		{
			m_pickupTimer = timeToPickup;
		}
		if (arrowSFX != null)
		{
			arrowSFX.Play();
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision != null && collision.collider != null)
		{
			RouteHit(collision.collider);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		RouteHit(other);
	}

	private void RouteHit(Collider other)
	{
		if (other == null)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (isPlayer)
		{
			if (weaponOwner == WeaponOwner.Player)
			{
				return;
			}
			PlayerDamage(other);
		}
		else if (other.GetComponentInParent<EnemyStats>() != null)
		{
			EnemyHit(other);
		}
		else if (other.gameObject.name.IndexOf("Dummy", System.StringComparison.OrdinalIgnoreCase) >= 0)
		{
			CombatDummy(other);
		}
		else if (other.gameObject.name.IndexOf("Smash", System.StringComparison.OrdinalIgnoreCase) >= 0)
		{
			SmashableHit(other);
		}
		ArrowHit(other.gameObject);
	}

	private void CombatDummy(Collider other)
	{
	var dummy = other.gameObject.GetComponent<CombatDummy>();
	if (dummy != null)
	{
		dummy.ApplyDamage(damage);
		if (weaponOwner == WeaponOwner.Player)
		{
			DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.weaponClash);
		}
	}
	}

	private void Explode()
	{
		if (m_exploded)
		{
			return;
		}
		m_exploded = true;
		EnablePhysics(false);
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(true);
		}
		if (arrowGfx != null)
		{
			arrowGfx.SetActive(false);
		}
		if (explosionCollider != null)
		{
			explosionCollider.ClearHitList();
			var col = explosionCollider.GetComponent<Collider>();
			if (col != null)
			{
				col.enabled = true;
			}
		}
		if (arrowSFX != null && explosionSfx != null)
		{
			arrowSFX.PlayOneShot(explosionSfx);
		}
		Invoke(nameof(ExplosionAnimComplete), 0.6f);
	}

	public void ExplosionAnimComplete()
	{
		DieNow();
	}

	[IteratorStateMachine(typeof(_003CWaitForAudio_003Ed__25))]
	private IEnumerator WaitForAudio()
	{
	yield return new WaitForSeconds(explosionSfx != null ? explosionSfx.length : 0f);
	if (explosionGfx != null) explosionGfx.SetActive(false);
	UnityEngine.Object.Destroy(gameObject);
	}

	private void EnemyHit(Collider other)
	{
		if (weaponOwner == WeaponOwner.Enemy && !friendlyFire)
		{
			return;
		}
		var stats = other.GetComponentInParent<EnemyStats>();
		if (stats == null)
		{
			return;
		}
		bool byPlayer = weaponOwner == WeaponOwner.Player || weaponOwner == WeaponOwner.Ally;
		stats.EnemyTakesDamage(Mathf.RoundToInt(Damage()), 0f, true, byPlayer, myController, staggerLevel);
		if (poisonTimer > 0) stats.ApplyPoison(poisonTimer);
		if (burnTimer > 0) stats.ApplyBurn(burnTimer);
		if (charmPower > 0) stats.ApplyCharm(charmPower);
	}

	private float Damage()
	{
		float dmg = damage;
		if (weaponOwner == WeaponOwner.Player)
		{
			var ds = DelusionStats.Instance;
			if (ds != null && ds.characterStats != null)
			{
				int str = ds.characterStats.might != null ? ds.characterStats.might.GetValue(true) : 0;
				int agi = ds.characterStats.agility != null ? ds.characterStats.agility.GetValue() : 0;
				int cha = ds.characterStats.persona != null ? ds.characterStats.persona.GetValue(true) : 0;
				dmg += damagePerStr * str + damagePerAgi * agi + damagePerCha * cha;
			}
		}
		else if (myController != null)
		{
			var stats = myController.GetComponent<EnemyStats>();
			if (stats != null && stats.enemyDamage > 0)
			{
				dmg = stats.enemyDamage;
			}
		}
		return Mathf.Max(1f, dmg);
	}

	private void SmashableHit(Collider other)
	{
	other.transform.SendMessage("Smash");
	Destroy(gameObject);
	}

	private void PlayerDamage(Collider other)
	{
		if (weaponOwner != WeaponOwner.Enemy && weaponOwner != WeaponOwner.Explosion)
		{
			return;
		}
		TryParry();
		int dmg = Mathf.RoundToInt(Damage());
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.TryBlockEnemy(false))
		{
			int reduced = weapons.ReduceBlockDamage(dmg);
			if (reduced <= 0)
			{
				return;
			}
			dmg = reduced;
		}
		var shield = DelusionPlayerSpell.Instance;
		if (shield != null && shield.spellShieldActive)
		{
			dmg = Mathf.Max(1, dmg / 2);
		}
		PortBootstrap.DamagePlayer(dmg);
	}

	private void TryParry()
	{
	var weapons = DelusionPlayerWeapons.Instance;
	if (weapons != null && weapons.TryBlockEnemy(true))
	{
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("[PARRY] Success");
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.ParriedEnemy();
		return;
	}
	var ds = DelusionStats.Instance;
	if (ds != null) ds.TakeDamage(damage, true, true, false);
	UnityEngine.Object.Destroy(gameObject);
	}

	private void HitCombatDummy(Collider other)
	{
		CombatDummy(other);
	}
}
