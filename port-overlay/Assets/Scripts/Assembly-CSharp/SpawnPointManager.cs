using System.Collections.Generic;
using UnityEngine;

public class SpawnPointManager : MonoBehaviour
{
	[Header("Spawn Points")]
	public Transform gameStartSpawn;

	public Transform altStartSpawn;

	public Transform beforeSwordSpawn;

	public Transform afterVelaSpawn;

	public Transform underlandsSpawn;

	public Transform underlandsCity;

	public Transform underlandsCradle;

	public Transform cradleSpawn;

	public Transform cradleSpawn2;

	public Transform returnFromCradle;

	[Header("Death Spawn Points")]
	public DeathRespawnPoint tutorialRespawnOne;

	public DeathRespawnPoint tutorialRespawnTwo;

	public DeathRespawnPoint oldChainedGodRespawn;

	public DeathRespawnPoint chainedGodRespawn;

	public DeathRespawnPoint demoRespawn;

	public List<DeathRespawnPoint> deathRespawnPoints;

	public DeathRespawnPoint defaultDeathSpawn;

	[Header("Crystal / Academy Spawn Points")]
	public List<CrystalSavePoint> crystalPoints;

	public CrystalSavePoint defaultCrystal;

	public List<TransitAcademyPortal> academyPortals;

	public TransitAcademyPortal defaultAcademyPortal;

	[Header("Debug Points - cheats only ")]
	public List<DeathRespawnPoint> debugRespawnPoints;

	[Header("Possibly to bne discontinued ")]
	public Transform quickStartSpawn;

	public Transform demoStartSpawn;

	public Transform demoStartSpawn_PlayerHouse;

	private void Start()
	{
		CollectScenePoints();
				PositionPlayerAtStart();
	}

	private void PositionPlayerAtStart()
	{
		Transform target = null;
				var save = DelusionSave.Instance;
				bool altStart = false;
				bool demo = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact("alternateStart", out altStart);
					save.Facts.GetFact("demoMode", out demo);
				}
				if (demo && demoStartSpawn != null)
				{
					target = demoStartSpawn;
				}
				else if (altStart && altStartSpawn != null)
				{
					target = altStartSpawn;
				}
				else if (gameStartSpawn != null)
				{
					target = gameStartSpawn;
				}
				if (target != null && PlayerMove.instance != null)
				{
					var actions = DelusionPlayerActions.Instance;
					if (actions != null)
					{
						actions.PlayerTransitTeleport(target, false, false);
					}
					else
					{
						PortPositionStore.Teleport(PlayerMove.instance, target.position);
					}
					UnityEngine.Debug.Log($"[SpawnPointManager] player positioned at '{target.name}'");
				}
	}

	internal List<Transform> GetDeathRespawnPos()
	{
		var result = new List<Transform>();
				if (deathRespawnPoints != null)
				{
					foreach (var point in deathRespawnPoints)
					{
						if (point != null)
						{
							result.Add(point.spawnPointTransform != null ? point.spawnPointTransform : point.transform);
						}
					}
				}
				return result;
	}

	internal Transform GetQuickStartSpawn()
	{
		return quickStartSpawn;
	}

	internal Transform GetDefaultDeathSpawn()
	{
		if (defaultDeathSpawn == null)
				{
					return null;
				}
				return defaultDeathSpawn.spawnPointTransform != null ? defaultDeathSpawn.spawnPointTransform : defaultDeathSpawn.transform;
	}

	internal Transform GetTutorialDeathSpawn()
	{
		var chosen = tutorialRespawnOne;
				if (chosen != null && !chosen.PointActive() && tutorialRespawnTwo != null)
				{
					chosen = tutorialRespawnTwo;
				}
				if (chosen == null)
				{
					return null;
				}
				return chosen.spawnPointTransform != null ? chosen.spawnPointTransform : chosen.transform;
	}

	internal Transform GetAltStartSpawn()
	{
		return altStartSpawn;
	}

	internal Transform GetAfterVelaSpawn()
	{
		return afterVelaSpawn;
	}

	internal Transform GetDemoDeathSpawn()
	{
		if (demoRespawn == null)
				{
					return demoStartSpawn;
				}
				return demoRespawn.spawnPointTransform != null ? demoRespawn.spawnPointTransform : demoRespawn.transform;
	}

	internal Transform GetChainedGodDeathSpawn()
	{
		var chosen = chainedGodRespawn;
				if (chosen != null && !chosen.PointActive() && oldChainedGodRespawn != null)
				{
					chosen = oldChainedGodRespawn;
				}
				if (chosen == null)
				{
					return null;
				}
				return chosen.spawnPointTransform != null ? chosen.spawnPointTransform : chosen.transform;
	}

	internal bool CanFindCrystalSpawn()
	{
		return (crystalPoints != null && crystalPoints.Count > 0) || defaultCrystal != null;
	}

	internal Transform GetCrystalSpawnPos()
	{
		var ds = DelusionStats.Instance;
				string lastSavePoint = ds != null && ds.characterStats != null ? ds.characterStats.lastSavePoint : null;
				if (!string.IsNullOrEmpty(lastSavePoint) && CheckSavePointID(lastSavePoint) && crystalPoints != null)
				{
					foreach (var crystal in crystalPoints)
					{
						if (crystal != null && crystal.crystalSaveID == lastSavePoint)
						{
							return crystal.spawnPointTransform != null ? crystal.spawnPointTransform : crystal.transform;
						}
					}
				}
				if (PlayerMove.instance != null && crystalPoints != null && crystalPoints.Count > 0)
				{
					CrystalSavePoint nearest = null;
					float best = float.MaxValue;
					foreach (var crystal in crystalPoints)
					{
						if (crystal == null)
						{
							continue;
						}
						float dist = Vector3.Distance(PlayerMove.instance.transform.position, crystal.transform.position);
						if (dist < best)
						{
							best = dist;
							nearest = crystal;
						}
					}
					if (nearest != null)
					{
						return nearest.spawnPointTransform != null ? nearest.spawnPointTransform : nearest.transform;
					}
				}
				if (defaultCrystal != null)
				{
					return defaultCrystal.spawnPointTransform != null ? defaultCrystal.spawnPointTransform : defaultCrystal.transform;
				}
				return null;
	}

	internal Transform GetAirshipCrystal()
	{
		if (crystalPoints != null)
				{
					foreach (var crystal in crystalPoints)
					{
						if (crystal != null && !string.IsNullOrEmpty(crystal.airshipDockOverride))
						{
							return crystal.spawnPointTransform != null ? crystal.spawnPointTransform : crystal.transform;
						}
					}
				}
				if (defaultCrystal != null)
				{
					return defaultCrystal.spawnPointTransform != null ? defaultCrystal.spawnPointTransform : defaultCrystal.transform;
				}
				return null;
	}

	private bool CheckSavePointID(string IDtoCheck)
	{
		if (string.IsNullOrEmpty(IDtoCheck) || crystalPoints == null)
				{
					return false;
				}
				foreach (var crystal in crystalPoints)
				{
					if (crystal != null && crystal.crystalSaveID == IDtoCheck)
					{
						return true;
					}
				}
				return false;
	}

	public void SetAcademyPortalFact(AcademyPortalType portalToGet)
	{
		var save = DelusionSave.Instance;
				if (save != null && save.Facts != null)
				{
					save.Facts.SetFact("academyPortal_" + portalToGet, true);
					save.TriggerFactEvent();
				}
				if (academyPortals != null)
				{
					foreach (var portal in academyPortals)
					{
						if (portal != null && portal.academyPortalType == portalToGet)
						{
							portal.PlayerEnter();
						}
					}
				}
				UnityEngine.Debug.Log($"[SpawnPointManager] academy portal fact set: {portalToGet}");
	}

	internal Transform GetAcademySpawnPos(AcademyPortalType portalToGet)
	{
		if (academyPortals != null)
				{
					foreach (var portal in academyPortals)
					{
						if (portal != null && portal.academyPortalType == portalToGet)
						{
							return portal.ReturnSpawnPoint();
						}
					}
				}
				if (defaultAcademyPortal != null)
				{
					return defaultAcademyPortal.ReturnSpawnPoint();
				}
				return null;
	}
	private void CollectScenePoints()
	{
		if (deathRespawnPoints == null || deathRespawnPoints.Count == 0)
		{
			deathRespawnPoints = new List<DeathRespawnPoint>(FindObjectsOfType<DeathRespawnPoint>());
		}
		if (crystalPoints == null || crystalPoints.Count == 0)
		{
			crystalPoints = new List<CrystalSavePoint>(FindObjectsOfType<CrystalSavePoint>());
		}
		if (academyPortals == null || academyPortals.Count == 0)
		{
			academyPortals = new List<TransitAcademyPortal>(FindObjectsOfType<TransitAcademyPortal>());
		}
		if (debugRespawnPoints == null || debugRespawnPoints.Count == 0)
		{
			debugRespawnPoints = new List<DeathRespawnPoint>(deathRespawnPoints);
		}
	}
}
