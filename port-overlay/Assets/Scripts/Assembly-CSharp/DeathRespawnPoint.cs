using UnityEngine;

public class DeathRespawnPoint : MonoBehaviour, ISaveable
{
	[Tooltip("Only used by Debug Spawn Points")]
	public string spawnPointName;

	public Transform spawnPointTransform;

	internal bool pointActive;

	[Header("ALWAYS active? This will override everything else.")]
	public bool alwaysActive;

	[Header("savesActivation will mean this point never deactivates once spawned at (& this is saved).")]
	public bool savesActivation;

	internal bool hasBeenActivated;

	[Header("Points can also be added to RegionTriggers directly.")]
	public DreadMasterRegions masterRegionNeeded;

	public DreadSubRegions subRegionNeeded;

	public bool requireGroundHit;

	private bool groundHitRegistered;

	internal bool playerInside;

	// Порт (batch39): активация точки респауна пишет позицию в PortPositionStore (те же ключи).
	public bool PointActive()
	{
		return pointActive || alwaysActive;
	}

	public void ActivatePoint(bool isActive)
	{
		pointActive = isActive;
		if (isActive)
		{
			hasBeenActivated = true;
			var target = spawnPointTransform != null ? spawnPointTransform.position : transform.position;
			if (float.IsFinite(target.x) && float.IsFinite(target.y) && float.IsFinite(target.z) && target.magnitude < 10000f)
			{
				PlayerPrefs.SetFloat(PortSaveSlots.Key("PortPlayerPosX"), target.x);
				PlayerPrefs.SetFloat(PortSaveSlots.Key("PortPlayerPosY"), target.y);
				PlayerPrefs.SetFloat(PortSaveSlots.Key("PortPlayerPosZ"), target.z);
				PlayerPrefs.Save();
				Debug.Log($"[DeathRespawn] point '{spawnPointName}' activated at {target}");
			}
		}
	}

	public void PlayerInside(bool isInside)
	{
		playerInside = isInside;
	}

	private bool CheckTriggers()
	{
		if (alwaysActive)
		{
			return true;
		}
		if (requireGroundHit && !groundHitRegistered)
		{
			return false;
		}
		return CheckRegions();
	}

	private void OnTriggerStay(Collider other)
	{
		if (other == null || other.GetComponentInParent<PlayerMove>() == null)
		{
			return;
		}
		playerInside = true;
		if (requireGroundHit)
		{
			groundHitRegistered = true;
		}
		if (CheckTriggers() && !pointActive)
		{
			ActivatePoint(true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.GetComponentInParent<PlayerMove>() != null)
		{
			playerInside = false;
		}
	}

	private void FixedUpdate()
	{
		if (alwaysActive && !pointActive)
		{
			ActivatePoint(true);
		}
	}

	private bool CheckRegions()
	{
		// Регионные требования пока не проверяем (стример регионов — источник правды по загрузке).
		return true;
	}

	object ISaveable.CaptureState()
	{
	return pointActive;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is bool active) pointActive = active;
	}
}
