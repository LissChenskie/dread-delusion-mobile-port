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
	loadingArtwork.SetActive(hasArtwork);
	generalFadeTimer = timer;
	StopAllCoroutines();
	StartCoroutine(GeneralScreenFadeTimer());
	}

	public void StartScreenFadeWhile(float timer, Func<bool> condition, bool hasArtwork, bool showRotatingIcon)
	{
	loadingArtwork.SetActive(hasArtwork);
	if (showRotatingIcon)
	{
		restoreRotatingIconState = true;
		previousRotatingIconActive = rotatingIcon.activeSelf;
		rotatingIcon.SetActive(showRotatingIcon);
	}
	generalFadeTimer = timer;
	StopAllCoroutines();
	StartCoroutine(GeneralScreenFadeWhile(condition));
	}

	[IteratorStateMachine(typeof(_003CGeneralScreenFadeTimer_003Ed__10))]
	private IEnumerator GeneralScreenFadeTimer()
	{
	StartCoroutine(Fade(1f, generalFadeTimer));
	yield return new WaitForSecondsRealtime(generalFadeTimer);
	StartCoroutine(Fade(0f, generalFadeTimer));
	FadeCompleteEvent();
	}

	[IteratorStateMachine(typeof(_003CGeneralScreenFadeWhile_003Ed__11))]
	private IEnumerator GeneralScreenFadeWhile(Func<bool> condition)
	{
	yield return StartCoroutine(Fade(1f, generalFadeTimer));
	yield return new WaitForSecondsRealtime(generalFadeTimer);
	yield return new WaitWhile(condition);
	StartCoroutine(Fade(0f, generalFadeTimer));
	FadeCompleteEvent();
	}

	private void FadeCompleteEvent()
	{
	if (restoreRotatingIconState)
	{
		rotatingIcon.SetActive(previousRotatingIconActive);
		restoreRotatingIconState = false;
	}
	DelusionGUI.Instance.ScreenFadeCompleted();
	}

	[IteratorStateMachine(typeof(_003CFade_003Ed__13))]
	private IEnumerator Fade(float finalAlpha, float fadeDuration)
	{
	fadeScreenCanvas.SetActive(true);
	faderCanvasGroup.blocksRaycasts = true;
	float velocity = Mathf.Abs(faderCanvasGroup.alpha - finalAlpha) / fadeDuration;
	float startTime = Time.realtimeSinceStartup;
	while (!Mathf.Approximately(faderCanvasGroup.alpha, finalAlpha))
	{
		float current = faderCanvasGroup.alpha;
		float elapsed = (Time.realtimeSinceStartup - startTime) / 10f;
		float step = elapsed * velocity;
		float delta = finalAlpha - current;
		if (step < Mathf.Abs(delta))
		{
			float coeff = delta >= 0f ? 1f : -1f;
			current += coeff * step;
		}
		else current = finalAlpha;
		faderCanvasGroup.alpha = current;
		yield return null;
	}
	faderCanvasGroup.blocksRaycasts = false;
	}


}
