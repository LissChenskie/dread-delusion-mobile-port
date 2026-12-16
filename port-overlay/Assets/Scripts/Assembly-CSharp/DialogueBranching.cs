using System;
using System.Collections.Generic;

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
	FactKey = "";
	FactValue = "";
	CharmValue = "";
	NodeIfTrue = "";
	NodeIfFalse = "";
	}

	public DialogueBranching(DialogueBranching copyFrom)
	{
	FactKey = "";
	FactValue = "";
	CharmValue = "";
	NodeIfTrue = "";
	NodeIfFalse = "";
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
		int hCheckCharm = CheckCharm.GetHashCode();
		int hFactKey = EqualityComparer<object>.Default.GetHashCode(FactKey);
		int hFactValue = EqualityComparer<object>.Default.GetHashCode(FactValue);
		int hCharmValue = EqualityComparer<object>.Default.GetHashCode(CharmValue);
		int hCondition = Condition.GetHashCode();
		int hNodeIfTrue = EqualityComparer<object>.Default.GetHashCode(NodeIfTrue);
		int hNodeIfFalse = EqualityComparer<object>.Default.GetHashCode(NodeIfFalse);
		return hNodeIfFalse + unchecked((int)0xC337044E) + (hFactKey * unchecked((int)0xF89F9C49) - hNodeIfTrue * 0x5AAAAAD7 + hCharmValue * 0x325D7C39 + hFactValue * 0x1724D221 - hCondition * 0x7C71BF6F - hCheckCharm * 0x3E4EBB4F);
	}
	}
}
