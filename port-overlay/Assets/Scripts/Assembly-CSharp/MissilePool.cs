using UnityEngine;

public class MissilePool : MonoBehaviour
{
	public MagicMissile[] missilePool;

	public Transform defaultPosition;

	private int currentMissile;

	// Порт (batch56): круговая выдача ракет из пула сцены.
	private void Start()
	{
		if (missilePool != null)
		{
			foreach (var m in missilePool)
			{
				if (m != null)
				{
					m.gameObject.SetActive(false);
				}
			}
		}
	}

	public void SetAllMissilesActive(bool isActive)
	{
		if (missilePool == null)
		{
			return;
		}
		foreach (var m in missilePool)
		{
			if (m != null)
			{
				m.gameObject.SetActive(isActive);
			}
		}
	}

	public void SelectNextMissile(int missileDamage, int explosionDamage, int m_burnTimer, int m_poisonTimer, int charmPower)
	{
		if (missilePool == null || missilePool.Length == 0)
		{
			UnityEngine.Debug.LogWarning("[MissilePool] SelectNextMissile: empty pool in scene");
			return;
		}
		currentMissile = (currentMissile + 1) % missilePool.Length;
		var missile = missilePool[currentMissile];
		if (missile != null)
		{
			ShootMissile(missile, missileDamage, explosionDamage, m_burnTimer, m_poisonTimer, charmPower);
		}
	}

	private void ShootMissile(MagicMissile missile, int missileDamage, int explosionDamage, int m_burnTimer, int m_poisonTimer, int charmPower)
	{
		if (missile == null)
		{
			return;
		}
		if (defaultPosition != null)
		{
			missile.transform.position = defaultPosition.position;
			missile.transform.rotation = defaultPosition.rotation;
		}
		else
		{
			var cam = PortBootstrap.PlayerCam;
			if (cam != null)
			{
				missile.transform.position = cam.transform.position + cam.transform.forward * 1.2f + Vector3.down * 0.2f;
				missile.transform.rotation = cam.transform.rotation;
			}
		}
		GameObject target = null;
		var cam2 = PortBootstrap.PlayerCam;
		if (cam2 != null && Physics.Raycast(cam2.transform.position, cam2.transform.forward, out var hit, 40f))
		{
			target = hit.collider.gameObject;
		}
		missile.ShootMissile(missileDamage, explosionDamage, m_burnTimer, m_poisonTimer, charmPower, target);
	}
}
