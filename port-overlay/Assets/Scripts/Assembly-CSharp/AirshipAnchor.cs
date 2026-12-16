using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AirshipAnchor : UsableBase
{
	[CompilerGenerated]
	private sealed class _003CDropAnchorAfterLoad_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AirshipAnchor _003C_003E4__this;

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
		public _003CDropAnchorAfterLoad_003Ed__15(int _003C_003E1__state)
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

	public Transform anchorOrigin;

	public Transform warpPoint;

	public Transform warpTarget;

	public BoxCollider useTrigger;

	public LineRenderer anchorLine;

	private int hitMask;

	private float preloadAnchorDistance;

	private bool hitPreload;

	private Coroutine dropping;

	public bool isAnchored { get; private set; }

	// Порт (batch60): якорь дирижабля — луч вниз от anchorOrigin, линия до точки попадания.
	private Vector3 m_hitPoint;
	private bool m_hasHit;

	private void Awake()
	{
		if (anchorLine != null)
		{
			anchorLine.positionCount = 2;
			anchorLine.enabled = false;
		}
	}

	private void Update()
	{
		if (isAnchored && anchorLine != null && anchorOrigin != null)
		{
			anchorLine.SetPosition(0, anchorOrigin.position);
			anchorLine.SetPosition(1, m_hitPoint);
		}
	}

	[IteratorStateMachine(typeof(_003CDropAnchorAfterLoad_003Ed__15))]
	private IEnumerator DropAnchorAfterLoad()
	{
	hitPreload = CastAnchorRay(out var hit);
	if (hitPreload) m_hitPoint = hit.point;
	UnityEngine.Debug.Log("ANCHOR: waiting for load end");
	yield return new UnityEngine.WaitForSeconds(0.5f);
	yield return new UnityEngine.WaitUntil(() => !RegionSceneManager.Instance.IsLoadingOrUnloading());
	UnityEngine.Debug.Log("ANCHOR: dropping");
	if (dropping != null)
	{
		StopCoroutine(dropping);
		dropping = null;
	}
	DoDropAnchor();
	}

	public void DropAnchor()
	{
		DoDropAnchor();
	}

	private void DoDropAnchor()
	{
		RaycastHit hit;
		if (CastAnchorRay(out hit))
		{
			m_hitPoint = hit.point;
			m_hasHit = true;
			isAnchored = true;
			if (anchorLine != null)
			{
				anchorLine.enabled = true;
				anchorLine.SetPosition(0, anchorOrigin.position);
				anchorLine.SetPosition(1, hit.point);
			}
			UnityEngine.Debug.Log($"[AirshipAnchor] anchored at '{hit.collider.gameObject.name}' dist={hit.distance:F1}");
		}
		else
		{
			UnityEngine.Debug.LogWarning("[AirshipAnchor] DropAnchor: no hit below (over void?)");
		}
	}

	public void RetrieveAnchor()
	{
		isAnchored = false;
		m_hasHit = false;
		if (anchorLine != null)
		{
			anchorLine.enabled = false;
		}
		UnityEngine.Debug.Log("[AirshipAnchor] anchor retrieved");
	}

	public override void PlayerUse()
	{
		if (isAnchored)
		{
			RetrieveAnchor();
		}
		else
		{
			DropAnchor();
		}
	}

	private bool CastAnchorRay(out RaycastHit hit)
	{
		hit = default;
		if (anchorOrigin == null)
		{
			return false;
		}
		int mask = hitMask != 0 ? hitMask : ~0;
		return Physics.Raycast(anchorOrigin.position, Vector3.down, out hit, 500f, mask, QueryTriggerInteraction.Ignore);
	}
}
