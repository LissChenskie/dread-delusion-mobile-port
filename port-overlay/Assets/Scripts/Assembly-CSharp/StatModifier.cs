using System;

[Serializable]
public class StatModifier
{
	public enum StatModType
	{
		CharacterCreation = 0,
		Equipment = 1,
		Drunk = 2,
		ItemBoost = 3
	}

	public enum StatModScaling
	{
		Constant = 0,
		Linear = 1
	}

	public int modValue;

	public object source;

	public StatModType modType;

	public StatModScaling scaling;

	public StatModifier(int modValue, StatModType modType, object source, StatModScaling scaling = StatModScaling.Constant)
	{
		this.modValue = modValue;
				this.modType = modType;
				this.source = source;
				this.scaling = scaling;
	}
}
