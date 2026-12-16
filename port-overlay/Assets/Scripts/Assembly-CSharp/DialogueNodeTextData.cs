using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueNodeTextData : IEquatable<DialogueNodeTextData>
{
	public string Default;

	public List<string> ExtendedDefault;

	public List<FactBasedConditionText> FactBasedConditions;

	public HideChoiceCondition HideCondition;

	public AudioClip[] audioClips;

	public bool skipAfterAudio;

	// Порт (batch44): скрытие выбора по HideCondition (раньше всегда false — скрытые выборы показывались).
	// hideIfSelectedOnce пока не учитывается (нет реестра выбранных выборов).
	public bool IsHidden
	{
		get
		{
			if (HideCondition == null || HideCondition.IsNullCondition())
			{
				return false;
			}
			bool ifNull = HideCondition.IfFactIsNull == EIfFactIsNull.Hides;
			return FactDB.ValidateFactCondition(HideCondition.FactKey, HideCondition.FactValue, HideCondition.Condition, ifNull);
		}
	}

	public DialogueNodeTextData()
	{
	Default = "";
	ExtendedDefault = new List<string>();
	FactBasedConditions = new List<FactBasedConditionText>();
	HideCondition = new HideChoiceCondition();
	}

	public DialogueNodeTextData(DialogueNodeTextData copyFrom)
	{
	Default = "";
	ExtendedDefault = new List<string>();
	FactBasedConditions = new List<FactBasedConditionText>();
	HideCondition = new HideChoiceCondition();
	if (copyFrom != null)
	{
		Default = copyFrom.Default;
		ExtendedDefault.Clear();
		for (int i = 0; i < copyFrom.ExtendedDefault.Count; i++)
		{
			ExtendedDefault.Add(copyFrom.ExtendedDefault[i]);
		}
		FactBasedConditions.Clear();
		for (int i = 0; i < copyFrom.FactBasedConditions.Count; i++)
		{
			FactBasedConditions.Add(new FactBasedConditionText(copyFrom.FactBasedConditions[i]));
		}
		HideCondition.FactKey = copyFrom.HideCondition.FactKey;
		HideCondition.FactValue = copyFrom.HideCondition.FactValue;
		HideCondition.Condition = copyFrom.HideCondition.Condition;
		HideCondition.IfFactIsNull = copyFrom.HideCondition.IfFactIsNull;
	}
	}

	public bool Equals(DialogueNodeTextData other)
	{
	bool extendedEqual = ExtendedDefault.Count == other.ExtendedDefault.Count;
	if (extendedEqual)
	{
		for (int i = 0; i < ExtendedDefault.Count; i++)
		{
			if (!string.Equals(ExtendedDefault[i], other.ExtendedDefault[i]))
			{
				extendedEqual = false;
				break;
			}
		}
	}
	bool factEqual = FactBasedConditions.Count == other.FactBasedConditions.Count;
	if (factEqual)
	{
		for (int i = 0; i < FactBasedConditions.Count; i++)
		{
			if (!FactBasedConditions[i].Equals(other.FactBasedConditions[i]))
			{
				factEqual = false;
				break;
			}
		}
	}
	return extendedEqual && factEqual && Default == other.Default && HideCondition.Equals(other.HideCondition) && IsHidden == other.IsHidden;
	}

	public override int GetHashCode()
	{
	unchecked
	{
		int hDefault = EqualityComparer<object>.Default.GetHashCode(Default);
		int hExtended = EqualityComparer<object>.Default.GetHashCode(ExtendedDefault);
		int hFact = EqualityComparer<object>.Default.GetHashCode(FactBasedConditions);
		int hHide = EqualityComparer<object>.Default.GetHashCode(HideCondition);
		int hIsHidden = IsHidden.GetHashCode();
		return hIsHidden + unchecked((int)0x6782439E) + (hExtended * 0x325D7C39 - hHide * 0x5AAAAAD7 + hDefault * 0x1724D221 - hFact * 0x7C71BF6F);
	}
	}
}
