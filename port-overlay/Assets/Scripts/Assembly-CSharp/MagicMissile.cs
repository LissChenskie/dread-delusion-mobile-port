using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MagicMissile : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CWaitForAudio_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MagicMissile _003C_003E4__this;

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
		public _003CWaitForAudio_003Ed__33(int _003C_003E1__state)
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

	[Header("Scripts")]
	public ArrowCollider missileCollider;

	public WeaponCollider explosionCollider;

	public Rigidbody thisRigidBody;

	[Header("Stats")]
	public AudioSource missileSFX;

	public AudioClip exposionSFX;

	public float missileSpeed;

	private float missleDynamicSpeed;

	public float missileTurnSpeed;

	public float missileHomingLimit;

	public float missileSpeedup;

	public float finalSpeed;

	public bool isStopped;

	public int missileDamage;

	public int explosionDamage;

	public float selfDestructTime;

	public bool autoExplode;

	public GameObject homingTarget;

	[Header("deBuffs")]
	public int burnTimer;

	public int poisonTimer;

	public int charmPower;

	[Header("Graphics")]
	public GameObject missileGfx;

	public GameObject explosionGfx;

	public Animator explosionAnim;

	private float missileLifetime;

	// Порт (batch52): самонаводящаяся ракета с взрывом по таймеру/попаданию.
	private void Start()
	{
		if (thisRigidBody == null)
		{
			thisRigidBody = GetComponent<Rigidbody>();
		}
		DisableMissile();
	}

	private void Update()
	{
		if (isStopped || !gameObject.activeInHierarchy)
		{
			return;
		}
		missileLifetime += Time.unscaledDeltaTime;
		ConstantMove();
		if (selfDestructTime > 0f && missileLifetime >= selfDestructTime)
		{
			if (autoExplode)
			{
				TriggerExplosion();
			}
			else
			{
				DisableMissile();
			}
		}
	}

	private void ConstantMove()
	{
		if (isStopped)
		{
			return;
		}
		Vector3 dir = transform.forward;
		if (homingTarget != null)
		{
			Vector3 toTarget = homingTarget.transform.position + Vector3.up * 1f - transform.position;
			float dist = toTarget.magnitude;
			float limit = missileHomingLimit > 0f ? missileHomingLimit : 40f;
			if (dist > 0.01f && dist <= limit)
			{
				Vector3 desired = toTarget.normalized;
				float angle = Vector3.Angle(dir, desired);
				float maxTurn = missileTurnSpeed > 0f ? missileTurnSpeed * Time.unscaledDeltaTime : 180f * Time.unscaledDeltaTime;
				if (angle > 0.01f)
				{
					dir = Vector3.RotateTowards(dir, desired, Mathf.Deg2Rad * maxTurn, 0f).normalized;
				}
			}
		}
		float baseSpeed = missileSpeed > 0f ? missileSpeed : 12f;
		missleDynamicSpeed = Mathf.Min(baseSpeed * 2f, missleDynamicSpeed + missileSpeedup * Time.unscaledDeltaTime);
		finalSpeed = missleDynamicSpeed;
		if (thisRigidBody != null && !thisRigidBody.isKinematic)
		{
			thisRigidBody.velocity = dir * finalSpeed;
		}
		else
		{
			transform.position += dir * finalSpeed * Time.unscaledDeltaTime;
		}
		if (dir.sqrMagnitude > 0.0001f)
		{
			transform.rotation = Quaternion.LookRotation(dir);
		}
	}

	public void StartRespawn()
	{
		isStopped = false;
		missileLifetime = 0f;
		homingTarget = null;
		if (missileGfx != null)
		{
			missileGfx.SetActive(true);
		}
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(false);
		}
		DisableMissile();
	}

	public void ShootMissile(int missileDmg, int explosionDmg, int m_burnTimer, int m_poisonTimer, int charmPower, GameObject target)
	{
		missileDamage = missileDmg;
		explosionDamage = explosionDmg;
		burnTimer = m_burnTimer;
		poisonTimer = m_poisonTimer;
		this.charmPower = charmPower;
		homingTarget = target;
		isStopped = false;
		missileLifetime = 0f;
		missleDynamicSpeed = (missileSpeed > 0f ? missileSpeed : 12f) * 0.5f;
		if (missileCollider != null)
		{
			missileCollider.damage = missileDmg;
			missileCollider.burnTimer = m_burnTimer;
			missileCollider.poisonTimer = m_poisonTimer;
			missileCollider.charmPower = charmPower;
			missileCollider.ClearHitList();
		}
		if (missileGfx != null)
		{
			missileGfx.SetActive(true);
		}
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(false);
		}
		gameObject.SetActive(true);
		if (thisRigidBody != null)
		{
			thisRigidBody.isKinematic = false;
		}
		if (missileSFX != null)
		{
			missileSFX.Play();
		}
	}

	public void MissileImpact(GameObject objectHit)
	{
		if (isStopped)
		{
			return;
		}
		// Урон по точке уже нанёс ArrowCollider до вызова; здесь только взрыв.
		TriggerExplosion();
	}

	private void DisableMissile()
	{
		isStopped = true;
		homingTarget = null;
		if (thisRigidBody != null)
		{
			thisRigidBody.velocity = Vector3.zero;
			thisRigidBody.isKinematic = true;
		}
		gameObject.SetActive(false);
	}

	private void TriggerExplosion()
	{
		if (isStopped && explosionGfx == null)
		{
			return;
		}
		isStopped = true;
		if (thisRigidBody != null)
		{
			thisRigidBody.velocity = Vector3.zero;
			thisRigidBody.isKinematic = true;
		}
		if (missileGfx != null)
		{
			missileGfx.SetActive(false);
		}
		if (explosionGfx != null)
		{
			explosionGfx.SetActive(true);
		}
		if (explosionCollider != null)
		{
			explosionCollider.damage = explosionDamage;
			explosionCollider.burnTimer = burnTimer;
			explosionCollider.poisonTimer = poisonTimer;
			explosionCollider.charmPower = charmPower;
			explosionCollider.ClearHitList();
			var col = explosionCollider.GetComponent<Collider>();
			if (col != null)
			{
				col.enabled = true;
			}
		}
		if (explosionAnim != null && explosionAnim.runtimeAnimatorController != null)
		{
			explosionAnim.SetTrigger("Explode");
		}
		if (missileSFX != null && exposionSFX != null)
		{
			missileSFX.PlayOneShot(exposionSFX);
		}
		UnityEngine.Debug.Log($"[MagicMissile] explosion dmg={explosionDamage}");
		// Без анимационного ивента завершаем сами через короткий таймер в Update (selfDestruct ветка не сработает — isStopped).
		Invoke(nameof(ExplosionAnimComplete), 0.6f);
	}

	public void ExplosionAnimComplete()
	{
		DisableMissile();
	}

	[IteratorStateMachine(typeof(_003CWaitForAudio_003Ed__33))]
	private IEnumerator WaitForAudio()
	{
	yield return new UnityEngine.WaitForSeconds(missileSFX.clip.length);
	gameObject.SetActive(false);
	}
}
