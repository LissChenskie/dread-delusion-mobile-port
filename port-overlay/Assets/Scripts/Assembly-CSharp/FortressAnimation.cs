using UnityEngine;

public class FortressAnimation : StateMachineBehaviour
{
	private VelaFortressLift velaLiftScript;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (velaLiftScript == null && animator != null)
				{
					velaLiftScript = animator.GetComponentInParent<VelaFortressLift>();
				}
				if (velaLiftScript != null)
				{
					velaLiftScript.CinematicAnimComplete();
				}
	}
}
