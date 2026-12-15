using UnityEngine;
public abstract class OneTimeAction : AIState
{
	protected bool isDone;

	public bool onlyOnce;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch110): !isDone && IsIdle && !EvaluateTransitions && !onlyOnce -> Perform().
		if (isDone)
		{
			return;
		}
		var agent = Agent();
		if (agent == null || !agent.IsIdle())
		{
			return;
		}
		if (EvaluateTransitions())
		{
			return;
		}
		if (onlyOnce)
		{
			return;
		}
		isDone = false;
		Perform();
	}

	public override void Enter()
	{
		// Оригинал (batch110): isDone=false; Perform(); onBecomesIdle += Continue.
		isDone = false;
		Perform();
		var agent = Agent();
		if (agent != null)
		{
			agent.onBecomesIdle += Continue;
		}
	}

	protected abstract void Perform();

	public override void Exit()
	{
		// Оригинал (batch110): onBecomesIdle -= Continue.
		var agent = Agent();
		if (agent != null)
		{
			agent.onBecomesIdle -= Continue;
		}
	}

	private void Continue()
	{
		// Оригинал (batch110): isDone=true; Resume().
		isDone = true;
		Resume();
	}
}
