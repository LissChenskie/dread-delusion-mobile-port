using System;
using System.Collections.Generic;

[Serializable]
public class FactBasedConditionText : IEquatable<FactBasedConditionText>
{
	public string Text;

	public List<string> ExtendedText;

	public string FactKey;

	public string FactValue;

	[NodeEnum]
	public EFactValueCondition Condition;

	public FactBasedConditionText()
	{
		
	}

	public FactBasedConditionText(FactBasedConditionText copyFrom)
	{
		if (copyFrom != null)
				{
					Text = copyFrom.Text;
					ExtendedText = copyFrom.ExtendedText != null ? new List<string>(copyFrom.ExtendedText) : null;
					FactKey = copyFrom.FactKey;
					FactValue = copyFrom.FactValue;
					Condition = copyFrom.Condition;
				}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as FactBasedConditionText);
	}

	public bool Equals(FactBasedConditionText other)
	{
		if (other == null)
				{
					return false;
				}
				return Text == other.Text
					&& FactKey == other.FactKey
					&& FactValue == other.FactValue
					&& Condition == other.Condition;
	}

	public override int GetHashCode()
	{
		unchecked
				{
					int hash = 17;
					hash = hash * 31 + (Text != null ? Text.GetHashCode() : 0);
					hash = hash * 31 + (FactKey != null ? FactKey.GetHashCode() : 0);
					hash = hash * 31 + (FactValue != null ? FactValue.GetHashCode() : 0);
					hash = hash * 31 + Condition.GetHashCode();
					return hash;
				}
	}
}
