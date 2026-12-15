using UnityEngine;
public class DrinkPotion : OneTimeAction
{
	protected override void Perform()
	{
		// Оригинал (batch110): Agent().Stop(); Agent().DrinkPotion().
		var agent = Agent();
		if (agent != null)
		{
			agent.Stop();
			agent.DrinkPotion();
		}
	}
}
