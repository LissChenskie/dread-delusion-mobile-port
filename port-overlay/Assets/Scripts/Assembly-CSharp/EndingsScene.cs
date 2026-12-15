using UnityEngine;

public class EndingsScene : MonoBehaviour
{
	public NPCBase conversationToTrigger;

	private bool hasBeenTriggered;

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += CheckEndingsReady;
				}
				CheckEndingsReady();
	}

	private void OnDisable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= CheckEndingsReady;
				}
	}

	public void CheckEndingsReady()
	{
		if (hasBeenTriggered)
				{
					return;
				}
				string[] readyFacts = { "endgameReady", "finaleReady", "readyForEndings", "endingsReady" };
				foreach (var fact in readyFacts)
				{
					if (CheckFactTrue(fact))
					{
						TriggerEndings();
						return;
					}
				}
	}

	private bool CheckFactTrue(string factID)
	{
		if (string.IsNullOrEmpty(factID))
				{
					return false;
				}
				var save = DelusionSave.Instance;
				bool value = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(factID, out value);
				}
				return value;
	}

	public void CalculateKarma()
	{
		var save = DelusionSave.Instance;
				int karma = 0;
				float karmaFloat = 0f;
				if (save != null && save.Facts != null)
				{
					if (save.Facts.GetFact("karma", out int karmaInt))
					{
						karma = karmaInt;
					}
					else if (save.Facts.GetFact("karma", out karmaFloat))
					{
						karma = Mathf.RoundToInt(karmaFloat);
					}
				}
				var ds = DelusionStats.Instance;
				if (ds != null)
				{
					foreach (var faction in System.Enum.GetValues(typeof(Factions)))
					{
						var rep = ds.CheckFactionRepAsInt((Factions)faction);
						karma += rep;
					}
				}
				UnityEngine.Debug.Log($"[EndingsScene] karma={karma}");
				if (save != null && save.Facts != null)
				{
					save.Facts.SetFact("finalKarma", karma);
					save.TriggerFactEvent();
				}
	}

	public void TriggerEndings()
	{
		if (hasBeenTriggered)
				{
					return;
				}
				hasBeenTriggered = true;
				CalculateKarma();
				if (conversationToTrigger != null)
				{
					conversationToTrigger.StartTalking();
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[EndingsScene] '{name}': no ending conversation assigned");
				}
	}
}
