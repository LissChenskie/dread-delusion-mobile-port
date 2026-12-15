using System;

[Serializable]
public class ItmPotion : Item
{
	public enum PotionType
	{
		health = 0,
		mana = 1,
		fatigue = 2,
		luck = 3
	}

	public PotionType potionType;

	public int useValue;

	private void Awake()
	{
		UnityEngine.Debug.Log($"[ItmPotion] potion '{itemInstanceID}' type={potionType} useValue={useValue}");
	}
}
