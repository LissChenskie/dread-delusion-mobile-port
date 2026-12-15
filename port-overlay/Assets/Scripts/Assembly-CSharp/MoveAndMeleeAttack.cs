using UnityEngine;

public class MoveAndMeleeAttack : AIState
{
	public float stoppingDistance;

	public float attackAngle;

	public bool attackImmediatelyIfAble;

	[Range(0f, 1f)]
	[Header("Attacks")]
	public float attackOne;

	[Range(0f, 1f)]
	public float attackTwo;

	[Range(0f, 1f)]
	public float attackStrong;

	[Range(0f, 1f)]
	public float taunt;

	public bool alwaysOneTwo;

	public bool noConsecutiveTaunts;

	public float consecutiveAttackWeightMultiplier;

	private bool attackFinished;

	private Agent.MeleeAttackType lastAttackType;

	public override void AIUpdate(float delta)
	{
		if (attackFinished)
				{
					return;
				}
				if (AttackIfInRange())
				{
					Perform();
				}
				else
				{
					var agent = Agent();
					if (agent != null && PlayerMove.instance != null)
					{
						agent.Follow(PlayerMove.instance.transform, stoppingDistance > 0f ? stoppingDistance : 2f, false);
					}
				}
	}

	private bool AttackIfInRange()
	{
		var agent = Agent();
				if (agent == null || PlayerMove.instance == null)
				{
					return false;
				}
				Vector3 self = agent.transform.position;
				Vector3 targetPos = PlayerMove.instance.transform.position;
				float dist = Vector3.Distance(self, targetPos);
				float stop = stoppingDistance > 0f ? stoppingDistance : 2.5f;
				if (dist > stop)
				{
					return false;
				}
				if (attackAngle > 0f && attackAngle < 180f)
				{
					Vector3 toTarget = targetPos - self;
					toTarget.y = 0f;
					if (toTarget.sqrMagnitude > 0.01f)
					{
						float angle = Vector3.Angle(agent.transform.forward, toTarget.normalized);
						if (angle > attackAngle)
						{
							agent.Look(targetPos);
							return false;
						}
					}
				}
				return true;
	}

	public override void Enter()
	{
		attackFinished = false;
				if (attackImmediatelyIfAble && AttackIfInRange())
				{
					Perform();
				}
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
				global::Agent.MeleeAttackType chosen;
				if (alwaysOneTwo)
				{
					chosen = lastAttackType == global::Agent.MeleeAttackType.AttackOne ? global::Agent.MeleeAttackType.AttackTwo : global::Agent.MeleeAttackType.AttackOne;
				}
				else
				{
					float wOne = Mathf.Max(0f, attackOne);
					float wTwo = Mathf.Max(0f, attackTwo);
					float wStrong = Mathf.Max(0f, attackStrong);
					float wTaunt = Mathf.Max(0f, taunt);
					if (noConsecutiveTaunts && lastAttackType == global::Agent.MeleeAttackType.Taunt)
					{
						wTaunt = 0f;
					}
					else if (lastAttackType == global::Agent.MeleeAttackType.Taunt)
					{
						wTaunt *= consecutiveAttackWeightMultiplier > 0f ? consecutiveAttackWeightMultiplier : 0.5f;
					}
					float total = wOne + wTwo + wStrong + wTaunt;
					if (total <= 0f)
					{
						chosen = global::Agent.MeleeAttackType.AttackOne;
					}
					else
					{
						float roll = Random.value * total;
						if (roll < wOne) chosen = global::Agent.MeleeAttackType.AttackOne;
						else if (roll < wOne + wTwo) chosen = global::Agent.MeleeAttackType.AttackTwo;
						else if (roll < wOne + wTwo + wStrong) chosen = global::Agent.MeleeAttackType.StrongAttack;
						else chosen = global::Agent.MeleeAttackType.Taunt;
					}
				}
				lastAttackType = chosen;
				agent.MeleeAttack(target, chosen);
				UnityEngine.Debug.Log($"[MeleeAttack] performed {chosen}");
				attackFinished = true;
				AfterAttack();
	}

	public override void Exit()
	{
		attackFinished = false;
	}

	private void AfterAttack()
	{
		Resume();
	}
}
