using UnityEngine;

public class QuestEssentialChecker : MonoBehaviour
{
	public CrystalSavePoint quickStartSavePt;

	private void OnEnable()
	{
		CheckQuests();
	}

	private void OnDisable()
	{
		
	}

	public void CheckQuests()
	{
		CheckMainTask();
				CheckCharactersQuest();
	}

	public void CheckQuestsOnUpdated()
	{
		CheckQuests();
	}

	private void CheckMainTask()
	{
		var tasks = DelusionTasks.Instance;
				if (tasks == null)
				{
					UnityEngine.Debug.LogWarning("[QuestEssentialChecker] DelusionTasks missing in scene");
					return;
				}
				string[] mainIds = { "main", "MainQuest", "mainQuest", "prologue" };
				foreach (var id in mainIds)
				{
					var task = tasks.GetPlayerTask(id);
					if (task != null)
					{
						UnityEngine.Debug.Log($"[QuestEssentialChecker] main task '{id}' complete={task.isComplete} stage={(task.activeStage != null ? task.activeStage.stageID.ToString() : "none")}");
						return;
					}
				}
				UnityEngine.Debug.LogWarning("[QuestEssentialChecker] no main task found (quick-start save point available)");
	}

	private void CheckCharactersQuest()
	{
		var tasks = DelusionTasks.Instance;
				if (tasks == null)
				{
					return;
				}
				string[] ids = { "character", "charactersQuest", "CharacterQuest" };
				foreach (var id in ids)
				{
					var task = tasks.GetPlayerTask(id);
					if (task != null)
					{
						UnityEngine.Debug.Log($"[QuestEssentialChecker] character quest '{id}' complete={task.isComplete}");
						return;
					}
				}
	}

	private void QuickStart()
	{
		if (quickStartSavePt == null)
				{
					UnityEngine.Debug.LogWarning("[QuestEssentialChecker] QuickStart: no quick-start save point assigned");
					return;
				}
				quickStartSavePt.OverrideActive(true);
				Transform dest = quickStartSavePt.spawnPointTransform != null ? quickStartSavePt.spawnPointTransform : quickStartSavePt.transform;
				if (dest != null && PlayerMove.instance != null)
				{
					PortPositionStore.Teleport(PlayerMove.instance, dest.position);
					UnityEngine.Debug.Log("[QuestEssentialChecker] quick-start teleport complete");
				}
	}
}
