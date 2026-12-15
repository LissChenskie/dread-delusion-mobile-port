using System;

[Serializable]
public class ItmHelmet : Item
{
	private void Awake()
	{
		UnityEngine.Debug.Log($"[ItmHelmet] helmet '{itemInstanceID}'");
	}
}
