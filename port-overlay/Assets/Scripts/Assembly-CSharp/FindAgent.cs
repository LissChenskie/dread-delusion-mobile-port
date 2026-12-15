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
		if (agent == null || choice == FilterChoice.Any)
				{
					return true;
				}
				float v = EvaluateCriterion(c, agent);
				return choice == FilterChoice.Above ? v > comparisonValue : v < comparisonValue;
	}

	private float EvaluateCriterion(Criterion c, Agent agent)
	{
		if (agent == null)
				{
					return 0f;
				}
				var self = Agent();
				switch (c)
				{
					case Criterion.Distance:
						return self != null ? Vector3.Distance(self.transform.position, agent.transform.position) : 0f;
					case Criterion.HP:
						return agent.GetHPFraction();
					case Criterion.MP:
						return agent.GetStaminaFraction();
					case Criterion.Buffed:
						return agent.IsBuffed() ? 1f : 0f;
					case Criterion.Aggression:
						try
						{
							var known = self != null ? self.GetKnownAgents() : null;
							if (known != null && known.TryGetValue(agent, out var knownData))
							{
								return knownData.aggression;
							}
						}
						catch (System.Exception)
						{
						}
						return 0f;
					case Criterion.Random:
						return Random.value;
					default:
						return 0f;
				}
	}

	public static bool MatchDisposition(Agent a, Agent b, Disposition disposition)
	{
		if (a == null || b == null)
				{
					return false;
				}
				switch (disposition)
				{
					case Disposition.Enemy:
						return !a.IsFriendly(b);
					case Disposition.Friendly:
						return a.IsFriendly(b);
					case Disposition.FriendlyPlayer:
						return b.GetComponent<PlayerMove>() != null;
					default:
						return true;
				}
	}

	private bool CheckRadius(Agent other, bool known = false)
	{
		var self = Agent();
				if (self == null || other == null || radiusCheck == RadiusCheck.Ignore)
				{
					return true;
				}
				if (known && radiusCheck == RadiusCheck.ApplyToSeen)
				{
					return true;
				}
				float dist = Vector3.Distance(self.transform.position, other.transform.position);
				return dist <= radius;
	}

	private Agent ProcessAgents(int n)
	{
		var self = Agent();
				if (self == null || agents == null)
				{
					return null;
				}
				if (processed == null)
				{
					processed = new HashSet<Agent>();
				}
				processed.Clear();
				Agent best = null;
				float bestValue = 0f;
				bool haveBest = false;
				for (int i = 0; i < n && i < agents.Length; i++)
				{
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
					float value = 0f;
					if (!EvaluateAgent(ref value, candidate, false))
					{
						continue;
					}
					if (!haveBest)
					{
						best = candidate;
						bestValue = value;
						haveBest = true;
						continue;
					}
					switch (choice)
					{
						case Choice.Lowest:
						case Choice.Below:
							if (value < bestValue) { best = candidate; bestValue = value; }
							break;
						case Choice.Highest:
						case Choice.Above:
							if (value > bestValue) { best = candidate; bestValue = value; }
							break;
						default:
							best = candidate;
							break;
					}
				}
				if (includeKnownAgents)
				{
					try
					{
						var known = self.GetKnownAgents();
						if (known != null)
						{
							foreach (var entry in known)
							{
								var candidate = entry.Key;
								if (candidate == null)
								{
									continue;
								}
								float value = 0f;
								if (!EvaluateAgent(ref value, candidate, true))
								{
									continue;
								}
								bool take = !haveBest
									|| (choice == Choice.Lowest && value < bestValue)
									|| (choice == Choice.Highest && value > bestValue);
								if (take)
								{
									best = candidate;
									bestValue = value;
									haveBest = true;
								}
							}
						}
					}
					catch (System.Exception)
					{
					}
				}
				return best;
	}

	public override string DebugInfo()
	{
		if (debugInfo != null && debugInfo.Length > 0)
				{
					return debugInfo.ToString();
				}
				return $"FindAgent radius={radius} disposition={disposition} criterion={criterion}/{choice}";
	}

	private bool EvaluateAgent(ref float value, Agent agent, bool known)
	{
		var self = Agent();
				if (self == null || agent == null)
				{
					return false;
				}
				if (processed != null && processed.Contains(agent))
				{
					return false;
				}
				if (processed != null)
				{
					processed.Add(agent);
				}
				if (!includeSelf && agent == self)
				{
					return false;
				}
				if (!MatchDisposition(self, agent, disposition))
				{
					return false;
				}
				if (requireLineOfSight && !self.CheckLineOfSight(agent.gameObject))
				{
					return false;
				}
				if (!CheckRadius(agent, known))
				{
					return false;
				}
				value = EvaluateCriterion(criterion, agent);
				if (!EvaluateFilter(criterion, filterChoice, agent))
				{
					return false;
				}
				try
				{
					var knownAgents = self.GetKnownAgents();
					if (knownAgents != null && knownAgents.TryGetValue(agent, out var knownData) && indirectionLimit > 0 && knownData.indirectionLevel > indirectionLimit)
					{
						return false;
					}
				}
				catch (System.Exception)
				{
				}
				if (debugMode)
				{
					if (debugInfo == null)
					{
						debugInfo = new StringBuilder();
					}
					debugInfo.AppendLine($"candidate {agent.name} value={value} known={known}");
				}
				return true;
	}

	public override AIState Evaluate(TransitionData data)
	{
		var self = Agent();
				if (self == null)
				{
					return Traverse("noTargets");
				}
				if (debugInfo != null)
				{
					debugInfo.Clear();
				}
				if (agents == null)
				{
					agents = new GameObject[16];
				}
				int found = 0;
				try
				{
					found = self.FindAgents(radius, ref agents);
				}
				catch (System.Exception ex)
				{
					UnityEngine.Debug.LogWarning($"[FindAgent] FindAgents failed: {ex.Message}");
					return Traverse("noTargets");
				}
				var best = ProcessAgents(found);
				if (best == null)
				{
					return Traverse("noTargets");
				}
				UnityEngine.Debug.Log($"[FindAgent] target '{best.name}' disposition={disposition} criterion={criterion}");
				return Traverse("output");
	}
}
