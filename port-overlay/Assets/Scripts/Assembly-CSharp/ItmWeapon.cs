using System;

[Serializable]
public class ItmWeapon : Item
{
	public enum WeaponType
	{
		sword = 0,
		bow = 1
	}

	public WeaponType weaponType;

	private void Awake()
	{
		UnityEngine.Debug.Log($"[ItmWeapon] weapon '{itemInstanceID}' type={weaponType}");
	}
}
