using UnityEngine;

public class EnemyDamageTrigger : MonoBehaviour
{
	public EnemyStats myStats;

	public EnemyCombat myCombat;

	public EnemyController myController;

	private void Start()
	{
		if (myStats == null)
				{
					myStats = GetComponent<EnemyStats>();
				}
				if (myCombat == null)
				{
					myCombat = GetComponent<EnemyCombat>();
				}
				if (myController == null)
				{
					myController = GetComponent<EnemyController>();
				}
	}

	public int ApplyDamage(int damage, float piercing, int poisonTimer, int burnTimer, int charmPower, float slowMultiplier, bool displayUI, bool isPlayer, EnemyController agressorController, int staggerLevel = 0)
	{
		if (myStats == null)
				{
					return 0;
				}
				bool hit = myStats.EnemyTakesDamage(damage, piercing, displayUI, isPlayer, agressorController, staggerLevel);
				ApplySideEffects(poisonTimer, burnTimer, charmPower, slowMultiplier);
				return hit ? damage : 0;
	}

	public int ApplyDamage(int damage, int poisonTimer, int burnTimer, int charmPower, float slowMultiplier, bool displayUI, bool isPlayer, EnemyController agressorController, int staggerLevel = 0)
	{
		return ApplyDamage(damage, 0f, poisonTimer, burnTimer, charmPower, slowMultiplier, displayUI, isPlayer, agressorController, staggerLevel);
	}
	private void ApplySideEffects(int poisonTimer, int burnTimer, int charmPower, float slowMultiplier)
	{
		if (myStats == null)
		{
			return;
		}
		if (poisonTimer > 0) myStats.ApplyPoison(poisonTimer);
		if (burnTimer > 0) myStats.ApplyBurn(burnTimer);
		if (charmPower > 0) myStats.ApplyCharm(charmPower);
		if (slowMultiplier > 0f && slowMultiplier < 1f) myStats.ApplySlow(slowMultiplier);
		UnityEngine.Debug.Log($"[EnemyDamageTrigger] side effects poison={poisonTimer} burn={burnTimer} charm={charmPower} slow={slowMultiplier}");
	}
}
