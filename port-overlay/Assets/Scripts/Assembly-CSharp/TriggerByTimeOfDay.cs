using UnityEngine;

public class TriggerByTimeOfDay : MonoBehaviour
{
	private bool _isActive;

	[Header("TIME WHEN ACTIVE:")]
	public TypeOfDay timeWhenActive;

	[Header("WHEN ACTIVATED: GameObjects.")]
	public GameObject[] objectsToTurnOn;

	public GameObject[] objectsToTurnOff;

	[Header("Regions")]
	public bool cantBeInRegion;

	public DreadSubRegions cantBeInThisSubRegion;

	public PlayerColliderTrigger cantBeInThisCollider;

	private bool hasBeenInitialized;

	public bool isActive => _isActive;

	private void Start()
	{
		hasBeenInitialized = true;
				CheckTimeOfDay();
	}

	private void OnEnable()
	{
		var dn = DelusionDayNight.Instance;
				if (dn != null)
				{
					dn.OnTypeOfDayChanged += OnTypeOfDayChanged;
					dn.OnRest += OnRest;
				}
				var regions = DelusionRegions.Instance;
				if (regions != null)
				{
					regions.OnSubRegionChange += OnRegionChanged;
				}
				CheckTimeOfDay();
	}

	private void OnDisable()
	{
		var dn = DelusionDayNight.Instance;
				if (dn != null)
				{
					dn.OnTypeOfDayChanged -= OnTypeOfDayChanged;
					dn.OnRest -= OnRest;
				}
				var regions = DelusionRegions.Instance;
				if (regions != null)
				{
					regions.OnSubRegionChange -= OnRegionChanged;
				}
				Deactivate();
	}

	private void OnRest()
	{
		CheckTimeOfDay();
	}

	private void OnTypeOfDayChanged()
	{
		CheckTimeOfDay();
	}

	private bool IsSafeToChange()
	{
		return CheckColliderSafe() && CheckRegionSafe();
	}

	private bool CheckColliderSafe()
	{
		return cantBeInThisCollider == null || !cantBeInThisCollider.playerIsInTrigger;
	}

	private bool CheckRegionSafe()
	{
		if (!cantBeInRegion)
				{
					return true;
				}
				var regions = DelusionRegions.Instance;
				return regions == null || regions.currentSubRegion != cantBeInThisSubRegion;
	}

	private void CheckTimeOfDay()
	{
		var dn = DelusionDayNight.Instance;
				if (dn == null)
				{
					return;
				}
				bool shouldBeActive = dn.typeOfDay == timeWhenActive && IsSafeToChange();
				if (shouldBeActive == _isActive)
				{
					return;
				}
				if (shouldBeActive)
				{
					Activate();
				}
				else
				{
					Deactivate();
				}
	}

	public void Activate()
	{
		_isActive = true;
				SetArray(objectsToTurnOn, true);
				SetArray(objectsToTurnOff, false);
	}

	public void Deactivate()
	{
		_isActive = false;
				SetArray(objectsToTurnOn, false);
				SetArray(objectsToTurnOff, true);
	}
	private void OnRegionChanged()
	{
		CheckTimeOfDay();
	}

	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null)
			{
				go.SetActive(isActive);
			}
		}
	}
}
