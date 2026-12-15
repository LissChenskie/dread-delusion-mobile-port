using UnityEngine;
public class DoNothing : AIState
{
	public bool stopMoving;

	public string animatorTrigger;

	public override void AIUpdate(float delta)
	{
		
	}

	public override void Enter()
	{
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
