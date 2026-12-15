using XNode;

public class EnemyLevel : AITransition
{
	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public EnemyController.CombatantLevel level;

	public bool orHigher;

	public override AIState Evaluate(TransitionData data)
	{
		var ec = Agent() as EnemyController;
		if (ec != null && ec.mySpawner != null)
		{
			var lvl = ec.mySpawner.EffectiveLevel();
			if (lvl == level || (orHigher && lvl > level))
			{
				output = data;
				return Traverse("output");
			}
		}
		elseOut = data;
		return Traverse("elseOut");
	}
}
