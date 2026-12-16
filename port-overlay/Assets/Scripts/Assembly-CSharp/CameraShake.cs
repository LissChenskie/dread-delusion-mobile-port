using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CHoldAutoOff_003Ed__22 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CameraShake _003C_003E4__this;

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
		public _003CHoldAutoOff_003Ed__22(int _003C_003E1__state)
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

	public Transform camTransform;

	public PlayerLook playerLook;

	public float shakeDuration;

	public float shakeAmount;

	public float decreaseFactor;

	public float feedbackSmooth;

	private Vector3 originalPos;

	public bool isSceneryCam;

	[Tooltip("Multiplier of feedback from movement.")]
	public float moveFeedback;

	[Tooltip("Multiplier of feedback from player attacks.")]
	public float attackFeedback;

	[Tooltip("Global feedback multiplier so it might be turned off as a setting for players with motion sickness")]
	public float globalFeedback;

	private Vector3 moveFeed;

	private Vector3 attackFeed;

	private bool attackHold;

	private Coroutine HoldOff;

	// Порт (batch65): тряска камеры от движения/атак с глобальным множителем доступности.
	private float m_shakeTimer;
	private float m_shakeDuration;

	private void Awake()
	{
		if (camTransform == null)
		{
			camTransform = transform;
		}
		originalPos = camTransform.localPosition;
	}

	private void OnEnable()
	{
		if (camTransform != null)
		{
			originalPos = camTransform.localPosition;
		}
	}

	private void FixedUpdate()
	{
		Feedback();
		CalculateCameraPosition();
	}

	private void CalculateCameraPosition()
	{
		if (camTransform == null)
		{
			return;
		}
		Vector3 offset = (moveFeed * moveFeedback + attackFeed * attackFeedback) * GlobalFeedback();
		if (m_shakeTimer > 0f)
		{
			m_shakeTimer -= Time.fixedDeltaTime;
			float strength = m_shakeDuration > 0f ? m_shakeTimer / m_shakeDuration : 0f;
			offset += UnityEngine.Random.insideUnitSphere * shakeAmount * strength * GlobalFeedback();
		}
		camTransform.localPosition = originalPos + offset;
	}

	private void Feedback()
	{
		float decay = decreaseFactor > 0f ? decreaseFactor : 5f;
		float step = Time.fixedDeltaTime * decay;
		moveFeed = Vector3.MoveTowards(moveFeed, Vector3.zero, step);
		if (!attackHold)
		{
			attackFeed = Vector3.MoveTowards(attackFeed, Vector3.zero, step);
		}
	}

	private float GlobalFeedback()
	{
		// globalFeedback=0 в данных = не настроено -> нейтральный x1.
		return globalFeedback > 0f ? globalFeedback : 1f;
	}

	public void GiveFeedback(Vector3 FEED, int type, bool hold)
	{
		if (type == 0)
		{
			moveFeed += FEED;
		}
		else
		{
			attackFeed += FEED;
		}
		attackHold = hold;
		float magnitude = FEED.magnitude;
		if (magnitude > 0.01f)
		{
			m_shakeDuration = shakeDuration > 0f ? shakeDuration : 0.3f;
			m_shakeTimer = m_shakeDuration;
		}
	}

	[IteratorStateMachine(typeof(_003CHoldAutoOff_003Ed__22))]
	private IEnumerator HoldAutoOff()
	{
	while (attackHold)
	{
		yield return new UnityEngine.WaitForSeconds(2f);
		attackHold = false;
	}
	}

	private void CamShake()
	{
		CalculateCameraPosition();
	}
}
