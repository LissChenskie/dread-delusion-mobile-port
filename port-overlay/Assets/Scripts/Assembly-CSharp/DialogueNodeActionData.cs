using System;

[Serializable]
public class DialogueNodeActionData : IEquatable<DialogueNodeActionData>
{
	[NodeEnum]
	public EDialogueActionType Type;

	public string Name;

	public string Param;

	public DialogueNodeActionData()
	{
		Name = "";
		Param = "";
	}

	public DialogueNodeActionData(DialogueNodeActionData copyFrom)
	{
		if (copyFrom != null)
				{
					Type = copyFrom.Type;
					Name = copyFrom.Name;
					Param = copyFrom.Param;
				}
	}

	public bool Equals(DialogueNodeActionData other)
	{
		if (other == null)
				{
					return false;
				}
				return Type == other.Type && Name == other.Name && Param == other.Param;
	}

	public override int GetHashCode()
	{
		unchecked
				{
					int hash = 17;
					hash = hash * 31 + Type.GetHashCode();
					hash = hash * 31 + (Name != null ? Name.GetHashCode() : 0);
					hash = hash * 31 + (Param != null ? Param.GetHashCode() : 0);
					return hash;
				}
	}
}
