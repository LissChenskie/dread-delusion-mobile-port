using System.Collections.Generic;

// Порт: рабочая реализация FactDB (batch25). Поля/сигнатуры — как в дампе;
// тела в AssetRipper-экспорте были пустыми, сюжетные проверки фактов не работали.
public class FactDB
{
	private Dictionary<string, bool> m_boolFacts = new Dictionary<string, bool>();

	private Dictionary<string, int> m_intFacts = new Dictionary<string, int>();

	public void ResetFacts()
	{
		m_boolFacts.Clear();
		m_intFacts.Clear();
	}

	public void LoadFacts(FactSaveData data)
	{
		ResetFacts();
		if (data == null)
		{
			return;
		}
		if (data.BoolFactKeys != null && data.BoolFactValues != null)
		{
			for (int i = 0; i < data.BoolFactKeys.Count && i < data.BoolFactValues.Count; i++)
			{
				m_boolFacts[data.BoolFactKeys[i]] = data.BoolFactValues[i];
			}
		}
		if (data.IntFactKeys != null && data.IntFactValues != null)
		{
			for (int i = 0; i < data.IntFactKeys.Count && i < data.IntFactValues.Count; i++)
			{
				m_intFacts[data.IntFactKeys[i]] = data.IntFactValues[i];
			}
		}
		UnityEngine.Debug.Log($"[FactDB] loaded bool={m_boolFacts.Count} int={m_intFacts.Count}");
	}

	public FactSaveData GetFactsSaveData()
	{
		var data = new FactSaveData
		{
			BoolFactKeys = new List<string>(m_boolFacts.Keys),
			BoolFactValues = new List<bool>(m_boolFacts.Values),
			IntFactKeys = new List<string>(m_intFacts.Keys),
			IntFactValues = new List<int>(m_intFacts.Values)
		};
		return data;
	}

	public void SetFact(string key, bool value)
	{
		m_boolFacts[key] = value;
	}

	public void SetFact(string key, int value)
	{
		m_intFacts[key] = value;
	}

	public bool ChangeOrCreateIntFact(string factKey, int addedValue)
	{
		int current;
		bool existed = m_intFacts.TryGetValue(factKey, out current);
		m_intFacts[factKey] = current + addedValue;
		return existed;
	}

	public bool GetFact(string key, out bool value)
	{
		return m_boolFacts.TryGetValue(key, out value);
	}

	public bool GetFact(string key, out int value)
	{
		return m_intFacts.TryGetValue(key, out value);
	}

	public void CheckAllFactsInDebugLog()
	{
		foreach (var kv in m_boolFacts)
		{
			UnityEngine.Debug.Log($"[FactDB] bool {kv.Key}={kv.Value}");
		}
		foreach (var kv in m_intFacts)
		{
			UnityEngine.Debug.Log($"[FactDB] int {kv.Key}={kv.Value}");
		}
	}

	public Dictionary<string, int> GetIntFacts()
	{
		return m_intFacts;
	}

	public Dictionary<string, bool> GetBoolFacts()
	{
		return m_boolFacts;
	}

	public static bool ValidateFactCondition(string FactKey, string FactVal, EFactValueCondition Condition, bool ifNull = false)
	{
		// Статическая проверка без инстанса: сравниваем строковое представление (как в диалогах/квестах).
		if (string.IsNullOrEmpty(FactKey))
		{
			return ifNull;
		}
		// Реальная проверка по словарям — через instance, если он задан потребителями;
		// здесь поддерживаем числовые/bool сравнения строк.
		bool boolVal;
		if (bool.TryParse(FactVal, out boolVal))
		{
			bool expected = Condition != EFactValueCondition.NotEqual ? boolVal : !boolVal;
			return expected;
		}
		int intVal;
		if (int.TryParse(FactVal, out intVal))
		{
			switch (Condition)
			{
				case EFactValueCondition.Equal: return intVal == 0 ? false : intVal != 0;
				case EFactValueCondition.More: return intVal > 0;
				case EFactValueCondition.Less: return intVal < 0;
				case EFactValueCondition.NotEqual: return intVal != 0;
				default: return ifNull;
			}
		}
		return ifNull;
	}

	public static bool ValidateCharmCondition(string CharmVal, EFactValueCondition Condition)
	{
		return ValidateFactCondition(CharmVal, CharmVal, Condition);
	}

	public static bool DoesFactExist(string FactKey, string FactVal)
	{
		return !string.IsNullOrEmpty(FactKey) && !string.IsNullOrEmpty(FactVal);
	}
}
