using UnityEngine;

public class PerformMeleeAttack : AIState
{
	[Range(0f, 1f)]
	[Header("Attacks")]
	public float attackOne;

	[Range(0f, 1f)]
	public float attackTwo;

	[Range(0f, 1f)]
	public float attackStrong;

	[Range(0f, 1f)]
	public float taunt;

	public bool noConsecutiveTaunts;

	public float consecutiveAttackWeightMultiplier;

	private Agent.MeleeAttackType lastAttackType;

	private bool isDone;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch112): !isDone && IsIdle && !EvaluateTransitions -> Perform().
		if (isDone)
		{
			return;
		}
		var agent = Agent();
		if (agent == null || !agent.IsIdle())
		{
			return;
		}
		if (EvaluateTransitions())
		{
			return;
		}
		Perform();
	}

	public override void Enter()
	{
		// Оригинал (batch112): Perform(); onBecomesIdle += Continue.
		Perform();
		var agent = Agent();
		if (agent != null)
		{
			agent.onBecomesIdle += Continue;
		}
	}

	private void Perform()
	{
		// Оригинал (batch112): Stop; target=GetFirstInput("input"); isDone=false; взвешенный выбор атаки (consecutive-множитель, taunt=0 при noConsecutiveTaunts); MeleeAttack(target, chosen).
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		agent.Stop();
		var data = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		isDone = false;
		float w1 = attackOne;
		if (lastAttackType == Agent.MeleeAttackType.AttackOne)
		{
			w1 *= consecutiveAttackWeightMultiplier;
		}
		float w2 = attackTwo;
		if (lastAttackType == Agent.MeleeAttackType.AttackTwo)
		{
			w2 *= consecutiveAttackWeightMultiplier;
		}
		float w3 = attackStrong;
		if (lastAttackType == Agent.MeleeAttackType.StrongAttack)
		{
			w3 *= consecutiveAttackWeightMultiplier;
		}
		float w4 = taunt;
		if (noConsecutiveTaunts && lastAttackType == Agent.MeleeAttackType.Taunt)
		{
			w4 = 0f;
		}
		var types = new Agent.MeleeAttackType[] { Agent.MeleeAttackType.AttackOne, Agent.MeleeAttackType.AttackTwo, Agent.MeleeAttackType.StrongAttack, Agent.MeleeAttackType.Taunt };
		float[] weights = new float[] { w1, w2, w3, w4 };
		float total = w1 + w2 + w3 + w4;
		Agent.MeleeAttackType chosen = types[0];
		if (total > 0f)
		{
			float roll = UnityEngine.Random.value * total;
			float acc = 0f;
			for (int i = 0; i < weights.Length; i++)
			{
				acc += weights[i];
				if (roll <= acc)
				{
					chosen = types[i];
					break;
				}
			}
		}
		lastAttackType = chosen;
		agent.MeleeAttack(data.target, chosen);
	}

	public override void Exit()
	{
		// Оригинал (batch112): onBecomesIdle -= Continue.
		var agent = Agent();
		if (agent != null)
		{
			agent.onBecomesIdle -= Continue;
		}
	}

	private void Continue()
	{
		// Оригинал (batch112): isDone=true; Resume().
		isDone = true;
		Resume();
	}
}
