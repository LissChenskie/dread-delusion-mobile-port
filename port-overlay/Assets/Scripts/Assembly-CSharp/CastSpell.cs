using UnityEngine;
public class CastSpell : OneTimeAction
{
	public EnemyCombat.SpellType spellType;

	protected override void Perform()
	{
		// Оригинал (batch110): Stop; data=GetFirstInput; switch spellType: Missile->RangedAttack, Heal->UseHeal, Buff->UseBuff.
		var agent = Agent();
		if (agent == null)
		{
			return;
		}
		agent.Stop();
		var data = AINodeGraph.GetFirstInput(this, "input", d => d.target != null);
		switch (spellType)
		{
			case EnemyCombat.SpellType.Heal:
				agent.UseHeal(data.target);
				break;
			case EnemyCombat.SpellType.Buff:
				agent.UseBuff(data.target);
				break;
			default:
				agent.RangedAttack(data.target);
				break;
		}
	}
}
