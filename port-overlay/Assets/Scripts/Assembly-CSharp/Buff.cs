using System;

[Serializable]
public class Buff
{
	public enum AbilityBuff
	{
		None = 0,
		Regen = 1,
		Fade = 2,
		Poison = 3,
		PoisonedWeapons = 4,
		Fatigue = 5,
		Curse = 6,
		RevealTruth = 7,
		Luck = 8,
		Drunk = 9,
		RegenPotion = 10,
		Agility_SpeedOnly = 11
	}

	public enum BuffQuality
	{
		Weak = 0,
		Standard = 1,
		Fine = 2
	}

	public string buffName;

	public string buffSpriteID;

	public int buffValue;

	public float buffMaxCountdown;

	public float buffCountdown;

	public bool infiniteTimer;

	public bool canBeDispelled;

	public bool canStack;

	public AbilityBuff abilityBuff;

	public BuffQuality buffQuality;

	public SkillType statType;

	public Buff(string buffName, string buffSpriteID, int buffValue, float maxCountdown, bool infiniteTimer, AbilityBuff abBuff, BuffQuality buffQuality, SkillType statType, bool canBeDispelled, bool canStack)
	{
		this.buffName = buffName;
				this.buffSpriteID = buffSpriteID;
				this.buffValue = buffValue;
				buffMaxCountdown = maxCountdown;
				buffCountdown = maxCountdown;
				this.infiniteTimer = infiniteTimer;
				abilityBuff = abBuff;
				this.buffQuality = buffQuality;
				this.statType = statType;
				this.canBeDispelled = canBeDispelled;
				this.canStack = canStack;
	}
}
