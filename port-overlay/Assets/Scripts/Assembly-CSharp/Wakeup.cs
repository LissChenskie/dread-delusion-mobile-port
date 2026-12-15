using UnityEngine;
public class Wakeup : OneTimeAction
{
	protected override void Perform()
	{
		// Оригинал (batch110): Agent().Wakeup().
		var agent = Agent();
		if (agent != null)
		{
			agent.Wakeup();
		}
	}
}
