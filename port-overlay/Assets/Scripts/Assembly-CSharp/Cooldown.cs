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
		float now = Time.time;
				if (now - lastTransitionTime >= cooldown)
				{
					lastTransitionTime = now;
					return Traverse("output");
				}
				return Traverse("elseOut");
	}

	public override void ClearState()
	{
		lastTransitionTime = 0f;
	}
}
