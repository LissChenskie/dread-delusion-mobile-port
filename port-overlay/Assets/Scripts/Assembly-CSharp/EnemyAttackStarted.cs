using UnityEngine;

public class EnemyAttackStarted : StateMachineBehaviour
{
	public enum WeaponAnimationType
	{
		AttackOne = 0,
		AttackTwo = 1,
		AttackStrong = 2,
		Taunt = 3,
		WeaponOut = 4,
		WeaponAway = 5,
		FireBow = 6,
		CastSpell = 7,
		SpellFinished = 8,
		CombatHolster = 9,
		FireBowInstant = 10,
		DrinkPotion = 11,
		GrabPotion = 12,
		PutAwayPotion = 13,
		RaiseShield = 14,
		Wakeup = 15
	}

	public enum DetectsAttackType
	{
		both = 0,
		whenStarted = 1,
		whenFinished = 2
	}

	public WeaponAnimationType weaponAnimType;

	public DetectsAttackType detectsAttackType;

	// По ISIL: события анимации врага.
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (detectsAttackType == DetectsAttackType.whenFinished || animator == null) return;
		var combat = animator.GetComponentInParent<EnemyCombat>();
		var anim = animator.GetComponentInParent<EnemyAnimator>();
		switch (weaponAnimType)
		{
			case WeaponAnimationType.AttackOne: if (combat != null) combat.AttackOneStarted(); break;
			case WeaponAnimationType.AttackTwo: if (combat != null) combat.AttackTwoStarted(); break;
			case WeaponAnimationType.AttackStrong: if (combat != null) combat.AttackStrongStarted(); break;
			case WeaponAnimationType.Taunt: if (combat != null) combat.TauntStarted(); break;
			case WeaponAnimationType.WeaponOut: if (anim != null) anim.WeaponOut(); break;
			case WeaponAnimationType.WeaponAway: if (anim != null) anim.WeaponAway(); break;
			case WeaponAnimationType.FireBow: if (combat != null) combat.BowIsReady(); break;
			case WeaponAnimationType.CastSpell: if (combat != null) combat.SpellIsReady(); break;
			case WeaponAnimationType.FireBowInstant: if (combat != null) combat.ReleaseBow(); break;
			case WeaponAnimationType.DrinkPotion: if (combat != null) combat.ApplyPotion(); break;
			case WeaponAnimationType.GrabPotion: if (combat != null) combat.GrabPotion(); break;
			case WeaponAnimationType.PutAwayPotion: if (combat != null) combat.PutAwayPotion(); break;
			case WeaponAnimationType.RaiseShield: if (combat != null) combat.ShieldRaiseStart(); break;
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (detectsAttackType == DetectsAttackType.whenStarted || animator == null) return;
		var combat = animator.GetComponentInParent<EnemyCombat>();
		var anim = animator.GetComponentInParent<EnemyAnimator>();
		switch (weaponAnimType)
		{
			case WeaponAnimationType.AttackOne: if (combat != null) combat.AttackOneEnded(); break;
			case WeaponAnimationType.AttackTwo: if (combat != null) combat.AttackTwoEnded(); break;
			case WeaponAnimationType.AttackStrong: if (combat != null) combat.AttackStrongEnded(); break;
			case WeaponAnimationType.Taunt: if (combat != null) combat.TauntEnded(); break;
			case WeaponAnimationType.WeaponOut: if (anim != null) anim.HolsterComplete(); break;
			case WeaponAnimationType.WeaponAway: if (anim != null) anim.HolsterComplete(); break;
			case WeaponAnimationType.FireBow: if (combat != null) combat.BowAttackEnded(); break;
			case WeaponAnimationType.CastSpell: if (combat != null) combat.TriggerSpellCast(); break;
			case WeaponAnimationType.SpellFinished: if (combat != null) combat.SpellAttackEnded(); break;
			case WeaponAnimationType.FireBowInstant: if (combat != null) combat.ReleaseBow(); break;
			case WeaponAnimationType.DrinkPotion: if (combat != null) combat.ApplyPotion(); break;
			case WeaponAnimationType.GrabPotion: if (combat != null) combat.GrabPotion(); break;
			case WeaponAnimationType.PutAwayPotion: if (combat != null) combat.PutAwayPotion(); break;
			case WeaponAnimationType.RaiseShield: if (combat != null) combat.ShieldRaiseEnd(); break;
			case WeaponAnimationType.Wakeup: if (combat != null) combat.WakeupEnded(); break;
		}
	}
}
