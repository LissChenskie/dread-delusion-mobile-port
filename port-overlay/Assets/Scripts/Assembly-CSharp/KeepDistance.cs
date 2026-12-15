using UnityEngine;
public class KeepDistance : AIState
{
	public float distance;

	public float panicRatio;

	public bool walking;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch112): output=GetFirstInput("input", null); IsIdle && !EvaluateTransitions && target:
		// dest = своя позиция + (своя-цель).normalized*distance; SamplePosition(5f) ok и dist(dest,target) > panicRatio*distance -> Go(hit, 0.5);
		// иначе случайная точка вокруг себя на distance -> Go(dest, 0.5).
		output = AINodeGraph.GetFirstInput(this, "input", null);
		var agent = Agent();
		if (agent == null || !agent.IsIdle())
		{
			return;
		}
		if (EvaluateTransitions())
		{
			return;
		}
		if (output.target == null)
		{
			return;
		}
		Vector3 selfPos = agent.transform.position;
		Vector3 targetPos = output.target.transform.position;
		Vector3 away = (selfPos - targetPos).normalized;
		Vector3 dest = selfPos + away * distance;
		UnityEngine.AI.NavMeshHit hit;
		bool ok = UnityEngine.AI.NavMesh.SamplePosition(dest, out hit, 5f, UnityEngine.AI.NavMesh.AllAreas);
		bool useHit = false;
		if (ok)
		{
			dest = hit.position;
			float distToTarget = Vector3.Distance(dest, targetPos);
			if (panicRatio * distance < distToTarget)
			{
				useHit = true;
			}
		}
		if (!useHit)
		{
			Vector2 circle = UnityEngine.Random.insideUnitCircle;
			Vector3 randDir = new Vector3(circle.x, 0f, circle.y).normalized;
			dest = selfPos + randDir * distance;
		}
		agent.Go(dest, 0.5f);
	}

	public override void Enter()
	{
		// Оригинал (batch112): AIUpdate(0f); Agent()?.SetWalking(walking).
		AIUpdate(0f);
		var agent = Agent();
		if (agent != null)
		{
			agent.SetWalking(walking);
		}
	}

	public override void Exit()
	{
		// Оригинал (batch112): Agent().Stop(); Agent().SetWalking(false).
		var agent = Agent();
		if (agent != null)
		{
			agent.Stop();
			agent.SetWalking(false);
		}
	}
}
