using UnityEngine;
public class SeekLineOfSight : AIState
{
	public enum Method
	{
		Random = 0,
		Approach = 1
	}

	public float searchRadius;

	public float perpendicularBias;

	public Method method;

	private bool arrived;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch110): EvaluateTransitions -> ArrivedOrStopped -> FindNextPoint().
		if (EvaluateTransitions())
		{
			return;
		}
		var agent = Agent();
		if (agent != null && agent.ArrivedOrStopped())
		{
			FindNextPoint();
		}
	}

	private void FindNextPoint()
	{
		// Оригинал (batch110): method Random — точка в searchRadius вокруг направления на цель со случайным отклонением; Approach — прямо к цели на searchRadius; Go(dest, 0.5).
		var agent = Agent();
		if (agent == null || output.target == null)
		{
			return;
		}
		Vector3 dest;
		if (method == Method.Random)
		{
			Vector3 toTarget = (output.target.transform.position - agent.transform.position).normalized;
			Vector3 rand = UnityEngine.Random.insideUnitSphere;
			float upScale = (1f - perpendicularBias) * rand.z;
			Quaternion q = Quaternion.LookRotation(toTarget, Vector3.up * upScale) * Quaternion.Euler(rand * perpendicularBias * 360f);
			dest = agent.transform.position + q * Vector3.forward * searchRadius;
		}
		else if (method == Method.Approach)
		{
			Vector3 toTarget = output.target.transform.position - agent.transform.position;
			if (toTarget.sqrMagnitude > searchRadius * searchRadius)
			{
				toTarget = toTarget.normalized;
			}
			dest = agent.transform.position + toTarget * searchRadius;
		}
		else
		{
			dest = Vector3.zero;
		}
		agent.Go(dest, 0.5f);
	}

	public override void Enter()
	{
		// Оригинал (batch110): output=GetFirstInput("input"); если CheckLineOfSight(target) — EvaluateTransitions().
		output = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		var agent = Agent();
		if (agent != null && agent.CheckLineOfSight(output.target))
		{
			EvaluateTransitions();
		}
	}

	public override void Exit()
	{
		arrived = false;
	}
}
