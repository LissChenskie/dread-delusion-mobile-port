using UnityEngine;

public class LoreStats : MonoBehaviour
{
	public bool isSealed;

	public SkillDifficulty skillDifficulty;

	public bool noLoreNeeded;

	// Порт (batch86): проверка лора/маны по сложности.
	public bool CheckLore()
	{
		if (noLoreNeeded)
		{
			return true;
		}
		var ds = DelusionStats.Instance;
		return ds != null && ds.CheckLoreSkill(skillDifficulty);
	}

	public int CheckMana()
	{
		var ds = DelusionStats.Instance;
		return ds != null ? ds.CheckLoreManaNeeded(skillDifficulty) : 10;
	}
}
