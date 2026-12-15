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
	var actions = DelusionPlayerActions.Instance;
	if (actions != null) actions.OnQuestTransition += CheckTaskUpdate;
	}

	private void OnDisable()
	{
	if (!Application.isPlaying) return;
	var actions = DelusionPlayerActions.Instance;
	if (actions != null) actions.OnQuestTransition -= CheckTaskUpdate;
	}

	public override void PlayerUse()
	{
	base.PlayerUse();
	ActivateTask();
	}

	public override void ActivateObject()
	{
	base.ActivateObject();
	}

	private void CheckTaskUpdate()
	{
	var tasks = DelusionTasks.Instance;
	if (tasks == null) return;
	var task = tasks.GetPlayerTask(taskID);
	if (requiresExactStage)
	{
		if (task != null && task.activeStage != null && task.activeStage.stageID != taskStage) return;
	}
	else if (requiresStage)
	{
		if (task != null && task.activeStage != null && task.activeStage.stageID < taskStage) return;
	}
	CheckTransitionForUpdate();
	}

	private void CheckTransitionForUpdate()
	{
	if (!hasTransition)
	{
		var tasks = DelusionTasks.Instance;
		if (tasks != null) tasks.TriggerTaskUpdate_NoQuest();
		if (willDisableSelf) gameObject.SetActive(false);
		return;
	}
	ActivateTransitionUpdate();
	}

	public void ActivateTask()
	{
	if (triggersTaskUpdate)
	{
		CheckTaskUpdate();
		return;
	}
	if (string.IsNullOrWhiteSpace(taskID)) return;
	if (taskStage == 0) return;
	if (!hasTransition)
	{
		var tasks = DelusionTasks.Instance;
		if (tasks != null && tasks.TaskStageTrigger(taskID, taskStage, hasPopup)) DisableSelf();
		return;
	}
	ActivateTransition();
	}

	private void ActivateTransition()
	{
	var tasks = DelusionTasks.Instance;
	if (tasks == null) return;
	var task = tasks.GetPlayerTask(taskID);
	if (task == null || task.activeStage == null) return;
	if (task.activeStage.stageID >= taskStage) return;
	isWaitingForTransition = true;
	var actions = DelusionPlayerActions.Instance;
	if (actions != null) actions.StartQuestTransition();
	}

	private void ActivateTransitionUpdate()
	{
	isWaitingForTransition = true;
	var actions = DelusionPlayerActions.Instance;
	if (actions != null) actions.StartQuestTransition();
	}

	private void TransitionComplete()
	{
	if (!isWaitingForTransition) return;
	var tasks = DelusionTasks.Instance;
	if (triggersTaskUpdate)
	{
		if (tasks != null) tasks.TriggerTaskUpdate_NoQuest();
		if (willDisableSelf) gameObject.SetActive(false);
		return;
	}
	isWaitingForTransition = false;
	if (tasks != null && tasks.TaskStageTrigger(taskID, taskStage, hasPopup)) DisableSelf();
	}

	private void DisableSelf()
	{
	if (willDisableSelf) gameObject.SetActive(false);
	}
}
