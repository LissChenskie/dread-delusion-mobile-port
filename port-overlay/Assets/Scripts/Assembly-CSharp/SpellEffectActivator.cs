using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SpellEffectActivator : MonoBehaviour
{
	private delegate void Callback();

	[CompilerGenerated]
	private sealed class _003CSpellEffectDuration_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float duration;

		public Callback callback;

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
		public _003CSpellEffectDuration_003Ed__8(int _003C_003E1__state)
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

	private PlayerAnimations playerAnims;

	private Coroutine vignetteCoroutine;

	private Coroutine spiralCoroutine;

	private Coroutine glyphsCoroutine;

	private Coroutine wallCoroutine;

	private Coroutine speedStarsCoroutine;

	private PlayerAnimations PlayerAnims()
	{
		if (playerAnims == null)
				{
					playerAnims = FindObjectOfType<PlayerAnimations>();
				}
				return playerAnims;
	}

	[IteratorStateMachine(typeof(_003CSpellEffectDuration_003Ed__8))]
	private IEnumerator SpellEffectDuration(Callback callback, float duration)
	{
	yield return new UnityEngine.WaitForSeconds(duration);
	UnityEngine.Debug.Log("Callback complete");
	if (callback != null) callback();
	}

	public void ActivateSpiral(float duration)
	{
		ActivateEffect("Spiral", duration, nameof(EndSpiral));
	}

	public void ActivateVignette(float duration)
	{
		ActivateEffect("Vignette", duration, nameof(EndVignette));
	}

	public void ActivateGlyphs(float duration)
	{
		ActivateEffect("Glyphs", duration, nameof(EndGlyphs));
	}

	public void ActivateWall(float duration)
	{
		ActivateEffect("Wall", duration, nameof(EndWall));
	}

	public void ActivateSpeedStars(float duration)
	{
		ActivateEffect("SpeedStars", duration, nameof(EndSpeedStars));
	}
	private void ActivateEffect(string effectName, float effectDuration, string endMethod)
	{
		var pa = PlayerAnims();
		SetEffectBool(pa, effectName, true);
		CancelInvoke(endMethod);
		Invoke(endMethod, effectDuration > 0f ? effectDuration : 3f);
		UnityEngine.Debug.Log($"[SpellEffectActivator] '{effectName}' active for {(effectDuration > 0f ? effectDuration : 3f):F2}s");
	}

	private void SetEffectBool(PlayerAnimations pa, string effectName, bool isActive)
	{
		if (pa == null)
		{
			return;
		}
		var animator = pa.ReturnParentAnimator();
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return;
		}
		foreach (var prm in animator.parameters)
		{
			string lower = prm.name.ToLowerInvariant();
			string needle = effectName.ToLowerInvariant();
			if (!lower.Contains(needle))
			{
				continue;
			}
			if (prm.type == AnimatorControllerParameterType.Bool)
			{
				animator.SetBool(prm.name, isActive);
			}
			else if (prm.type == AnimatorControllerParameterType.Float)
			{
				animator.SetFloat(prm.name, isActive ? 1f : 0f);
			}
		}
	}

	private void EndEffect(string effectName)
	{
		SetEffectBool(PlayerAnims(), effectName, false);
		UnityEngine.Debug.Log("[SpellEffectActivator] effect ended");
	}

	private void EndSpiral() { EndEffect("Spiral"); }
	private void EndVignette() { EndEffect("Vignette"); }
	private void EndGlyphs() { EndEffect("Glyphs"); }
	private void EndWall() { EndEffect("Wall"); }
	private void EndSpeedStars() { EndEffect("SpeedStars"); }
}
