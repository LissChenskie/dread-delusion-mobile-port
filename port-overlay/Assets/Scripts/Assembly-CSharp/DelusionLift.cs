using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(QuestObject))]
public class DelusionLift : MonoBehaviour, ISaveable
{
	public enum LiftPosition
	{
		Top = 0,
		Bot = 1,
		MovingDown = 2,
		MovingUp = 3
	}

	[CompilerGenerated]
	private sealed class _003CDelayedReset_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionLift _003C_003E4__this;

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
		public _003CDelayedReset_003Ed__27(int _003C_003E1__state)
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
	private sealed class _003CMoveToPosition_003Ed__47 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionLift _003C_003E4__this;

		public Transform transform;

		public Vector3 position;

		public float timeToMove;

		public LiftPosition finalPos;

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
		public _003CMoveToPosition_003Ed__47(int _003C_003E1__state)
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

	[Header("Must be used first?")]
	public bool recallLocked;

	public bool liftDisabled;

	[Header("MUST be checked if there are no anims")]
	public bool overrideAnimations;

	[Header("QuestStuff")]
	public bool onlyTriggersAfterJourney;

	private QuestObject questObjectRef;

	[Tooltip("this fact is set true any time the elevator is used. Use this to check if a locked elevator has been unlocked, for example")]
	public string factToSetWhenUsed;

	[Header("Item Needed")]
	public string keyItemNeeded;

	[Header("Assignments")]
	public GameObject liftCarriage;

	public Animator liftAnim;

	[Tooltip("optionalAnim will hard play: MovingDown / MovingUp / ArrivedDown / ArrivedUp ")]
	public Animator optionalAnim;

	public AudioSource liftAudio;

	public GameObject doorClipping;

	public GameObject killCube;

	public DelusionLever leverTop;

	public DelusionLever leverBot;

	public Transform topPos;

	public Transform botPos;

	public float liftTimer;

	public Action liftAnimationComplete;

	private bool bounceBackActive;

	private bool playerIsOnBounceBackLift;

	public LiftPosition liftPosition;

	public LiftPosition startingLiftPosition;

	private bool factIsSet;

	private Vector3 currentMovePos;

	private Vector3 moveDestination;

	private float timeLeft;

	private bool isMoving;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch79): лифт-каретка между Top/Bot — рычаги, ключ-предмет, recall-lock, факты использования.
	private LiftPosition m_moveTarget;
	private float m_moveDuration = 3f;
	private Vector3 m_moveFrom;

	private bool AnimHas(Animator animator, string param)
	{
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return false;
		}
		foreach (var p in animator.parameters)
		{
			if (p.name == param)
			{
				return true;
			}
		}
		return false;
	}

	private void AnimTrigger(Animator animator, string triggerName)
	{
		if (animator != null && AnimHas(animator, triggerName))
		{
			animator.SetTrigger(triggerName);
		}
	}

	private void PlayLiftSfx()
	{
		if (liftAudio != null && !liftAudio.isPlaying)
		{
			liftAudio.Play();
		}
	}

	private void Start()
	{
		questObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (saveData.IsActive())
		{
			factIsSet = true;
		}
		liftPosition = startingLiftPosition;
		PositionInstant(liftPosition);
	}

	private void OnEnable()
	{
	StopAllCoroutines();
	if (liftPosition == LiftPosition.MovingDown || liftPosition == LiftPosition.MovingUp)
	{
		isMoving = false;
		PositionInstant(startingLiftPosition);
	}
	}

	[IteratorStateMachine(typeof(_003CDelayedReset_003Ed__27))]
	private IEnumerator DelayedReset()
	{
	yield return null;
	PositionInstant(liftPosition);
	}

	public bool CheckLiftInDefaultPos()
	{
		return liftPosition == startingLiftPosition && !isMoving;
	}

	public void PlayerBounceBackTrigger(bool hasEntered)
	{
		bounceBackActive = hasEntered;
		playerIsOnBounceBackLift = hasEntered;
		if (!hasEntered && isMoving)
		{
			// Игрок сошёл с движущейся каретки — останавливаемся на месте.
			EndLiftMovement(liftPosition == LiftPosition.MovingDown ? LiftPosition.Bot : LiftPosition.Top);
		}
	}

	public void ToggleLiftActive(bool isActive, bool resetPosition)
	{
		liftDisabled = !isActive;
		if (leverTop != null)
		{
			leverTop.gameObject.SetActive(isActive);
		}
		if (leverBot != null)
		{
			leverBot.gameObject.SetActive(isActive);
		}
		if (resetPosition)
		{
			PositionInstant(startingLiftPosition);
		}
	}

	public bool TryActivateCarriage(bool startLift)
	{
		if (liftDisabled)
		{
			LiftInactive();
			return false;
		}
		if (isMoving)
		{
			return false;
		}
		if (MissingKeyItem(true))
		{
			return false;
		}
		var target = liftPosition == LiftPosition.Top ? LiftPosition.Bot : LiftPosition.Top;
		return ActivateLift(target);
	}

	public bool TryRecallTop()
	{
		if (recallLocked)
		{
			NeedItem();
			return false;
		}
		if (isMoving)
		{
			return false;
		}
		if (liftPosition == LiftPosition.Top)
		{
			LiftAlreadyHere();
			return true;
		}
		if (MissingKeyItem(true))
		{
			return false;
		}
		return ActivateLift(LiftPosition.Top);
	}

	public bool TryRecallBot()
	{
		if (isMoving)
		{
			return false;
		}
		if (liftPosition == LiftPosition.Bot)
		{
			LiftAlreadyHere();
			return true;
		}
		if (MissingKeyItem(true))
		{
			return false;
		}
		return ActivateLift(LiftPosition.Bot);
	}

	private void NeedItem()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "LIFT_NEEDS_ITEM", false);
		}
		UnityEngine.Debug.LogWarning($"[DelusionLift] recall locked / needs item '{keyItemNeeded}'");
	}

	private void ActivateLever(DelusionLever lever)
	{
		if (lever != null && lever == leverTop)
		{
			TryRecallTop();
		}
		else if (lever != null && lever == leverBot)
		{
			TryRecallBot();
		}
		else
		{
			TryActivateCarriage(true);
		}
	}

	private void LiftAlreadyHere()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "LIFT_ALREADY_HERE", false);
		}
	}

	private void LiftInactive()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "LIFT_INACTIVE", false);
		}
	}

	private bool MissingKeyItem(bool hasNote)
	{
		if (string.IsNullOrEmpty(keyItemNeeded))
		{
			return false;
		}
		var inv = DelusionInventory.Instance;
		bool has = inv != null && inv.CheckItemInInventory(keyItemNeeded, ItemRarity.Poor, false);
		if (!has && hasNote)
		{
			NeedItem();
		}
		return !has;
	}

	private bool ActivateLift(LiftPosition newPos)
	{
		if (isMoving || liftDisabled)
		{
			return false;
		}
		if (newPos != LiftPosition.Top && newPos != LiftPosition.Bot)
		{
			return false;
		}
		StartLiftMovement(newPos);
		return true;
	}

	public void LiftAnimClosed()
	{
		if (doorClipping != null)
		{
			doorClipping.SetActive(true);
		}
	}

	private void StartLiftMovement(LiftPosition newPos)
	{
		m_moveTarget = newPos;
		liftPosition = newPos == LiftPosition.Bot ? LiftPosition.MovingDown : LiftPosition.MovingUp;
		var dest = newPos == LiftPosition.Bot ? botPos : topPos;
		moveDestination = dest != null ? dest.position : transform.position;
		m_moveFrom = liftCarriage != null ? liftCarriage.transform.position : transform.position;
		currentMovePos = m_moveFrom;
		m_moveDuration = liftTimer > 0f ? liftTimer : 3f;
		timeLeft = m_moveDuration;
		isMoving = true;
		if (doorClipping != null)
		{
			doorClipping.SetActive(false);
		}
		if (killCube != null)
		{
			killCube.SetActive(false);
		}
		PlayLiftSfx();
		if (!overrideAnimations)
		{
			string trigger = newPos == LiftPosition.Bot ? "MovingDown" : "MovingUp";
			AnimTrigger(liftAnim, trigger);
			AnimTrigger(optionalAnim, trigger);
		}
	}

	private void FixedUpdate()
	{
		if (!isMoving || liftCarriage == null)
		{
			return;
		}
		timeLeft -= Time.fixedDeltaTime;
		float t = m_moveDuration > 0f ? 1f - Mathf.Clamp01(timeLeft / m_moveDuration) : 1f;
		float smooth = t * t * (3f - 2f * t);
		liftCarriage.transform.position = Vector3.Lerp(m_moveFrom, moveDestination, smooth);
		if (timeLeft <= 0f)
		{
			EndLiftMovement(m_moveTarget);
		}
	}

	[IteratorStateMachine(typeof(_003CMoveToPosition_003Ed__47))]
	public IEnumerator MoveToPosition(Transform transform, Vector3 position, float timeToMove, LiftPosition finalPos)
	{
	// Оригинал: сохраняет start/target/t=0/isMoving и корутиной двигает t (FixedUpdate лерпит).
	// Порт: FixedUpdate сам ведёт timeLeft — здесь только настройка полей движения.
	if (transform != null) m_moveFrom = transform.position;
	moveDestination = position;
	m_moveDuration = timeToMove > 0f ? timeToMove : 3f;
	timeLeft = m_moveDuration;
	m_moveTarget = finalPos;
	isMoving = true;
	yield break;
	}

	private void PositionInstant(LiftPosition finalPos)
	{
		isMoving = false;
		liftPosition = finalPos;
		var dest = finalPos == LiftPosition.Bot ? botPos : topPos;
		if (liftCarriage != null && dest != null)
		{
			liftCarriage.transform.position = dest.position;
		}
		if (doorClipping != null)
		{
			doorClipping.SetActive(true);
		}
	}

	private void EndLiftMovement(LiftPosition finalPos)
	{
		isMoving = false;
		liftPosition = finalPos;
		if (liftCarriage != null)
		{
			liftCarriage.transform.position = moveDestination;
		}
		if (!overrideAnimations)
		{
			string arrived = finalPos == LiftPosition.Bot ? "ArrivedDown" : "ArrivedUp";
			AnimTrigger(liftAnim, arrived);
			AnimTrigger(optionalAnim, arrived);
		}
		TriggerFactsAndTasks();
		try
		{
			liftAnimationComplete?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionLift] liftAnimationComplete failed: {ex.Message}");
		}
		UnityEngine.Debug.Log($"[DelusionLift] arrived {finalPos}");
	}

	private void TriggerFactsAndTasks()
	{
		if (!factIsSet && !string.IsNullOrEmpty(factToSetWhenUsed))
		{
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				save.Facts.SetFact(factToSetWhenUsed, true);
				save.TriggerFactEvent();
			}
			factIsSet = true;
		}
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		if (questObjectRef != null)
		{
			questObjectRef.CallUsed();
		}
	}

	public void LiftAnimOpen()
	{
		if (doorClipping != null)
		{
			doorClipping.SetActive(false);
		}
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) recallLocked = false;
	}
}
