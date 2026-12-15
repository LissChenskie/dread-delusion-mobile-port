using UnityEngine;
public class Follow : AIState
{
	public float stoppingDistance;

	public bool autoWarp;

	public float minWarpDistance;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch112): output=GetFirstInput; Follow(target, stoppingDistance, false);
		// autoWarp и дистанция > minWarpDistance -> Warp за спину цели (targetPos - forward*2); EvaluateTransitions() в конце.
		output = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		var agent = Agent();
		if (agent != null && output.target != null)
		{
			agent.Follow(output.target.transform, stoppingDistance, false);
		}
		if (autoWarp && agent != null && output.target != null)
		{
			float dist = Vector3.Distance(agent.transform.position, output.target.transform.position);
			if (dist > minWarpDistance)
			{
				Vector3 dest = output.target.transform.position - output.target.transform.forward * 2f;
				agent.Warp(dest);
			}
		}
		EvaluateTransitions();
	}

	public override void Enter()
	{
		// Оригинал (batch112): data=GetFirstInput("input"); если target — Agent().Follow(target.transform, stoppingDistance, false).
		var data = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		var agent = Agent();
		if (agent != null && data.target != null)
		{
			agent.Follow(data.target.transform, stoppingDistance, false);
		}
	}

	public override void Exit()
	{
		// Оригинал (batch112): Agent().Stop().
		var agent = Agent();
		if (agent != null)
		{
			agent.Stop();
		}
	}
}
