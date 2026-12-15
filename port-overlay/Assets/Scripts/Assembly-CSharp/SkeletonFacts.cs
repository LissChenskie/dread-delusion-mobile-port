using UnityEngine;

public class SkeletonFacts : MonoBehaviour
{
	public string killsFact;

	public string deathsFact;

	public string lastKilledByFact;

	public string lastDiedToBuffDamageFact;

	private int m_lastDeaths;

	private void OnEnable()
	{
		m_lastDeaths = currentDeaths();
				var enemies = FindObjectsOfType<EnemyController>();
				if (enemies != null)
				{
					foreach (var enemy in enemies)
					{
						if (enemy != null)
						{
							enemy.onDeath += OnEnemyDeath;
						}
					}
				}
	}

	private void OnDisable()
	{
		var enemies = FindObjectsOfType<EnemyController>();
				if (enemies != null)
				{
					foreach (var enemy in enemies)
					{
						if (enemy != null)
						{
							enemy.onDeath -= OnEnemyDeath;
						}
					}
				}
	}

	private void OnKill()
	{
		var save = DelusionSave.Instance;
				if (save == null || save.Facts == null || string.IsNullOrEmpty(killsFact))
				{
					return;
				}
				int kills = 0;
				if (save.Facts.GetFact(killsFact, out int existing))
				{
					kills = existing;
				}
				save.Facts.SetFact(killsFact, kills + 1);
				save.TriggerFactEvent();
	}

	private void OnDeath(EnemyController killer, bool isBuffDamage)
	{
		var save = DelusionSave.Instance;
				if (save == null || save.Facts == null)
				{
					return;
				}
				if (!string.IsNullOrEmpty(deathsFact))
				{
					int deaths = 0;
					if (save.Facts.GetFact(deathsFact, out int existing))
					{
						deaths = existing;
					}
					save.Facts.SetFact(deathsFact, deaths + 1);
				}
				if (!string.IsNullOrEmpty(lastKilledByFact) && killer != null)
				{
					save.Facts.SetFact(lastKilledByFact, killer.name.GetHashCode());
				}
				if (!string.IsNullOrEmpty(lastDiedToBuffDamageFact))
				{
					save.Facts.SetFact(lastDiedToBuffDamageFact, isBuffDamage);
				}
				save.TriggerFactEvent();
	}
	private int currentDeaths()
	{
		var ds = DelusionStats.Instance;
		return ds != null ? ds.CheckDeaths() : 0;
	}

	private void Update()
	{
		int deaths = currentDeaths();
		if (deaths > m_lastDeaths)
		{
			m_lastDeaths = deaths;
			OnDeath(null, false);
		}
	}
	private void OnEnemyDeath(EnemyController enemy, bool killedByPlayer)
	{
		if (killedByPlayer)
		{
			OnKill();
		}
	}
}
