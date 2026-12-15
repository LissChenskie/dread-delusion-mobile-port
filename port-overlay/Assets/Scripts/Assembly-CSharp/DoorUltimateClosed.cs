using UnityEngine;

public class DoorUltimateClosed : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var door = animator != null ? animator.GetComponentInParent<DoorsUltimate>() : null;
				if (door != null)
				{
					door.AnimDone();
				}
	}
}
