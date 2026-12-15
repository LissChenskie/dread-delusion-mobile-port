using UnityEngine;

[RequireComponent(typeof(SaveableObject))]
public class PlayerHouseTrophy : UsableBase, ISaveable
{
	public SaveData saveData;

	public GameObject[] noTrophyObj;

	public TrophyType[] trophies;

	public AudioClip switchingSFX;

	// Порт (batch83): трофейная стойка дома — цикл по разблокированным трофеям, условия по фактам/фракциям/карте/книгам.
	private int m_currentTrophy = -1;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		CheckDefaultData();
		CalculateTrophy();
	}

	private void OnEnable()
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		CheckDefaultData();
	}

	private void CheckDefaultData()
	{
		if (saveData != null && saveData.IsActive())
		{
			m_currentTrophy = saveData.ReturnInt();
		}
	}

	public override void PlayerUse()
	{
		TrySwitchNextTrophy();
	}

	private void TrySwitchNextTrophy()
	{
		SwitchToNextTrophy();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void SwitchToNextTrophy()
	{
		int next = GetNextTrophy();
		if (next < 0)
		{
			ActivateNullTrophy();
			return;
		}
		if (ActivateTrophy(next))
		{
			m_currentTrophy = next;
			if (saveData == null) saveData = new SaveData();
			saveData.ChangeValue(next);
			saveData.ToggleActivate(true);
			if (switchingSFX != null)
			{
				var audio = DelusionAudio.Instance;
				if (audio != null) audio.PlayAudio(switchingSFX);
			}
		}
		UnityEngine.Debug.Log($"[PlayerHouseTrophy] switched to trophy #{next}");
	}

	private void ActivateNullTrophy()
	{
		DisableAllTrophies();
		if (noTrophyObj != null)
		{
			foreach (var go in noTrophyObj)
			{
				if (go != null) go.SetActive(true);
			}
		}
		m_currentTrophy = -1;
	}

	private void CalculateTrophy()
	{
		if (m_currentTrophy >= 0 && ActivateTrophy(m_currentTrophy))
		{
			return;
		}
		int next = GetNextTrophy();
		if (next >= 0)
		{
			m_currentTrophy = next;
			ActivateTrophy(next);
		}
		else
		{
			ActivateNullTrophy();
		}
	}

	private bool CheckTrophyFact(string factToCheck, int factInt)
	{
		if (string.IsNullOrEmpty(factToCheck))
		{
			return false;
		}
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return false;
		}
		int value;
		bool boolValue;
		if (save.Facts.GetFact(factToCheck, out value))
		{
			return value > factInt;
		}
		if (save.Facts.GetFact(factToCheck, out boolValue))
		{
			return boolValue;
		}
		return false;
	}

	private bool CheckTrophyFaction(Factions factionToCheck)
	{
		var regions = DelusionRegions.Instance;
		if (regions == null)
		{
			return false;
		}
		var rep = regions.CheckFactionReputation(factionToCheck);
		return rep == FactionReputations.Friendly || rep == FactionReputations.Loved || rep == FactionReputations.Accepted;
	}

	private bool CheckTrophyMapLandmark(string mapLandmark)
	{
		if (string.IsNullOrEmpty(mapLandmark))
		{
			return false;
		}
		var ds = DelusionStats.Instance;
		return ds != null && ds.CheckMapList(mapLandmark);
	}

	private bool CheckBookRead(string bookString)
	{
		if (string.IsNullOrEmpty(bookString))
		{
			return false;
		}
		var ds = DelusionStats.Instance;
		return ds != null && ds.CheckBookList(bookString);
	}

	private void DisableAllTrophies()
	{
		if (trophies != null)
		{
			foreach (var trophy in trophies)
			{
				if (trophy == null || trophy.graphicObj == null)
				{
					continue;
				}
				foreach (var go in trophy.graphicObj)
				{
					if (go != null) go.SetActive(false);
				}
			}
		}
		if (noTrophyObj != null)
		{
			foreach (var go in noTrophyObj)
			{
				if (go != null) go.SetActive(false);
			}
		}
	}

	private bool ActivateTrophy(int trophyNum)
	{
		if (trophies == null || trophyNum < 0 || trophyNum >= trophies.Length)
		{
			return false;
		}
		var trophy = trophies[trophyNum];
		if (trophy == null || !trophy.unlocked)
		{
			return false;
		}
		DisableAllTrophies();
		if (trophy.graphicObj != null)
		{
			foreach (var go in trophy.graphicObj)
			{
				if (go != null) go.SetActive(true);
			}
		}
		return true;
	}

	private int CheckActiveTrophies()
	{
		int count = 0;
		if (trophies != null)
		{
			foreach (var trophy in trophies)
			{
				if (trophy != null && trophy.unlocked) count++;
			}
		}
		return count;
	}

	private bool CheckSingleTrophy(TrophyType trophy)
	{
		if (trophy == null)
		{
			return false;
		}
		if (CheckTrophyFact(trophy.factToCheck, trophy.factIntHigherThan))
		{
			return true;
		}
		if (CheckTrophyFaction(trophy.friendlyFaction))
		{
			return true;
		}
		if (CheckTrophyMapLandmark(trophy.mapLandmark))
		{
			return true;
		}
		if (CheckBookRead(trophy.bookRead))
		{
			return true;
		}
		return false;
	}

	private int GetNextTrophy()
	{
		if (trophies == null || trophies.Length == 0)
		{
			return -1;
		}
		for (int i = 0; i < trophies.Length; i++)
		{
			var trophy = trophies[i];
			if (trophy == null)
			{
				continue;
			}
			if (!trophy.unlocked)
			{
				trophy.unlocked = CheckSingleTrophy(trophy);
			}
			if (trophy.unlocked && i > m_currentTrophy)
			{
				return i;
			}
		}
		for (int i = 0; i < trophies.Length; i++)
		{
			if (trophies[i] != null && trophies[i].unlocked)
			{
				return i;
			}
		}
		return -1;
	}

	object ISaveable.CaptureState()
	{
	if (saveData == null) return null;
	if (saveData.CheckDefaultChanged()) return saveData;
	UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	CheckDefaultData();
	}
}
