using XNode;

[NodeTint("#418a49")]
public class Listen : AITransition
{
	public enum QueueType
	{
		Unrestricted = 0,
		OncePerTarget = 1,
		One = 2
	}

	public Message.Type type;

	private TransitionData incomingData;

	private bool queued;

	public QueueType queueType;

	public bool CanQueue(TransitionData data)
	{

				switch (queueType)
				{
					case QueueType.One:
						return !queued;
					case QueueType.OncePerTarget:
						return !queued || incomingData.Equals(data) == false;
					default:
						return true;
				}
	}

	public void SetQueued(TransitionData data)
	{
		incomingData = data;
				queued = true;
	}

	public override AIState Evaluate(TransitionData data)
	{
		if (queued)
				{
					queued = false;
					return Traverse("output");
				}
				return Traverse("elseOut");
	}
}
