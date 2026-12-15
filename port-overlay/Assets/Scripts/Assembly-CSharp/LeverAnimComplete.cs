using UnityEngine;

public class LeverAnimComplete : StateMachineBehaviour
{
	private DelusionLever leverScript;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (leverScript == null && animator != null)
				{
					leverScript = animator.GetComponentInParent<DelusionLever>();
				}
				if (leverScript != null)
				{
					leverScript.LeverPullAnimComplete();
				}
	}
}
