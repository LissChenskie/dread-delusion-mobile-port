using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CompletableObject : UsableBase
{
	[CompilerGenerated]
	private sealed class _003CDelayedCalculate_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CompletableObject _003C_003E4__this;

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
		public _003CDelayedCalculate_003Ed__10(int _003C_003E1__state)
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

	public CompletableObjectComponent[] components;

	private bool isComplete;

	public GameObject object_clipping;

	public AudioSource completeAudio;

	public Animator animator;

	public string boolToToggle;

	public string triggerToActivate;

	public string instantAnimName;

	private void OnEnable()
	{
		if (!isComplete && CheckAllComponentsComplete())
				{
					AllComponentsCompleteInstant();
				}
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				Invoke(nameof(CalculateNow), 0.1f);
	}

	[IteratorStateMachine(typeof(_003CDelayedCalculate_003Ed__10))]
	private IEnumerator DelayedCalculate()
	{
	yield return null;
	if (CheckAllComponentsComplete())
	{
		isComplete = true;
		gameObject.tag = "Untagged";
		object_clipping.SetActive(false);
		if (!string.IsNullOrEmpty(instantAnimName)) animator.Play(instantAnimName);
	}
	}

	public override void PlayerUse()
	{
		if (TryCompleteComponents())
				{
					AllComponentsComplete();
				}
				else if (CheckAnyComponentIsComplete())
				{
					UnityEngine.Debug.Log($"[CompletableObject] '{name}': partially complete");
				}
				else
				{
					UnityEngine.Debug.Log($"[CompletableObject] '{name}': requirements not met");
				}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private bool TryCompleteComponents()
	{
		if (components == null)
				{
					return false;
				}
				foreach (var comp in components)
				{
					if (comp != null && comp.CheckItemReqsMet())
					{
						comp.CompleteItem();
					}
				}
				return CheckAllComponentsComplete();
	}

	private bool CheckAnyComponentIsComplete()
	{
		if (components == null)
				{
					return false;
				}
				foreach (var comp in components)
				{
					if (comp != null && comp.CheckItemReqsMet())
					{
						return true;
					}
					if (comp != null && comp.saveData != null && comp.saveData.IsActive())
					{
						return true;
					}
				}
				return false;
	}

	private bool CheckAllComponentsComplete()
	{
		if (components == null || components.Length == 0)
				{
					return false;
				}
				foreach (var comp in components)
				{
					if (comp == null)
					{
						continue;
					}
					bool done = comp.CheckItemReqsMet() || (comp.saveData != null && comp.saveData.IsActive());
					if (!done)
					{
						return false;
					}
				}
				return true;
	}

	private void AllComponentsComplete()
	{
		SharedComplete();
				if (animator != null && animator.runtimeAnimatorController != null)
				{
					foreach (var prm in animator.parameters)
					{
						if (!string.IsNullOrEmpty(triggerToActivate) && prm.name == triggerToActivate && prm.type == AnimatorControllerParameterType.Trigger)
						{
							animator.SetTrigger(triggerToActivate);
						}
						if (!string.IsNullOrEmpty(boolToToggle) && prm.name == boolToToggle && prm.type == AnimatorControllerParameterType.Bool)
						{
							animator.SetBool(boolToToggle, true);
						}
					}
				}
	}

	private void AllComponentsCompleteInstant()
	{
		SharedComplete();
				if (animator != null && animator.runtimeAnimatorController != null && !string.IsNullOrEmpty(instantAnimName))
				{
					foreach (var prm in animator.parameters)
					{
						if (prm.name == instantAnimName && prm.type == AnimatorControllerParameterType.Trigger)
						{
							animator.SetTrigger(instantAnimName);
							break;
						}
					}
				}
	}

	private void SharedComplete()
	{
		isComplete = true;
				if (object_clipping != null)
				{
					object_clipping.SetActive(false);
				}
				if (completeAudio != null)
				{
					completeAudio.Play();
				}
				if (QuestObjectRef != null)
				{
					QuestObjectRef.CallUsed();
				}
				UnityEngine.Debug.Log($"[CompletableObject] '{name}' complete");
	}
	private void CalculateNow()
	{
		if (CheckAllComponentsComplete())
		{
			AllComponentsCompleteInstant();
		}
	}
}
