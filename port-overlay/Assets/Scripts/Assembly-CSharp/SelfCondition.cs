using UnityEngine;
using XNode;

public class SelfCondition : AITransition
{
	public enum Condition
	{
		HP = 0,
		MP = 1,
		Stamina = 2,
		KnownAllies = 3,
		KnownEnemies = 4
	}

	public enum Comparison
	{
		Less = 0,
		GreaterOrEqual = 1
	}

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData elseOut;

	public Condition condition;

	public Comparison comparison;

	public bool setTargetToSelf;

	public float value;

	public override AIState Evaluate(TransitionData data)
	{
		var agent = Agent();
				if (agent == null)
				{
					return Traverse("elseOut");
				}
				float actual = 0f;
				switch (condition)
				{
					case Condition.HP:
						actual = agent.GetHPFraction();
						break;
					case Condition.MP:
					case Condition.Stamina:
						actual = agent.GetStaminaFraction();
						break;
					case Condition.KnownAllies:
					case Condition.KnownEnemies:
						actual = CountKnown(agent, condition == Condition.KnownAllies);
						break;
				}
				bool pass = comparison == Comparison.Less ? actual < value : actual >= value;
				if (pass && setTargetToSelf)
				{
					UnityEngine.Debug.Log("[SelfCondition] target set to self (data target unsupported in port graph)");
				}
				return Traverse(pass ? "output" : "elseOut");
	}
	private float CountKnown(Agent agent, bool allies)
	{
		try
		{
			var known = agent.GetKnownAgents();
			if (known == null)
			{
				return 0f;
			}
			int count = 0;
			foreach (var entry in known)
			{
				if (entry.Key == null)
				{
					continue;
				}
				bool friendly = agent.IsFriendly(entry.Key);
				if (allies ? friendly : !friendly)
				{
					count++;
				}
			}
			return count;
		}
		catch (System.Exception)
		{
			return 0f;
		}
	}
}
