using System;
using System.Collections.Generic;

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
	var other = obj as HideChoiceCondition;
	if (other == null) return false;
	return Equals(other);
	}

	public bool Equals(HideChoiceCondition other)
	{
	if (other == null) return false;
	return FactKey == other.FactKey
		&& FactValue == other.FactValue
		&& Condition == other.Condition
		&& IfFactIsNull == other.IfFactIsNull
		&& hideIfSelectedOnce == other.hideIfSelectedOnce;
	}

	public override int GetHashCode()
	{
	unchecked
	{
		int hFactKey = EqualityComparer<object>.Default.GetHashCode(FactKey);
		int hFactValue = EqualityComparer<object>.Default.GetHashCode(FactValue);
		int hCondition = Condition.GetHashCode();
		int hIfFactIsNull = IfFactIsNull.GetHashCode();
		int hHide = hideIfSelectedOnce.GetHashCode();
		return hHide + unchecked((int)0xDF2A5F31) + (hFactValue * 0x325D7C39 - hIfFactIsNull * 0x5AAAAAD7 + hFactKey * 0x1724D221 - hCondition * 0x7C71BF6F);
	}
	}
}
