using UnityEngine;

public class EndlessQuake : MonoBehaviour
{
	public EndlessQuakeReset resetScript;

	private Task entombedTask;

	private readonly string taskID;

	private readonly int stageID;

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					TriggerEarthquake();
				}
	}

	private void TriggerEarthquake()
	{
		if (resetScript != null && !resetScript.CheckEarthquakeReady())
				{
					return;
				}
				var pa = FindObjectOfType<PlayerAnimations>();
				if (pa != null)
				{
					pa.ScreenShake(1.2f);
				}
				if (!string.IsNullOrEmpty(taskID))
				{
					var tasks = DelusionTasks.Instance;
					if (tasks != null)
					{
						tasks.TaskStageTrigger(taskID, stageID, true);
					}
				}
				UnityEngine.Debug.Log($"[EndlessQuake] '{name}': earthquake triggered");
	}
}
