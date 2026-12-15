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
		}
	}

	public CanvasGroup redFlashScreen;

	public CanvasGroup whiteFlashScreen;

	public CanvasGroup blackFlashScreen;

	private bool delayWhiteFlash;

	// Порт (batch44): вспышки экрана (урон/события) — alpha=1 и затухание в Update.
	private void Update()
	{
		float dt = UnityEngine.Time.unscaledDeltaTime;
		if (redFlashScreen != null && redFlashScreen.alpha > 0f)
		{
			redFlashScreen.alpha = Mathf.Max(0f, redFlashScreen.alpha - dt * 1.5f);
		}
		if (whiteFlashScreen != null && whiteFlashScreen.alpha > 0f)
		{
			whiteFlashScreen.alpha = Mathf.Max(0f, whiteFlashScreen.alpha - dt * 1.2f);
		}
	}

	public void EnableRedFlash()
	{
		if (redFlashScreen != null)
		{
			redFlashScreen.alpha = 1f;
		}
	}

	public void EnableWhiteFlash()
	{
		if (whiteFlashScreen != null)
		{
			whiteFlashScreen.alpha = 1f;
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedWhiteFlash_003Ed__7))]
	private IEnumerator DelayedWhiteFlash()
	{
		return null;
	}
}
