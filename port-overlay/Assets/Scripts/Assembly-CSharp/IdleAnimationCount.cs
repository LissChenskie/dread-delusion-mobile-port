using UnityEngine;

public class IdleAnimationCount : StateMachineBehaviour
{
	public float idleLookTimer;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (animator == null || animator.runtimeAnimatorController == null)
				{
					return;
				}
				foreach (var prm in animator.parameters)
				{
					if (prm.name == "IdleLookTimer" && prm.type == AnimatorControllerParameterType.Float)
					{
						animator.SetFloat("IdleLookTimer", idleLookTimer);
						break;
					}
				}
	}
}
