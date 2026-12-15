using UnityEngine;
public class Follow : AIState
{
	public float stoppingDistance;

	public bool autoWarp;

	public float minWarpDistance;

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				GameObject target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
				Transform targetTransform = target != null ? target.transform : null;
				if (targetTransform == null)
				{
					return;
				}
				float dist = Vector3.Distance(agent.transform.position, targetTransform.position);
				float warpDist = minWarpDistance > 0f ? minWarpDistance : 20f;
				if (autoWarp && dist > warpDist)
				{
					agent.Warp(targetTransform.position);
					return;
				}
				agent.Follow(targetTransform, stoppingDistance > 0f ? stoppingDistance : 2f, false);
	}

	public override void Enter()
	{
		var agent = Agent();
				if (agent != null && PlayerMove.instance != null)
				{
					agent.Follow(PlayerMove.instance.transform, stoppingDistance > 0f ? stoppingDistance : 2f, false);
				}
	}

	public override void Exit()
	{
		var agent = Agent();
				if (agent != null)
				{
					agent.StopFollowing();
				}
	}
}
