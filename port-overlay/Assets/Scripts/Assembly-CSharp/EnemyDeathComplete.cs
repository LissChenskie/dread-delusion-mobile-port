using UnityEngine;

public class EnemyDeathComplete : StateMachineBehaviour
{
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var controller = animator != null ? animator.GetComponentInParent<EnemyController>() : null;
				if (controller != null)
				{
					controller.OnDeath(false);
				}
				else
				{
					UnityEngine.Debug.Log("[EnemyDeathComplete] death animation finished (no controller)");
				}
	}
}
