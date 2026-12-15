using UnityEngine;

public class TransitCrystalPoint : MonoBehaviour
{
	public Transform spawnPointTransform;

	// Порт (batch85): точка телепорта кристалла (спелл Home/телепорт ведёт сюда).
	public Transform ReturnSpawnPoint()
	{
		return spawnPointTransform != null ? spawnPointTransform : transform;
	}
}
