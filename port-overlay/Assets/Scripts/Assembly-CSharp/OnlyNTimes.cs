using XNode;

public class OnlyNTimes : AITransition
{
	public int times;

	private int count;

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public override AIState Evaluate(TransitionData data)
	{
		count++;
				if (count <= times)
				{
					return Traverse("output");
				}
				return Traverse("elseOut");
	}

	public override void ClearState()
	{
		count = 0;
	}
}
