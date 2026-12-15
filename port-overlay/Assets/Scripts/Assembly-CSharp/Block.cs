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
		// Оригинал (batch112): timer+=delta; IsIdle && !IsBlocking -> SetBlocking(true,target);
		// в радиусе blockingAttackRange и Random<blockingAttackChance -> Stop + MeleeAttack(AttackOne);
		// footsies: ArrivedOrStopped && IsIdle -> случайная точка на aggression-интерполяции к цели (мин. дистанция radius*1.5) Go 0.2;
		// IsIdle и !(timer<=minimumBlockingTime && IsBlocking) -> EvaluateTransitions.
		timer += delta;
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		if (agent.IsIdle() && !agent.IsBlocking())
		{
			agent.SetBlocking(true, output.target);
		}
		bool attacked = false;
		if (output.target != null)
		{
			float dist = Vector3.Distance(agent.transform.position, output.target.transform.position) - agent.Radius();
			if (blockingAttackRange > dist)
			{
				if (agent.IsIdle() && UnityEngine.Random.value < blockingAttackChance)
				{
					agent.Stop();
					agent.MeleeAttack(output.target, global::Agent.MeleeAttackType.AttackOne);
				}
				attacked = true;
			}
		}
		if (!attacked && footsies && output.target != null && agent.ArrivedOrStopped() && agent.IsIdle())
		{
			Vector3 rand = UnityEngine.Random.onUnitSphere * 1.25f;
			Vector3 point = agent.transform.position + rand;
			Vector3 dest = point + (output.target.transform.position - point) * aggression;
			var targetAgent = output.target.GetComponent<Agent>();
			if (targetAgent != null)
			{
				float targetRadius = targetAgent.Radius();
				Vector3 toDest = dest - output.target.transform.position;
				float distDest = toDest.magnitude;
				if (targetRadius > distDest)
				{
					if (toDest.sqrMagnitude > 0.0000000001f)
					{
						dest = dest + toDest.normalized * targetRadius * 1.5f;
					}
				}
			}
			agent.Go(dest, 0.2f);
		}
		if (agent.IsIdle())
		{
			if (!(timer <= minimumBlockingTime && agent.IsBlocking()))
			{
				EvaluateTransitions();
			}
		}
	}

	public override void Enter()
	{
		// Оригинал (batch112): output=GetFirstInput("input"); timer=0; Agent().Stop(); если IsIdle — SetBlocking(true, output.target).
		output = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		timer = 0f;
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		agent.Stop();
		if (agent.IsIdle())
		{
			agent.SetBlocking(true, output.target);
		}
	}

	public override void Exit()
	{
		// Оригинал (batch112): Agent().SetBlocking(false, null).
		var agent = Agent();
		if (agent != null)
		{
			agent.SetBlocking(false, null);
		}
	}
}
