using UnityEngine;
public class Patrol : AIState
{
	private int nextWaypoint;

	public float waitBetweenWaypoints;

	private float timer;

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				if (agent.ArrivedOrStopped())
				{
					timer += delta;
					if (timer >= waitBetweenWaypoints)
					{
						timer = 0f;
						GoNextWaypoint(agent);
					}
				}
	}

	public override void Enter()
	{
		timer = waitBetweenWaypoints;
				var agent = Agent();
				if (agent != null)
				{
					GoNextWaypoint(agent);
				}
	}

	public override void Exit()
	{
		timer = 0f;
	}
	private void GoNextWaypoint(Agent agent)
	{
		var route = agent.GetPatrolRoute();
		if (route == null || route.Length == 0)
		{
			return;
		}
		nextWaypoint = ((nextWaypoint % route.Length) + route.Length) % route.Length;
		var point = route[nextWaypoint];
		nextWaypoint++;
		if (point != null)
		{
			agent.Go(point.position, 0.5f);
		}
	}
}
