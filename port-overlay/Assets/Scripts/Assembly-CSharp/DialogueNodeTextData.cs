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
	}

	public DialogueNodeTextData(DialogueNodeTextData copyFrom)
	{
	}

	public bool Equals(DialogueNodeTextData other)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
