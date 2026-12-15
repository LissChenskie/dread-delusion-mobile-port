using System;
using UnityEngine;

public class PlayerHouseWeapon : UsableBase, ISaveable
{
	[Serializable]
	public class SaveData
	{
		public ItemInstance trophyWeapon;
	}

	[HideInInspector]
	public SaveData saveData;

	public PlayerWpn swords;

	public PlayerWpn daggers;

	public PlayerWpn gSwords;

	public PlayerWpn bows;

	// Порт (batch83): стойка оружия в доме — повесить экипированное оружие на стену.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		CalculateWeaponMount();
	}

	private void OnEnable()
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		CalculateWeaponMount();
	}

	public override void PlayerUse()
	{
		UseWeaponMount();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void CalculateWeaponMount()
	{
		DisableAllWeapons();
		if (saveData != null && saveData.trophyWeapon != null)
		{
			EnableWeapon(saveData.trophyWeapon);
		}
	}

	private bool CheckItemIsWeapon()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		return weapons != null && weapons.currentWeapon != null && weapons.currentWeapon.item != null;
	}

	private void UseWeaponMount()
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons == null || weapons.currentWeapon == null || !CheckItemIsWeapon())
		{
			CantMountWpnNote();
			return;
		}
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.trophyWeapon = weapons.currentWeapon.CloneItem();
		CalculateWeaponMount();
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		UnityEngine.Debug.Log($"[PlayerHouseWeapon] mounted '{weapons.currentWeapon.ReturnItemName()}'");
	}

	private void CantMountWpnNote()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "CANT_MOUNT_WEAPON", false);
		}
		UnityEngine.Debug.LogWarning("[PlayerHouseWeapon] no weapon equipped to mount");
	}

	private void DisableAllWeapons()
	{
		if (swords != null) swords.DisableAllWeapons();
		if (daggers != null) daggers.DisableAllWeapons();
		if (gSwords != null) gSwords.DisableAllWeapons();
		if (bows != null) bows.DisableAllWeapons();
	}

	private void EnableWeapon(ItemInstance playerWpn)
	{
		if (playerWpn == null || playerWpn.item == null)
		{
			return;
		}
		DisableAllWeapons();
		string id = (playerWpn.itemInstanceID ?? "").ToLowerInvariant();
		PlayerWpn target = swords;
		if (id.Contains("bow")) target = bows;
		else if (id.Contains("dagger")) target = daggers;
		else if (id.Contains("gsword") || id.Contains("great") || id.Contains("claymore")) target = gSwords;
		if (target != null)
		{
			target.EnableWeapon(playerWpn.rarity);
		}
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null) return saveData;
	UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.trophyWeapon != null) CalculateWeaponMount();
	}
}
