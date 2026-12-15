using UnityEngine;
public abstract class OneTimeAction : AIState
{
	protected bool isDone;

	public bool onlyOnce;

	public override void AIUpdate(float delta)
	{
		Continue();
	}

	public override void Enter()
	{
		if (onlyOnce && isDone)
				{
					return;
				}
				Perform();
				isDone = true;
	}

	protected abstract void Perform();

	public override void Exit()
	{
		
	}

	private void Continue()
	{
		Resume();
	}
}
