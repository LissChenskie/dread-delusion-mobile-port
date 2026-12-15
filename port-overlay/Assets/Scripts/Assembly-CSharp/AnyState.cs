using UnityEngine;
using XNode;

[NodeTint("#418a49")]
public class AnyState : AITransition
{
	private TransitionData incomingData;

	[HideInInspector]
	public bool hasBeenTriggered;

	public void SetData(TransitionData data)
	{
		incomingData = data;
				hasBeenTriggered = true;
	}

	public override AIState Evaluate(TransitionData data)
	{
		if (hasBeenTriggered)
				{
					hasBeenTriggered = false;
					return Traverse("output");
				}
				return null;
	}
}
