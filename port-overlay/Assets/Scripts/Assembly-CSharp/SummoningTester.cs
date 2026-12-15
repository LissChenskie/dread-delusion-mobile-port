using UnityEngine;

public class SummoningTester : MonoBehaviour
{
	public EnemySpawner spawner;

	public bool letsGo;

	public bool killThisGuy;

	private void Update()
	{
		if (spawner == null)
				{
					return;
				}
				if (letsGo)
				{
					letsGo = false;
					spawner.RespawnEnemy(true);
					UnityEngine.Debug.Log("[SummoningTester] spawned enemy via spawner");
					return;
				}
				if (killThisGuy)
				{
					killThisGuy = false;
					spawner.EnemyKilled(true);
					UnityEngine.Debug.Log("[SummoningTester] killed spawned enemy");
				}
	}
}
