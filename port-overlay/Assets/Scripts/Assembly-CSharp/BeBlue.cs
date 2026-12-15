using UnityEngine;

public class BeBlue : AIState
{
	private Color oldColor;

	public override void Enter()
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				var rend = agent.GetComponentInChildren<Renderer>(true);
				if (rend != null && rend.material != null)
				{
					oldColor = rend.material.color;
					rend.material.color = Color.blue;
				}
	}

	public override void AIUpdate(float delta)
	{
	// База AIUpdate абстрактна в порту; оригинал делегирует в базовую реализацию.
	}

	public override void Exit()
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				var rend = agent.GetComponentInChildren<Renderer>(true);
				if (rend != null && rend.material != null)
				{
					rend.material.color = oldColor;
				}
	}
}
