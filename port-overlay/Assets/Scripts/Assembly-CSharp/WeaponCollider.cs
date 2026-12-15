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
	if (other == null) return;
	var trigger = other.gameObject.GetComponent<EnemyDamageTrigger>();
	if (trigger == null)
	{
		UnityEngine.Debug.LogError("Couldn't find enemy damage trigger.");
		return;
	}
	if (trigger.myController != null && trigger.myController.hostileType == EnemyController.HostileType.CannotFight) return;
	if (!canSlow) slowMultiplier = 0f;
	bool isPlayer = weaponOwner == WeaponOwner.Player;
	if (isPlayer)
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs == null || !buffs.CheckIfBuffPresent("Poisoned Weapons")) poisonTimer = 0;
		else { var b = buffs.GetBuff("Poisoned Weapons"); if (b != null) poisonTimer = b.buffValue; }
	}
	int dealt = trigger.ApplyDamage(damage, poisonTimer, burnTimer, charmPower, slowMultiplier, true, isPlayer, null, staggerLevel);
	if (dealt <= 0) return;
	var audio = DelusionAudio.Instance;
	if (audio != null && trigger.myStats != null)
	{
		// Выбор клипа по полю myStats+72 (attackStaminaCost в дампе) — буквально по ISIL.
		if (trigger.myStats.attackStaminaCost == 2f) audio.PlayAudio(audio.swordFleshHits);
		else if (trigger.myStats.attackStaminaCost == 1f) audio.PlayAudio(audio.weaponClash);
		else if (trigger.myStats.attackStaminaCost == 3f) audio.PlayAudio(audio.boneCrunch);
		else audio.PlayAudio(audio.bluntFleshHits);
	}
	if (!isPlayer) return;
	var buffs2 = DelusionBuffs.Instance;
	var ds = DelusionStats.Instance;
	if (buffs2 != null && ds != null && buffs2.CheckItemBuffs("vampiricAmulet"))
	{
		int amt = dealt / 10;
		if (amt < 1) amt = 1; else if (amt > 50) amt = 50;
		ds.ChangeHealth(amt, false);
		UnityEngine.Debug.Log("Vampire damage stolen: " + amt);
	}
	if (buffs2 != null && ds != null && buffs2.CheckItemBuffs("manaSyphon"))
	{
		int amt = dealt / 20;
		if (amt < 1) amt = 1; else if (amt > 50) amt = 50;
		ds.ChangeMana(amt);
		UnityEngine.Debug.Log("Mana draculafied: " + amt);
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
	if (weaponOwner != WeaponOwner.Enemy && weaponOwner != WeaponOwner.Explosion) return;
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
	if (audio != null) audio.PlayAudio(audio.weaponClash);
	}
}
