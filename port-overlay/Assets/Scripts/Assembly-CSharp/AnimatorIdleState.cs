using UnityEngine;

public class AnimatorIdleState : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var listener = animator != null ? animator.GetComponentInParent<AnimatorIdleStateListener>() : null;
				if (listener != null)
				{
					listener.EnterIdleState(animator, stateInfo, layerIndex);
				}
	}
}
