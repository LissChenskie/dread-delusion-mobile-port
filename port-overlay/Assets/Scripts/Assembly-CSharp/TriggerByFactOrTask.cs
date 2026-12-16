using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TriggerByFactOrTask : MonoBehaviour
{
	public enum FactOrTask
	{
		Fact = 0,
		Task = 1,
		CharWorldState = 2,
		Difficulty = 3
	}

	public enum TypeOfFact
	{
		Bool = 0,
		Int = 1
	}

	[Serializable]
	public class FactConditions
	{
		public TypeOfFact factType;

		public string factToCheck;

		public bool mustBeTrue;

		public int activeIfGreaterInt;

		public float activeIfGreaterFloat;
	}

	public enum HardModeSwitch
	{
		Indifferent = 0,
		NormalOnly = 1,
		HardOnly = 2
	}

	public enum BoolOrTrigger
	{
		Bool = 0,
		Trigger = 1,
		Int = 2
	}

	[CompilerGenerated]
	private sealed class _003CDelayedTriggerCheck_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TriggerByFactOrTask _003C_003E4__this;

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
		public _003CDelayedTriggerCheck_003Ed__28(int _003C_003E1__state)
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

	[Tooltip("note to help you keep organized")]
	public string note;

	public bool onlyCheckOnRegionSwap;

	public FactOrTask typeOfTrigger;

	public TriggerByRest triggerByRest;

	[SerializeField]
	public FactConditions factCnd;

	[SerializeField]
	public TaskConditions taskCnd;

	public CharWorldState worldState;

	public HardModeSwitch hardMode;

	public GameObject[] objectsOnWhenActive;

	public GameObject[] objectsOffWhenActive;

	public Animator[] animatorsToSetBool;

	public BoolOrTrigger animationVariable;

	public int animationIntValue;

	public string animBoolOrTriggerString;

	public string newTag;

	public GameObject[] objectsToChangeTags;

	private bool hasBeenInitialized;

	// Порт (batch66): гейтинг объектов/аниматоров по фактам, задачам, world state и сложности.
	public bool isActive => _isActive;

	private bool m_subscribed;
	private bool m_subscribedScene;
	private bool m_applied;

	private void Start()
	{
		hasBeenInitialized = true;
		CheckTrigger();
	}

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
		if (save != null && !m_subscribed)
		{
			save.OnFactChange += OnFactChanged;
			m_subscribed = true;
		}
		if (!m_subscribedScene)
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoadedForSwap;
			m_subscribedScene = true;
		}
	}

	private void OnDestroy()
	{
		var save = DelusionSave.Instance;
		if (save != null && m_subscribed)
		{
			save.OnFactChange -= OnFactChanged;
			m_subscribed = false;
		}
		if (m_subscribedScene)
		{
			UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoadedForSwap;
			m_subscribedScene = false;
		}
	}

	private void OnFactChanged()
	{
		CheckTrigger();
	}

	private void OnSceneLoadedForSwap(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
	{
		if (onlyCheckOnRegionSwap)
		{
			CheckTriggerRegionSwap();
		}
	}

	[IteratorStateMachine(typeof(_003CDelayedTriggerCheck_003Ed__28))]
	private IEnumerator DelayedTriggerCheck()
	{
	yield return 1;
	CheckTrigger_Logic(true);
	}

	public void CheckTrigger()
	{
		CheckTrigger_Logic(false);
	}

	private void CheckTriggerRegionSwap()
	{
		CheckTrigger_Logic(true);
	}

	private void CheckTrigger_Logic(bool isRegionSwap)
	{
		if (onlyCheckOnRegionSwap && !isRegionSwap && hasBeenInitialized)
		{
			return;
		}
		bool active;
		switch (typeOfTrigger)
		{
			case FactOrTask.Task:
				CheckTask();
				active = _isActive;
				break;
			case FactOrTask.CharWorldState:
				CheckWorldState();
				active = _isActive;
				break;
			case FactOrTask.Difficulty:
				CheckDifficulty();
				active = _isActive;
				break;
			default:
				CheckFact();
				active = _isActive;
				break;
		}
		// HardMode-гейт поверх основного условия.
		var dm = DelusionManager.Instance;
		bool managerHard = dm != null && dm.CheckHardMode();
		if (hardMode == HardModeSwitch.NormalOnly && managerHard)
		{
			active = false;
		}
		else if (hardMode == HardModeSwitch.HardOnly && !managerHard)
		{
			active = false;
		}
		if (active == _isActive && m_applied)
		{
			return;
		}
		_isActive = active;
		m_applied = true;
		if (active)
		{
			Activate();
		}
		else
		{
			Deactivate();
		}
	}

	private void CheckDifficulty()
	{
		var dm = DelusionManager.Instance;
		bool hard = dm != null && dm.CheckHardMode();
		switch (hardMode)
		{
			case HardModeSwitch.NormalOnly:
				_isActive = !hard;
				break;
			case HardModeSwitch.HardOnly:
				_isActive = hard;
				break;
			default:
				_isActive = true;
				break;
		}
	}

	private void CheckFact()
	{
		if (factCnd == null || string.IsNullOrEmpty(factCnd.factToCheck))
		{
			_isActive = false;
			return;
		}
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			_isActive = false;
			return;
		}
		if (factCnd.factType == TypeOfFact.Bool)
		{
			bool value;
			bool exists = save.Facts.GetFact(factCnd.factToCheck, out value);
			_isActive = exists ? value == factCnd.mustBeTrue : !factCnd.mustBeTrue;
		}
		else
		{
			int value;
			save.Facts.GetFact(factCnd.factToCheck, out value);
			_isActive = value > factCnd.activeIfGreaterInt;
		}
	}

	private void CheckTask()
	{
		var tasks = DelusionTasks.Instance;
		_isActive = tasks != null && taskCnd != null && tasks.CheckTask(taskCnd);
	}

	private void CheckWorldState()
	{
		bool matches = false;
		var dm = DelusionManager.Instance;
		if (dm != null && dm.GetWorldState() == worldState)
		{
			matches = true;
		}
		var ds = DelusionStats.Instance;
		if (!matches && ds != null && ds.GetWorldState() == worldState)
		{
			matches = true;
		}
		_isActive = matches;
	}

	private void SetAnimatorValues(bool active)
	{
		if (animatorsToSetBool == null || string.IsNullOrEmpty(animBoolOrTriggerString))
		{
			return;
		}
		foreach (var animator in animatorsToSetBool)
		{
			if (animator == null || animator.runtimeAnimatorController == null)
			{
				continue;
			}
			switch (animationVariable)
			{
				case BoolOrTrigger.Bool:
					foreach (var p in animator.parameters)
					{
						if (p.name == animBoolOrTriggerString && p.type == AnimatorControllerParameterType.Bool)
						{
							animator.SetBool(animBoolOrTriggerString, active);
							break;
						}
					}
					break;
				case BoolOrTrigger.Trigger:
					if (active)
					{
						foreach (var p in animator.parameters)
						{
							if (p.name == animBoolOrTriggerString && p.type == AnimatorControllerParameterType.Trigger)
							{
								animator.SetTrigger(animBoolOrTriggerString);
								break;
							}
						}
					}
					break;
				case BoolOrTrigger.Int:
					if (active)
					{
						foreach (var p in animator.parameters)
						{
							if (p.name == animBoolOrTriggerString && p.type == AnimatorControllerParameterType.Int)
							{
								animator.SetInteger(animBoolOrTriggerString, animationIntValue);
								break;
							}
						}
					}
					break;
			}
		}
	}

	private void ApplyTags()
	{
		if (objectsToChangeTags == null || string.IsNullOrEmpty(newTag))
		{
			return;
		}
		foreach (var go in objectsToChangeTags)
		{
			if (go == null)
			{
				continue;
			}
			try
			{
				go.tag = newTag;
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning($"[TriggerByFactOrTask] tag '{newTag}' failed on '{go.name}': {ex.Message}");
			}
		}
	}

	public virtual void Activate()
	{
		if (objectsOnWhenActive != null)
		{
			foreach (var go in objectsOnWhenActive)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (objectsOffWhenActive != null)
		{
			foreach (var go in objectsOffWhenActive)
			{
				if (go != null) go.SetActive(false);
			}
		}
		SetAnimatorValues(true);
		ApplyTags();
		UnityEngine.Debug.Log($"[TriggerByFactOrTask] ACTIVE '{note}' type={typeOfTrigger}");
	}

	public virtual void Deactivate()
	{
		if (objectsOnWhenActive != null)
		{
			foreach (var go in objectsOnWhenActive)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (objectsOffWhenActive != null)
		{
			foreach (var go in objectsOffWhenActive)
			{
				if (go != null) go.SetActive(true);
			}
		}
		SetAnimatorValues(false);
	}
}
