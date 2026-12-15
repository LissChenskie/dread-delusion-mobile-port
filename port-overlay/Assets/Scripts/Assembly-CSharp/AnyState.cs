using UnityEngine;
using XNode;

[NodeTint("#418a49")]
public class AnyState : AITransition
{
	internal TransitionData incomingData;

	[HideInInspector]
	public bool hasBeenTriggered;

	public void SetData(TransitionData data)
	{
		// Оригинал (batch109): только incomingData = data.
		incomingData = data;
	}

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch109): если !hasBeenTriggered — hasBeenTriggered=true, input=incomingData, Traverse("output"); иначе null.
		if (!hasBeenTriggered)
		{
			input = incomingData;
			hasBeenTriggered = true;
			return Traverse("output");
		}
		return null;
	}
}
