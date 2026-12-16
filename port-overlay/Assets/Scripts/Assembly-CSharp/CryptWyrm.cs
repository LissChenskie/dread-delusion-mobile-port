using UnityEngine;

public class CryptWyrm : MonoBehaviour
{
	public Animator cryptWyrmAnim;

	public GameObject wyrmDialogue;

	public bool playerIsNear;

	public bool wyrmHasLanded;

	public string questCompleteString;

	private void Start()
	{
		RefreshStatus();
	}

	private void OnDestroy()
	{
	if (DelusionTasks.Instance != null)
	{
		DelusionTasks.Instance.OnTaskUpdated -= RefreshStatus;
	}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (!isPlayer && other.CompareTag("Player"))
				{
					isPlayer = true;
				}
				if (isPlayer)
				{
					playerIsNear = true;
					Activate();
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null || PlayerMove.instance == null)
				{
					return;
				}
				if (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null)
				{
					playerIsNear = false;
				}
	}

	private bool QuestComplete()
	{
		if (string.IsNullOrEmpty(questCompleteString))
				{
					return false;
				}
				var save = DelusionSave.Instance;
				bool value = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(questCompleteString, out value);
				}
				return value;
	}

	private void RefreshStatus()
	{
		wyrmHasLanded = QuestComplete();
				if (wyrmHasLanded)
				{
					WyrmLanded();
				}
				else
				{
					WyrmFlying();
				}
	}

	public void Activate()
	{
		if (wyrmDialogue != null)
				{
					wyrmDialogue.SetActive(!wyrmHasLanded);
				}
				SetAnimTrigger("Activate");
	}

	public void Deactivate()
	{
		if (wyrmDialogue != null)
				{
					wyrmDialogue.SetActive(false);
				}
				SetAnimTrigger("Deactivate");
	}

	public void WyrmLanded()
	{
		wyrmHasLanded = true;
				SetAnimTrigger("Land");
				if (wyrmDialogue != null)
				{
					wyrmDialogue.SetActive(playerIsNear);
				}
	}

	public void WyrmFlying()
	{
		wyrmHasLanded = false;
				SetAnimTrigger("Fly");
				if (wyrmDialogue != null)
				{
					wyrmDialogue.SetActive(false);
				}
	}
	private void SetAnimTrigger(string triggerName)
	{
		if (cryptWyrmAnim == null || cryptWyrmAnim.runtimeAnimatorController == null || string.IsNullOrEmpty(triggerName))
		{
			return;
		}
		foreach (var prm in cryptWyrmAnim.parameters)
		{
			if (prm.name == triggerName && prm.type == AnimatorControllerParameterType.Trigger)
			{
				cryptWyrmAnim.SetTrigger(triggerName);
				break;
			}
		}
	}
}
