using XNode;

[NodeTint("#2c7182")]
public abstract class AITransition : Node
{
	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData input;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData output;

	protected Agent Agent()
	{
		// Оригинал (batch109): ((AINodeGraph)graph).agent
		var g = graph as AINodeGraph;
		return g != null ? g.agent : null;
	}

	public abstract AIState Evaluate(TransitionData data);

	public override object GetValue(NodePort port)
	{
		return output;
	}

	protected AIState Traverse(string portName)
	{
		// Оригинал (batch109): порт -> onNodeTraverse -> IsConnected -> узел AIState напрямую,
		// иначе AITransition: CheckEvaluationChain-гард и Evaluate(this.input) цепочки.
		var port = GetOutputPort(portName);
		var g = graph as AINodeGraph;
		if (g != null && g.onNodeTraverse != null)
		{
			g.onNodeTraverse(this, port);
		}
		if (port == null || !port.IsConnected)
		{
			return null;
		}
		var conn = port.Connection;
		var node = conn != null ? conn.node : null;
		var state = node as AIState;
		if (state != null)
		{
			return state;
		}
		var trans = node as AITransition;
		if (trans == null)
		{
			return null;
		}
		if (!AINodeGraph.CheckEvaluationChain(trans))
		{
			return null;
		}
		return trans.Evaluate(input);
	}

	public virtual void ClearState()
	{
	}

	public virtual string DebugInfo()
	{
		// Оригинал (batch109): return string.Empty
		return "";
	}
}
