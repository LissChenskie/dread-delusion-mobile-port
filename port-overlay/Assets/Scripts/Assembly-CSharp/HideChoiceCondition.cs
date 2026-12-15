using System;

[Serializable]
public class HideChoiceCondition : IEquatable<HideChoiceCondition>
{
	public string FactKey;

	public string FactValue;

	[NodeEnum]
	public EFactValueCondition Condition;

	[NodeEnum]
	public EIfFactIsNull IfFactIsNull;

	public bool hideIfSelectedOnce;

	public bool IsNullCondition()
	{
		// Порт (batch44): условие пусто, если не задан ключ факта.
		return string.IsNullOrEmpty(FactKey);
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public bool Equals(HideChoiceCondition other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
