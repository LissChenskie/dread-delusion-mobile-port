using UnityEngine;
public class CastSpell : OneTimeAction
{
	public EnemyCombat.SpellType spellType;

	protected override void Perform()
	{
		var controller = Agent() as EnemyController;
				var combat = controller != null ? controller.GetComponent<EnemyCombat>() : null;
				if (combat != null)
				{
					combat.TriggerSpellCast();
					UnityEngine.Debug.Log($"[CastSpell] casting spell type={spellType}");
				}
				else
				{
					UnityEngine.Debug.LogWarning("[CastSpell] Perform: no EnemyCombat on agent (graph dormant)");
				}
	}
}
