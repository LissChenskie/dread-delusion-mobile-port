using UnityEngine;

public class TransitAcademyPortal : MonoBehaviour, ISaveable
{
	[HideInInspector]
	public Animator portalAnim;

	public BoxCollider proximityTrig;

	public GameObject[] inactive_objs;

	public GameObject[] active_objs;

	public AudioSource activateAudio;

	public Transform spawnPointTransform;

	public AcademyPortalType academyPortalType;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch82): транзитный портал академии — активация по квесту/факту, точка спавна для телепорта.
	private bool m_activePortal;

	private void Start()
	{
		InitialSetup();
	}

	private void OnEnable()
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		SetActiveObjects();
	}

	public Transform ReturnSpawnPoint()
	{
		return m_activePortal ? spawnPointTransform : null;
	}

	private void InactiveUse()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "PORTAL_INACTIVE", false);
		}
		UnityEngine.Debug.Log($"[TransitAcademyPortal] '{name}' inactive (type={academyPortalType})");
	}

	private bool CheckPlayerHasKey()
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return false;
		}
		bool access;
		return save.Facts.GetFact("academyAccess", out access) && access;
	}

	private void InitialSetup()
	{
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		if (saveData.IsActive())
		{
			m_activePortal = true;
		}
		SetActiveObjects();
	}

	private void SetActiveObjects()
	{
		bool active = m_activePortal || (saveData != null && saveData.IsActive());
		ToggleGameobjects(active_objs, active);
		ToggleGameobjects(inactive_objs, !active);
	}

	private bool CheckPortal(string portalString)
	{
		return string.Equals(portalString, academyPortalType.ToString(), System.StringComparison.OrdinalIgnoreCase);
	}

	private void CheckQuest()
	{
		var tasks = DelusionTasks.Instance;
		if (tasks == null)
		{
			return;
		}
		var task = tasks.GetPlayerTask("academy");
		if (task != null && task.activeStage != null)
		{
			ActivatePortal();
		}
	}

	private void ActivatePortal()
	{
		if (m_activePortal)
		{
			return;
		}
		m_activePortal = true;
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		saveData.ToggleActivate(true);
		SetActiveObjects();
		if (portalAnim != null && portalAnim.runtimeAnimatorController != null)
		{
			foreach (var p in portalAnim.parameters)
			{
				if (p.name == "Activate" && p.type == AnimatorControllerParameterType.Trigger)
				{
					portalAnim.SetTrigger("Activate");
					break;
				}
			}
		}
		if (activateAudio != null)
		{
			activateAudio.Play();
		}
		UnityEngine.Debug.Log($"[TransitAcademyPortal] '{name}' activated type={academyPortalType}");
	}

	private void ToggleGameobjects(GameObject[] array, bool isEnabled)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null) go.SetActive(isEnabled);
		}
	}

	public void PlayerEnter()
	{
		CheckQuest();
		if (!m_activePortal)
		{
			if (CheckPlayerHasKey())
			{
				ActivatePortal();
			}
			else
			{
				InactiveUse();
			}
			return;
		}
		if (portalAnim != null && portalAnim.runtimeAnimatorController != null)
		{
			foreach (var p in portalAnim.parameters)
			{
				if (p.name == "PlayerNear" && p.type == AnimatorControllerParameterType.Trigger)
				{
					portalAnim.SetTrigger("PlayerNear");
					break;
				}
			}
		}
	}

	public void PlayerExit()
	{
		if (portalAnim != null && portalAnim.runtimeAnimatorController != null)
		{
			foreach (var p in portalAnim.parameters)
			{
				if (p.name == "PlayerFar" && p.type == AnimatorControllerParameterType.Trigger)
				{
					portalAnim.SetTrigger("PlayerFar");
					break;
				}
			}
		}
	}

	object ISaveable.CaptureState()
	{
	if (saveData != null && saveData.CheckDefaultChanged()) return saveData;
	var mgr = DelusionManager.Instance;
	if (mgr != null && mgr.debugMode) UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive()) portalAnim.Play("portal_closedIdle");
	SetActiveObjects();
	}
}
