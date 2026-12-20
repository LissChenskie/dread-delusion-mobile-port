using System;
using System.Collections.Generic;

// Самодостаточные тесты чистой логики сюжета (без xunit/NuGet): код возврата != 0 при любой ошибке.
public static class Program
{
	private static int failures;

	private static void Check(bool cond, string name)
	{
		if (!cond)
		{
			failures++;
			Console.WriteLine("FAIL: " + name);
		}
	}

	private static void Eq<T>(T expected, T actual, string name)
	{
		if (!EqualityComparer<T>.Default.Equals(expected, actual))
		{
			failures++;
			Console.WriteLine("FAIL: " + name + " expected=<" + expected + "> actual=<" + actual + ">");
		}
	}

	public static int Main()
	{
		string p, i;
		// --- ключи
		Check(PortStoryCore.TryParseKey("<cwk><Reza20>", out p, out i) && p == "cwk" && i == "Reza20", "key basic");
		Check(PortStoryCore.TryParseKey("  <MainQD><UnderVela14> ", out p, out i) && p == "MainQD" && i == "UnderVela14", "key trimmed");
		Check(!PortStoryCore.TryParseKey("<<Say nothing.>>", out p, out i), "narration is not a key");
		Check(!PortStoryCore.TryParseKey("Hello there", out p, out i), "plain text is not a key");
		Check(!PortStoryCore.TryParseKey("<cwk>", out p, out i), "prefix only");
		Check(!PortStoryCore.TryParseKey("<cwk><>", out p, out i), "empty id");
		Check(!PortStoryCore.TryParseKey("", out p, out i) && !PortStoryCore.TryParseKey(null, out p, out i), "empty/null");
		// --- таблицы
		string table = "NPC Name:|Endless||||\r\nID|English|French|German\r\np1|Goodbye.||||\r\nm24|A guest? ##<<He sniffs.>> Welcome.|Bienvenue||\r\n\r\ndup|first||\r\ndup|second||\r\n|nobody||\r\n";
		var t = PortStoryCore.ParseTable(table);
		Eq(3, t.Count, "table count");
		Eq("Goodbye.", t["p1"], "table p1");
		Eq("A guest? ##<<He sniffs.>> Welcome.", t["m24"], "table m24 english only");
		Eq("first", t["dup"], "table duplicate keeps first");
		Check(!t.ContainsKey("ID") && !t.ContainsKey("NPC Name:"), "table headers skipped");
		Eq(0, PortStoryCore.ParseTable(null).Count, "table null");
		// --- форматирование
		Eq("A<i>b</i>c", PortStoryCore.FormatText("A<<b>>c"), "narration italic");
		Eq("<i>She sighs.</i> Hi", PortStoryCore.FormatText("<She sighs.> Hi"), "stage direction italic");
		Eq("one\n\ntwo", PortStoryCore.FormatText("one##two"), "paragraph break");
		Eq("see <color=#E8C872>ALAS</color> now", PortStoryCore.FormatText("see [[ALAS]] now"), "highlight");
		Eq("<b>bold</b>", PortStoryCore.FormatText("<b>bold</b>"), "tmp tags untouched");
		Eq("", PortStoryCore.FormatText(null), "format null");
		// --- сравнение фактов
		var B = PortStoryCore.FactKind.Bool; var I = PortStoryCore.FactKind.Int; var N = PortStoryCore.FactKind.None;
		Check(PortStoryCore.Evaluate(B, true, 0, "true", 0, false), "bool true==true");
		Check(!PortStoryCore.Evaluate(B, false, 0, "true", 0, false), "bool false!=true");
		Check(PortStoryCore.Evaluate(B, false, 0, "true", 3, false), "bool NotEqual");
		Check(PortStoryCore.Evaluate(B, true, 0, "", 0, false), "bool empty expected means true");
		Check(PortStoryCore.Evaluate(N, false, 0, "true", 0, true), "missing fact -> ifNull true");
		Check(!PortStoryCore.Evaluate(N, false, 0, "true", 0, false), "missing fact -> ifNull false");
		Check(PortStoryCore.Evaluate(I, false, 5, "3", 1, false), "int More");
		Check(!PortStoryCore.Evaluate(I, false, 3, "3", 1, false), "int More strict");
		Check(PortStoryCore.Evaluate(I, false, 2, "3", 2, false), "int Less");
		Check(PortStoryCore.Evaluate(I, false, 85, "85", 0, false), "int Equal");
		Check(PortStoryCore.Evaluate(I, false, 4, "85", 3, false), "int NotEqual");
		Check(PortStoryCore.Evaluate(I, false, 1, "true", 0, false), "int vs bool-string");
		Check(!PortStoryCore.Evaluate(I, false, 1, "banana", 0, false), "garbage value -> false");
		// --- задачи
		int st;
		Check(PortStoryCore.TryParseTask("cwkMadness,85", out p, out st) && p == "cwkMadness" && st == 85, "task parse");
		Check(PortStoryCore.TryParseTask(" castle , 50 ", out p, out st) && p == "castle" && st == 50, "task parse spaces");
		Check(!PortStoryCore.TryParseTask("justid", out p, out st), "task without stage");
		Check(!PortStoryCore.TryParseTask(",5", out p, out st), "task without id");
		Check(PortStoryCore.ShouldAdvanceTask(false, 0, 10, false), "advance new task");
		Check(PortStoryCore.ShouldAdvanceTask(true, 10, 20, false), "advance forward");
		Check(!PortStoryCore.ShouldAdvanceTask(true, 20, 10, false), "never roll back");
		Check(PortStoryCore.ShouldAdvanceTask(true, 20, 10, true), "rollback when ignoring hierarchy");
		// --- значения SetFact
		bool b; int n;
		Eq(PortStoryCore.FactKind.Bool, PortStoryCore.ParseFactValue("true", out b, out n), "factvalue true kind"); Check(b, "factvalue true");
		Eq(PortStoryCore.FactKind.Bool, PortStoryCore.ParseFactValue("False", out b, out n), "factvalue False kind"); Check(!b, "factvalue False");
		Eq(PortStoryCore.FactKind.Int, PortStoryCore.ParseFactValue("42", out b, out n), "factvalue int kind"); Eq(42, n, "factvalue int");
		Eq(PortStoryCore.FactKind.Bool, PortStoryCore.ParseFactValue("", out b, out n), "factvalue empty = true"); Check(b, "factvalue empty true");
		Eq(PortStoryCore.FactKind.None, PortStoryCore.ParseFactValue("banana", out b, out n), "factvalue garbage");
		// --- карта префиксов
		Eq(18, PortStoryCore.TablePaths.Count, "18 table prefixes");
		Check(PortStoryCore.TablePaths["cwk"].EndsWith("Dialogue_Clockwork"), "cwk path");

		// --- ключи сохранений по слотам (PortSaveKeys)
		Eq("PortSaveFacts", PortSaveKeys.Compose("PortSaveFacts", 1), "slot 1 keeps legacy key (existing saves stay valid)");
		Eq("PortSaveFacts_S2", PortSaveKeys.Compose("PortSaveFacts", 2), "slot 2 suffix");
		Eq("PortSaveFacts_S3", PortSaveKeys.Compose("PortSaveFacts", 3), "slot 3 suffix");
		Eq("PortSaveFacts", PortSaveKeys.Compose("PortSaveFacts", 0), "slot 0 falls back to slot 1");
		Eq("PortSaveFacts", PortSaveKeys.Compose("PortSaveFacts", 99), "unknown slot falls back to slot 1");
		var seenKeys = new HashSet<string>();
		string[] bases = { "PortSaveFacts", "PortSaveFactsBak", "PortSaveInventory", "PortSaveTasks", "PortSaveableIds", "PortSaveable_chest1", "PortPlayerPosX", "PortPlayerPosY", "PortPlayerPosZ" };
		for (int s = PortSaveKeys.MinSlot; s <= PortSaveKeys.MaxSlot; s++)
		{
			foreach (string baseKey in bases)
			{
				Check(seenKeys.Add(PortSaveKeys.Compose(baseKey, s)), "slot key collision: " + baseKey + " slot " + s);
			}
		}
		Eq(bases.Length * 3, seenKeys.Count, "all slot keys distinct");

		if (failures == 0)
		{
			Console.WriteLine("StoryCore: all tests passed");
			return 0;
		}
		Console.WriteLine("StoryCore: " + failures + " failure(s)");
		return 1;
	}
}
