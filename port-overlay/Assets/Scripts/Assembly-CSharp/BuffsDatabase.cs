// Порт (batch67): фабрика баффов BuffsDatabase — создаёт Buff и отдаёт в DelusionBuffs.AddBuff.
public class BuffsDatabase
{
	private static Buff MakeBuff(string buffName, int value, float timer, bool isInfinite, Buff.AbilityBuff ability, Buff.BuffQuality quality, SkillType statType)
	{
		var buff = new Buff(buffName, null, value, timer, isInfinite, ability, quality, statType, true, false);
		// Конструктор базы пустой — поля выставляем явно.
		buff.buffName = buffName;
		buff.buffSpriteID = null;
		buff.buffValue = value;
		buff.buffMaxCountdown = timer;
		buff.buffCountdown = timer;
		buff.infiniteTimer = isInfinite;
		buff.canBeDispelled = true;
		buff.canStack = false;
		buff.abilityBuff = ability;
		buff.buffQuality = quality;
		buff.statType = statType;
		return buff;
	}

	private static void Apply(Buff buff)
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null)
		{
			buffs.AddBuff(buff);
		}
	}

	public void AddGenericSkillBuff(SkillType skillType, int skillAmt, float timer, bool createNotification)
	{
		Apply(MakeBuff("Skill_" + skillType, skillAmt, timer, timer <= 0f, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, skillType));
	}

	public void ApplyFatigue()
	{
		Apply(MakeBuff("Fatigue", 0, 0f, true, Buff.AbilityBuff.Fatigue, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void RemoveFatigue()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Fatigue");
	}

	public void ApplyCurse(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Curse", 0, timer, isInfinite, Buff.AbilityBuff.Curse, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void RemoveCurse()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Curse");
	}

	public void ApplyPoison(int damage, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Poison", damage, timer, isInfinite, Buff.AbilityBuff.Poison, Buff.BuffQuality.Standard, SkillType.Health));
	}

	public void RemovePoison()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Poison");
	}

	public void ApplyLuck(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Luck", 0, timer, isInfinite, Buff.AbilityBuff.Luck, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyRested(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Rested", 0, timer, isInfinite, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyRegenBuff(int buffValue, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Regen", buffValue, timer, isInfinite, Buff.AbilityBuff.Regen, Buff.BuffQuality.Standard, SkillType.Health));
	}

	public void ApplyCastBuff(int buffValue, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Cast", buffValue, timer, isInfinite, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.Casting));
	}

	public void ApplyDefenceBuff(int buffValue, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Defence", buffValue, timer, isInfinite, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.Defence));
	}

	public void RemoveLuck()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Luck");
	}

	public void ApplyRegenHeal(int healing, float timer)
	{
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.ChangeHealth(healing, false);
		}
		Apply(MakeBuff("RegenHeal", healing, timer, false, Buff.AbilityBuff.Regen, Buff.BuffQuality.Standard, SkillType.Health));
	}

	public void ApplyAllyBuff(int value, float timer)
	{
		Apply(MakeBuff("Ally", value, timer, false, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyPoisonedWeapons(int enemyDebuffDuration, float playerBuffDuration)
	{
		Apply(MakeBuff("PoisonedWeapons", enemyDebuffDuration, playerBuffDuration, false, Buff.AbilityBuff.PoisonedWeapons, Buff.BuffQuality.Standard, SkillType.Damage));
	}

	public void ApplyAgility(int amount, float timer)
	{
		Apply(MakeBuff("Agility", amount, timer, false, Buff.AbilityBuff.Agility_SpeedOnly, Buff.BuffQuality.Standard, SkillType.Agility));
	}

	public void ApplyAgility_SpeedOnly(int amount, float timer)
	{
		Apply(MakeBuff("Agility_SpeedOnly", amount, timer, false, Buff.AbilityBuff.Agility_SpeedOnly, Buff.BuffQuality.Standard, SkillType.Agility));
	}

	public void ApplyTruth(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Truth", 0, timer, isInfinite, Buff.AbilityBuff.RevealTruth, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyFade(float timer)
	{
		Apply(MakeBuff("Fade", 0, timer, false, Buff.AbilityBuff.Fade, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyDrunk(int amount, float timer)
	{
		Apply(MakeBuff("Drunk", amount, timer, false, Buff.AbilityBuff.Drunk, Buff.BuffQuality.Standard, SkillType.Charm));
	}

	public void RemoveTruth()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Truth");
	}

	internal string BuffContextTextRef(string buffID, bool isTitle)
	{
		// Контекстные тексты баффов — из DelusionTextFiles позже; пока id как есть.
		return buffID ?? "";
	}
}
