using UnityEngine;

public class EnemyCombatEncounter : MonoBehaviour
{
	public EnemySpawner[] enemiesToSpawn;

	public bool neverDisables;

	[Header("Only triggers on fact.")]
	public string factMustBeTrue;

	public int intEqualOrHigher;

	private bool hasInitialized;

	private void Start()
	{
		hasInitialized = true;
				GetEnemySpawners();
				ToggleEnemies(false);
	}

	private void GetEnemySpawners()
	{
		if (enemiesToSpawn == null || enemiesToSpawn.Length == 0)
				{
					enemiesToSpawn = GetComponentsInChildren<EnemySpawner>(true);
				}
	}

	private void OnEnable()
	{
		if (!hasInitialized)
				{
					hasInitialized = true;
					GetEnemySpawners();
				}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if ((isPlayer || other.CompareTag("Player")) && CheckFact())
				{
					ToggleEnemies(true);
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (neverDisables || other == null || PlayerMove.instance == null)
				{
					return;
				}
				if (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null)
				{
					ToggleEnemies(false);
				}
	}

	private void ToggleEnemies(bool isActive)
	{
		if (enemiesToSpawn == null)
				{
					return;
				}
				foreach (var spawner in enemiesToSpawn)
				{
					if (spawner != null)
					{
						spawner.ActivateSpawner(isActive);
					}
				}
	}

	private bool CheckFact()
	{
		if (string.IsNullOrEmpty(factMustBeTrue))
				{
					return true;
				}
				var save = DelusionSave.Instance;
				if (save == null || save.Facts == null)
				{
					return false;
				}
				bool boolValue = false;
				int intValue = 0;
				bool hasBool = save.Facts.GetFact(factMustBeTrue, out boolValue);
				bool hasInt = save.Facts.GetFact(factMustBeTrue, out intValue);
				if (intEqualOrHigher > 0)
				{
					return hasInt && intValue >= intEqualOrHigher || hasBool && boolValue;
				}
				return hasBool && boolValue || hasInt && intValue > 0;
	}
}
