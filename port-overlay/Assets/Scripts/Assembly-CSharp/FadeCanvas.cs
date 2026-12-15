using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FadeCanvas : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFade_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FadeCanvas _003C_003E4__this;

		public float finalAlpha;

		public float fadeDuration;

		private float _003CfadeSpeed_003E5__2;

		private float _003CtimeNow_003E5__3;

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
		public _003CFade_003Ed__13(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CGeneralScreenFadeTimer_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FadeCanvas _003C_003E4__this;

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
		public _003CGeneralScreenFadeTimer_003Ed__10(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CGeneralScreenFadeWhile_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FadeCanvas _003C_003E4__this;

		public Func<bool> condition;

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
		public _003CGeneralScreenFadeWhile_003Ed__11(int _003C_003E1__state)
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

	[Header("Canvas Stuff")]
	public GameObject fadeScreenCanvas;

	public CanvasGroup faderCanvasGroup;

	public GameObject loadingArtwork;

	[SerializeField]
	private GameObject rotatingIcon;

	public float setFadeDuration;

	private float generalFadeTimer;

	private bool restoreRotatingIconState;

	private bool previousRotatingIconActive;

	public void StartScreenFade(float timer, bool hasArtwork)
	{
		m_condition = null;
				BeginFade(timer, hasArtwork, false, true);
	}

	public void StartScreenFadeWhile(float timer, Func<bool> condition, bool hasArtwork, bool showRotatingIcon)
	{
		m_condition = condition;
				BeginFade(timer, hasArtwork, showRotatingIcon, false);
	}

	[IteratorStateMachine(typeof(_003CGeneralScreenFadeTimer_003Ed__10))]
	private IEnumerator GeneralScreenFadeTimer()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CGeneralScreenFadeWhile_003Ed__11))]
	private IEnumerator GeneralScreenFadeWhile(Func<bool> condition)
	{
		return null;
	}

	private void FadeCompleteEvent()
	{
		m_fadePhase = 0;
				m_fading = false;
				if (fadeScreenCanvas != null)
				{
					fadeScreenCanvas.SetActive(false);
				}
				if (restoreRotatingIconState && rotatingIcon != null)
				{
					rotatingIcon.SetActive(previousRotatingIconActive);
				}
				restoreRotatingIconState = false;
				UnityEngine.Debug.Log("[FadeCanvas] fade complete");
	}

	[IteratorStateMachine(typeof(_003CFade_003Ed__13))]
	private IEnumerator Fade(float finalAlpha, float fadeDuration)
	{
		return null;
	}
	private System.Func<bool> m_condition;
	private float m_fadeFrom;
	private float m_fadeTo;
	private float m_fadeElapsed;
	private float m_fadeDur;
	private int m_fadePhase;
	private bool m_fading;
	private bool m_waitForCondition;

	private void BeginFade(float timer, bool hasArtwork, bool showRotatingIcon, bool useTimer)
	{
		if (fadeScreenCanvas != null)
		{
			fadeScreenCanvas.SetActive(true);
		}
		if (loadingArtwork != null)
		{
			loadingArtwork.SetActive(hasArtwork);
		}
		if (rotatingIcon != null)
		{
			previousRotatingIconActive = rotatingIcon.activeInHierarchy;
			restoreRotatingIconState = true;
			rotatingIcon.SetActive(showRotatingIcon || hasArtwork);
		}
		generalFadeTimer = timer > 0f ? timer : 0.5f;
		m_waitForCondition = !useTimer;
		m_fadeFrom = faderCanvasGroup != null ? faderCanvasGroup.alpha : 0f;
		m_fadeTo = 1f;
		m_fadeDur = setFadeDuration > 0f ? setFadeDuration : (setFadeDuration > 0f ? setFadeDuration : 0.5f);
		m_fadeElapsed = 0f;
		m_fadePhase = 1;
		m_fading = true;
	}

	private void Update()
	{
		if (!m_fading || faderCanvasGroup == null)
		{
			return;
		}
		m_fadeElapsed += Time.unscaledDeltaTime;
		float t = m_fadeDur > 0f ? Mathf.Clamp01(m_fadeElapsed / m_fadeDur) : 1f;
		faderCanvasGroup.alpha = Mathf.Lerp(m_fadeFrom, m_fadeTo, t);
		if (t < 1f)
		{
			return;
		}
		faderCanvasGroup.alpha = m_fadeTo;
		if (m_fadePhase == 1)
		{
			m_fadePhase = 2;
			m_fadeElapsed = 0f;
		}
		else if (m_fadePhase == 2)
		{
			bool done = m_waitForCondition
				? (m_condition == null || m_condition())
				: m_fadeElapsed >= generalFadeTimer;
			if (!done)
			{
				return;
			}
			m_fadePhase = 3;
			m_fadeFrom = 1f;
			m_fadeTo = 0f;
			m_fadeElapsed = 0f;
		}
		else if (m_fadePhase == 3)
		{
			FadeCompleteEvent();
		}
	}
}
