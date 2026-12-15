using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class WorldStartScript : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedCheckQuests_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WorldStartScript _003C_003E4__this;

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
		public _003CDelayedCheckQuests_003Ed__6(int _003C_003E1__state)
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

	[CompilerGenerated]
	private sealed class _003CDelayedCreation_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WorldStartScript _003C_003E4__this;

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
		public _003CDelayedCreation_003Ed__5(int _003C_003E1__state)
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

	public QuestEssentialChecker questEssentials;

	private void Start()
	{
		Invoke(nameof(WorldStart), 1f);
	}

	private void OnEnable()
	{
		
	}

	private void OnNewGame()
	{
		WorldStart();
	}

	private void WorldStart()
	{
		if (questEssentials != null)
				{
					questEssentials.CheckQuests();
				}
				UnityEngine.Debug.Log("[WorldStartScript] world start quest check complete");
	}

	[IteratorStateMachine(typeof(_003CDelayedCreation_003Ed__5))]
	private IEnumerator DelayedCreation()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CDelayedCheckQuests_003Ed__6))]
	private IEnumerator DelayedCheckQuests()
	{
		return null;
	}
}
