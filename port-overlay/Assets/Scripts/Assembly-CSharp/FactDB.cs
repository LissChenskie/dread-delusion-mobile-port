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
	// Оригинал (batch309, дизасм SetFact 0x3A4440): после записи словаря — DelusionSave.TriggerFactEvent().
	var save = DelusionSave.Instance;
	if (save != null) save.TriggerFactEvent();
	}

	public void SetFact(string key, int value)
	{
	m_intFacts[key] = value;
	// Оригинал (batch309, дизасм SetFact 0x3A46C0): после записи словаря — DelusionSave.TriggerFactEvent().
	var save = DelusionSave.Instance;
	if (save != null) save.TriggerFactEvent();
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

	private static bool CompareInts(int actual, int expected, EFactValueCondition condition)
	{
		switch (condition)
		{
			case EFactValueCondition.Equal: return actual == expected;
			case EFactValueCondition.More: return actual > expected;
			case EFactValueCondition.Less: return actual < expected;
			case EFactValueCondition.NotEqual: return actual != expected;
			default: return false;
		}
	}

	public static bool ValidateFactCondition(string FactKey, string FactVal, EFactValueCondition Condition, bool ifNull = false)
	{
		// Порт (batch44): настоящая проверка по живому FactDB (раньше сравнивалось строковое
		// представление FactVal само с собой — ветвления диалогов от фактов не работали).
		// ifNull возвращается, когда факт отсутствует в обеих словарях (или сейв ещё не создан).
		if (string.IsNullOrEmpty(FactKey))
		{
			return ifNull;
		}
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return ifNull;
		}
		bool expectedBool;
		if (bool.TryParse(FactVal, out expectedBool))
		{
			bool actualBool;
			if (save.Facts.GetFact(FactKey, out actualBool))
			{
				return CompareInts(actualBool ? 1 : 0, expectedBool ? 1 : 0, Condition);
			}
			int actualInt;
			if (save.Facts.GetFact(FactKey, out actualInt))
			{
				return CompareInts(actualInt, expectedBool ? 1 : 0, Condition);
			}
			return ifNull;
		}
		int expectedInt;
		if (int.TryParse(FactVal, out expectedInt))
		{
			int actualInt;
			if (save.Facts.GetFact(FactKey, out actualInt))
			{
				return CompareInts(actualInt, expectedInt, Condition);
			}
			bool actualBool;
			if (save.Facts.GetFact(FactKey, out actualBool))
			{
				return CompareInts(actualBool ? 1 : 0, expectedInt, Condition);
			}
			return ifNull;
		}
		return ifNull;
	}

	public static bool ValidateCharmCondition(string CharmVal, EFactValueCondition Condition)
	{
		// Порт (batch44): CharmValue в ветвлениях — числовой порог (19/29/44...).
		// Стат чарма живёт int-фактом "charm" (полноценный CharacterStats — отдельный батч).
		int threshold;
		if (!int.TryParse(CharmVal, out threshold))
		{
			return false;
		}
		var save = DelusionSave.Instance;
		int charm = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("charm", out charm);
		}
		return CompareInts(charm, threshold, Condition);
	}

	public static bool DoesFactExist(string FactKey, string FactVal)
	{
		if (string.IsNullOrEmpty(FactKey))
		{
			return false;
		}
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return false;
		}
		bool b;
		int i;
		return save.Facts.GetFact(FactKey, out b) || save.Facts.GetFact(FactKey, out i);
	}
}
