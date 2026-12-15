public class CurrentTarget : AITransition
{
	public override AIState Evaluate(TransitionData data)
	{
		if (data != null) output = data;
		var port = GetOutputPort("output");
		if (port == null || port.Connection == null) return null;
		return port.Connection.node as AIState;
	}
}
