using UnityEngine;

public class PlayerWpn : MonoBehaviour
{
	[Header("Weapons - Arrows MUST be #2.")]
	public GameObject[] weaponParent;

	public GameObject[] rusty;

	public GameObject[] steel;

	public GameObject[] fine;

	public GameObject[] emberian;

	public GameObject[] clockwork;

	public GameObject[] voidsteel;

	public GameObject[] shroom;

	private int currentRarity;

	// Порт (batch55): визуалы оружия по редкости; weaponParent[0] — основное, [1] — второе (стрелы #2 по Header).
	private GameObject[] ArrayForRarity(ItemRarity rarity)
	{
		switch (rarity)
		{
			case ItemRarity.Poor: return rusty;
			case ItemRarity.Common: return steel;
			case ItemRarity.Fine: return fine;
			case ItemRarity.Shroomweave: return shroom;
			case ItemRarity.Clockwork: return clockwork;
			case ItemRarity.Void: return voidsteel;
			case ItemRarity.Emberian: return emberian;
			default: return steel;
		}
	}

	private void SetActiveWpn(GameObject[] objArray, bool isActive)
	{
		if (objArray == null)
		{
			return;
		}
		foreach (var go in objArray)
		{
			if (go != null)
			{
				go.SetActive(isActive);
			}
		}
	}

	public void ToggleWeaponParent(bool isActive)
	{
		if (weaponParent == null)
		{
			return;
		}
		foreach (var go in weaponParent)
		{
			if (go != null && go != gameObject)
			{
				go.SetActive(isActive);
			}
		}
		if (isActive)
		{
			gameObject.SetActive(true);
		}
	}

	public void DisableAllWeapons()
	{
		SetActiveWpn(rusty, false);
		SetActiveWpn(steel, false);
		SetActiveWpn(fine, false);
		SetActiveWpn(emberian, false);
		SetActiveWpn(clockwork, false);
		SetActiveWpn(voidsteel, false);
		SetActiveWpn(shroom, false);
		currentRarity = -1;
	}

	public void EnableWeapon(ItemRarity rarity)
	{
		DisableAllWeapons();
		currentRarity = (int)rarity;
		SetActiveWpn(ArrayForRarity(rarity), true);
		ToggleWeaponParent(true);
	}

	public void ToggleArrows(bool isActive)
	{
		// Стрелы — второй объект (Header: "Arrows MUST be #2").
		if (weaponParent != null && weaponParent.Length > 1 && weaponParent[1] != null)
		{
			weaponParent[1].SetActive(isActive);
		}
	}

	public void ToggleSingleArrow(ItemRarity rarity, bool isActive)
	{
		var arr = ArrayForRarity(rarity);
		ToggleSecondObj(arr, isActive);
	}

	private void ToggleSecondObj(GameObject[] objArray, bool isActive)
	{
		if (objArray == null || objArray.Length < 2)
		{
			return;
		}
		if (objArray[1] != null)
		{
			objArray[1].SetActive(isActive);
		}
	}
}
