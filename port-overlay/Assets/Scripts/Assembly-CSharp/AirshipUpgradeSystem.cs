using UnityEngine.UI;

public class AirshipUpgradeSystem : MonoSingleton<AirshipUpgradeSystem>
{
	public enum AirshipPartSlot
	{
		Hull = 0,
		Sails = 1,
		Cabin = 2
	}

	public AirshipController airship;

	public SlotAirship hullSlot;

	public SlotAirship sailsSlot;

	public SlotAirship cabinSlot;

	public string currentDock;

	public Text speedText;

	public Text handlingText;

	public Button recallButton;

	public Button removeAllButton;

	public bool needsToWarpAirship;

	private void Start()
	{
		if (recallButton != null)
				{
					recallButton.onClick.AddListener(RecallShip);
				}
				if (removeAllButton != null)
				{
					removeAllButton.onClick.AddListener(Reset);
				}
				if (airship == null)
				{
					airship = FindObjectOfType<AirshipController>();
				}
				Refresh();
	}

	public void StartSelection()
	{
		var panels = DelusionCharPanels.Instance;
				if (panels != null)
				{
					panels.ActivatePanel(DelusionCharPanels.ActiveCharacterPanel.airship);
				}
				Refresh();
				UnityEngine.Debug.Log($"[AirshipUpgradeSystem] '{name}': selection opened dock={currentDock}");
	}

	public void Reset()
	{
		RemoveInSlot(AirshipPartSlot.Hull);
				RemoveInSlot(AirshipPartSlot.Sails);
				RemoveInSlot(AirshipPartSlot.Cabin);
				Refresh();
	}

	public void RemoveInSlot(AirshipPartSlot slot)
	{
		SlotAirship target = SlotFor(slot);
				if (target != null)
				{
					target.itemInst = null;
				}
				if (airship != null && airship.data != null)
				{
					switch (slot)
					{
						case AirshipPartSlot.Hull: airship.data.currentHull = ""; break;
						case AirshipPartSlot.Sails: airship.data.currentSails = ""; break;
						case AirshipPartSlot.Cabin: airship.data.currentCabin = ""; break;
					}
					airship.AssembleShipModel();
					airship.CalculateAirshipNumbers();
				}
				Refresh();
	}

	public void SelectItem(ItemInstance item, AirshipPartSlot slotToFill)
	{
		if (item == null)
				{
					return;
				}
				SlotAirship target = SlotFor(slotToFill);
				if (target != null)
				{
					target.itemInst = item;
				}
				if (airship != null && airship.data != null)
				{
					switch (slotToFill)
					{
						case AirshipPartSlot.Hull: airship.data.currentHull = item.itemInstanceID; break;
						case AirshipPartSlot.Sails: airship.data.currentSails = item.itemInstanceID; break;
						case AirshipPartSlot.Cabin: airship.data.currentCabin = item.itemInstanceID; break;
					}
					airship.AssembleShipModel();
					airship.CalculateAirshipNumbers();
				}
				Refresh();
				UnityEngine.Debug.Log($"[AirshipUpgradeSystem] installed '{item.ReturnItemName()}' into {slotToFill}");
	}

	private void Refresh()
	{
		if (airship == null)
				{
					airship = FindObjectOfType<AirshipController>();
				}
				if (airship != null)
				{
					if (speedText != null) speedText.text = airship.speedStat.ToString("0");
					if (handlingText != null) handlingText.text = airship.handlingStat.ToString("0");
					if (!string.IsNullOrEmpty(airship.data != null ? airship.data.dockId : ""))
					{
						currentDock = airship.data.dockId;
					}
				}
				if (recallButton != null)
				{
					recallButton.gameObject.SetActive(airship != null);
				}
	}
	private SlotAirship SlotFor(AirshipPartSlot slot)
	{
		switch (slot)
		{
			case AirshipPartSlot.Hull: return hullSlot;
			case AirshipPartSlot.Sails: return sailsSlot;
			case AirshipPartSlot.Cabin: return cabinSlot;
			default: return null;
		}
	}

	private void RecallShip()
	{
		if (airship != null)
		{
			needsToWarpAirship = true;
			airship.WarpToClosestDockToPlayer();
			UnityEngine.Debug.Log("[AirshipUpgradeSystem] recall: airship warping to closest dock");
		}
	}
}
