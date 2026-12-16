using UnityEngine;

public class EnemyLootDrop : MonoBehaviour
{
	[Header("Rare drop chance is 0.0 - 1.0")]
	public bool dropsNothing;

	public float rareDropChance;

	public bool rareDropScalesWithLevel;

	public GameObject[] lootDropItems_Common;

	public GameObject[] lootDropItems_Rare;

	public GameObject[] lootDropItems_Common_Hard;

	public GameObject[] lootDropItems_Rare_Hard;

	[Tooltip("this is the point where the fx and item will originate, usually a bone at the center of a character. If left blank, THIS object's position will be used instead.")]
	public Transform dropPoint;

	// Порт (batch63): дроп лута с врага — common/rare (+hardMode варианты), точка dropPoint или свой трансформ.
	public void SpawnItem()
	{
		if (dropsNothing)
		{
			return;
		}
		var dm = DelusionManager.Instance;
		bool hard = dm != null && dm.CheckHardMode();
		bool rare = rareDropChance > 0f && Random.value < rareDropChance;
		GameObject[] array = rare
			? (hard && lootDropItems_Rare_Hard != null && lootDropItems_Rare_Hard.Length > 0 ? lootDropItems_Rare_Hard : lootDropItems_Rare)
			: (hard && lootDropItems_Common_Hard != null && lootDropItems_Common_Hard.Length > 0 ? lootDropItems_Common_Hard : lootDropItems_Common);
		SpawnFromArray(array);
	}

	internal void SpawnFromArray(GameObject[] objArray)
	{
		if (objArray == null || objArray.Length == 0)
		{
			return;
		}
		var chosen = objArray[Random.Range(0, objArray.Length)];
		SpawnItem(chosen);
	}

	private void SpawnItem(GameObject objToSpawn)
	{
		if (objToSpawn == null)
		{
			return;
		}
		Vector3 pos = dropPoint != null ? dropPoint.position : transform.position + Vector3.up * 0.5f;
		var instance = Instantiate(objToSpawn, pos, Quaternion.identity);
		UnityEngine.Debug.Log($"[EnemyLootDrop] spawned '{instance.name}' rareChance={rareDropChance:F2}");
	}
}
