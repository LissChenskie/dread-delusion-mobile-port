using UnityEngine;

public class DoorsDelusionVert : UsableBase, ISaveable
{
	public AudioSource doorAudio;

	public Animator doorAnim;

	public bool playerCanOpen;

	private bool isAnimating;

	public string openOnFactTrue;

	public bool closeOnFactFalse;

	private bool isOpen;

	private static int playerMask;

	[HideInInspector]
	public SaveData saveData;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				if (saveData == null)
				{
					saveData = new SaveData();
				}
				var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += TriggerOnFact;
				}
				if (playerMask == 0)
				{
					playerMask = LayerMask.GetMask("Player");
					if (playerMask == 0)
					{
						playerMask = ~0;
					}
				}
				isOpen = saveData.IsActive();
				SetDoor(isOpen, true);
				TriggerOnFact();
	}

	public void OnDestroy()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= TriggerOnFact;
				}
	}

	public override void PlayerUse()
	{
		if (isAnimating)
				{
					return;
				}
				if (!playerCanOpen)
				{
					return;
				}
				if (!DoorIsClear())
				{
					UnityEngine.Debug.LogWarning($"[DoorsDelusionVert] '{name}': doorway blocked");
					return;
				}
				ToggleDoor();
	}

	// ISIL: CheckBox по коллайдеру самой двери с маской игрока — занято, только если в проёме стоит игрок.
	// Раньше проверялись любые твёрдые коллайдеры в 1.1 м, и стены корабля всегда «блокировали» дверь.
	private bool DoorIsClear()
	{
		var box = GetComponent<BoxCollider>();
		if (box == null)
		{
			return true;
		}
		Vector3 half = Vector3.Scale(box.size, transform.lossyScale) * 0.5f;
		half = new Vector3(Mathf.Abs(half.x), Mathf.Abs(half.y), Mathf.Abs(half.z));
		foreach (var hit in Physics.OverlapBox(transform.TransformPoint(box.center), half, transform.rotation, ~0, QueryTriggerInteraction.Ignore))
		{
			if (hit != null && hit.GetComponentInParent<PlayerMove>() != null)
			{
				return false;
			}
		}
		return true;
	}

	public override void ActivateObject()
	{
		ToggleDoor();
	}

	public void TriggerOnFact()
	{
		if (string.IsNullOrEmpty(openOnFactTrue))
				{
					return;
				}
				var save = DelusionSave.Instance;
				bool factTrue = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(openOnFactTrue, out factTrue);
				}
				if (factTrue && !isOpen)
				{
					SetDoor(true, false);
				}
				else if (!factTrue && closeOnFactFalse && isOpen)
				{
					SetDoor(false, false);
				}
	}

	private bool CheckIfOpen()
	{
		return isOpen;
	}

	public void ToggleDoor()
	{
		SetDoor(!isOpen, false);
	}

	public void SetDoor(bool open, bool isInstant)
	{
		isOpen = open;
				isAnimating = !isInstant;
				// Контроллер a_DelusionDoorVertical (и ISIL SetDoor): bool "open" и trigger "instant".
				// Триггеров "Open"/"Close" в нём нет, поэтому раньше дверь не двигалась; аниматор также не выключаем.
				if (doorAnim != null && doorAnim.runtimeAnimatorController != null)
				{
					doorAnim.enabled = true;
					if (isInstant && open)
					{
						doorAnim.SetTrigger("instant");
					}
					doorAnim.SetBool("open", open);
				}
				if (doorAudio != null && !isInstant)
				{
					doorAudio.Play();
				}
				var obstacle = GetComponentInChildren<UnityEngine.AI.NavMeshObstacle>(false);
				if (obstacle != null)
				{
					obstacle.enabled = !open;
				}
				if (saveData == null)
				{
					saveData = new SaveData();
				}
				saveData.ToggleActivate(open);
				saveData.ChangeValue(open ? 1 : 0);
				if (!isInstant)
				{
					Invoke(nameof(ResetAnimating), 0.6f);
				}
				else
				{
					isAnimating = false;
				}
	}

	public bool IsAnimating()
	{
		return isAnimating;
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
	if (saveData != null && saveData.CheckDefaultChanged()) SetDoor(saveData.IsActive(), true);
	}
	private void ResetAnimating()
	{
		isAnimating = false;
	}
}
