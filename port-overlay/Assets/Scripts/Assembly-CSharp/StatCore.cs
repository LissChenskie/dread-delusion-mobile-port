using System;
using UnityEngine;

[Serializable]
public class StatCore
{
	[SerializeField]
	private int baseValue;

	// Порт (batch46): кор-стат — база + инкременты (баффы кор-статов не хранятся).
	public StatCore(int startingValue)
	{
		baseValue = startingValue;
	}

	public void ResetStat()
	{
		baseValue = 1;
	}

	public int GetValue(bool useBuffs)
	{
		return baseValue;
	}

	public void IncreaseCoreStat()
	{
		baseValue++;
	}
}
