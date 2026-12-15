using UnityEngine;

public class StatTestCubes : MonoBehaviour
{
	public enum DebugStatType
	{
		health = 0,
		mana = 1,
		stamina = 2
	}

	public DebugStatType statType;

	public int amount;

	public void PlayerUse()
	{
		var ds = DelusionStats.Instance;
				if (ds == null)
				{
					return;
				}
				switch (statType)
				{
					case DebugStatType.health:
						ds.ChangeHealth(amount, true);
						break;
					case DebugStatType.mana:
						ds.ChangeMana(amount);
						break;
					case DebugStatType.stamina:
						ds.ChangeStamina(amount, true);
						break;
				}
				UnityEngine.Debug.Log($"[StatTestCubes] '{name}': {statType} {(amount >= 0 ? "+" : "")}{amount}");
	}
}
