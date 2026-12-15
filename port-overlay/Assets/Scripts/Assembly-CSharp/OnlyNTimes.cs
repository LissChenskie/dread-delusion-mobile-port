using XNode;

public class OnlyNTimes : AITransition
{
	public int times;

	private int count;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch113): input=data; count < times -> count++, output; иначе elseOut.
		input = data;
		if (count < times)
		{
			count++;
			return Traverse("output");
		}
		return Traverse("elseOut");
	}

	public override void ClearState()
	{
		// Оригинал (batch113): пустой (count не сбрасывается).
	}
}
