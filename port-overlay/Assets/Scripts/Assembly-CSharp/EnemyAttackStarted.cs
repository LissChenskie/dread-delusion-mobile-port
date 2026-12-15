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

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (detectsAttackType == DetectsAttackType.whenStarted || detectsAttackType == DetectsAttackType.both)
				{
					SetAttackStarted(animator, true);
				}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (detectsAttackType == DetectsAttackType.whenFinished || detectsAttackType == DetectsAttackType.both)
				{
					SetAttackStarted(animator, false);
				}
	}
	private void SetAttackStarted(Animator animator, bool started)
	{
		UnityEngine.Debug.Log($"[EnemyAttackStarted] {weaponAnimType} started={started}");
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return;
		}
		foreach (var prm in animator.parameters)
		{
			if (prm.name == "AttackStarted" && prm.type == AnimatorControllerParameterType.Bool)
			{
				animator.SetBool("AttackStarted", started);
				break;
			}
		}
	}
}
