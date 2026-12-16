using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class WeaponColliderBase : MonoBehaviour
{
	public enum WeaponOwner
	{
		Player = 0,
		Ally = 1,
		Enemy = 2,
		Explosion = 3
	}

	[CompilerGenerated]
	private sealed class _003CDisableAfterTime_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WeaponColliderBase _003C_003E4__this;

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
		public _003CDisableAfterTime_003Ed__17(int _003C_003E1__state)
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

	private BoxCollider col;

	public int damage;

	public int staggerLevel;

	public float disableTimer;

	public List<GameObject> objectsHit;

	public bool neverDisables;

	public int poisonTimer;

	public int burnTimer;

	public int charmPower;

	public bool canSlow;

	public bool friendlyFire;

	[HideInInspector]
	public float slowMultiplier;

	public WeaponOwner weaponOwner;

	// Порт (batch52): база коллайдеров оружия — кэш коллайдера и список задетых за удар.
	private void Start()
	{
		col = GetComponent<BoxCollider>();
		if (objectsHit == null)
		{
			objectsHit = new List<GameObject>();
		}
	}

	private void OnEnable()
	{
	StopAllCoroutines();
	if (!neverDisables)
	{
		StopAllCoroutines();
		StartCoroutine(DisableAfterTime());
	}
	ClearHitList();
	}

	public void ClearHitList()
	{
		if (objectsHit == null)
		{
			objectsHit = new List<GameObject>();
		}
		else
		{
			objectsHit.Clear();
		}
	}

	[IteratorStateMachine(typeof(_003CDisableAfterTime_003Ed__17))]
	private IEnumerator DisableAfterTime()
	{
	yield return new UnityEngine.WaitForSeconds(disableTimer);
	gameObject.SetActive(false);
	}
}
