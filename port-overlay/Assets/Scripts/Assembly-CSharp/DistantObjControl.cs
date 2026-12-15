using UnityEngine;

public class DistantObjControl : MonoBehaviour
{
	public DistantObject[] distantChildren;

	public DreadMasterRegions thisMasterRegion;

	[Header("Sub region overrides master.")]
	public DreadSubRegions thisSubRegion;

	public bool allowNoneSubregion;

	private void Start()
	{
		GetDistantChildren();
				AnyRegionChange();
	}

	private void OnEnable()
	{
		var regions = DelusionRegions.Instance;
				if (regions != null)
				{
					regions.OnMasterRegionChange += MasterRegionChange;
					regions.OnSubRegionChange += SubRegionChange;
				}
				AnyRegionChange();
	}

	private void OnDestroy()
	{
		var regions = DelusionRegions.Instance;
				if (regions != null)
				{
					regions.OnMasterRegionChange -= MasterRegionChange;
					regions.OnSubRegionChange -= SubRegionChange;
				}
	}

	private void AnyRegionChange()
	{
		var regions = DelusionRegions.Instance;
				if (regions == null)
				{
					return;
				}
				bool masterMatches = regions.currentMasterRegion == thisMasterRegion;
				bool subMatches = allowNoneSubregion || regions.currentSubRegion == thisSubRegion;
				if (masterMatches && subMatches)
				{
					ActivateNear();
				}
				else
				{
					ActivateDistant();
				}
	}

	private void MasterRegionChange()
	{
		AnyRegionChange();
	}

	private void SubRegionChange()
	{
		AnyRegionChange();
	}

	private void ActivateNear()
	{
		if (distantChildren == null)
				{
					return;
				}
				foreach (var child in distantChildren)
				{
					if (child != null)
					{
						child.ActivateNear();
					}
				}
	}

	private void ActivateDistant()
	{
		if (distantChildren == null)
				{
					return;
				}
				foreach (var child in distantChildren)
				{
					if (child != null)
					{
						child.ActivateDistant();
					}
				}
	}

	public void GetDistantChildren()
	{
		distantChildren = GetComponentsInChildren<DistantObject>(true);
	}
}
