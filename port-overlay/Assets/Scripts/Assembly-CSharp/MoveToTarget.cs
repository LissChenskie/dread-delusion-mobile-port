using UnityEngine;
public class MoveToTarget : AIState
{
	public float stoppingDistance;

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null || PlayerMove.instance == null)
				{
					return;
				}
				agent.Follow(PlayerMove.instance.transform, stoppingDistance > 0f ? stoppingDistance : 2f, false);
				if (agent.ArrivedOrStopped())
				{
					Resume();
				}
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
