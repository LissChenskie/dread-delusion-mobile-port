using UnityEngine;

public class PortalMirror : UsableBase, ISaveable
{
	public enum PortalMirrorState
	{
		active = 0,
		needsActivating = 1,
		exitOnly = 2
	}

	[Header("Portal Stats")]
	public PortalMirror destinationPortal;

	public Transform spawnPoint;

	public Camera portalCam;

	public bool useFadeTransition;

	public bool useCamera;

	public PortalMirrorState portalMirrorState;

	[Header("Game Objects")]
	public GameObject[] nearObjects;

	public GameObject[] farObjects;

	public GameObject inactiveDoors;

	[HideInInspector]
	public SaveData saveData;

	// Порт (batch82): зеркальный портал — активация, телепорт к точке назначения, камера-портал.
	private bool m_pendingTeleport;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (saveData == null)
		{
			saveData = new SaveData();
		}
		DelusionManager.PlayerRepositionCompleted += DelusionManager_PlayerRepositionCompleted;
		if (saveData.IsActive())
		{
			portalMirrorState = PortalMirrorState.active;
		}
		RefreshVisuals();
	}

	public override void PlayerUse()
	{
		if (portalMirrorState == PortalMirrorState.needsActivating)
		{
			portalMirrorState = PortalMirrorState.active;
			if (saveData == null) saveData = new SaveData();
			saveData.ToggleActivate(true);
			ShowActivationMessage();
			RefreshVisuals();
			if (QuestObjectRef != null) QuestObjectRef.CallUsed();
			return;
		}
		if (destinationPortal != null)
		{
			destinationPortal.TeleportToThisPortal();
		}
		else
		{
			TeleportToThisPortal();
		}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void DelusionManager_PlayerRepositionCompleted()
	{
		if (!m_pendingTeleport)
		{
			return;
		}
		m_pendingTeleport = false;
		PlayerExit();
	}

	private void ShowActivationMessage()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "PORTAL_ACTIVATED", false);
		}
	}

	private void RefreshVisuals()
	{
		bool active = portalMirrorState == PortalMirrorState.active;
		if (inactiveDoors != null)
		{
			inactiveDoors.SetActive(!active);
		}
	}

	public void TeleportToThisPortal()
	{
		if (portalMirrorState == PortalMirrorState.needsActivating)
		{
			UnityEngine.Debug.LogWarning($"[PortalMirror] '{name}' needs activating first");
			return;
		}
		if (spawnPoint == null)
		{
			UnityEngine.Debug.LogWarning($"[PortalMirror] '{name}': no spawnPoint assigned");
			return;
		}
		m_pendingTeleport = true;
		var actions = DelusionPlayerActions.Instance;
		if (actions != null)
		{
			actions.PlayerTransitTeleport(spawnPoint, useFadeTransition, false);
		}
		else
		{
			var dm = DelusionManager.Instance;
			if (dm != null)
			{
				dm.RepositionPlayer(spawnPoint, false);
			}
		}
		CalculatePortal();
	}

	public void PlayerEnter()
	{
		if (nearObjects != null)
		{
			foreach (var go in nearObjects)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (farObjects != null)
		{
			foreach (var go in farObjects)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (useCamera)
		{
			ToggleRenderCamera(true);
		}
	}

	public void PlayerExit()
	{
		ToggleRenderCamera(false);
		if (farObjects != null)
		{
			foreach (var go in farObjects)
			{
				if (go != null) go.SetActive(true);
			}
		}
	}

	private void ToggleRenderCamera(bool isActive)
	{
		if (portalCam != null)
		{
			portalCam.gameObject.SetActive(isActive);
			portalCam.enabled = isActive;
		}
	}

	private void CalculatePortal()
	{
		if (portalCam == null || destinationPortal == null || destinationPortal.spawnPoint == null)
		{
			return;
		}
		portalCam.transform.position = destinationPortal.spawnPoint.position;
		portalCam.transform.rotation = destinationPortal.spawnPoint.rotation;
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
			if (restored.IsActive())
			{
				portalMirrorState = PortalMirrorState.active;
			}
			RefreshVisuals();
		}
	}
}
