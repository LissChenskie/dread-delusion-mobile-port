using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Stat
{
	public enum ParentCoreStat
	{
		Strength = 0,
		Guile = 1,
		Wisdom = 2,
		Persona = 3
	}

	[SerializeField]
	private int baseValue;

	[SerializeField]
	private List<StatModifier> statModifiers;

	[SerializeField]
	private List<Buff> statBuffs;

	[SerializeField]
	private int coreStatMultiplier;

	public ParentCoreStat parentCoreStat;

	// Порт (batch46): значение = база + модификаторы (+ баффы в GetValue).
	public Stat(int startingValue, ParentCoreStat coreStat, int coreStatMult)
	{
		baseValue = startingValue;
		parentCoreStat = coreStat;
		coreStatMultiplier = coreStatMult;
		statModifiers = new List<StatModifier>();
		statBuffs = new List<Buff>();
	}

	public int GetValueNoBuffs()
	{
		int total = baseValue;
		if (statModifiers != null)
		{
			foreach (var mod in statModifiers)
			{
				if (mod != null)
				{
					total += mod.modValue;
				}
			}
		}
		return total;
	}

	public int GetValue()
	{
		int total = GetValueNoBuffs();
		if (statBuffs != null)
		{
			foreach (var buff in statBuffs)
			{
				if (buff != null)
				{
					total += buff.buffValue;
				}
			}
		}
		return total;
	}

	[SerializeField]
	private int GetCoreStat(bool useBuffs)
	{
		// Вклад кор-стата в оригинале добавлялся снаружи (RefreshStats); здесь база без модов/бафов.
		return useBuffs ? GetValue() : GetValueNoBuffs();
	}

	public void AddModifier(StatModifier modifier)
	{
		if (statModifiers == null)
		{
			statModifiers = new List<StatModifier>();
		}
		if (modifier != null && !statModifiers.Contains(modifier))
		{
			statModifiers.Add(modifier);
		}
	}

	public void AddBuff(Buff buff)
	{
		if (statBuffs == null)
		{
			statBuffs = new List<Buff>();
		}
		if (buff != null && !statBuffs.Contains(buff))
		{
			statBuffs.Add(buff);
		}
	}

	public void RemoveBuff(Buff buff)
	{
		if (statBuffs != null && buff != null)
		{
			statBuffs.Remove(buff);
		}
	}

	public void RemoveAllBuffs()
	{
		if (statBuffs != null)
		{
			statBuffs.Clear();
		}
	}

	public void RemoveModifier(StatModifier modifier)
	{
		if (statModifiers != null && modifier != null)
		{
			statModifiers.Remove(modifier);
		}
	}

	public bool RemoveAllModifiersFromSource(object thisSource)
	{
		if (statModifiers == null || thisSource == null)
		{
			return false;
		}
		bool removed = statModifiers.RemoveAll(mod => mod != null && (mod.source == thisSource || object.Equals(mod.source, thisSource))) > 0;
		return removed;
	}

	public void RemoveAllModsOfType(StatModifier.StatModType type)
	{
		if (statModifiers != null)
		{
			statModifiers.RemoveAll(mod => mod != null && mod.modType == type);
		}
	}
}
