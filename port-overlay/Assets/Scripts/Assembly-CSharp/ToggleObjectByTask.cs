using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ToggleObjectByTask : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CDelayedTriggerCheck_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ToggleObjectByTask _003C_003E4__this;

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
		public _003CDelayedTriggerCheck_003Ed__9(int _003C_003E1__state)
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

	private bool _isActive;

	[Header("Task Conditions")]
	[SerializeField]
	public TaskConditions taskCnd;

	[Header("WHEN ACTIVATED: GameObjects.")]
	public GameObject[] objectsOnWhenActive;

	public GameObject[] objectsOffWhenActive;

	public bool isActive => _isActive;

	private void Start()
	{
		Invoke(nameof(CheckTask), 0.1f);
	}

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += OnFactRefresh;
				}
				Invoke(nameof(CheckTask), 0.1f);
	}

	private void OnDestroy()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= OnFactRefresh;
				}
	}

	[IteratorStateMachine(typeof(_003CDelayedTriggerCheck_003Ed__9))]
	private IEnumerator DelayedTriggerCheck()
	{
	yield return 1;
	CheckTask();
	}

	private void CheckTask()
	{
		var tasks = DelusionTasks.Instance;
				bool active = tasks != null && tasks.CheckTask(taskCnd);
				if (active == _isActive)
				{
					return;
				}
				if (active)
				{
					Activate();
				}
				else
				{
					Deactivate();
				}
	}

	public void Activate()
	{
		_isActive = true;
				SetArray(objectsOnWhenActive, true);
				SetArray(objectsOffWhenActive, false);
	}

	public void Deactivate()
	{
		_isActive = false;
				SetArray(objectsOnWhenActive, false);
				SetArray(objectsOffWhenActive, true);
	}
	private void OnFactRefresh()
	{
		CheckTask();
	}

	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null) go.SetActive(isActive);
		}
	}
}
