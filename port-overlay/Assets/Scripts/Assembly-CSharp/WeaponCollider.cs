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
	if (objectsHit == null) objectsHit = new System.Collections.Generic.List<GameObject>();
	if (other.CompareTag("Combatant"))
	{
		if (!objectsHit.Contains(other.gameObject)) EnemyHit(other);
	}
	if (other.CompareTag("Smashable"))
	{
		if (!objectsHit.Contains(other.gameObject) && weaponOwner == WeaponOwner.Player)
		{
			UnityEngine.Debug.Log("SmashHit");
			objectsHit.Add(other.gameObject);
			other.transform.SendMessage("Smash");
			DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.weaponClash);
		}
	}
	if (other.CompareTag("CombatDummy"))
	{
		if (!objectsHit.Contains(other.gameObject))
		{
			var dummy = other.gameObject.GetComponent<CombatDummy>();
			if (dummy != null)
			{
				dummy.ApplyDamage(damage);
				if (weaponOwner == WeaponOwner.Player) DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.weaponClash);
			}
		}
	}
	if (other.CompareTag("PlayerDamage"))
	{
		if (!objectsHit.Contains(other.gameObject) && friendlyFire) PlayerHit(other);
	}
	objectsHit.Add(other.gameObject);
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
	if (weaponOwner == WeaponOwner.Player)
	{
		UnityEngine.Debug.Log("SmashHit");
		objectsHit.Add(other.gameObject);
		other.transform.SendMessage("Smash");
		DelusionAudio.Instance.PlayAudio(DelusionAudio.Instance.weaponClash);
	}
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

	private void PlayerHit(Collider other)
	{
	if (weaponOwner != WeaponOwner.Enemy && weaponOwner != WeaponOwner.Explosion) return;
	// ISIL: удар из-за спины блоком не отбить.
	var weapons = DelusionPlayerWeapons.Instance;
	if (weapons != null && weapons.IsBlocking && !weapons.CheckEnemyInView(gameObject))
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
