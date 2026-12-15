using UnityEngine;

public class WeaponCollider : WeaponColliderBase
{
	// Порт (batch52): коллайдер взмаха/взрыва — урон по владельцу (Player/Enemy/Explosion).
	private void OnTriggerEnter(Collider other)
	{
		CompareTags(other);
	}

	private void OnTriggerStay(Collider other)
	{
		CompareTags(other);
	}

	private void CompareTags(Collider other)
	{
		if (other == null)
		{
			return;
		}
		if (objectsHit == null)
		{
			objectsHit = new System.Collections.Generic.List<GameObject>();
		}
		var root = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
		if (objectsHit.Contains(root))
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (isPlayer)
		{
			if (pm != null && other.transform.IsChildOf(pm.transform) && weaponOwner == WeaponOwner.Player)
			{
				return;
			}
			PlayerHit(other);
			objectsHit.Add(root);
			return;
		}
		if (other.GetComponentInParent<EnemyStats>() != null)
		{
			EnemyHit(other);
			objectsHit.Add(root);
			return;
		}
		if (other.gameObject.name.IndexOf("Dummy", System.StringComparison.OrdinalIgnoreCase) >= 0)
		{
			CombatDummy(other);
			objectsHit.Add(root);
		}
		else if (other.gameObject.name.IndexOf("Smash", System.StringComparison.OrdinalIgnoreCase) >= 0)
		{
			SmashHit(other);
		}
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
		stats.EnemyTakesDamage(damage, 0f, true, byPlayer, null, staggerLevel);
		// Batch65: слоу-эффект взрывов (ExplosionPool).
		if (canSlow && slowMultiplier > 0f)
		{
			stats.ApplySlow(slowMultiplier);
		}
		if (poisonTimer > 0)
		{
			stats.ApplyPoison(poisonTimer);
		}
		if (burnTimer > 0)
		{
			stats.ApplyBurn(burnTimer);
		}
		if (charmPower > 0)
		{
			stats.ApplyCharm(charmPower);
		}
	}

	private void SmashHit(Collider other)
	{
		UnityEngine.Debug.Log($"[WeaponCollider] smash hit '{other.gameObject.name}' dmg={damage}");
	}

	private void CombatDummy(Collider other)
	{
		UnityEngine.Debug.Log($"[WeaponCollider] combat dummy hit '{other.gameObject.name}' dmg={damage}");
	}

	private void PlayerHit(Collider other)
	{
		if (weaponOwner != WeaponOwner.Enemy && weaponOwner != WeaponOwner.Explosion)
		{
			return;
		}
		TryPlayerBlock();
		// Batch55: блок/парирование игрока.
		var weapons = DelusionPlayerWeapons.Instance;
		int dmg = damage;
		if (weapons != null && weapons.TryBlockEnemy(false))
		{
			int reduced = weapons.ReduceBlockDamage(dmg);
			if (reduced <= 0)
			{
				return;
			}
			dmg = reduced;
		}
		DamagePlayer(dmg, false);
	}

	private void TryPlayerBlock()
	{
		// Блок игрока — позже в PlayerMove.
	}

	private void DamagePlayer(int newDamage, bool isBlocked)
	{
		if (isBlocked)
		{
			return;
		}
		PortBootstrap.DamagePlayer(Mathf.Max(1, newDamage));
	}
}
