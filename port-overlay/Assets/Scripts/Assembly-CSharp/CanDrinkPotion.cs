using XNode;

public class CanDrinkPotion : AITransition
{
	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch110): input=data; CanDrinkPotion ? Traverse("output") : Traverse("elseOut").
		input = data;
		var agent = Agent();
		return agent != null && agent.CanDrinkPotion() ? Traverse("output") : Traverse("elseOut");
	}
}
