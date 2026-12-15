using XNode;

[NodeTint("#85862c")]
public class ReturnToStart : AITransition
{
	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch110): return ((AINodeGraph)graph).startingNode.
		var g = graph as AINodeGraph;
		return g != null ? g.startingNode : null;
	}
}
