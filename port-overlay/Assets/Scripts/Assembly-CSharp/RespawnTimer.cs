using System;

[Serializable]
public class RespawnTimer
{
	[UnityEngine.SerializeField] private bool isChangedFromDefault; // без SerializeField JsonUtility не сохранял состояние

	[UnityEngine.SerializeField] private bool isActive = true; // ISIL .ctor

	public float respawnTimer;

	public int daysUntilRespawn;

	public int daysPassedOnToggle;

	// Порт (batch63): таймер респавна в днях (ItemPickup/EnemySpawner). День — DelusionDayNight/CharacterStats.daysPlayed.
	private static int CurrentDays()
	{
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			return ds.characterStats.daysPlayed;
		}
		var save = DelusionSave.Instance;
		int days = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("daysPlayed", out days);
		}
		return days;
	}

	public bool CheckIfDaysPassed(int maxDaysUntilSpawn)
	{
		if (maxDaysUntilSpawn <= 0)
		{
			return true;
		}
		return CurrentDays() - daysPassedOnToggle >= maxDaysUntilSpawn;
	}

	public void ToggleActivate(bool newActive)
	{
		// ISIL: день запоминается при любой смене состояния, в том числе при гибели.
		if (newActive != isActive)
		{
			daysPassedOnToggle = CurrentDays();
		}
		isActive = newActive;
		isChangedFromDefault = true;
	}

	public bool IsActive()
	{
		return isActive;
	}

	public bool CheckDefaultChanged()
	{
		return isChangedFromDefault;
	}

	public void ChangeRewpawnTimer(float newFloat)
	{
		respawnTimer = newFloat;
		isChangedFromDefault = true;
	}

	public void ReduceDaysUntilSpawn()
	{
		if (daysUntilRespawn > 0)
		{
			daysUntilRespawn--;
		}
	}

	public void OverrideDaysUntilSpawn(int newInt)
	{
		daysUntilRespawn = newInt;
		isChangedFromDefault = true;
	}
}
