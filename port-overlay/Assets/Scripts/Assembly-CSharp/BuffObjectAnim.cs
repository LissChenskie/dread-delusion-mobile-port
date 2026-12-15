using UnityEngine;

public class BuffObjectAnim : StateMachineBehaviour
{
	private BuffObject buffObject;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (buffObject == null && animator != null)
				{
					buffObject = animator.GetComponentInParent<BuffObject>();
				}
				if (buffObject != null)
				{
					buffObject.AnimationComplete();
				}
	}
}
