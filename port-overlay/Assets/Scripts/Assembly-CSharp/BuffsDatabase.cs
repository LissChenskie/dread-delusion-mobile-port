using System.Collections.Generic;
// Порт (batch67): фабрика баффов BuffsDatabase — создаёт Buff и отдаёт в DelusionBuffs.AddBuff.
public class BuffsDatabase
{
	private static Buff MakeBuff(string buffName, string buffSpriteID, int value, float timer, bool isInfinite, Buff.AbilityBuff ability, Buff.BuffQuality quality, SkillType statType)
	{
		var buff = new Buff(buffName, buffSpriteID, value, timer, isInfinite, ability, quality, statType, true, false);
		buff.buffName = buffName;
		buff.buffSpriteID = buffSpriteID;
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
		Apply(MakeBuff("Skill_" + skillType, null, skillAmt, timer, timer <= 0f, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, skillType));
	}

	public void ApplyFatigue()
	{
		Apply(MakeBuff("Fatigue", "debuffFatigue", 0, 0f, true, Buff.AbilityBuff.Fatigue, Buff.BuffQuality.Standard, SkillType.None));
		var ds = DelusionStats.Instance;
		if (ds != null) ds.SetThresholdToHalfStam();
	}

	public void RemoveFatigue()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Fatigue");
	}

	public void ApplyCurse(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Curse", "debuffCurse", 0, timer, isInfinite, Buff.AbilityBuff.Curse, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void RemoveCurse()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Curse");
	}

	public void ApplyPoison(int damage, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Poison", null, damage, timer, isInfinite, Buff.AbilityBuff.Poison, Buff.BuffQuality.Standard, SkillType.Health));
	}

	public void RemovePoison()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Poison");
	}

	public void ApplyLuck(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Luck", null, 0, timer, isInfinite, Buff.AbilityBuff.Luck, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyRested(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Rested", null, 0, timer, isInfinite, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyRegenBuff(int buffValue, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Regen", null, buffValue, timer, isInfinite, Buff.AbilityBuff.Regen, Buff.BuffQuality.Standard, SkillType.Health));
	}

	public void ApplyCastBuff(int buffValue, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Cast", null, buffValue, timer, isInfinite, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.Casting));
	}

	public void ApplyDefenceBuff(int buffValue, float timer, bool isInfinite)
	{
		Apply(MakeBuff("Defence", null, buffValue, timer, isInfinite, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.Defence));
	}

	public void RemoveLuck()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Luck");
	}

	public void ApplyRegenHeal(int healing, float timer)
	{
		Apply(MakeBuff("RegenHeal", "smallHeal", healing, timer, false, Buff.AbilityBuff.Regen, Buff.BuffQuality.Standard, SkillType.Health));
	}

	public void ApplyAllyBuff(int value, float timer)
	{
		Apply(MakeBuff("Ally", null, value, timer, false, Buff.AbilityBuff.None, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyPoisonedWeapons(int enemyDebuffDuration, float playerBuffDuration)
	{
		Apply(MakeBuff("PoisonedWeapons", null, enemyDebuffDuration, playerBuffDuration, false, Buff.AbilityBuff.PoisonedWeapons, Buff.BuffQuality.Standard, SkillType.Damage));
	}

	public void ApplyAgility(int amount, float timer)
	{
		Apply(MakeBuff("Agility", null, amount, timer, false, Buff.AbilityBuff.Agility_SpeedOnly, Buff.BuffQuality.Standard, SkillType.Agility));
	}

	public void ApplyAgility_SpeedOnly(int amount, float timer)
	{
		Apply(MakeBuff("Agility_SpeedOnly", null, amount, timer, false, Buff.AbilityBuff.Agility_SpeedOnly, Buff.BuffQuality.Standard, SkillType.Agility));
	}

	public void ApplyTruth(float timer, bool isInfinite)
	{
		Apply(MakeBuff("Truth", null, 0, timer, isInfinite, Buff.AbilityBuff.RevealTruth, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyFade(float timer)
	{
		Apply(MakeBuff("Fade Spell", "smallFade", 0, timer, false, Buff.AbilityBuff.Fade, Buff.BuffQuality.Standard, SkillType.None));
	}

	public void ApplyDrunk(int amount, float timer)
	{
		Apply(MakeBuff("Drunk", "BuffDrunk", amount, timer, false, Buff.AbilityBuff.Drunk, Buff.BuffQuality.Standard, SkillType.Charm));
	}

	public void RemoveTruth()
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null) buffs.RemoveBuffByName("Truth");
	}

	// ISIL: id баффа -> ключ в generalData (заголовок: ключ + "_TITLE").
	private static readonly Dictionary<string, string> contextKeys = new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
	{
		{ "HEALTH", "BUFF_HEALTH" },
		{ "LORE", "BUFF_LORE" },
		{ "Poison", "DEBUFF_POISON" },
		{ "CHARM", "BUFF_CHARM" },
		{ "AGILITY", "BUFF_AGILITY" },
		{ "Speed Spell", "BUFF_SPEED" },
		{ "BARTER", "BUFF_BARTER" },
		{ "Drunk", "BUFF_DRUNK" },
		{ "RegenHeal", "BUFF_REGENHEAL" },
		{ "Fade Spell", "BUFF_FADE" },
		{ "Poisoned Weapons", "BUFF_POISONWPN" },
		{ "DEFENCE", "BUFF_DEFENCE" },
		{ "MANA", "BUFF_MANA" },
		{ "AllyBuff", "BUFF_ALLYBUFF" },
		{ "Luck", "BUFF_LUCK" },
		{ "Fatigue", "BUFF_FATIGUE" },
		{ "REGEN", "BUFF_REGEN" },
		{ "CastBuff", "BUFF_CASTBUFF" },
		{ "STAMINA", "BUFF_STAMINA" },
		{ "DefenceBuff", "BUFF_DEFBUFF" },
		{ "ATTACK", "BUFF_ATTACK" },
		{ "SPELLCAST", "BUFF_SPELLCAST" },
		{ "RegenBuff", "BUFF_REGENBUFF" },
		{ "LOCKPICK", "BUFF_LOCKPICK" },
		{ "Reveal Truth", "BUFF_TRUTH" },
		{ "Curse", "BUFF_CURSE" },
		{ "Cast", "BUFF_CASTBUFF" },
		{ "Ally", "BUFF_ALLYBUFF" },
		{ "PoisonedWeapons", "BUFF_POISONWPN" },
		{ "Truth", "BUFF_TRUTH" },
		{ "Agility_SpeedOnly", "BUFF_AGILITY" },
	};

	internal string BuffContextTextRef(string buffID, bool isTitle)
	{
		if (string.IsNullOrEmpty(buffID)) return "";
		string id = buffID.StartsWith("Skill_") ? buffID.Substring(6) : buffID;
		var texts = DelusionTextFiles.Instance;
		if (texts == null || !contextKeys.TryGetValue(id, out string textKey))
		{
			UnityEngine.Debug.LogWarning("Could not find contextual text for this buff ID: " + buffID);
			return buffID;
		}
		return texts.GetText(isTitle ? textKey + "_TITLE" : textKey);
	}
}
