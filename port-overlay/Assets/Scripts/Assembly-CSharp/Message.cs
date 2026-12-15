using UnityEngine;

public class Message : AITransition
{
	public enum Type
	{
		Alert = 0,
		RequestHeal = 1,
		RequestAttack = 2,
		ShareTargetList = 3,
		Attack = 4,
		PlayerApproach = 5
	}

	public Type type;

	public float range;

	public FindAgent.Disposition disposition;

	private GameObject[] agents;

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch109): input=data -> result=Traverse("output") -> null?return null ->
		// FindAgents(range, ref agents): по агентам MatchDisposition -> действия по type:
		// RequestHeal/Attack -> NotifyMessage(type, {own GO}); RequestAttack -> GetFirstInput("input"); ShareTargetList -> NotifyAgent известным.
		input = data;
		var result = Traverse("output");
		if (result == null)
		{
			return null;
		}
		var self = Agent();
		if (self == null)
		{
			return result;
		}
		int count = self.FindAgents(range, ref agents);
		for (int i = 0; i < count; i++)
		{
			if (agents == null || i >= agents.Length || agents[i] == null)
			{
				continue;
			}
			var other = agents[i].GetComponent<Agent>();
			if (other == null)
			{
				continue;
			}
			if ((UnityEngine.Object)other == (UnityEngine.Object)self)
			{
				continue;
			}
			if (!FindAgent.MatchDisposition(self, other, disposition))
			{
				continue;
			}
			switch (type)
			{
				case Type.RequestHeal:
				{
					other.NotifyMessage(Type.RequestHeal, new TransitionData { target = self.gameObject });
					break;
				}
				case Type.RequestAttack:
				{
					var attackData = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
					other.NotifyMessage(Type.RequestAttack, attackData);
					break;
				}
				case Type.ShareTargetList:
				{
					var known = self.GetKnownAgents();
					if (known != null)
					{
						foreach (var kv in known)
						{
							other.NotifyAgent(kv.Key, kv.Value.indirectionLevel + 1, 0f);
						}
					}
					break;
				}
				case Type.Attack:
				{
					other.NotifyMessage(Type.Attack, new TransitionData { target = self.gameObject });
					break;
				}
			}
		}
		return result;
	}
}
