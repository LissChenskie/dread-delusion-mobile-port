using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MovingFactory : MonoBehaviour
{
	public enum MoveState
	{
		MovingToB = 0,
		RotatingAtB = 1,
		MovingToA = 2,
		RotatingAtA = 3
	}

	[CompilerGenerated]
	private sealed class _003CMoveToPosition_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MovingFactory _003C_003E4__this;

		public Transform transform;

		public Vector3 position;

		public float timeToMove;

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
		public _003CMoveToPosition_003Ed__27(int _003C_003E1__state)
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
	private sealed class _003CPauseMovement_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MovingFactory _003C_003E4__this;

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
		public _003CPauseMovement_003Ed__30(int _003C_003E1__state)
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
	private sealed class _003CRotateToPosition_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MovingFactory _003C_003E4__this;

		public Transform transform;

		public Vector3 rotation;

		public float timeToMove;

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
		public _003CRotateToPosition_003Ed__28(int _003C_003E1__state)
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

	private bool isMoving;

	private bool isRotating;

	private float timeLeft;

	[Header("Variables")]
	public float moveTime;

	public float rotateTime;

	public float pauseTime;

	[Header("Assignments")]
	public MoveState currentMoveState;

	public Transform moveObjectTransform;

	public Transform pointA;

	public Transform pointB;

	public RotationConstant rotateA;

	public RotationConstant rotateB;

	public RotationConstant rotateC;

	public TextureScroll scrollLeft;

	public TextureScroll scrollRight;

	private Vector3 currentMovePos;

	private Vector3 moveDestination;

	private Vector3 currentRotatePos;

	private Vector3 rotateDestination;

	// Порт (batch79): циклическое движение A<->B с ротациями на точках и паузами.
	private float m_pauseLeft;
	private Quaternion m_rotateFrom;
	private Quaternion m_rotateTo;
	private Transform m_moveTargetObj;

	private Transform MoveObj()
	{
		return moveObjectTransform != null ? moveObjectTransform : transform;
	}

	private void Start()
	{
		currentMovePos = MoveObj().position;
		currentRotatePos = MoveObj().eulerAngles;
		StartMovement();
	}

	private void StartMovement()
	{
		isMoving = false;
		isRotating = false;
		m_pauseLeft = 0f;
		CalculateNextMove();
	}

	private void FixedUpdate()
	{
		if (m_pauseLeft > 0f)
		{
			m_pauseLeft -= Time.fixedDeltaTime;
			if (m_pauseLeft <= 0f)
			{
				CalculateNextMove();
			}
			return;
		}
		if (isMoving)
		{
			timeLeft -= Time.fixedDeltaTime;
			float duration = moveTime > 0f ? moveTime : 3f;
			float t = 1f - Mathf.Clamp01(timeLeft / duration);
			float smooth = t * t * (3f - 2f * t);
			MoveObj().position = Vector3.Lerp(currentMovePos, moveDestination, smooth);
			if (timeLeft <= 0f)
			{
				MoveComplete();
			}
			return;
		}
		if (isRotating)
		{
			timeLeft -= Time.fixedDeltaTime;
			float duration = rotateTime > 0f ? rotateTime : 2f;
			float t = 1f - Mathf.Clamp01(timeLeft / duration);
			MoveObj().rotation = Quaternion.Slerp(m_rotateFrom, m_rotateTo, t);
			if (timeLeft <= 0f)
			{
				MoveComplete();
			}
		}
	}

	private void MoveComplete()
	{
		isMoving = false;
		isRotating = false;
		MoveObj().position = moveDestination;
		MoveObj().rotation = m_rotateTo;
		currentMovePos = MoveObj().position;
		currentRotatePos = MoveObj().eulerAngles;
		StartPause();
		switch (currentMoveState)
		{
			case MoveState.MovingToB:
				currentMoveState = MoveState.RotatingAtB;
				break;
			case MoveState.RotatingAtB:
				currentMoveState = MoveState.MovingToA;
				break;
			case MoveState.MovingToA:
				currentMoveState = MoveState.RotatingAtA;
				break;
			default:
				currentMoveState = MoveState.MovingToB;
				break;
		}
	}

	private void CalculateNextMove()
	{
		switch (currentMoveState)
		{
			case MoveState.MovingToB:
				MoveStart(MoveState.MovingToB);
				break;
			case MoveState.RotatingAtB:
				RotateStart(MoveState.RotatingAtB);
				break;
			case MoveState.MovingToA:
				MoveStart(MoveState.MovingToA);
				break;
			default:
				RotateStart(MoveState.RotatingAtA);
				break;
		}
	}

	private void MoveStart(MoveState nextMoveState)
	{
		currentMoveState = nextMoveState;
		Transform dest = nextMoveState == MoveState.MovingToB ? pointB : pointA;
		moveDestination = dest != null ? dest.position : MoveObj().position;
		currentMovePos = MoveObj().position;
		timeLeft = moveTime > 0f ? moveTime : 3f;
		isMoving = true;
		isRotating = false;
		StartAllScrolls();
	}

	private void RotateStart(MoveState nextMoveState)
	{
		currentMoveState = nextMoveState;
		RotationConstant rotateScript = nextMoveState == MoveState.RotatingAtB ? rotateB : rotateA;
		m_rotateFrom = MoveObj().rotation;
		m_rotateTo = rotateScript != null ? rotateScript.transform.rotation : m_rotateFrom;
		rotateDestination = m_rotateTo.eulerAngles;
		currentRotatePos = MoveObj().eulerAngles;
		timeLeft = rotateTime > 0f ? rotateTime : 2f;
		isRotating = true;
		isMoving = false;
		StartAllRotates();
	}

	[IteratorStateMachine(typeof(_003CMoveToPosition_003Ed__27))]
	public IEnumerator MoveToPosition(Transform transform, Vector3 position, float timeToMove)
	{
	// Порт: FixedUpdate ведёт движение по timeLeft; корутина только настраивает поля.
	if (transform != null) currentMovePos = transform.position;
	moveDestination = position;
	moveTime = timeToMove > 0f ? timeToMove : 3f;
	timeLeft = moveTime;
	isMoving = true;
	isRotating = false;
	yield break;
	}

	[IteratorStateMachine(typeof(_003CRotateToPosition_003Ed__28))]
	public IEnumerator RotateToPosition(Transform transform, Vector3 rotation, float timeToMove)
	{
	if (transform != null) m_rotateFrom = transform.rotation;
	m_rotateTo = Quaternion.Euler(rotation);
	rotateDestination = rotation;
	rotateTime = timeToMove > 0f ? timeToMove : 2f;
	timeLeft = rotateTime;
	isRotating = true;
	isMoving = false;
	yield break;
	}

	private void StartPause()
	{
		m_pauseLeft = pauseTime > 0f ? pauseTime : 1f;
		StopAllRotates();
		StopAllScrolls();
	}

	[IteratorStateMachine(typeof(_003CPauseMovement_003Ed__30))]
	public IEnumerator PauseMovement()
	{
	StopAllRotates();
	StopAllScrolls();
	yield return new WaitForSeconds(pauseTime > 0f ? pauseTime : 1f);
	CalculateNextMove();
	}

	private void StartAllRotates()
	{
		if (rotateA != null) rotateA.RestartRotate();
		if (rotateB != null) rotateB.RestartRotate();
		if (rotateC != null) rotateC.RestartRotate();
	}

	private void StopAllRotates()
	{
		if (rotateA != null) rotateA.PauseRotate();
		if (rotateB != null) rotateB.PauseRotate();
		if (rotateC != null) rotateC.PauseRotate();
	}

	private void StartAllScrolls()
	{
		if (scrollLeft != null) scrollLeft.RestartScroll();
		if (scrollRight != null) scrollRight.RestartScroll();
	}

	private void StopAllScrolls()
	{
		if (scrollLeft != null) scrollLeft.PauseScroll();
		if (scrollRight != null) scrollRight.PauseScroll();
	}

	private void ReverseLeftTrack()
	{
		if (scrollLeft != null)
		{
			scrollLeft.ScrollX = -scrollLeft.ScrollX;
			scrollLeft.ScrollY = -scrollLeft.ScrollY;
		}
	}

	private void ReverseRightTrack()
	{
		if (scrollRight != null)
		{
			scrollRight.ScrollX = -scrollRight.ScrollX;
			scrollRight.ScrollY = -scrollRight.ScrollY;
		}
	}

	private void StopRotation(RotationConstant rotateScript)
	{
		if (rotateScript != null)
		{
			rotateScript.PauseRotate();
		}
	}

	private void ResetRotation(RotationConstant rotateScript)
	{
		if (rotateScript != null)
		{
			rotateScript.transform.localRotation = Quaternion.identity;
			rotateScript.RestartRotate();
		}
	}

	private void StopScroll(TextureScroll texScroll)
	{
		if (texScroll != null)
		{
			texScroll.PauseScroll();
		}
	}

	private void InvertScroll(TextureScroll texScroll)
	{
		if (texScroll != null)
		{
			texScroll.ScrollX = -texScroll.ScrollX;
			texScroll.ScrollY = -texScroll.ScrollY;
		}
	}

	private void ResetScroll(TextureScroll texScroll)
	{
		if (texScroll != null)
		{
			texScroll.ResetScrollValues();
			texScroll.RestartScroll();
		}
	}
}
