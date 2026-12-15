using UnityEngine;
public class PerformRangedAttack : OneTimeAction
{
	protected override void Perform()
	{
		var agent = Agent();
				if (agent != null && PlayerMove.instance != null)
				{
					agent.RangedAttack(PlayerMove.instance.gameObject);
				}
	}
}
