using UnityEngine;

public class HyperArmorState : StateMachineBehaviour
{
	public int amount;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		ApplyHyperArmor(animator, true);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		ApplyHyperArmor(animator, false);
	}
	private void ApplyHyperArmor(Animator animator, bool entering)
	{
		int value = entering ? amount : 0;
		UnityEngine.Debug.Log($"[HyperArmorState] hyper armor={value}");
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return;
		}
		foreach (var prm in animator.parameters)
		{
			if (prm.name == "HyperArmor" && prm.type == AnimatorControllerParameterType.Int)
			{
				animator.SetInteger("HyperArmor", value);
				break;
			}
		}
	}
}
