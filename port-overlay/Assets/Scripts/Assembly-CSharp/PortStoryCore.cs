using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

// Порт: чистая логика сюжета БЕЗ зависимостей от Unity (покрыта тестами: port-overlay/ci/StoryCoreTests).
// Здесь: ключи локализации диалогов, разбор таблиц, форматирование текста, сравнение фактов,
// разбор параметров действий диалога. Unity-обвязка — в PortStory.cs.
public static class PortStoryCore
{
	public enum FactKind
	{
		None = 0,
		Bool = 1,
		Int = 2
	}

	// Префикс ключа "<префикс><id>" -> путь TextAsset в Resources (без расширения).
	// Соответствие выведено по реальным данным: покрытие id узлов диалогов 94.8-100% по каждому префиксу.
	public static readonly Dictionary<string, string> TablePaths = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		{ "cwk", "delusion_dialogue/Dialogue_Clockwork" },
		{ "MainQD", "delusion_dialogue/Dialogue_MainQuest" },
		{ "ArtifactQ", "delusion_dialogue/ArtifactQuestDialogue" },
		{ "FactionD", "delusion_dialogue/FactionDialogue" },
		{ "endMine", "delusion_dialogue/Dialogue_Endless_Mines" },
		{ "EndQD", "delusion_dialogue/Dialogue_GameEndings" },
		{ "shops", "delusion_dialogue/shopsHallowDialogue" },
		{ "CharQD", "delusion_dialogue/Dialogue_CharacterQuests" },
		{ "HighCD", "delusion_dialogue/Dialogue_HighConfessor" },
		{ "DebugD", "delusion_dialogue/DebugDialogue" },
		{ "PwyllD", "delusion_dialogue/Dialogue_Pwyll" },
		{ "endQD", "delusion_dialogue/Dialogue_Endless" },
		{ "HallowQD", "delusion_dialogue/HallowQuestDialogue" },
		{ "AcademyD", "delusion_dialogue/AcademyDialogue" },
		{ "objD", "delusion_dialogue/ObjectDialogue" },
		{ "godQD", "delusion_dialogue/Dialogue_GodHunt" },
		{ "isle", "delusion_dialogue/Dialogue_Isles" },
		{ "Gildernstern", "delusion_dialogue/HallowNPC_Test" }
	};

	// "<cwk><Reza20>" -> prefix="cwk", id="Reza20". Обычный текст и "<<повествование>>" ключами не считаются.
	public static bool TryParseKey(string raw, out string prefix, out string id)
	{
		prefix = null;
		id = null;
		if (string.IsNullOrEmpty(raw))
		{
			return false;
		}
		string s = raw.Trim();
		if (s.Length < 5 || s[0] != '<' || s[s.Length - 1] != '>')
		{
			return false;
		}
		int close1 = s.IndexOf('>');
		if (close1 < 2 || close1 + 1 >= s.Length || s[close1 + 1] != '<')
		{
			return false;
		}
		string p = s.Substring(1, close1 - 1);
		string i = s.Substring(close1 + 2, s.Length - close1 - 3);
		if (p.Length == 0 || i.Length == 0 || p.IndexOf('<') >= 0 || i.IndexOf('<') >= 0 || i.IndexOf('>') >= 0)
		{
			return false;
		}
		prefix = p;
		id = i;
		return true;
	}

	// Таблица: строки "ID|English|French|...". Заголовки ("NPC Name:|...", "ID|English|...", пустые) пропускаются.
	// Возвращается только английская колонка; при дубликатах id остаётся первое значение.
	public static Dictionary<string, string> ParseTable(string text)
	{
		var result = new Dictionary<string, string>(StringComparer.Ordinal);
		if (string.IsNullOrEmpty(text))
		{
			return result;
		}
		string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		for (int n = 0; n < lines.Length; n++)
		{
			string line = lines[n];
			if (line.Length == 0)
			{
				continue;
			}
			int bar = line.IndexOf('|');
			if (bar <= 0)
			{
				continue;
			}
			string id = line.Substring(0, bar).Trim();
			if (id.Length == 0 || id == "ID" || id.EndsWith(":", StringComparison.Ordinal))
			{
				continue;
			}
			string rest = line.Substring(bar + 1);
			int bar2 = rest.IndexOf('|');
			string english = bar2 >= 0 ? rest.Substring(0, bar2) : rest;
			if (!result.ContainsKey(id))
			{
				result[id] = english;
			}
		}
		return result;
	}

	private static readonly Regex Narration = new Regex("<<(.+?)>>", RegexOptions.Singleline);

	private static readonly Regex StageDirection = new Regex("<([A-Z][^<>\\n]{1,60})>");

	private static readonly Regex Highlight = new Regex("\\[\\[(.+?)\\]\\]");

	// Разметка текстов оригинала -> TMP rich text:
	//   "##" -> абзац, "<<повествование>>" и "<He sighs.>" -> курсив, "[[термин]]" -> выделенный цвет.
	public static string FormatText(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return "";
		}
		string t = s.Replace("##", "\n\n");
		t = Narration.Replace(t, "<i>$1</i>");
		t = StageDirection.Replace(t, "<i>$1</i>");
		t = Highlight.Replace(t, "<color=#E8C872>$1</color>");
		return t.Trim();
	}

	public static bool TryParseBoolish(string v, out bool b)
	{
		b = false;
		if (v == null)
		{
			return false;
		}
		string t = v.Trim().Trim('\'', '"');
		if (string.Equals(t, "true", StringComparison.OrdinalIgnoreCase))
		{
			b = true;
			return true;
		}
		if (string.Equals(t, "false", StringComparison.OrdinalIgnoreCase))
		{
			b = false;
			return true;
		}
		return false;
	}

	public static bool TryParseInt(string v, out int i)
	{
		i = 0;
		if (v == null)
		{
			return false;
		}
		return int.TryParse(v.Trim().Trim('\'', '"'), NumberStyles.Integer, CultureInfo.InvariantCulture, out i);
	}

	// cond: 0 Equal, 1 More, 2 Less, 3 NotEqual (EFactValueCondition).
	public static bool CompareInt(int actual, int expected, int cond)
	{
		switch (cond)
		{
			case 0:
				return actual == expected;
			case 1:
				return actual > expected;
			case 2:
				return actual < expected;
			case 3:
				return actual != expected;
			default:
				return false;
		}
	}

	// Проверка условия по факту. kind == None (факта нет) -> ifNull.
	// Пустое ожидаемое значение для bool-факта трактуется как "true".
	public static bool Evaluate(FactKind kind, bool boolValue, int intValue, string expected, int cond, bool ifNull)
	{
		if (kind == FactKind.None)
		{
			return ifNull;
		}
		bool eb;
		int ei;
		if (kind == FactKind.Bool)
		{
			int actual = boolValue ? 1 : 0;
			if (string.IsNullOrWhiteSpace(expected))
			{
				return CompareInt(actual, 1, cond);
			}
			if (TryParseBoolish(expected, out eb))
			{
				return CompareInt(actual, eb ? 1 : 0, cond);
			}
			if (TryParseInt(expected, out ei))
			{
				return CompareInt(actual, ei, cond);
			}
			return false;
		}
		if (string.IsNullOrWhiteSpace(expected))
		{
			return CompareInt(intValue, 1, cond);
		}
		if (TryParseInt(expected, out ei))
		{
			return CompareInt(intValue, ei, cond);
		}
		if (TryParseBoolish(expected, out eb))
		{
			return CompareInt(intValue, eb ? 1 : 0, cond);
		}
		return false;
	}

	// "cwkMadness,85" -> id="cwkMadness", stage=85.
	public static bool TryParseTask(string param, out string id, out int stage)
	{
		id = null;
		stage = 0;
		if (string.IsNullOrEmpty(param))
		{
			return false;
		}
		int comma = param.IndexOf(',');
		if (comma <= 0)
		{
			return false;
		}
		string a = param.Substring(0, comma).Trim().Trim('\'', '"');
		string b = param.Substring(comma + 1).Trim();
		if (a.Length == 0 || !TryParseInt(b, out stage))
		{
			return false;
		}
		id = a;
		return true;
	}

	// Значение для SetFact-действия: bool ("true"/"false"), число или пусто (= true).
	public static FactKind ParseFactValue(string param, out bool b, out int i)
	{
		b = true;
		i = 0;
		if (string.IsNullOrWhiteSpace(param))
		{
			return FactKind.Bool;
		}
		if (TryParseBoolish(param, out b))
		{
			return FactKind.Bool;
		}
		if (TryParseInt(param, out i))
		{
			return FactKind.Int;
		}
		return FactKind.None;
	}

	// Новая стадия задачи не должна откатывать уже достигнутую (если нет явного разрешения).
	public static bool ShouldAdvanceTask(bool exists, int current, int newStage, bool ignoreHierarchy)
	{
		return ignoreHierarchy || !exists || newStage > current;
	}
}
