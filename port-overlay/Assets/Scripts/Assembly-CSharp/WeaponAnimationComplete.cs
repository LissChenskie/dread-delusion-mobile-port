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

	private void TriggerAnimationFunction(OnAnimationStateType stateType)
	{
		UnityEngine.Debug.Log($"[WeaponAnimationComplete] {weaponAnimType} on {stateType}");
				switch (weaponAnimType)
				{
					case WeaponAnimationType.Attack:
					case WeaponAnimationType.PowerAttack:
					case WeaponAnimationType.ClockworkAttack:
					case WeaponAnimationType.ClockworkPower:
						UnityEngine.Debug.Log("[WeaponAnimationComplete] attack animation state reached");
						break;
					case WeaponAnimationType.BowReady:
						var spellSys = DelusionPlayerSpell.Instance;
						if (spellSys != null)
						{
							UnityEngine.Debug.Log("[WeaponAnimationComplete] bow ready state reached");
						}
						break;
				}
	}
}
