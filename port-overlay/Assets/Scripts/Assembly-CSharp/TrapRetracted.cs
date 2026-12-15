using UnityEngine;

public class TrapRetracted : StateMachineBehaviour
{
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var trap = animator != null ? animator.GetComponentInParent<Trap>() : null;
				if (trap != null)
				{
					trap.TrapRetracted();
				}
	}
}
