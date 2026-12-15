using UnityEngine;
public class DrinkPotion : OneTimeAction
{
	protected override void Perform()
	{
		var agent = Agent();
				if (agent != null)
				{
					agent.DrinkPotion();
				}
	}
}
