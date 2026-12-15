using UnityEngine;

public class PlayerHouseFurnishings : MonoBehaviour
{
	public FurnishState furnishState;

	[Header("Trophies")]
	public GameObject[] constantFurnishings;

	[Header("No theme")]
	public GameObject[] unfurnishedObjects;

	public GameObject[] noThemeObjects;

	[Header("Theme Objects")]
	public GameObject[] unionObjs;

	public GameObject[] outlawObjs;

	public GameObject[] endlessObjs;

	public GameObject[] clockworkObjs;

	// Порт (batch64): мебель секции по теме (union/outlaw/endless/clockwork/noTheme).
	public void DisableFurnishings()
	{
		DisableAllObjects();
		if (unfurnishedObjects != null)
		{
			foreach (var go in unfurnishedObjects)
			{
				if (go != null) go.SetActive(true);
			}
		}
	}

	public void RefreshFurnishOverride(PlayerHouseState sectionState, FurnishState masterFurnishState)
	{
		furnishState = masterFurnishState;
		RefreshFurnishingsForState(sectionState);
	}

	private void RefreshFurnishingsForState(PlayerHouseState sectionState)
	{
		DisableAllObjects();
		if (sectionState == PlayerHouseState.unbuilt || sectionState == PlayerHouseState.constructing || sectionState == PlayerHouseState.unfurnished)
		{
			if (unfurnishedObjects != null)
			{
				foreach (var go in unfurnishedObjects)
				{
					if (go != null) go.SetActive(true);
				}
			}
			return;
		}
		if (constantFurnishings != null)
		{
			foreach (var go in constantFurnishings)
			{
				if (go != null) go.SetActive(true);
			}
		}
		GameObject[] themed = null;
		switch (furnishState)
		{
			case FurnishState.union: themed = unionObjs; break;
			case FurnishState.outlaw: themed = outlawObjs; break;
			case FurnishState.endless: themed = endlessObjs; break;
			case FurnishState.clockwork: themed = clockworkObjs; break;
			case FurnishState.noTheme: themed = noThemeObjects; break;
			default: themed = noThemeObjects; break;
		}
		if (themed != null)
		{
			foreach (var go in themed)
			{
				if (go != null) go.SetActive(true);
			}
		}
	}

	private void RefreshFurnishings()
	{
		var section = GetComponentInParent<PlayerHouseSection>();
		var state = section != null ? section.sectionState : PlayerHouseState.unfurnished;
		RefreshFurnishingsForState(state);
	}

	private void DisableAllObjects()
	{
		GameObject[][] groups = new[] { constantFurnishings, unfurnishedObjects, noThemeObjects, unionObjs, outlawObjs, endlessObjs, clockworkObjs };
		foreach (var group in groups)
		{
			if (group == null) continue;
			foreach (var go in group)
			{
				if (go != null) go.SetActive(false);
			}
		}
	}
}
