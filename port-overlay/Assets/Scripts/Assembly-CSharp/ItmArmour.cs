using System;

[Serializable]
public class ItmArmour : Item
{
	private void Awake()
	{
		UnityEngine.Debug.Log($"[ItmArmour] armour '{itemInstanceID}'");
	}
}
