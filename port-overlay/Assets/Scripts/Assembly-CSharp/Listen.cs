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

	internal TransitionData incomingData;

	private bool queued;

	public QueueType queueType;

	public bool CanQueue(TransitionData data)
	{
		// Оригинал (batch109): Unrestricted -> true; иначе !queued. data игнорируется.
		if (queueType == QueueType.Unrestricted)
		{
			return true;
		}
		return !queued;
	}

	public void SetQueued(TransitionData data)
	{
		incomingData = data;
				queued = true;
	}

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch109): input = incomingData; queued = false; return Traverse("output"). data игнорируется.
		input = incomingData;
		queued = false;
		return Traverse("output");
	}
}
