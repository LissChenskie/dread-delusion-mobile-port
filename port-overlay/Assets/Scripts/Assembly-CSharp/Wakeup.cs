using UnityEngine;
public class Wakeup : OneTimeAction
{
	protected override void Perform()
	{
		var agent = Agent();
				if (agent != null)
				{
					agent.Wakeup();
				}
	}
}
