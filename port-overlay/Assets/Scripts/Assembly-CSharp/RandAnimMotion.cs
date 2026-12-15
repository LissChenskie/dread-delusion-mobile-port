using UnityEngine;

public class RandAnimMotion : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (animator != null)
				{
					animator.speed = Random.Range(0.85f, 1.15f);
				}
	}
}
