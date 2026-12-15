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
		if (isDone)
				{
					Continue();
				}
	}

	public override void Enter()
	{
		isDone = false;
				Perform();
	}

	private void Perform()
	{
		var agent = Agent();
				if (agent == null)
				{
					return;
				}
				GameObject target = PlayerMove.instance != null ? PlayerMove.instance.gameObject : null;
				if (target == null)
				{
					return;
				}
				Agent.MeleeAttackType chosen;
				if (alwaysOneTwo)
				{
					chosen = lastAttackType == Agent.MeleeAttackType.AttackOne ? Agent.MeleeAttackType.AttackTwo : Agent.MeleeAttackType.AttackOne;
				}
				else
				{
					float wOne = Mathf.Max(0f, attackOne);
					float wTwo = Mathf.Max(0f, attackTwo);
					float wStrong = Mathf.Max(0f, attackStrong);
					float wTaunt = Mathf.Max(0f, taunt);
					if (noConsecutiveTaunts && lastAttackType == Agent.MeleeAttackType.Taunt)
					{
						wTaunt = 0f;
					}
					else if (lastAttackType == Agent.MeleeAttackType.Taunt)
					{
						wTaunt *= consecutiveAttackWeightMultiplier > 0f ? consecutiveAttackWeightMultiplier : 0.5f;
					}
					float total = wOne + wTwo + wStrong + wTaunt;
					if (total <= 0f)
					{
						chosen = Agent.MeleeAttackType.AttackOne;
					}
					else
					{
						float roll = Random.value * total;
						if (roll < wOne) chosen = Agent.MeleeAttackType.AttackOne;
						else if (roll < wOne + wTwo) chosen = Agent.MeleeAttackType.AttackTwo;
						else if (roll < wOne + wTwo + wStrong) chosen = Agent.MeleeAttackType.StrongAttack;
						else chosen = Agent.MeleeAttackType.Taunt;
					}
				}
				lastAttackType = chosen;
				agent.MeleeAttack(target, chosen);
				UnityEngine.Debug.Log($"[MeleeAttack] performed {chosen}");
				isDone = true;
	}

	public override void Exit()
	{
		isDone = false;
	}

	private void Continue()
	{
		Resume();
	}
}
