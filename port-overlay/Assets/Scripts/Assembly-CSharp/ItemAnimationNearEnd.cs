using UnityEngine;

public class ItemAnimationNearEnd : StateMachineBehaviour
{
	public ItemAnimationType animationType;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		UnityEngine.Debug.Log($"[ItemAnimationNearEnd] near end type={animationType}");
	}
}
