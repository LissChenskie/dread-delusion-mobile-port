using UnityEngine;
public class DoNothing : AIState
{
	public bool stopMoving;

	public string animatorTrigger;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch110): EvaluateTransitions() (tail call).
		EvaluateTransitions();
	}

	public override void Enter()
	{
		// Оригинал (batch110): stopMoving -> Agent().Stop(); animatorTrigger не пуст -> Agent().SetAnimatorTrigger(trigger).
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		if (stopMoving)
		{
			agent.Stop();
		}
		if (!string.IsNullOrEmpty(animatorTrigger))
		{
			agent.SetAnimatorTrigger(animatorTrigger);
		}
	}

	public override void Exit()
	{
		
	}
}
