using UnityEngine;

public class WeaponAnimationComplete : StateMachineBehaviour
{
	public enum WeaponAnimationType
	{
		Idle = 0,
		Holstered = 1,
		Attack = 2,
		PowerAttack = 3,
		ClockworkAttack = 4,
		ClockworkPower = 5,
		BowReady = 6,
		Blocking = 7
	}

	public enum OnAnimationStateType
	{
		OnStateEnter = 0,
		OnStateExit = 1
	}

	public WeaponAnimationType weaponAnimType;

	public OnAnimationStateType animStateType;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (animStateType == OnAnimationStateType.OnStateEnter)
				{
					TriggerAnimationFunction(animStateType);
				}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (animStateType == OnAnimationStateType.OnStateExit)
				{
					TriggerAnimationFunction(animStateType);
				}
	}

	public void GiveFeedback(Vector3 FEED)
	{
		var pa = FindObjectOfType<PlayerAnimations>();
				if (pa != null)
				{
					pa.ScreenShake(0.15f);
				}
				UnityEngine.Debug.Log($"[WeaponAnimationComplete] feedback {FEED}");
	}

	// По ISIL TriggerAnimationFunction. Без этих вызовов удары не срабатывали и оружие не возвращалось в стойку.
	private void TriggerAnimationFunction(OnAnimationStateType stateType)
	{
		var w = DelusionPlayerWeapons.Instance;
		if (w == null) return;
		bool enter = stateType == OnAnimationStateType.OnStateEnter;
		switch (weaponAnimType)
		{
			case WeaponAnimationType.Idle:
				w.IdleAnim();
				break;
			case WeaponAnimationType.Holstered:
				w.HolsterAnim();
				break;
			case WeaponAnimationType.Attack:
				if (enter) w.AttackAnimStart(); else w.AttackAnimEnd();
				break;
			case WeaponAnimationType.PowerAttack:
				if (enter) w.PowerAnimStart(); else w.PowerAnimEnd();
				break;
			case WeaponAnimationType.ClockworkAttack:
				if (enter) w.ClockworkAttackAnimStart(); else w.AttackAnimEnd();
				break;
			case WeaponAnimationType.ClockworkPower:
				if (enter) w.ClockworkPowerAnimStart(); else w.PowerAnimEnd();
				break;
			case WeaponAnimationType.BowReady:
				if (enter) w.BowReady();
				break;
			case WeaponAnimationType.Blocking:
				if (enter) w.BlockStateEnter(); else w.BlockStateExit();
				break;
		}
	}
}
