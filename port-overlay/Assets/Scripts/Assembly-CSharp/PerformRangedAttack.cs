using UnityEngine;
public class PerformRangedAttack : OneTimeAction
{
	protected override void Perform()
	{
		// Оригинал (batch110): Stop; data=GetFirstInput("input"); Agent().RangedAttack(data.target); лог "{0} attacks {1}".
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		agent.Stop();
		var data = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		agent.RangedAttack(data.target);
		UnityEngine.Debug.Log(string.Format("{0} attacks {1}", agent.gameObject.name, data.target));
	}
}
