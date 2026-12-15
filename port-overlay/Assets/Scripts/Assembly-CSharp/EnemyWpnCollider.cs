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
		return null;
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
		if (other == null)
		{
			return;
		}
		if (objectsHit == null)
		{
			objectsHit = new List<GameObject>();
		}
		var root = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
		if (objectsHit.Contains(root))
		{
			return;
		}
		objectsHit.Add(root);
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (isPlayer || other.CompareTag("Player"))
		{
			PlayerHit(other);
		}
		else
		{
			EnemyHit(other);
		}
	}

	private void PlayerHit(Collider other)
	{
		TryPlayerBlock();
		int dmg = damage;
		// Batch55: блок/парирование игрока через DelusionPlayerWeapons.
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.TryBlockEnemy(false))
		{
			int reduced = weapons.ReduceBlockDamage(dmg > 0 ? dmg : 8);
			if (reduced <= 0)
			{
				return;
			}
			dmg = reduced;
		}
		if (dmg <= 0 && myController != null)
		{
			var stats = myController.GetComponent<EnemyStats>();
			if (stats != null)
			{
				dmg = stats.enemyDamage;
			}
		}
		if (dmg <= 0)
		{
			dmg = 8;
		}
		// Batch56: спелл-щит игрока режет урон вдвое.
		var shield = DelusionPlayerSpell.Instance;
		if (shield != null && shield.spellShieldActive)
		{
			dmg = Mathf.Max(1, dmg / 2);
			UnityEngine.Debug.Log("[EnemyWpnCollider] spell shield halves damage");
		}
		DamagePlayer(dmg, false);
	}

	private void TryPlayerBlock()
	{
		// Блок игрока живёт в PlayerMove-порту позже; сейчас удар всегда проходит.
	}

	private void DamagePlayer(int newDamage, bool isBlocked)
	{
		if (isBlocked)
		{
			UnityEngine.Debug.Log("[EnemyWpnCollider] player blocked hit");
			return;
		}
		UnityEngine.Debug.Log($"[EnemyWpnCollider] hit player for {newDamage}");
		PortBootstrap.DamagePlayer(newDamage);
	}

	private void OnDrawGizmos()
	{
	}

	private void EnemyHit(Collider other)
	{
		// Попадания по другим врагам/миру от оружия врага не обрабатываем (friendly-fire выключен).
	}
}
