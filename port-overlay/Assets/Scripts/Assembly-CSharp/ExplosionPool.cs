using UnityEngine;

public class ExplosionPool : MonoBehaviour
{
	public Explosion[] explosionPool;

	public Transform defaultPosition;

	private int currentMissile;

	// Порт (batch65): круговая выдача взрывов из пула.
	private void Start()
	{
		SetAllMissilesActive(false);
	}

	public void SetAllMissilesActive(bool isActive)
	{
		if (explosionPool == null)
		{
			return;
		}
		foreach (var e in explosionPool)
		{
			if (e != null)
			{
				e.gameObject.SetActive(isActive);
			}
		}
	}

	public void SelectNextExplosion(int explosionDamage, float slowMultiplier)
	{
		if (explosionPool == null || explosionPool.Length == 0)
		{
			UnityEngine.Debug.LogWarning("[ExplosionPool] SelectNextExplosion: empty pool");
			return;
		}
		currentMissile = (currentMissile + 1) % explosionPool.Length;
		var explosion = explosionPool[currentMissile];
		if (explosion != null)
		{
			TriggerExplosion(explosion, explosionDamage, slowMultiplier);
		}
	}

	private void TriggerExplosion(Explosion explosion, int explosionDamage, float slowMultiplier)
	{
		if (explosion == null)
		{
			return;
		}
		if (defaultPosition != null)
		{
			explosion.transform.position = defaultPosition.position;
		}
		else
		{
			var cam = PortBootstrap.PlayerCam;
			if (cam != null)
			{
				explosion.transform.position = cam.transform.position + cam.transform.forward * 6f;
			}
		}
		explosion.StartExplosion(explosionDamage, slowMultiplier, 0);
	}
}
