using UnityEngine;
using XNode;

public class Cooldown : AITransition
{
	public float cooldown;

	private float lastTransitionTime;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch113): input=data; now=timeSinceLevelLoad; now-lastTransitionTime > cooldown -> lastTransitionTime=now, output; иначе elseOut.
		input = data;
		float now = Time.timeSinceLevelLoad;
		if (now - lastTransitionTime > cooldown)
		{
			lastTransitionTime = now;
			return Traverse("output");
		}
		return Traverse("elseOut");
	}

	public override void ClearState()
	{
		// Оригинал (batch113): пустой.
	}
}
