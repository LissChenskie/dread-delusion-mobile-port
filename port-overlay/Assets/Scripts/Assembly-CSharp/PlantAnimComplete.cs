using UnityEngine;

public class PlantAnimComplete : StateMachineBehaviour
{
	private PlantPickup plantPickup;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (plantPickup == null && animator != null)
				{
					plantPickup = animator.GetComponentInParent<PlantPickup>();
				}
				if (plantPickup != null)
				{
					plantPickup.AnimComplete();
				}
	}
}
