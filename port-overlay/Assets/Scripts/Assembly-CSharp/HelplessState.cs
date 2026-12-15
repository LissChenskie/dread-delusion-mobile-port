using UnityEngine;

public class HelplessState : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		SetHelpless(animator, true);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		SetHelpless(animator, false);
	}
	private void SetHelpless(Animator animator, bool helpless)
	{
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return;
		}
		foreach (var prm in animator.parameters)
		{
			if (prm.name == "Helpless" && prm.type == AnimatorControllerParameterType.Bool)
			{
				animator.SetBool("Helpless", helpless);
				break;
			}
		}
	}
}
