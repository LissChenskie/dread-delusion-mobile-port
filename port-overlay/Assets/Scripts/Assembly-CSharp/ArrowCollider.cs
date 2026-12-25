using UnityEngine;

public class ArrowCollider : WeaponColliderBase
{
	public Arrow arrow;

	public MagicMissile magicMissile;

	public EnemyController myController;

	// Порт (batch52): попадание стрелы/ракеты — игрок (от врагов), враг (от игрока), манекены/стены.
	private static bool IsPlayerCollider(Collider other, out GameObject root)
	{
		root = other != null && other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : (other != null ? other.gameObject : null);
		var pm = PlayerMove.instance;
		if (other == null)
		{
			return false;
		}
		if (pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform)))
		{
			return true;
		}
		return other.CompareTag("Player");
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision != null && collision.collider != null)
		{
			ArrowContact(collision.collider, false);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ArrowContact(other, true);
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

	private void EnemyHit(Collider other)
	{
		var stats = other.GetComponentInParent<EnemyStats>();
		if (stats == null)
		{
			return;
		}
		bool byPlayer = weaponOwner == WeaponOwner.Player || weaponOwner == WeaponOwner.Ally;
		if (!byPlayer && !friendlyFire && weaponOwner == WeaponOwner.Enemy)
		{
			return;
		}
		stats.EnemyTakesDamage(damage, 0f, true, byPlayer, myController, staggerLevel);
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

	private void SmashableHit(Collider other)
	{
	other.transform.SendMessage("SmashMissile");
	ArrowContact(other, true);
	}

	private void PlayerDamage(Collider other)
	{
	if (weaponOwner != WeaponOwner.Enemy && weaponOwner != WeaponOwner.Explosion) return;
	TryParryArrow();
	}

	private void TryParryArrow()
	{
	var weapons = DelusionPlayerWeapons.Instance;
	if (weapons == null) return;
	if (weapons.TryBlockEnemy(true))
	{
		var note = DelusionNote.Instance;
		if (note != null) note.ConsoleLine("[PARRY] Success");
		var actions = DelusionPlayerActions.Instance;
		if (actions != null) actions.ParriedEnemy();
		return;
	}
	var ds = DelusionStats.Instance;
	if (ds != null) ds.TakeDamage(damage, true, true, false);
	}

	private void ArrowContact(Collider other, bool hitDamageable)
	{
		if (other == null)
		{
			return;
		}
		GameObject root;
		bool isPlayer = IsPlayerCollider(other, out root);
		if (isPlayer)
		{
			var pm = PlayerMove.instance;
			if (pm != null && other.transform.IsChildOf(pm.transform)
				&& (weaponOwner == WeaponOwner.Player || weaponOwner == WeaponOwner.Ally))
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
		if (arrow != null)
		{
			arrow.ArrowHit(other.gameObject, hitDamageable);
		}
		else if (magicMissile != null)
		{
			magicMissile.MissileImpact(other.gameObject);
		}
	}

	private void HitCombatDummy(Collider other)
	{
		CombatDummy(other);
	}
}
