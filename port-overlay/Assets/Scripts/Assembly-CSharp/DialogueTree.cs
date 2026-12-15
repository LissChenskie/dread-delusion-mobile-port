using UnityEngine;
using XNode;

// Порт (batch32): корень = узел диалога без входящих связей, иначе первый узел.
[CreateAssetMenu]
public class DialogueTree : NodeGraph
{
	public DialogueGraphNode GetRootNode()
	{
		DialogueGraphNode first = null;
		if (nodes != null)
		{
			foreach (var n in nodes)
			{
				var dgn = n as DialogueGraphNode;
				if (dgn == null)
				{
					continue;
				}
				if (first == null)
				{
					first = dgn;
				}
				bool hasInput = false;
				foreach (var port in dgn.Inputs)
				{
					if (port != null && port.ConnectionCount > 0)
					{
						hasInput = true;
						break;
					}
				}
				if (!hasInput)
				{
					return dgn;
				}
			}
		}
		return first;
	}
}
