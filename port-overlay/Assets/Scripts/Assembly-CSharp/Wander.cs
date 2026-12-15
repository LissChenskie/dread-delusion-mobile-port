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
		var agent = Agent();
				if (agent != null)
				{
					home = agent.transform.position;
				}
				timer = 0f;
				idleTimer = 0f;
				PickWanderPoint();
	}

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				if (idleTimer > 0f)
				{
					idleTimer -= delta;
					timer += delta;
					if (idleTimer <= 0f)
					{
						PickWanderPoint();
					}
					return;
				}
				if (agent.ArrivedOrStopped())
				{
					float minW = minWait > 0f ? minWait : 1f;
					float maxW = maxWait > minW ? maxWait : minW + 2f;
					idleTimer = Random.Range(minW, maxW);
					if (maxIdleTime > 0f)
					{
						idleTimer = Mathf.Min(idleTimer, maxIdleTime);
					}
					timer = 0f;
				}
	}

	public override void Exit()
	{
		idleTimer = 0f;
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
