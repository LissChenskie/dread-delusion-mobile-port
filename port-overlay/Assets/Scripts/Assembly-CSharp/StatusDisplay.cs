using System.Text;
using Kittehface.Framework20;
using UnityEngine;
using UnityEngine.UI;

public class StatusDisplay : SingletonBehaviour<StatusDisplay>
{
	private static StatusDisplay instance;
	[SerializeField]
	[Header("Status Display")]
	private GameObject displayRoot;

	[SerializeField]
	private Text positionText;

	[SerializeField]
	private Text regionText;

	[SerializeField]
	private Text subregionText;

	[SerializeField]
	private Text timeOfDayText;

	private StringBuilder masterRegionString;

	private StringBuilder subregionString;

	protected override void Awake()
	{
		instance = this;
				if (masterRegionString == null) masterRegionString = new StringBuilder();
				if (subregionString == null) subregionString = new StringBuilder();
				SetEnabledInternal(false);
	}

	private void Update()
	{
		if (displayRoot == null || !displayRoot.activeInHierarchy)
				{
					return;
				}
				var regions = DelusionRegions.Instance;
				if (positionText != null && PlayerMove.instance != null)
				{
					Vector3 p = PlayerMove.instance.transform.position;
					positionText.text = $"X {p.x:F1}  Y {p.y:F1}  Z {p.z:F1}";
				}
				if (masterRegionString != null)
				{
					masterRegionString.Clear();
					masterRegionString.Append(regions != null ? regions.currentMasterRegion.ToString() : "None");
					if (regionText != null) regionText.text = masterRegionString.ToString();
				}
				if (subregionString != null)
				{
					subregionString.Clear();
					subregionString.Append(regions != null ? regions.currentSubRegion.ToString() : "None");
					if (subregionText != null) subregionText.text = subregionString.ToString();
				}
				if (timeOfDayText != null)
				{
					var dn = DelusionDayNight.Instance;
					timeOfDayText.text = dn != null ? $"{dn.typeOfDay} {dn.starTimeHours:F1}h" : "";
				}
	}

	private void SetEnabledInternal(bool enabled)
	{
		if (displayRoot != null)
				{
					displayRoot.SetActive(enabled);
				}
	}

	public static void SetEnabled(bool enabled)
	{
		var target = instance;
				if (target == null)
				{
					target = FindObjectOfType<StatusDisplay>();
				}
				if (target != null)
				{
					target.SetEnabledInternal(enabled);
				}
	}
}
