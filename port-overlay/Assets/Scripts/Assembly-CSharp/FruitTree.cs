using UnityEngine;

public class FruitTree : UsableBase, ISaveable
{
	[Header(" • Stats")]
	public int healHP;

	public int healMP;

	public int healSP;

	[Header(" • Respawn Timer")]
	public RespawnTimer respawn;

	public bool canRespawn;

	public int maxDaysUntilRespawn;

	[Header(" • Refs")]
	public AudioClip itemPickupSound;

	public GameObject fruitModel;

	private Collider col;

	private bool canFruit;

	// Порт (batch81): фруктовое дерево — съесть плод (хил), респавн по дням/отдыху.
	private bool m_subscribed;

	public void Awake()
	{
		col = GetComponent<Collider>();
		canFruit = true;
		var dn = DelusionDayNight.Instance;
		if (dn != null && !m_subscribed)
		{
			dn.DayPassed += DayPassed;
			dn.OnRest += PlayerRest;
			m_subscribed = true;
		}
		SetFruitExists(true);
	}

	private void OnDestroy()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribed)
		{
			dn.DayPassed -= DayPassed;
			dn.OnRest -= PlayerRest;
			m_subscribed = false;
		}
	}

	public void Activate()
	{
		SetFruitExists(true);
	}

	public void Deactivate()
	{
		SetFruitExists(false);
	}

	private void EatFruit()
	{
		if (!canFruit)
		{
			return;
		}
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			if (healHP != 0) ds.ChangeHealth(healHP, false);
			if (healMP != 0) ds.ChangeMana(healMP);
			if (healSP != 0) ds.ChangeStamina(healSP, false);
		}
		if (itemPickupSound != null)
		{
			var audio = DelusionAudio.Instance;
			if (audio != null) audio.PlayAudio(itemPickupSound);
			else UnityEngine.AudioSource.PlayClipAtPoint(itemPickupSound, transform.position);
		}
		SetFruitExists(false);
		if (respawn != null)
		{
			respawn.ToggleActivate(true);
			respawn.OverrideDaysUntilSpawn(maxDaysUntilRespawn);
		}
		UnityEngine.Debug.Log($"[FruitTree] ate fruit hp={healHP} mp={healMP} sp={healSP}");
	}

	public void SpawnFruit()
	{
		SetFruitExists(true);
		if (respawn != null)
		{
			respawn.ToggleActivate(false);
			respawn.OverrideDaysUntilSpawn(0);
		}
	}

	private void SetFruitExists(bool b)
	{
		canFruit = b;
		if (fruitModel != null)
		{
			fruitModel.SetActive(b);
		}
		if (col != null)
		{
			col.enabled = b;
		}
	}

	public override void PlayerUse()
	{
		EatFruit();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void PlayerRest()
	{
		CheckRespawn();
	}

	private void DayPassed()
	{
		if (respawn != null)
		{
			respawn.ReduceDaysUntilSpawn();
		}
		CheckRespawn();
	}

	public void CheckRespawn()
	{
		CheckRespawn(false);
	}

	public void CheckRespawn(bool ignoreIfAlreadySpawned)
	{
		if (!canRespawn || (ignoreIfAlreadySpawned && canFruit))
		{
			return;
		}
		if (canFruit)
		{
			return;
		}
		if (respawn == null || respawn.daysUntilRespawn <= 0 || maxDaysUntilRespawn <= 0)
		{
			SpawnFruit();
		}
	}

	object ISaveable.CaptureState()
	{
	if (respawn == null) return null;
	if (respawn.CheckDefaultChanged()) return respawn;
	UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is RespawnTimer restored) respawn = restored;
	if (respawn != null && !respawn.IsActive())
	{
		col.enabled = false;
		fruitModel.SetActive(false);
	}
	}
}
