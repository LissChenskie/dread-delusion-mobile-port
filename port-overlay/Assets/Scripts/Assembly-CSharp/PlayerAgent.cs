using System.Collections.Generic;
using UnityEngine;

public class PlayerAgent : Agent
{
	public override bool ArrivedOrStopped()
	{
		return false;
	}

	public override int FindAgents(float radius, ref GameObject[] agents)
	{
		return 0;
	}

	public override void Follow(Transform target, float stoppingDistance = 0f, bool setAsEnemy = false)
	{
	}

	public override void Restart()
	{
	}

	public override AIState GetCurrentState()
	{
		return null;
	}

	public override Dictionary<Agent, KnownAgentData> GetKnownAgents()
	{
		return null;
	}

	public override bool CheckLineOfSight(GameObject target)
	{
		return false;
	}

	public override Transform[] GetPatrolRoute()
	{
		return null;
	}

	public override void Go(Vector3 point, float stoppingDistance = 0f)
	{
	}

	public override void Warp(Vector3 point)
	{
		throw new System.NotImplementedException();
	}

	public override bool IsFriendly(Agent other)
	{
		return false;
	}

	public override void Look(Vector3 point)
	{
	}

	public override void MeleeAttack(GameObject target, MeleeAttackType attackType)
	{
	}

	public override void NotifyAgent(Agent other, int indirectionLevel = 0, float aggression = 0f)
	{
	}

	public override void NotifyMessage(Message.Type type, TransitionData data)
	{
	}

	public override void RangedAttack(GameObject target)
	{
	}

	public override void SetAnimatorTrigger(string name)
	{
	}

	public override void SetGraph(AINodeGraph graph)
	{
	}

	public override AINodeGraph GetGraphInstance()
	{
		return null;
	}

	public override void Stop()
	{
	}

	public override void StopFollowing()
	{
	}

	public override float Radius()
	{
		// Оригинал (batch113): return 1f.
		return 1f;
	}

	public override float GetHPFraction()
	{
		// Оригинал (batch113): DelusionStats.characterStats.currentHealth / maxHealth.GetValue().
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.maxHealth == null)
		{
			return 0f;
		}
		float max = ds.characterStats.maxHealth.GetValue();
		return max != 0f ? ds.characterStats.currentHealth / max : 0f;
	}

	public override void UseBuff(GameObject target)
	{
	}

	public override void UseHeal(GameObject target)
	{
	}

	public override void DrinkPotion()
	{
		throw new System.NotImplementedException();
	}

	public override bool CanDrinkPotion()
	{
		throw new System.NotImplementedException();
	}

	public override void SetBlocking(bool blocking, GameObject target)
	{
		throw new System.NotImplementedException();
	}

	public override bool IsBlockedByDoor()
	{
		throw new System.NotImplementedException();
	}

	public override float GetStaminaFraction()
	{
		// Оригинал (batch113): DelusionStats.characterStats.currentStamina / maxStamina.GetValue().
		var ds = DelusionStats.Instance;
		if (ds == null || ds.characterStats == null || ds.characterStats.maxStamina == null)
		{
			return 0f;
		}
		float max = ds.characterStats.maxStamina.GetValue();
		return max != 0f ? ds.characterStats.currentStamina / max : 0f;
	}

	public override void SetWalking(bool value)
	{
		throw new System.NotImplementedException();
	}

	public override bool IsBuffed()
	{
		// Оригинал (batch113): DelusionBuffs.Instance.CheckIfBuffPresent("ATTACK").
		var buffs = DelusionBuffs.Instance;
		return buffs != null && buffs.CheckIfBuffPresent("ATTACK");
	}

	public override void Wakeup()
	{
		throw new System.NotImplementedException();
	}

	public override bool IsCharmed()
	{
		throw new System.NotImplementedException();
	}
}
