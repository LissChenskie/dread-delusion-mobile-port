using UnityEngine;

public class Wander : AIState
{
	public float radius;

	public float minWait;

	public float maxWait;

	public float maxIdleTime;

	public bool changeHome;

	private Vector3 home;

	private float timer;

	private float idleTimer;

	public override void Enter()
	{
		// Оригинал (batch110): home = Agent.transform.position; timer = 0; Agent().Stop().
		var agent = Agent();
		if (agent != null)
		{
			home = agent.transform.position;
		}
		timer = 0f;
		if (agent != null)
		{
			agent.Stop();
		}
	}

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch110): EvaluateTransitions -> idleTimer-=delta; arrived/timer условия -> новая точка (insideUnitCircle * radius), timer=Random(minWait,maxWait), idleTimer=maxIdleTime, Go(dest, 0).
		if (EvaluateTransitions())
		{
			return;
		}
		idleTimer -= delta;
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		bool arrived = agent.ArrivedOrStopped();
		if (arrived && timer > 0f && idleTimer > 0f)
		{
			timer -= delta;
			return;
		}
		if (!arrived && idleTimer > 0f)
		{
			return;
		}
		if (changeHome)
		{
			home = agent.transform.position;
		}
		timer = UnityEngine.Random.Range(minWait, maxWait);
		idleTimer = maxIdleTime;
		Vector2 circle = UnityEngine.Random.insideUnitCircle;
		Vector3 dest = new Vector3(home.x + circle.x * radius, home.y, home.z + circle.y * radius);
		agent.Go(dest, 0f);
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
	private void PickWanderPoint()
	{
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		if (changeHome)
		{
			home = agent.transform.position;
		}
		float r = radius > 0f ? radius : 5f;
		Vector3 offset = new Vector3(Random.Range(-r, r), 0f, Random.Range(-r, r));
		if (offset.magnitude > r)
		{
			offset = offset.normalized * r;
		}
		agent.Go(home + offset, 0.5f);
	}
}
