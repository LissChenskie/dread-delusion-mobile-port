using UnityEngine;

[RequireComponent(typeof(SaveableObject))]
public class EnemyFactionChanger : MonoBehaviour, ISaveable
{
	public EnemyController[] enemyControllers;

	[Header("Set Faction")]
	public Factions factionToChangeTo;

	public bool alwaysFriendlyToPlayer;

	private bool hasInitialized;

	[HideInInspector]
	public SaveData saveData;

	private void Start()
	{
		hasInitialized = true;
				GetEnemySpawners();
				if (saveData != null && saveData.IsActive())
				{
					ConvertEnemies();
				}
	}

	private void GetEnemySpawners()
	{
		var found = new System.Collections.Generic.List<EnemyController>();
				var spawners = GetComponentsInChildren<EnemySpawner>(true);
				if (spawners != null)
				{
					foreach (var spawner in spawners)
					{
						if (spawner != null && spawner.enemyObject != null)
						{
							var controller = spawner.enemyObject.GetComponent<EnemyController>();
							if (controller != null && !found.Contains(controller))
							{
								found.Add(controller);
							}
						}
					}
				}
				if (found.Count == 0)
				{
					var direct = GetComponentsInChildren<EnemyController>(true);
					if (direct != null)
					{
						found.AddRange(direct);
					}
				}
				if (found.Count > 0)
				{
					enemyControllers = found.ToArray();
				}
	}

	public void ConvertEnemies()
	{
		if (!hasInitialized)
				{
					GetEnemySpawners();
				}
				if (enemyControllers == null)
				{
					return;
				}
				foreach (var controller in enemyControllers)
				{
					if (controller == null)
					{
						continue;
					}
					controller.myFaction = factionToChangeTo;
					if (alwaysFriendlyToPlayer)
					{
						var friendly = new System.Collections.Generic.List<Factions>();
						if (controller.friendlyFactions != null)
						{
							friendly.AddRange(controller.friendlyFactions);
						}
						if (!friendly.Contains(Factions.Player))
						{
							friendly.Add(Factions.Player);
						}
						controller.friendlyFactions = friendly.ToArray();
					}
					UnityEngine.Debug.Log($"[EnemyFactionChanger] '{name}': enemy '{controller.name}' now faction {factionToChangeTo}");
				}
				if (saveData == null)
				{
					saveData = new SaveData();
				}
				saveData.ToggleActivate(true);
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) ConvertEnemies();
	}
}
