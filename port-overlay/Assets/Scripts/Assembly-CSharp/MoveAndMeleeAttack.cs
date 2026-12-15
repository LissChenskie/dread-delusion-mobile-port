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

	private global::Agent.MeleeAttackType lastAttackType;

	public override void AIUpdate(float delta)
	{
		// Оригинал (batch110): output=GetFirstInput каждый кадр; IsIdle -> EvaluateTransitions -> !AttackIfInRange -> Follow снова.
		output = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		var agent = Agent();
		if (agent == null || !agent.IsIdle())
		{
			return;
		}
		if (EvaluateTransitions())
		{
			return;
		}
		if (AttackIfInRange())
		{
			return;
		}
		if (output.target != null)
		{
			agent.Follow(output.target.transform, stoppingDistance * 0.6f, true);
		}
	}

	private bool AttackIfInRange()
	{
		// Оригинал (batch110): dist=|toTarget|-радиусы сторон < stoppingDistance и угол < attackAngle и !IsBlockedByDoor -> лог " attacks!" + Perform + true.
		if (output.target == null)
		{
			return false;
		}
		var agent = Agent();
		if (agent == null)
		{
			return false;
		}
		Vector3 toTarget = output.target.transform.position - agent.transform.position;
		float dist = toTarget.magnitude - agent.Radius();
		var targetAgent = output.target.GetComponent<Agent>();
		if (targetAgent != null)
		{
			dist -= targetAgent.Radius();
		}
		float angle = Vector3.Angle(agent.transform.forward, toTarget);
		if (stoppingDistance <= dist)
		{
			return false;
		}
		if (attackAngle <= angle)
		{
			return false;
		}
		if (agent.IsBlockedByDoor())
		{
			return false;
		}
		UnityEngine.Debug.Log(agent.gameObject.name + " attacks!");
		Perform();
		return true;
	}

	public override void Enter()
	{
		// Оригинал (batch110): output=GetFirstInput("input") -> Follow(target, stoppingDistance*0.6, true); onBecomesIdle+=Perform; ReadyMeleeAttack; лог; idle->AttackIfInRange.
		output = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		var agent = Agent();
		if (agent != null && output.target != null)
		{
			agent.Follow(output.target.transform, stoppingDistance * 0.6f, true);
		}
		if (agent != null)
		{
			agent.onBecomesIdle += Perform;
			agent.ReadyMeleeAttack();
			UnityEngine.Debug.Log(agent.gameObject.name + " entered Move And Attack");
			if (attackImmediatelyIfAble && agent.IsIdle())
			{
				UnityEngine.Debug.Log(agent.gameObject.name + " idle, tries to immediately attack");
				AttackIfInRange();
			}
		}
	}

	private void Perform()
	{
		// Оригинал (batch110): Stop; target=GetFirstInput; attackFinished=false; взвешенный выбор (attackOne/Two/Strong/Taunt с consecutive-множителем текущего типа; taunt=0 при noConsecutiveTaunts после Taunt); alwaysOneTwo: AttackOne->AttackOneTwo; MeleeAttack; лог "{0} attacks {1} with {2}".
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		agent.Stop();
		var data = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		attackFinished = false;
		float w1 = attackOne;
		if (lastAttackType == global::Agent.MeleeAttackType.AttackOne)
		{
			w1 *= consecutiveAttackWeightMultiplier;
		}
		float w2 = attackTwo;
		if (lastAttackType == global::Agent.MeleeAttackType.AttackTwo)
		{
			w2 *= consecutiveAttackWeightMultiplier;
		}
		float w3 = attackStrong;
		if (lastAttackType == global::Agent.MeleeAttackType.StrongAttack)
		{
			w3 *= consecutiveAttackWeightMultiplier;
		}
		float w4 = taunt;
		if (noConsecutiveTaunts && lastAttackType == global::Agent.MeleeAttackType.Taunt)
		{
			w4 = 0f;
		}
		var types = new global::Agent.MeleeAttackType[] { global::Agent.MeleeAttackType.AttackOne, global::Agent.MeleeAttackType.AttackTwo, global::Agent.MeleeAttackType.StrongAttack, global::Agent.MeleeAttackType.Taunt };
		float[] weights = new float[] { w1, w2, w3, w4 };
		float total = w1 + w2 + w3 + w4;
		global::Agent.MeleeAttackType chosen = types[0];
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
		global::Agent.MeleeAttackType finalType = chosen;
		if (alwaysOneTwo && chosen == global::Agent.MeleeAttackType.AttackOne)
		{
			finalType = global::Agent.MeleeAttackType.AttackOneTwo;
		}
		agent.MeleeAttack(data.target, finalType);
		UnityEngine.Debug.Log(string.Format("{0} attacks {1} with {2}", agent.gameObject.name, data.target, finalType));
	}

	public override void Exit()
	{
		// Оригинал (batch110): Agent().StopFollowing(); onBecomesIdle -= Perform.
		var agent = Agent();
		if (agent != null)
		{
			agent.StopFollowing();
			agent.onBecomesIdle -= Perform;
		}
	}

	private void AfterAttack()
	{
		// Оригинал (batch110): attackFinished=true; если Agent().IsIdle() -> Resume().
		attackFinished = true;
		var agent = Agent();
		if (agent != null && agent.IsIdle())
		{
			Resume();
		}
	}
}
