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
	Text = "";
	ExtendedText = new List<string>();
	FactKey = "";
	FactValue = "";
	}

	public FactBasedConditionText(FactBasedConditionText copyFrom)
	{
	Text = "";
	ExtendedText = new List<string>();
	FactKey = "";
	FactValue = "";
	if (copyFrom != null)
	{
		Text = copyFrom.Text;
		ExtendedText.Clear();
		for (int i = 0; i < copyFrom.ExtendedText.Count; i++)
		{
			ExtendedText.Add(copyFrom.ExtendedText[i]);
		}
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
