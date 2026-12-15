using System.Collections.Generic;
using System.Text;
using UnityEngine;
using XNode;

public class FindAgent : AITransition
{
	public enum Criterion
	{
		Distance = 0,
		HP = 1,
		MP = 2,
		Buffed = 3,
		Aggression = 4,
		Random = 5
	}

	public enum Choice
	{
		Lowest = 0,
		Highest = 1,
		Below = 2,
		Above = 3
	}

	public enum FilterChoice
	{
		Any = 0,
		Above = 1,
		Below = 2
	}

	public enum Disposition
	{
		Any = 0,
		Enemy = 1,
		Friendly = 2,
		FriendlyPlayer = 3
	}

	public enum RadiusCheck
	{
		ApplyToAll = 0,
		ApplyToKnown = 1,
		ApplyToSeen = 2,
		Ignore = 3
	}

	[Output(ShowBackingValue.Never, ConnectionType.Multiple, TypeConstraint.None, false)]
	public TransitionData noTargets;

	public float radius;

	public Disposition disposition;

	public Criterion filterCriterion;

	public FilterChoice filterChoice;

	public float comparisonValue;

	public Criterion criterion;

	public Choice choice;

	public bool includeKnownAgents;

	public int indirectionLimit;

	public bool includeSelf;

	public bool requireLineOfSight;

	public RadiusCheck radiusCheck;

	public bool debugMode;

	private Collider[] colliders;

	private GameObject[] agents;

	private HashSet<Agent> processed;

	private StringBuilder debugInfo;

	private bool EvaluateFilter(Criterion c, FilterChoice choice, Agent agent)
	{
		// Оригинал (batch111): Any -> true; Above -> EvaluateCriterion >= comparisonValue; Below -> false (бинарное поведение оригинала).
		if (choice == FilterChoice.Any)
		{
			return true;
		}
		float v = EvaluateCriterion(c, agent);
		if (choice == FilterChoice.Above)
		{
			return v >= comparisonValue;
		}
		return false;
	}

	private float EvaluateCriterion(Criterion c, Agent agent)
	{
		// Оригинал (batch111): Distance -> sqrMagnitude до агента; HP -> GetHPFraction; MP -> 0; Buffed -> IsBuffed?1:0;
		// Aggression -> BonusAggression + known.aggression (нет записи -> 0); Random -> 0.
		switch (c)
		{
			case Criterion.Distance:
			{
				var self = Agent();
				if (self == null || agent == null)
				{
					return 0f;
				}
				return (self.transform.position - agent.transform.position).sqrMagnitude;
			}
			case Criterion.HP:
				return agent != null ? agent.GetHPFraction() : 0f;
			case Criterion.Buffed:
				return agent != null && agent.IsBuffed() ? 1f : 0f;
			case Criterion.Aggression:
			{
				var self = Agent();
				if (self == null || agent == null)
				{
					return 0f;
				}
				var known = self.GetKnownAgents();
				Agent.KnownAgentData data;
				if (known == null || !known.TryGetValue(agent, out data))
				{
					return 0f;
				}
				return agent.BonusAggression() + data.aggression;
			}
			default:
				return 0f;
		}
	}

	public static bool MatchDisposition(Agent a, Agent b, Disposition disposition)
	{
		// Оригинал (batch111): Any->true; Enemy->!a.IsFriendly(b); Friendly->a.IsFriendly(b); FriendlyPlayer->a.IsFriendly(b) && b is PlayerAgent.
		switch (disposition)
		{
			case Disposition.Enemy:
				return !a.IsFriendly(b);
			case Disposition.Friendly:
				return a.IsFriendly(b);
			case Disposition.FriendlyPlayer:
				if (!a.IsFriendly(b))
				{
					return false;
				}
				return (UnityEngine.Object)(b as PlayerAgent) != null;
			default:
				return true;
		}
	}

	private bool CheckRadius(Agent other, bool known = false)
	{
		// Оригинал (batch111): Ignore -> true; ApplyToAll -> проверка всегда; ApplyToKnown только для known; ApplyToSeen только для !known; дистанция < radius.
		if (radiusCheck == RadiusCheck.Ignore)
		{
			return true;
		}
		bool apply = radiusCheck == RadiusCheck.ApplyToAll || (known && radiusCheck == RadiusCheck.ApplyToKnown) || (!known && radiusCheck == RadiusCheck.ApplyToSeen);
		if (!apply)
		{
			return true;
		}
		var self = Agent();
		if (self == null || other == null)
		{
			return false;
		}
		return Vector3.Distance(self.transform.position, other.transform.position) < radius;
	}

	private Agent ProcessAgents(int n)
	{
		// Оригинал (batch111): detected-цикл по agents[0..n) с EvaluateAgent(ref bestValue=+inf); при null best и includeKnownAgents — цикл по known с проверкой indirectionLimit; затем includeSelf-блок.
		float bestValue = float.PositiveInfinity;
		Agent best = null;
		if (debugInfo == null)
		{
			debugInfo = new StringBuilder();
		}
		for (int i = 0; i < n; i++)
		{
			if (agents == null || i >= agents.Length)
			{
				break;
			}
			var go = agents[i];
			if (go == null)
			{
				continue;
			}
			var candidate = go.GetComponent<Agent>();
			if (candidate == null)
			{
				continue;
			}
			debugInfo.Append("(detected) " + candidate.gameObject.name);
			if (EvaluateAgent(ref bestValue, candidate, false))
			{
				best = candidate;
				debugInfo.Append(" [OK]\n");
			}
			else
			{
				debugInfo.Append(" [X]\n");
			}
		}
		if (best == null && includeKnownAgents)
		{
			bestValue = float.PositiveInfinity;
			var self = Agent();
			var known = self != null ? self.GetKnownAgents() : null;
			if (known != null)
			{
				foreach (var kv in known)
				{
					var other = kv.Key;
					if (other == null)
					{
						continue;
					}
					debugInfo.Append(string.Format("(known:{0}) {1} {2:0.00}s", kv.Value.indirectionLevel, other.gameObject.name, kv.Value.remainingTime));
					if (kv.Value.indirectionLevel > indirectionLimit)
					{
						debugInfo.Append(" [X]\n");
						continue;
					}
					if (EvaluateAgent(ref bestValue, other, true))
					{
						best = other;
						debugInfo.Append(" [OK]\n");
					}
					else
					{
						debugInfo.Append(" [X]\n");
					}
				}
			}
		}
		if (includeSelf)
		{
			var self = Agent();
			if (self != null && EvaluateAgent(ref bestValue, self, false))
			{
				best = self;
				debugInfo.Append("[SELF] [OK]\n");
			}
		}
		return best;
	}

	public override string DebugInfo()
	{
		// Оригинал (batch111): return debugInfo.ToString().
		return debugInfo != null ? debugInfo.ToString() : "";
	}

	private bool EvaluateAgent(ref float value, Agent agent, bool known)
	{
		// Оригинал (batch111): null/self/MatchDisposition/IsActive гарды; inline radius-check; LOS; inline-фильтр по criterion (Above -> >= comparisonValue, Below -> false);
		// выбор по choice: Lowest/Highest обновляют value при улучшении; Below -> newVal < comparisonValue (без обновления); Above -> newVal > comparisonValue (с обновлением).
		if (agent == null)
		{
			return false;
		}
		var self = Agent();
		if (self == null)
		{
			return false;
		}
		if ((UnityEngine.Object)agent == (UnityEngine.Object)self)
		{
			return false;
		}
		if (!MatchDisposition(self, agent, disposition))
		{
			return false;
		}
		if (!agent.IsActive())
		{
			return false;
		}
		if (radiusCheck != RadiusCheck.Ignore)
		{
			bool apply = radiusCheck == RadiusCheck.ApplyToAll || (known && radiusCheck == RadiusCheck.ApplyToKnown) || (!known && radiusCheck == RadiusCheck.ApplyToSeen);
			if (apply)
			{
				float dist = Vector3.Distance(self.transform.position, agent.transform.position);
				if (!(radius > dist))
				{
					return false;
				}
			}
		}
		if (requireLineOfSight && !self.CheckLineOfSight(agent.gameObject))
		{
			return false;
		}
		if (filterChoice != FilterChoice.Any)
		{
			float fv = EvaluateCriterion(criterion, agent);
			if (filterChoice == FilterChoice.Above)
			{
				if (fv < comparisonValue)
				{
					return false;
				}
			}
			else
			{
				return false;
			}
		}
		float newVal = EvaluateCriterion(criterion, agent);
		switch (choice)
		{
			case Choice.Lowest:
				if (value <= newVal)
				{
					return false;
				}
				value = newVal;
				return true;
			case Choice.Highest:
				if (newVal <= value)
				{
					return false;
				}
				value = newVal;
				return true;
			case Choice.Below:
				return comparisonValue > newVal;
			case Choice.Above:
				if (newVal <= comparisonValue)
				{
					return false;
				}
				value = newVal;
				return true;
			default:
				return false;
		}
	}

	public override AIState Evaluate(TransitionData data)
	{
		// Оригинал (batch111): debugInfo.Clear; found=FindAgents(radius, ref agents); best=ProcessAgents(found);
		// includeKnownAgents: NotifyAgent каждому найденному (indirection 0); best==null -> output=data + Traverse(noTargets); иначе input={best} + Traverse(output).
		if (debugInfo == null)
		{
			debugInfo = new StringBuilder();
		}
		debugInfo.Clear();
		var self = Agent();
		if (self == null)
		{
			output = data;
			return Traverse("noTargets");
		}
		if (agents == null)
		{
			agents = new GameObject[32];
		}
		int found = self.FindAgents(radius, ref agents);
		var best = ProcessAgents(found);
		if (includeKnownAgents && found > 0 && agents != null)
		{
			for (int i = 0; i < found && i < agents.Length; i++)
			{
				var go = agents[i];
				if (go == null)
				{
					continue;
				}
				var candidate = go.GetComponent<Agent>();
				if (candidate != null)
				{
					self.NotifyAgent(candidate, 0, 0f);
				}
			}
		}
		if (best == null)
		{
			output = data;
			return Traverse("noTargets");
		}
		input = new TransitionData { target = best.gameObject };
		return Traverse("output");
	}
}
