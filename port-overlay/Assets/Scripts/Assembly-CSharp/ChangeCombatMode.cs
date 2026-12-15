public class ChangeCombatMode : AITransition
{
	public EnemyController.CombatModes mode;

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch110): input=data; (Agent() as EnemyController)?.CombatMode(mode); Traverse("output").
		input = data;
		var ec = Agent() as EnemyController;
		if (ec != null)
		{
			ec.CombatMode(mode);
		}
		return Traverse("output");
	}
}
