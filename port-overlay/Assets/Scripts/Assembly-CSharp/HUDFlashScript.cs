using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class HUDFlashScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedWhiteFlash_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public HUDFlashScript _003C_003E4__this;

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
		public _003CDelayedWhiteFlash_003Ed__7(int _003C_003E1__state)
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

	public CanvasGroup redFlashScreen;

	public CanvasGroup whiteFlashScreen;

	public CanvasGroup blackFlashScreen;

	private bool delayWhiteFlash;

	// Порт (batch44): вспышки экрана (урон/события) — alpha=1 и затухание в Update.
	private void Update()
	{
		float dt = Time.deltaTime;
		if (redFlashScreen != null && redFlashScreen.alpha > 0f) redFlashScreen.alpha -= dt;
		if (whiteFlashScreen != null && whiteFlashScreen.alpha > 0f && !delayWhiteFlash) whiteFlashScreen.alpha -= dt;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null && actions.isCrouched)
	{
			if (blackFlashScreen != null && blackFlashScreen.alpha < 1f) blackFlashScreen.alpha += dt;
		}
		else if (blackFlashScreen != null && blackFlashScreen.alpha > 0f) blackFlashScreen.alpha -= dt;
	}

	public void EnableRedFlash()
	{
		if (redFlashScreen == null) return;
		redFlashScreen.gameObject.SetActive(true);
		redFlashScreen.alpha = 1f;
	}

	public void EnableWhiteFlash()
	{
		if (whiteFlashScreen == null) return;
		whiteFlashScreen.gameObject.SetActive(true);
		whiteFlashScreen.alpha = 1f;
	}

	[IteratorStateMachine(typeof(_003CDelayedWhiteFlash_003Ed__7))]
	private IEnumerator DelayedWhiteFlash()
	{
		if (whiteFlashScreen != null) whiteFlashScreen.alpha = 1f;
		delayWhiteFlash = true;
		// Длительность [0x181DAFC1C] не разрешена; принята 0.1f.
		yield return new WaitForSeconds(0.1f);
		delayWhiteFlash = false;
	}
}
