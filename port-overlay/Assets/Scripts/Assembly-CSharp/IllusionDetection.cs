using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IllusionDetection : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CPauseEffect_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IllusionDetection _003C_003E4__this;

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
		public _003CPauseEffect_003Ed__4(int _003C_003E1__state)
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

	private bool effectPaused;

	private void OnEnable()
	{
		effectPaused = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if ((isPlayer || other.CompareTag("Player")) && !effectPaused)
				{
					IllusionGet();
				}
	}

	private void IllusionGet()
	{
		effectPaused = true;
				var activator = FindObjectOfType<SpellEffectActivator>();
				if (activator != null)
				{
					activator.ActivateVignette(6f);
				}
				var buffs = DelusionBuffs.Instance;
				if (buffs != null)
				{
					buffs.RevealTruthLogic(false, true);
				}
				UnityEngine.Debug.Log("[IllusionDetection] illusion effect applied to player");
				Invoke(nameof(ResumeEffect), 6f);
	}

	[IteratorStateMachine(typeof(_003CPauseEffect_003Ed__4))]
	private IEnumerator PauseEffect()
	{
	effectPaused = true;
	yield return new UnityEngine.WaitForSeconds(10f);
	effectPaused = false;
	}
	private void ResumeEffect()
	{
		effectPaused = false;
	}
}
