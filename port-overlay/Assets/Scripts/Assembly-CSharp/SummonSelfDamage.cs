using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SummonSelfDamage : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CTick_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SummonSelfDamage _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CTick_003Ed__5(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	public AnimationCurve damageVsSpellcast;

	public float multiplier;

	public bool useCharm;

	private EnemyStats stats;

	private void Awake()
	{
		if (stats == null)
				{
					stats = GetComponent<EnemyStats>();
					if (stats == null)
					{
						stats = GetComponentInChildren<EnemyStats>(true);
					}
				}
	}

	[IteratorStateMachine(typeof(_003CTick_003Ed__5))]
	private IEnumerator Tick()
	{
	while (true)
	{
		yield return new UnityEngine.WaitForSeconds(1f);
		Stat stat;
		if (useCharm) stat = DelusionStats.Instance.characterStats.charm;
		else stat = DelusionStats.Instance.characterStats.casting;
		int damage = (int)(damageVsSpellcast.Evaluate(stat.GetValue()) * multiplier);
		stats.EnemyTakesBuffDamage(damage);
	}
	}
	private float m_tickTimer;

	private void Update()
	{
		if (stats == null)
		{
			return;
		}
		m_tickTimer += Time.deltaTime;
		if (m_tickTimer < 1f)
		{
			return;
		}
		m_tickTimer = 0f;
		float healthFraction = stats.maxHealth > 0 ? (float)stats.currentHealth / stats.maxHealth : 1f;
		float curveValue = damageVsSpellcast != null ? damageVsSpellcast.Evaluate(healthFraction) : 1f;
		int damage = Mathf.RoundToInt(curveValue * (multiplier > 0f ? multiplier : 1f));
		if (damage > 0 && stats.CanTakeDamage())
		{
			stats.EnemyTakesBuffDamage(damage);
			UnityEngine.Debug.Log($"[SummonSelfDamage] '{name}': self damage {damage} (charm={useCharm})");
		}
	}
}
