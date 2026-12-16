using UnityEngine;

public class SkeletonFacts : MonoBehaviour
{
	public string killsFact;

	public string deathsFact;

	public string lastKilledByFact;

	public string lastDiedToBuffDamageFact;

	public SkeletonFacts()
	{
		killsFact = "summonSkeletonKills";
		deathsFact = "summonSkeletonDeaths";
		lastKilledByFact = "summonSkeletonLastKiller";
		lastDiedToBuffDamageFact = "summonSkeletonDiedOfBuffDamage";
	}

	private void OnEnable()
	{
		var controller = GetComponent<EnemyController>();
		controller.onKill += OnKill;
		controller.onDeath += OnDeath;
	}

	private void OnDisable()
	{
		var controller = GetComponent<EnemyController>();
		controller.onKill -= OnKill;
		controller.onDeath -= OnDeath;
	}

	private void OnKill()
	{
		int kills;
		DelusionSave.Instance.Facts.GetFact(killsFact, out kills);
		DelusionSave.Instance.Facts.SetFact(killsFact, kills + 1);
	}

	private void OnDeath(EnemyController killer, bool isBuffDamage)
	{
		int deaths;
		DelusionSave.Instance.Facts.GetFact(deathsFact, out deaths);
		DelusionSave.Instance.Facts.SetFact(deathsFact, deaths + 1);
		DelusionSave.Instance.Facts.SetFact(lastDiedToBuffDamageFact, isBuffDamage);
	}
}
