using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class RegionTrigger : MonoBehaviour
{
	public enum RegionType
	{
		MasterRegion = 0,
		SubRegion = 1
	}

	public RegionType thisRegionType;

	public DreadMasterRegions thisMasterRegion;

	public DreadSubRegions thisSubRegion;

	[Header("Spawn Points To Activate.")]
	public DeathRespawnPoint[] deathSpawnPoints;

	private bool areYouInsideMe;

	private bool areYouGrounded;

	private bool spawnPointsSet;

	private bool amITurnedOn;

	[Header("Skybox.")]
	public DelusionDayNight.SkyboxType regionSkybox;

	[Header("Overide Fog. Default fog set in DelusionDayNight.")]
	public bool overridesFog;

	public FogSettings newFogSettings;

	[Header("Overide Color Filter in the PostProcess stack.")]
	public bool enableColorFilter;

	public ColorParameter newColorFilter;

	// Порт (batch81): триггер региона — регистрация мастер/саб-региона, спавны, небо/туман/фильтр.
	public void BeInside()
	{
		areYouInsideMe = true;
	}

	// Порт: вход без условия «игрок на земле». Пол корабля сам включается этим триггером (DisablePropControl),
	// поэтому ждать isGrounded на старте нельзя — замкнутый круг.
	public void ForceEnter()
	{
		BeInside();
		if (!amITurnedOn)
		{
			EnterMe();
		}
		else
		{
			RegionEntered();
		}
	}

	private void OnDestroy()
	{
		if (amITurnedOn)
		{
			RegionLeft();
		}
	}

	private int missedSteps;

	// ISIL FixedUpdate: внутри -> войти (один раз), перестали отмечать -> выйти. Порт: без требования isGrounded
	// (замкнутый круг на старте) и с запасом по шагам, потому что детектор работает 4 раза в секунду.
	private void FixedUpdate()
	{
		if (areYouInsideMe)
		{
			areYouInsideMe = false;
			missedSteps = 0;
			if (!amITurnedOn)
			{
				EnterMe();
			}
		}
		else if (amITurnedOn && Time.fixedTime - RegionDetector.LastRunFixedTime < 0.5f && ++missedSteps > 40)
		{
			ExitMe();
		}
	}

	// ISIL LateUpdate пустой.
	private void LateUpdate()
	{
	}

	private void EnterMe()
	{
		amITurnedOn = true;
		RegionEntered();
		ChangeSceneEffects();
	}

	private void ExitMe()
	{
		amITurnedOn = false;
		areYouInsideMe = false;
		RegionLeft();
	}

	private void RegionEntered()
	{
		var regions = DelusionRegions.Instance;
		if (!spawnPointsSet)
		{
			spawnPointsSet = true;
			if (regions != null && deathSpawnPoints != null && deathSpawnPoints.Length > 0)
			{
				if (thisRegionType == RegionType.MasterRegion)
				{
					regions.FillSpawnInfo(deathSpawnPoints, true, (int)thisMasterRegion);
				}
				else
				{
					regions.FillSpawnInfo(deathSpawnPoints, false, (int)thisSubRegion);
				}
			}
		}
		SetSpawnPoints(true);
		if (regions != null)
		{
			if (thisRegionType == RegionType.MasterRegion)
			{
				regions.RegisterMasterRegion(thisMasterRegion);
			}
			else
			{
				regions.ChangeSubRegion(thisSubRegion);
			}
		}
		UnityEngine.Debug.Log($"[RegionTrigger] entered type={thisRegionType} master={thisMasterRegion} sub={thisSubRegion}");
	}

	private void ChangeSceneEffects()
	{
		var dn = DelusionDayNight.Instance;
		if (dn == null)
		{
			return;
		}
		dn.SkyboxChange(regionSkybox);
		if (overridesFog && newFogSettings != null)
		{
			dn.DefaultFogSettings_Change(newFogSettings);
		}
		if (enableColorFilter)
		{
			dn.ColorFilter_Change(newColorFilter);
		}
	}

	private void RegionLeft()
	{
		var regions = DelusionRegions.Instance;
		if (regions != null)
		{
			if (thisRegionType == RegionType.MasterRegion)
			{
				regions.UnregisterMasterRegion(thisMasterRegion);
			}
			else
			{
				regions.LeaveSubRegion(thisSubRegion);
			}
		}
		SetSpawnPoints(false);
		UnityEngine.Debug.Log($"[RegionTrigger] left type={thisRegionType} master={thisMasterRegion} sub={thisSubRegion}");
	}

	private void SetSpawnPoints(bool isActive)
	{
		if (deathSpawnPoints == null)
		{
			return;
		}
		foreach (var point in deathSpawnPoints)
		{
			if (point != null)
			{
				point.ActivatePoint(isActive);
			}
		}
	}
}
