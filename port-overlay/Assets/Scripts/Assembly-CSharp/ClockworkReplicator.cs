using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ClockworkReplicator : UsableBase
{
	[CompilerGenerated]
	private sealed class _003COpenDoors_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ClockworkReplicator _003C_003E4__this;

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
		public _003COpenDoors_003Ed__9(int _003C_003E1__state)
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

	public GameObject[] objectsToSpawn;

	public GameObject doorClip;

	public Animator doorsAnim;

	public AudioSource doorAudio;

	private bool isOpen;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		if (isOpen)
				{
					return;
				}
				SpawnObject();
				if (doorsAnim != null && doorsAnim.runtimeAnimatorController != null)
				{
					foreach (var prm in doorsAnim.parameters)
					{
						if (prm.name == "Open" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							doorsAnim.SetTrigger("Open");
							break;
						}
					}
				}
				if (doorAudio != null)
				{
					doorAudio.Play();
				}
				Invoke(nameof(OpenDoorsNow), 0.6f);
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void SpawnObject()
	{
		if (objectsToSpawn == null)
				{
					return;
				}
				foreach (var prefab in objectsToSpawn)
				{
					if (prefab == null)
					{
						continue;
					}
					var spawned = Instantiate(prefab, transform.position, Quaternion.identity);
					spawned.SetActive(true);
				}
	}

	[IteratorStateMachine(typeof(_003COpenDoors_003Ed__9))]
	private IEnumerator OpenDoors()
	{
		return null;
	}
	private void OpenDoorsNow()
	{
		isOpen = true;
		if (doorClip != null)
		{
			doorClip.SetActive(false);
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
	}
}
