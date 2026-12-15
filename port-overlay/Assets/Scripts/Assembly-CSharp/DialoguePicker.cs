using UnityEngine;

public class DialoguePicker : MonoBehaviour
{
	[Header("TASK")]
	public string taskToCheck;

	[Header("DEFAULT DIALOGUE - MUST be present.")]
	public GameObject dialogueTrigger0;

	[Header("Dialogue if this stage OR GREATER")]
	public int stageOrMore;

	public GameObject dialogueTriggerStageOrMore;

	[Header("Dialogue if 1")]
	public int stage1;

	public GameObject dialogueTrigger1;

	[Header("Dialogue if 2")]
	public int stage2;

	public GameObject dialogueTrigger2;

	[Header("Dialogue if 3")]
	public int stage3;

	public GameObject dialogueTrigger3;

	private bool hasBeenInitialized;

	private void Start()
	{
		hasBeenInitialized = true;
				CheckTrigger();
	}

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += OnFactRefresh;
				}
				CheckTrigger();
	}

	private void OnDestroy()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= OnFactRefresh;
				}
	}

	private void TurnOffTriggers()
	{
		SetTriggerState(dialogueTrigger0, false);
				SetTriggerState(dialogueTriggerStageOrMore, false);
				SetTriggerState(dialogueTrigger1, false);
				SetTriggerState(dialogueTrigger2, false);
				SetTriggerState(dialogueTrigger3, false);
	}

	private void TurnOnTrigger(GameObject triggerObj)
	{
		SetTriggerState(triggerObj, true);
	}

	private int CheckTask()
	{
		var tasks = DelusionTasks.Instance;
				if (tasks == null || string.IsNullOrEmpty(taskToCheck))
				{
					return 0;
				}
				var task = tasks.GetPlayerTask(taskToCheck);
				if (task == null)
				{
					return -1;
				}
				if (task.isComplete)
				{
					return int.MaxValue;
				}
				return task.activeStage != null ? task.activeStage.stageID : 0;
	}

	private void CheckTrigger()
	{
		TurnOffTriggers();
				int stage = CheckTask();
				if (stage < 0)
				{
					TurnOnTrigger(dialogueTrigger0);
					return;
				}
				if (stageOrMore > 0 && stage >= stageOrMore)
				{
					TurnOnTrigger(dialogueTriggerStageOrMore);
					return;
				}
				if (stage == stage1 && dialogueTrigger1 != null)
				{
					TurnOnTrigger(dialogueTrigger1);
				}
				else if (stage == stage2 && dialogueTrigger2 != null)
				{
					TurnOnTrigger(dialogueTrigger2);
				}
				else if (stage == stage3 && dialogueTrigger3 != null)
				{
					TurnOnTrigger(dialogueTrigger3);
				}
				else
				{
					TurnOnTrigger(dialogueTrigger0);
				}
	}
	private void OnFactRefresh()
	{
		CheckTrigger();
	}

	private void SetTriggerState(GameObject triggerObj, bool isActive)
	{
		if (triggerObj != null)
		{
			triggerObj.SetActive(isActive);
		}
	}
}
