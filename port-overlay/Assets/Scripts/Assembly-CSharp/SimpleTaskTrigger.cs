using UnityEngine;

// Порт (batch27): тело восстановлено по полям дампа. Задача = int-факт taskID=taskStage.
public class SimpleTaskTrigger : UsableBase
{
	public string taskID;

	public int taskStage;

	public bool hasPopup;

	public bool hasTransition;

	private bool isWaitingForTransition;

	[Header("Will update all tasks (for Only Check on Region Swap)")]
	public bool triggersTaskUpdate;

	public bool requiresStage;

	public bool requiresExactStage;

	public bool willDisableSelf;

	// UsableBase.Start в дампе пустой и OnStart ниоткуда не дёргается — вызываем сами.
	private void Start()
	{
		OnStart();
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override void PlayerUse()
	{
		ActivateTask();
	}

	public override void ActivateObject()
	{
		ActivateTask();
	}

	private void CheckTaskUpdate()
	{
	}

	private void CheckTransitionForUpdate()
	{
	}

	public void ActivateTask()
	{
		var save = DelusionSave.Instance;
		if (save == null || string.IsNullOrEmpty(taskID))
		{
			Debug.Log($"[SimpleTask] ActivateTask '{taskID}' (no save instance)");
			return;
		}
		if (requiresStage)
		{
			int current;
			bool exists = save.Facts.GetFact(taskID, out current);
			if (requiresExactStage && (!exists || current != taskStage))
			{
				Debug.Log($"[SimpleTask] '{taskID}' requires exact stage {taskStage}, current {(exists ? current.ToString() : "none")} — skipped");
				return;
			}
			if (!requiresExactStage && exists && current >= taskStage)
			{
				Debug.Log($"[SimpleTask] '{taskID}' already at stage {current} >= {taskStage} — skipped");
				return;
			}
		}
		save.Facts.SetFact(taskID, taskStage);
		save.TriggerFactEvent();
		// Batch45: движок задач (стадия целиком: награды/предметы/факты таблицы).
		var tasks = DelusionTasks.Instance;
		if (tasks != null)
		{
			tasks.TaskStageTrigger(taskID, taskStage, hasPopup);
		}
		Debug.Log($"[SimpleTask] task '{taskID}' -> stage {taskStage} popup={hasPopup} transition={hasTransition}");
		if (hasTransition)
		{
			ActivateTransition();
		}
		if (willDisableSelf)
		{
			DisableSelf();
		}
	}

	private void ActivateTransition()
	{
		isWaitingForTransition = true;
		Debug.Log($"[SimpleTask] '{taskID}' transition requested (cinematic port pending)");
	}

	private void ActivateTransitionUpdate()
	{
	}

	private void TransitionComplete()
	{
		isWaitingForTransition = false;
	}

	private void DisableSelf()
	{
		gameObject.SetActive(false);
	}
}
