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
		if (data == null)
				{
					return false;
				}
				switch (queueType)
				{
					case QueueType.One:
						return !queued;
					case QueueType.OncePerTarget:
						return incomingData == null || incomingData != data;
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
		if (queued && incomingData != null)
				{
					queued = false;
					var captured = incomingData;
					incomingData = null;
					return Traverse("output");
				}
				return Traverse("elseOut");
	}
}
