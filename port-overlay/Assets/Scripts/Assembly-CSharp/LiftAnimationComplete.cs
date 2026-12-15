using UnityEngine;

public class LiftAnimationComplete : StateMachineBehaviour
{
	public enum LiftState
	{
		OpenAnimComplete = 0,
		ClosedAnimComplete = 1
	}

	public LiftState liftState;

	private DelusionLift liftScript;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (liftScript == null && animator != null)
				{
					liftScript = animator.GetComponentInParent<DelusionLift>();
				}
				if (liftScript == null)
				{
					return;
				}
				switch (liftState)
				{
					case LiftState.OpenAnimComplete:
						liftScript.LiftAnimOpen();
						break;
					case LiftState.ClosedAnimComplete:
						liftScript.LiftAnimClosed();
						break;
				}
	}
}
