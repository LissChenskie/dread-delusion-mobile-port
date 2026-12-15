using UnityEngine;

public class OneThousandAndTwentyFourThings : MonoBehaviour
{
	public GameObject prefab;

	private static Vector3 deltaI;

	private static Vector3 deltaJ;

	private void Start()
	{
		if (prefab == null)
				{
					UnityEngine.Debug.LogWarning("[OneThousandAndTwentyFourThings] no prefab assigned");
					return;
				}
				deltaI = new Vector3(1.2f, 0f, 0f);
				deltaJ = new Vector3(0f, 0f, 1.2f);
				int spawned = 0;
				for (int i = 0; i < 32; i++)
				{
					for (int j = 0; j < 32; j++)
					{
						var instance = Instantiate(prefab, transform.position + deltaI * i + deltaJ * j, Quaternion.identity, transform);
						instance.name = prefab.name + "_" + i + "_" + j;
						spawned++;
					}
				}
				UnityEngine.Debug.Log($"[OneThousandAndTwentyFourThings] spawned {spawned} instances");
	}
}
