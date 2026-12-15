using System.Collections.Generic;
using UnityEngine;

public class SummonUIParent : MonoBehaviour
{
	public GameObject summonUI_Parent;

	public GameObject summonUI_Prefab;

	public Sprite charmSprite;

	public List<SummonUI> activeSummons;

	public SummonUI NewSummon(Sprite newSprite, string newID, string name = "", bool isCharm = false)
	{
		if (summonUI_Prefab == null)
				{
					UnityEngine.Debug.LogWarning("[SummonUIParent] NewSummon: no prefab assigned");
					return null;
				}
				var parent = summonUI_Parent != null ? summonUI_Parent.transform : transform;
				var instance = UnityEngine.Object.Instantiate(summonUI_Prefab, parent);
				var ui = instance.GetComponent<SummonUI>();
				if (ui == null)
				{
					ui = instance.AddComponent<SummonUI>();
				}
				ui.SetSummon(newSprite, newID, name, isCharm);
				if (activeSummons == null)
				{
					activeSummons = new List<SummonUI>();
				}
				activeSummons.Add(ui);
				UnityEngine.Debug.Log($"[SummonUIParent] new summon '{newID}' ({name}) charm={isCharm}");
				return ui;
	}

	public bool RemoveSummon(string summonID)
	{
		var ui = GetSummon(summonID);
				if (ui == null)
				{
					return false;
				}
				if (activeSummons != null)
				{
					activeSummons.Remove(ui);
				}
				ui.gameObject.SetActive(false);
				UnityEngine.Object.Destroy(ui.gameObject);
				return true;
	}

	public SummonUI GetSummon(string summonID)
	{
		if (activeSummons == null)
				{
					return null;
				}
				foreach (var ui in activeSummons)
				{
					if (ui != null && ui.summonID == summonID)
					{
						return ui;
					}
				}
				return null;
	}
}
