using UnityEngine;
public class Pass : AIState
{
	public override void AIUpdate(float delta)
	{
		Resume();
	}

	public override void Enter()
	{
		Resume();
	}

	public override void Exit()
	{
		
	}
}
