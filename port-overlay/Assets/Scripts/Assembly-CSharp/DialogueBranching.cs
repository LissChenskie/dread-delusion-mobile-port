using System;

[Serializable]
public class DialogueBranching : IEquatable<DialogueBranching>
{
	public bool CheckCharm;

	public string FactKey;

	public string FactValue;

	public string CharmValue;

	[NodeEnum]
	public EFactValueCondition Condition;

	public string NodeIfTrue;

	public string NodeIfFalse;

	public DialogueBranching()
	{
		
	}

	public DialogueBranching(DialogueBranching copyFrom)
	{
		if (copyFrom != null)
				{
					CheckCharm = copyFrom.CheckCharm;
					FactKey = copyFrom.FactKey;
					FactValue = copyFrom.FactValue;
					CharmValue = copyFrom.CharmValue;
					Condition = copyFrom.Condition;
					NodeIfTrue = copyFrom.NodeIfTrue;
					NodeIfFalse = copyFrom.NodeIfFalse;
				}
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as DialogueBranching);
	}

	public bool Equals(DialogueBranching other)
	{
		if (other == null)
				{
					return false;
				}
				return CheckCharm == other.CheckCharm
					&& FactKey == other.FactKey
					&& FactValue == other.FactValue
					&& CharmValue == other.CharmValue
					&& Condition == other.Condition
					&& NodeIfTrue == other.NodeIfTrue
					&& NodeIfFalse == other.NodeIfFalse;
	}

	public override int GetHashCode()
	{
		unchecked
				{
					int hash = 17;
					hash = hash * 31 + CheckCharm.GetHashCode();
					hash = hash * 31 + (FactKey != null ? FactKey.GetHashCode() : 0);
					hash = hash * 31 + (FactValue != null ? FactValue.GetHashCode() : 0);
					hash = hash * 31 + (CharmValue != null ? CharmValue.GetHashCode() : 0);
					hash = hash * 31 + Condition.GetHashCode();
					hash = hash * 31 + (NodeIfTrue != null ? NodeIfTrue.GetHashCode() : 0);
					hash = hash * 31 + (NodeIfFalse != null ? NodeIfFalse.GetHashCode() : 0);
					return hash;
				}
	}
}
