using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EPZone : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFadeLoop_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public EPZone _003C_003E4__this;

		private float _003CfadeInRate_003E5__2;

		private float _003CfadeOutRate_003E5__3;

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
		public _003CFadeLoop_003Ed__18(int _003C_003E1__state)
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

	[Tooltip("These GameObjects will be activated when the player is inside the pop area")]
	public GameObject[] objectsToActivate;

	[Tooltip("These GameObjects will be DEACTIVATED when the player is inside the pop area. Put low-LODs here. These objects and objectsToActivate will never be active at the same time. This array is not needed in most cases, but provided as an option.")]
	public GameObject[] objectsToDeactivate;

	[Tooltip("The layer(s) to react to. In most use-cases, this layer should only include the player character")]
	public LayerMask layerToCheck;

	private EPTransition transition;

	private bool playerInside;

	private bool loopGoing;

	private float transProg;

	private Transform tr;

	public List<ZoneShape> shapes;

	private Collider playerCollider;

	private LayerMask playerLayer;

	// Порт (batch82): зона отсечения — объекты активны внутри шейпов зоны (фейд-луп по прогрессу).
	private bool m_applied;

	private void Awake()
	{
		tr = transform;
		int playerLayerValue = LayerMask.NameToLayer("Player");
		playerLayer = playerLayerValue >= 0 ? (LayerMask)(1 << playerLayerValue) : (LayerMask)~0;
		var pm = PlayerMove.instance;
		playerCollider = pm != null ? pm.GetComponent<Collider>() : null;
	}

	private void OnEnable()
	{
		CheckZone(false);
	}

	private void OnDisable()
	{
	ActivateItems(false);
	playerInside = false;
	if (loopGoing)
	{
		transProg = 1f;
		transition.CompleteFadeOut();
		loopGoing = false;
		ActivateItems(false);
	}
	}

	private void Update()
	{
	CheckZone(true);
	}

	private void CheckZone(bool cull)
	{
		var pm = PlayerMove.instance;
		if (pm == null)
		{
			return;
		}
		Vector3 localPos = transform.InverseTransformPoint(pm.transform.position);
		bool inside = false;
		if (shapes != null)
		{
			foreach (var shape in shapes)
			{
				if (shape != null && shape.Check(localPos, playerLayer))
				{
					inside = true;
					break;
				}
			}
		}
		InTrigger(inside, cull);
	}

	private void ActivateItems(bool b)
	{
		if (objectsToActivate != null)
		{
			foreach (var go in objectsToActivate)
			{
				if (go != null) go.SetActive(b);
			}
		}
		if (objectsToDeactivate != null)
		{
			foreach (var go in objectsToDeactivate)
			{
				if (go != null) go.SetActive(!b);
			}
		}
		m_applied = b;
	}

	public void InTrigger(bool b, bool cull)
	{
	if (!cull && b == playerInside) return;
	playerInside = b;
	if (transition == null)
	{
		ActivateItems(b);
		return;
	}
	if (!loopGoing) StartCoroutine(FadeLoop());
	}

	[IteratorStateMachine(typeof(_003CFadeLoop_003Ed__18))]
	private IEnumerator FadeLoop()
	{
	loopGoing = true;
	ActivateItems(true);
	transition.StartTransition();
	float fadeInRate = 1f / transition.fadeInTime;
	float fadeOutRate = 1f / transition.fadeOutTime;
	while (loopGoing)
	{
		if (!playerInside)
		{
			transProg += fadeOutRate * Time.deltaTime;
			if (transProg >= 1f)
			{
				FadeOutComplete();
				yield break;
			}
		}
		else
		{
			transProg -= fadeInRate * Time.deltaTime;
			if (transProg <= 0f)
			{
				transProg = 0f;
				loopGoing = false;
				transition.CompleteFadeIn();
			}
		}
		transition.UpdateValue(transProg);
		yield return null;
	}
	}

	private void FadeInComplete()
	{
		loopGoing = false;
		ActivateItems(true);
	}

	private void FadeOutComplete()
	{
		loopGoing = false;
		ActivateItems(false);
	}

	private static float Max(Vector3 v)
	{
		return Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
	}
}
