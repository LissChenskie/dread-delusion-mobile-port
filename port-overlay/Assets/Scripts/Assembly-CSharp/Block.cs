using UnityEngine;
public class Block : AIState
{
	public float minimumBlockingTime;

	public float blockingAttackChance;

	public float blockingAttackRange;

	public bool footsies;

	public float aggression;

	private float timer;

	public override void AIUpdate(float delta)
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				timer += delta;
				GameObject target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
				Transform targetTransform = target != null ? target.transform : null;
				if (targetTransform != null)
				{
					agent.Look(targetTransform.position);
					float dist = Vector3.Distance(agent.transform.position, targetTransform.position);
					float range = blockingAttackRange > 0f ? blockingAttackRange : 3f;
					if (timer >= minimumBlockingTime && dist <= range && Random.value < blockingAttackChance)
					{
						Resume();
						return;
					}
					if (footsies && timer >= minimumBlockingTime)
					{
						timer = 0f;
						Vector3 dir = (targetTransform.position - agent.transform.position);
						dir.y = 0f;
						dir = dir.sqrMagnitude > 0.01f ? dir.normalized : Vector3.forward;
						float sign = Random.value < 0.5f ? -1f : 1f;
						agent.Go(agent.transform.position + dir * sign * 1.2f, 0.2f);
					}
				}
				if (aggression > 0f && timer > 4f)
				{
					Resume();
				}
	}

	public override void Enter()
	{
		timer = 0f;
				var agent = Agent();
				if (agent != null)
				{
					GameObject target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
					agent.SetBlocking(true, target);
				}
	}

	public override void Exit()
	{
		var agent = Agent();
				if (agent != null)
				{
					agent.SetBlocking(false, null);
				}
	}
}
