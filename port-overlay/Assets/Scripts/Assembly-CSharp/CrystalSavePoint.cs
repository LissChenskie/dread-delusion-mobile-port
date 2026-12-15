using UnityEngine;

public class CrystalSavePoint : UsableBase, ISaveable
{
	public Transform spawnPointTransform;

	public Animator crystalSaveAnim;

	public string crystalSaveID;

	public string airshipDockOverride;

	public SaveData saveData;

	// Порт (batch80): кристалл-сейв — активация сохраняет игру, ставит респавн и точку дома.
	public bool pointActive
	{
		get
		{
			return saveData != null && saveData.IsActive();
		}
		set
		{
			if (saveData == null)
			{
				saveData = new SaveData();
			}
			saveData.ToggleActivate(value);
			if (value)
			{
				SavePointChanged();
			}
			SetArmillarySphere();
		}
	}

	private bool m_subscribed;

	private void SubscribeDayNight()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && !m_subscribed)
		{
			dn.DayPassed += CheckForHomeSpell;
			m_subscribed = true;
		}
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		SetArmillarySphere();
		if (pointActive)
		{
			RegisterAsCurrentSavePoint(false);
		}
	}

	private void OnEnable()
	{
		SubscribeDayNight();
		SetArmillarySphere();
	}

	private void OnDestroy()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribed)
		{
			dn.DayPassed -= CheckForHomeSpell;
			m_subscribed = false;
		}
	}

	private void RegisterAsCurrentSavePoint(bool fromUse)
	{
		if (spawnPointTransform != null)
		{
			PortPositionStore.SaveAt(spawnPointTransform.position);
		}
		var ds = DelusionStats.Instance;
		if (ds != null && !string.IsNullOrEmpty(crystalSaveID))
		{
			ds.ChangeSavePoint(crystalSaveID);
		}
	}

	private void SavePointChanged()
	{
		RegisterAsCurrentSavePoint(true);
		if (crystalSaveAnim != null && crystalSaveAnim.runtimeAnimatorController != null)
		{
			foreach (var p in crystalSaveAnim.parameters)
			{
				if (p.name == "Activate" && p.type == AnimatorControllerParameterType.Trigger)
				{
					crystalSaveAnim.SetTrigger("Activate");
					break;
				}
			}
		}
		CheckForHomeSpell();
		UnityEngine.Debug.Log($"[CrystalSavePoint] save point '{crystalSaveID}' activated");
	}

	private void SetArmillarySphere()
	{
		var sphere = transform.Find("ArmillarySphere");
		if (sphere == null)
		{
			var all = GetComponentsInChildren<Transform>(true);
			foreach (var t in all)
			{
				if (t.name.IndexOf("Armillary", System.StringComparison.OrdinalIgnoreCase) >= 0)
				{
					sphere = t;
					break;
				}
			}
		}
		if (sphere != null)
		{
			sphere.gameObject.SetActive(pointActive);
		}
	}

	public override void PlayerUse()
	{
		OverrideActive(true);
		var ds = DelusionStats.Instance;
		if (ds != null)
		{
			ds.RestoreAllStats();
		}
		var save = DelusionSave.Instance;
		if (save != null)
		{
			save.Save();
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	public void OverrideActive(bool isActive)
	{
		pointActive = isActive;
	}

	private void CheckForHomeSpell()
	{
		if (!pointActive)
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			bool home;
			if (!save.Facts.GetFact("homeSpellUnlocked", out home) || !home)
			{
				save.Facts.SetFact("homeSpellUnlocked", true);
				save.TriggerFactEvent();
				UnityEngine.Debug.Log("[CrystalSavePoint] home spell unlocked");
			}
		}
	}

	object ISaveable.CaptureState()
	{
		return saveData;
	}

	void ISaveable.RestoreState(object state)
	{
		if (state is SaveData restored)
		{
			saveData = restored;
			SetArmillarySphere();
			if (pointActive)
			{
				RegisterAsCurrentSavePoint(false);
			}
		}
	}
}
