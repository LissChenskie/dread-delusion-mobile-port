using UnityEngine;
using XNode;

public class Randomly : AITransition
{
	public enum RandomlyMode
	{
		OnEvaluation = 0,
		PeriodicReroll = 1
	}

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public float chance;

	public RandomlyMode mode;

	public float rerollPeriod;

	private float lastEvalTime;

	private float storedRandomValue;

	private float RandomValue()
	{
		if (mode == RandomlyMode.PeriodicReroll)
				{
					float now = Time.time;
					if (rerollPeriod > 0f && now - lastEvalTime >= rerollPeriod)
					{
						lastEvalTime = now;
						storedRandomValue = Random.value;
					}
					return storedRandomValue;
				}
				storedRandomValue = Random.value;
				lastEvalTime = Time.time;
				return storedRandomValue;
	}

	public override AIState Evaluate(TransitionData data)
	{
		float roll = RandomValue();
				bool success = roll < chance;
				return Traverse(success ? "output" : "elseOut");
	}

	public override void ClearState()
	{
		storedRandomValue = 0f;
				lastEvalTime = 0f;
	}
}
