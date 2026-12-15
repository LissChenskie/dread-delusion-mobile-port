using System.Collections.Generic;
using UnityEngine;

public class NPCItemDropManager : MonoBehaviour
{
	public NPCItemDroplet dropletPrefab;

	public GameObject deathFXPrefab;

	public GameObject shatterFXPrefab;

	public float dropletVMin;

	public float dropletVMax;

	public float dropletHMin;

	public float dropletHMax;

	private List<NPCItemDroplet> droplets;

	private List<GameObject> deathFX;

	private List<GameObject> shatterFX;

	public static NPCItemDropManager instance;

	private void Awake()
	{
		if (instance == null)
				{
					instance = this;
				}
				if (droplets == null) droplets = new List<NPCItemDroplet>();
				if (deathFX == null) deathFX = new List<GameObject>();
				if (shatterFX == null) shatterFX = new List<GameObject>();
	}

	public void TriggerDeath(Vector3 pos, GameObject[] loot)
	{
		SpawnDeathFX(pos);
				if (loot != null)
				{
					foreach (var drop in loot)
					{
						if (drop != null)
						{
							MakeDroplet(pos, Random.Range(0f, 360f), Random.Range(dropletHMin, dropletHMax), drop);
						}
					}
				}
	}

	public void TriggerDeath(Vector3 pos)
	{
		SpawnDeathFX(pos);
	}

	public void TriggerDeath(Vector3 pos, GameObject loot)
	{
		SpawnDeathFX(pos);
				if (loot != null)
				{
					MakeDroplet(pos, Random.Range(0f, 360f), Random.Range(dropletHMin, dropletHMax), loot);
				}
	}

	public void TriggerShatter(Vector3 pos)
	{
		SpawnShatterFX(pos);
	}

	private void MakeDroplet(Vector3 pos, float angle, float hForce, GameObject toDrop)
	{
		if (dropletPrefab == null || toDrop == null)
				{
					return;
				}
				float vert = Random.Range(dropletVMin, dropletVMax);
				float rad = angle * Mathf.Deg2Rad;
				Vector3 vel = new Vector3(Mathf.Cos(rad) * hForce, vert, Mathf.Sin(rad) * hForce);
				var droplet = GetDroplet(pos);
				if (droplet != null)
				{
					droplet.Init(toDrop, vel);
				}
	}

	private void SpawnDeathFX(Vector3 pos)
	{
		SpawnPooledFX(pos, deathFXPrefab, deathFX);
	}

	private void SpawnShatterFX(Vector3 pos)
	{
		SpawnPooledFX(pos, shatterFXPrefab, shatterFX);
	}

	private NPCItemDroplet GetDroplet(Vector3 pos)
	{
		if (droplets == null) droplets = new List<NPCItemDroplet>();
				foreach (var droplet in droplets)
				{
					if (droplet != null && !droplet.gameObject.activeInHierarchy)
					{
						droplet.transform.position = pos;
						return droplet;
					}
				}
				var created = Instantiate(dropletPrefab, pos, Quaternion.identity);
				droplets.Add(created);
				return created;
	}
	private void SpawnPooledFX(Vector3 pos, GameObject prefab, List<GameObject> pool)
	{
		if (prefab == null)
		{
			return;
		}
		if (pool == null)
		{
			return;
		}
		foreach (var fx in pool)
		{
			if (fx != null && !fx.activeInHierarchy)
			{
				fx.transform.position = pos;
				fx.SetActive(true);
				return;
			}
		}
		var created = Instantiate(prefab, pos, Quaternion.identity);
		pool.Add(created);
	}
}
