using UnityEngine;

public class ToggleFactionButtons : MonoBehaviour
{
	public GameObject unionBtn;

	public GameObject outlawBtn;

	public GameObject wikkanBtn;

	public GameObject darkstarBtn;

	public GameObject endless1Btn;

	public GameObject endless2Btn;

	public GameObject cwk1Btn;

	public GameObject cwk2Btn;

	public GameObject deathgodBtn;

	public GameObject goblinBtn;

	public GameObject undeadBtn;

	public GameObject machineBtn;

	public GameObject[] otherButtons;

	private void Start()
	{
		GUIChange();
	}

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += GUIChange;
				}
				GUIChange();
	}

	private void OnDisable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= GUIChange;
				}
	}

	private void OnDestroy()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= GUIChange;
				}
	}

	private void GUIChange()
	{
		ToggleButton(Factions.Union, unionBtn);
				ToggleButton(Factions.Outlaw, outlawBtn);
				ToggleButton(Factions.Wikkan, wikkanBtn);
				ToggleButton(Factions.DarkStar, darkstarBtn);
				ToggleButton(Factions.EndlessRoyal, endless1Btn);
				ToggleButton(Factions.EndlessCadaver, endless2Btn);
				ToggleButton(Factions.ClockworkLoyal, cwk1Btn);
				ToggleButton(Factions.ClockworkRebel, cwk2Btn);
				ToggleButton(Factions.DeathGod, deathgodBtn);
				ToggleButton(Factions.Goblin, goblinBtn);
				ToggleButton(Factions.Undead, undeadBtn);
				ToggleButton(Factions.Machine, machineBtn);
				if (otherButtons != null)
				{
					foreach (var btn in otherButtons)
					{
						if (btn != null) btn.SetActive(true);
					}
				}
	}

	private void ToggleButton(Factions faction, GameObject buttonObj)
	{
		if (buttonObj == null)
				{
					return;
				}
				var regions = DelusionRegions.Instance;
				if (regions == null)
				{
					buttonObj.SetActive(true);
					return;
				}
				var rep = regions.CheckFactionReputation(faction);
				bool known = rep == FactionReputations.Accepted || rep == FactionReputations.Friendly || rep == FactionReputations.Loved;
				buttonObj.SetActive(known);
	}
}
