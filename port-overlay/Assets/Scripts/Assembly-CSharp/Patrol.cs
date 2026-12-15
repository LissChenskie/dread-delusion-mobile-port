using UnityEngine;
public class Patrol : AIState
{
	private int nextWaypoint;

	public float waitBetweenWaypoints;

	private float timer;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch110): EvaluateTransitions -> ArrivedOrStopped: waitBetweenWaypoints>timer -> timer+=delta; иначе Go(route[++nextWaypoint % len].position, 0.2), timer=0.
		if (EvaluateTransitions())
		{
			return;
		}
		var agent = Agent();
		if (agent == null || !agent.ArrivedOrStopped())
		{
			return;
		}
		if (waitBetweenWaypoints > timer)
		{
			timer += delta;
			return;
		}
		var route = agent.GetPatrolRoute();
		if (route == null || route.Length == 0)
		{
			return;
		}
		nextWaypoint++;
		int idx = nextWaypoint % route.Length;
		if (idx < 0)
		{
			idx += route.Length;
		}
		var point = route[idx];
		if (point != null)
		{
			agent.Go(point.position, 0.2f);
		}
		timer = 0f;
	}

	public override void Enter()
	{
		// Оригинал (batch110): Agent().Stop().
		var agent = Agent();
		if (agent != null)
		{
			agent.Stop();
		}
	}

	public override void Exit()
	{
		// Оригинал (batch110): Agent().Stop().
		var agent = Agent();
		if (agent != null)
		{
			agent.Stop();
		}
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
