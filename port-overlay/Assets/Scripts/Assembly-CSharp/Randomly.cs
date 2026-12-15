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
		// Оригинал (batch113): PeriodicReroll — refresh storedRandomValue если now-lastEvalTime > rerollPeriod; lastEvalTime=now всегда; OnEvaluation — свежий Random.value.
		if (mode == RandomlyMode.PeriodicReroll)
		{
			float now = Time.timeSinceLevelLoad;
			if (now - lastEvalTime > rerollPeriod)
			{
				storedRandomValue = Random.value;
			}
			lastEvalTime = now;
			return storedRandomValue;
		}
		return Random.value;
	}

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch113): input=data; RandomValue() < chance -> output, иначе elseOut.
		input = data;
		float roll = RandomValue();
		return Traverse(roll < chance ? "output" : "elseOut");
	}

	public override void ClearState()
	{
		// Оригинал (batch113): пустой.
	}
}
