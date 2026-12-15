using XNode;

public class CheckLineOfSight : AITransition
{
	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch110): input=data; CheckLineOfSight(input.target) ? Traverse("output") : Traverse("elseOut").
		input = data;
		var agent = Agent();
		return agent != null && agent.CheckLineOfSight(input.target) ? Traverse("output") : Traverse("elseOut");
	}
}
