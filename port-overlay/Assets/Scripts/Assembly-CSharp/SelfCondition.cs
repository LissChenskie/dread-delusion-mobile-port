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
		// Оригинал (batch111): setTargetToSelf -> data.target = своя GO; input = data;
		// HP/Stamina: сравнение fraction с value (Less/GreaterOrEqual); MP -> всегда elseOut;
		// KnownAllies/KnownEnemies: подсчёт известных агентов (не себя, IsActive, MatchDisposition) vs (int)value.
		if (setTargetToSelf)
		{
			var selfForTarget = Agent();
			if (selfForTarget != null)
			{
				data = new TransitionData { target = selfForTarget.gameObject };
			}
		}
		input = data;
		switch (condition)
		{
			case Condition.HP:
			{
				var agent = Agent();
				if (agent == null)
				{
					return Traverse("elseOut");
				}
				float frac = agent.GetHPFraction();
				bool pass = comparison == Comparison.Less ? frac < value : frac >= value;
				return Traverse(pass ? "output" : "elseOut");
			}
			case Condition.Stamina:
			{
				var agent = Agent();
				if (agent == null)
				{
					return Traverse("elseOut");
				}
				float frac = agent.GetStaminaFraction();
				bool pass = comparison == Comparison.Less ? frac < value : frac >= value;
				return Traverse(pass ? "output" : "elseOut");
			}
			case Condition.KnownAllies:
			case Condition.KnownEnemies:
			{
				bool allies = condition != Condition.KnownEnemies;
				var self = Agent();
				if (self == null)
				{
					return Traverse("elseOut");
				}
				var known = self.GetKnownAgents();
				int count = 0;
				if (known != null)
				{
					foreach (var kv in known)
					{
						var other = kv.Key;
						if (other == null)
						{
							continue;
						}
						if ((UnityEngine.Object)other == (UnityEngine.Object)self)
						{
							continue;
						}
						if (!other.IsActive())
						{
							continue;
						}
						var disp = allies ? FindAgent.Disposition.Friendly : FindAgent.Disposition.Enemy;
						if (!FindAgent.MatchDisposition(self, other, disp))
						{
							continue;
						}
						count++;
					}
				}
				int threshold = (int)value;
				bool pass = comparison == Comparison.Less ? count < threshold : count >= threshold;
				return Traverse(pass ? "output" : "elseOut");
			}
			default:
				return Traverse("elseOut");
		}
	}
}
