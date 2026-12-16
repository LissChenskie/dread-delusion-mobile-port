using XNode;

[NodeTint("#563133")]
public abstract class AIState : Node
{
	public bool startingNode;

	[Input(ShowBackingValue.Unconnected, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData input;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData output;

	public abstract void AIUpdate(float delta);

	public abstract void Enter();

	public abstract void Exit();

	protected virtual bool TransitionsToSelf()
	{
		return false;
	}

	protected Agent Agent()
	{
		// Оригинал (batch109): ((AINodeGraph)graph).agent
		var g = graph as AINodeGraph;
		return g != null ? g.agent : null;
	}

	protected virtual bool EvaluateTransitions()
	{
		// Оригинал (batch109): ProcessMessages графа -> перебор Outputs через EvaluateTransition(port).
		var g = graph as AINodeGraph;
		if (g != null && g.ProcessMessages())
		{
			return true;
		}
		foreach (var port in Outputs)
		{
			if (EvaluateTransition(port))
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool EvaluateTransition(NodePort port)
	{
		// Оригинал (batch109): по каждой связи порта — StartEvaluationChain, Evaluate(input) перехода;
		// при результате: onNodeTraverse, Exit(), graph.Transition(result) если не самоссылка (или TransitionsToSelf).
		if (port == null)
		{
			return false;
		}
		for (int i = 0; i < port.ConnectionCount; i++)
		{
			var conn = port.GetConnection(i);
			if (conn == null)
			{
				continue;
			}
			AINodeGraph.StartEvaluationChain();
			var trans = conn.node as AITransition;
			if (trans == null)
			{
				continue;
			}
			var result = trans.Evaluate(input);
			if (result != null)
			{
				var g = graph as AINodeGraph;
				if (g != null && g.onNodeTraverse != null)
				{
					g.onNodeTraverse(this, port);
				}
				if (TransitionsToSelf() || result != this)
				{
					Exit();
					if (g != null)
					{
						g.Transition(result);
					}
					return true;
				}
			}
		}
		return false;
	}

	protected virtual bool EvaluateTransition(string portName)
	{
		// Оригинал (batch109): EvaluateTransition(GetOutputPort(portName))
		return EvaluateTransition(GetOutputPort(portName));
	}

	public override object GetValue(NodePort port)
	{
		return output;
	}

	public virtual void ClearState()
	{
	}

	protected void Resume()
	{
		// Оригинал (batch109): graph.immediateResume = true через AINodeGraph.Resume()
		var g = graph as AINodeGraph;
		if (g != null)
		{
			g.Resume();
		}
	}
}
