using UnityEngine;

public class TriggerByTask : MonoBehaviour
{
	public enum BoolOrTrigger
	{
		Bool = 0,
		Trigger = 1
	}

	private bool _isActive;

	[Header("Task Conditions")]
	public string taskToCheck;

	public bool activeIfTaskNotStarted;

	public bool alwaysOnIfActive;

	public bool alwaysOffIfCompleted;

	public int[] stagesWhenActive;

	[Header("WHEN ACTIVATED: GameObjects.")]
	public GameObject[] objectsOnWhenActive;

	public GameObject[] objectsOffWhenActive;

	public Animator[] animatorsToSetBool;

	public BoolOrTrigger boolOrTrigger;

	public string animBoolOrTriggerString;

	private bool hasBeenInitialized;

	public bool isActive => _isActive;

	private void Start()
	{
		hasBeenInitialized = true;
				CheckTask();
	}

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += OnFactRefresh;
				}
				CheckTask();
	}

	private void OnDestroy()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= OnFactRefresh;
				}
	}

	private void CheckTask()
	{
		var tasks = DelusionTasks.Instance;
				bool active = false;
				if (tasks != null)
				{
					var cnd = new TaskConditions();
					cnd.taskToCheck = taskToCheck;
					cnd.activeIfTaskNotStarted = activeIfTaskNotStarted;
					cnd.alwaysOnIfActive = alwaysOnIfActive;
					cnd.alwaysOffIfCompleted = alwaysOffIfCompleted;
					cnd.stagesWhenActive = stagesWhenActive;
					cnd.stagesWhenInactive = null;
					cnd.activeByDefault = false;
					active = tasks.CheckTask(cnd);
				}
				if (active == _isActive && hasBeenInitialized)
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
				ApplyAnimators(true);
	}

	public void Deactivate()
	{
		_isActive = false;
				SetArray(objectsOnWhenActive, false);
				SetArray(objectsOffWhenActive, true);
				ApplyAnimators(false);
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

	private void ApplyAnimators(bool active)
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
			foreach (var prm in animator.parameters)
			{
				if (prm.name != animBoolOrTriggerString)
				{
					continue;
				}
				if (boolOrTrigger == BoolOrTrigger.Bool && prm.type == AnimatorControllerParameterType.Bool)
				{
					animator.SetBool(animBoolOrTriggerString, active);
				}
				else if (boolOrTrigger == BoolOrTrigger.Trigger && active && prm.type == AnimatorControllerParameterType.Trigger)
				{
					animator.SetTrigger(animBoolOrTriggerString);
				}
			}
		}
	}
}
