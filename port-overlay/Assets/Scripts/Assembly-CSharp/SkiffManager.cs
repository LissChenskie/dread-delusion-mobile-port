using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SkiffManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSetActiveGroupAfterDelay_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SkiffManager _003C_003E4__this;

		public GameObject[] toActivate;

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
		public _003CSetActiveGroupAfterDelay_003Ed__43(int _003C_003E1__state)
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

	[Header("  ~♪♫~  references")]
	[Tooltip("Animator responsible for moving the ship.")]
	private Animator animShipMover;

	[Tooltip("OPTIONAL: Animator responsible for opening the door.")]
	public Animator animShipDoor;

	[Tooltip("the object which will be parent to the player while the boat is running")]
	public GameObject parentObject;

	[Tooltip("the skiff will come to point A if the player is close to this object.")]
	[Header("  ~♪♫~  distance testing")]
	public Transform testPointA;

	[Tooltip("the skiff will come to point A if the player is this close to testPointA (in world units)")]
	public float testDistanceA;

	[Tooltip("the skiff will come to point B if the player is close to this object.")]
	public Transform testPointB;

	[Tooltip("the skiff will come to point B if the player is this close to testPointA (in world units)")]
	public float testDistanceB;

	[Tooltip("How frequently to recheck the player distance. ")]
	public float testFrequency;

	[Tooltip("the minimum time after arriving at a dropoff point before leaving. avoids the silly looking case where the door opens and immediately closes ")]
	public float minWaitTime;

	[Tooltip("these objects are activated when boarding at site A ")]
	[Header("  ~♪♫~  objects")]
	public GameObject[] activateOnBoardA;

	[Tooltip("these objects are activated when traveling from site A to site B ")]
	public GameObject[] activateOnTravelA;

	[Tooltip("these objects are activated when deboarding at site B, after traveling from site A ")]
	public GameObject[] activateOnDeboardA;

	[Tooltip("these objects are activated when boarding at site B ")]
	public GameObject[] activateOnBoardB;

	[Tooltip("these objects are activated when traveling from site B to site A ")]
	public GameObject[] activateOnTravelB;

	[Tooltip("these objects are activated when deboarding at site A, after traveling from site B ")]
	public GameObject[] activateOnDeboardB;

	[Header("  ~♪♫~  audio")]
	public AudioSource audioSource;

	public AudioClip sfxOpen;

	public AudioClip sfxClose;

	private bool startedAtA;

	private SkiffState st8;

	private int anim_EnterA;

	private int anim_EnterB;

	private int anim_IdleA;

	private int anim_IdleB;

	private int anim_ExitA;

	private int anim_ExitB;

	private int anim_AtoB;

	private int anim_BtoA;

	private int anim_OpenHatch;

	private Transform playerTr;

	private float f;

	private GameObject disableRoot;

	private IEnumerator coroutine;

	private bool isPlayerMyChild;

	// Порт (batch81): лодка-челнок A<->B — посадка/поездка/высадка по анимациям и таймерам.
	private System.Collections.Generic.List<object> m_unused;

	private void Start()
	{
		anim_EnterA = Animator.StringToHash("EnterA");
		anim_EnterB = Animator.StringToHash("EnterB");
		anim_IdleA = Animator.StringToHash("IdleA");
		anim_IdleB = Animator.StringToHash("IdleB");
		anim_ExitA = Animator.StringToHash("ExitA");
		anim_ExitB = Animator.StringToHash("ExitB");
		anim_AtoB = Animator.StringToHash("AtoB");
		anim_BtoA = Animator.StringToHash("BtoA");
		anim_OpenHatch = Animator.StringToHash("OpenHatch");
		if (disableRoot == null)
		{
			disableRoot = transform.root.gameObject;
		}
		startedAtA = NearPoint(true);
		SetSt8(SkiffState.Wait);
		EnableSkiff(true);
	}

	private void Update()
	{
		if (playerTr == null && PlayerMove.instance != null)
		{
			playerTr = PlayerMove.instance.transform;
		}
		switch (st8)
		{
			case SkiffState.Wait:
				f += Time.unscaledDeltaTime;
				if (f >= (minWaitTime > 0f ? minWaitTime : 2f) && isPlayerMyChild)
				{
					Depart();
				}
				break;
			case SkiffState.Travel:
				{
					float duration = testFrequency > 0f ? testFrequency : 6f;
					f += Time.unscaledDeltaTime / duration;
					float t = Mathf.Clamp01(f);
					float smooth = t * t * (3f - 2f * t);
					Transform from = startedAtA ? testPointA : testPointB;
					Transform to = startedAtA ? testPointB : testPointA;
					if (parentObject != null && from != null && to != null)
					{
						parentObject.transform.position = Vector3.Lerp(from.position, to.position, smooth);
					}
					if (f >= 1f)
					{
						ANIM_TripDone();
					}
					break;
				}
			default:
				break;
		}
	}

	private void SetSt8(SkiffState newSt8)
	{
		st8 = newSt8;
		if (animShipMover != null && animShipMover.runtimeAnimatorController != null)
		{
			switch (newSt8)
			{
				case SkiffState.Wait:
					animShipMover.SetInteger("StateHash", startedAtA ? anim_IdleA : anim_IdleB);
					break;
				case SkiffState.Enter:
					animShipMover.SetTrigger(startedAtA ? "EnterA" : "EnterB");
					break;
				case SkiffState.Travel:
					animShipMover.SetTrigger(startedAtA ? "AtoB" : "BtoA");
					break;
				case SkiffState.Deboard:
					animShipMover.SetTrigger(startedAtA ? "ExitB" : "ExitA");
					break;
				default:
					break;
			}
		}
	}

	private bool NearPoint(bool isPtA)
	{
		Transform point = isPtA ? testPointA : testPointB;
		float dist = isPtA ? testDistanceA : testDistanceB;
		if (point == null)
		{
			return isPtA;
		}
		return Vector3.Distance(transform.position, point.position) <= (dist > 0f ? dist : 20f);
	}

	private void EnableSkiff(bool isEnabled)
	{
		gameObject.SetActive(isEnabled);
		if (isEnabled)
		{
			SetActiveGroup(startedAtA ? activateOnBoardA : activateOnBoardB);
		}
	}

	public void ANIM_EnterDone()
	{
		SetSt8(SkiffState.Wait);
		f = 0f;
	}

	public void ANIM_TripDone()
	{
		startedAtA = !startedAtA;
		SetSt8(SkiffState.Deboard);
		SetActiveGroup(startedAtA ? activateOnDeboardA : activateOnDeboardB);
		SetPlayerIsMyChild(false);
		if (audioSource != null && sfxClose != null)
		{
			audioSource.PlayOneShot(sfxClose);
		}
		ANIM_ExitDone();
	}

	public void ANIM_ExitDone()
	{
		SetSt8(SkiffState.Wait);
		f = 0f;
	}

	public void Depart()
	{
		if (st8 != SkiffState.Wait && st8 != SkiffState.Disabled)
		{
			return;
		}
		if (!isPlayerMyChild)
		{
			SetSt8(SkiffState.Enter);
			SetPlayerIsMyChild(true);
			SetActiveGroup(startedAtA ? activateOnBoardA : activateOnBoardB);
			if (audioSource != null && sfxOpen != null)
			{
				audioSource.PlayOneShot(sfxOpen);
			}
			if (animShipDoor != null && animShipDoor.runtimeAnimatorController != null)
			{
				animShipDoor.SetTrigger("OpenHatch");
			}
			ANIM_EnterDone();
			f = 0f;
			return;
		}
		SetSt8(SkiffState.Travel);
		SetActiveGroup(startedAtA ? activateOnTravelA : activateOnTravelB);
		if (animShipDoor != null && animShipDoor.runtimeAnimatorController != null)
		{
			animShipDoor.SetTrigger("OpenHatch");
		}
		f = 0f;
		UnityEngine.Debug.Log($"[SkiffManager] departing {(startedAtA ? "A->B" : "B->A")}");
	}

	[IteratorStateMachine(typeof(_003CSetActiveGroupAfterDelay_003Ed__43))]
	private IEnumerator SetActiveGroupAfterDelay(GameObject[] toActivate)
	{
	yield return new UnityEngine.WaitForFixedUpdate();
	SetActiveGroup(toActivate);
	}

	private void SetActiveGroup(GameObject[] toActivate)
	{
		GameObject[][] all = new[]
		{
			activateOnBoardA, activateOnTravelA, activateOnDeboardA,
			activateOnBoardB, activateOnTravelB, activateOnDeboardB
		};
		foreach (var group in all)
		{
			if (group == null) continue;
			bool isTarget = group == toActivate;
			SetActiveArray(group, isTarget);
		}
		if (toActivate != null)
		{
			SetActiveArray(toActivate, true);
		}
	}

	private void SetActiveArray(GameObject[] a, bool b)
	{
		if (a == null)
		{
			return;
		}
		foreach (var go in a)
		{
			if (go != null) go.SetActive(b);
		}
	}

	private void SetPlayerIsMyChild(bool isMyChild)
	{
		if (playerTr == null && PlayerMove.instance != null)
		{
			playerTr = PlayerMove.instance.transform;
		}
		if (playerTr == null)
		{
			return;
		}
		isPlayerMyChild = isMyChild;
		if (isMyChild && parentObject != null)
		{
			playerTr.SetParent(parentObject.transform, true);
		}
		else
		{
			playerTr.SetParent(null, true);
			Transform arrived = startedAtA ? testPointA : testPointB;
			if (arrived != null && Vector3.Distance(playerTr.position, arrived.position) > 30f)
			{
				playerTr.position = arrived.position + Vector3.up * 1.5f;
			}
		}
	}

	public void OnPlayerDeath()
	{
		SetPlayerIsMyChild(false);
		if (parentObject != null)
		{
			Transform home = startedAtA ? testPointA : testPointB;
			if (home != null)
			{
				parentObject.transform.position = home.position;
			}
		}
		SetSt8(SkiffState.Wait);
		f = 0f;
	}

	private void OnDisable()
	{
		coroutine = null;
		if (isPlayerMyChild)
		{
			SetPlayerIsMyChild(false);
		}
	}
}
