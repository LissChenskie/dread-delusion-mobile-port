using UnityEngine;

// Порт (batch27): тело восстановлено по полям/сигнатурам дампа.
[RequireComponent(typeof(Collider))]
public class TriggerOnPlayerEnter : MonoBehaviour
{
	public enum BoolOrTrigger
	{
		Bool = 0,
		Trigger = 1
	}

	public GameObject[] objectsToTurnOn;

	public GameObject[] objectsToTurnOff;

	public Animator[] animatorsToSetBool;

	public bool staysActivated;

	public BoolOrTrigger boolOrTrigger;

	public string animBoolOrTriggerString;

	[Header("If assigned, Will only activate if item used. Can't deactivate.")]
	public string needsItemUsedID;

	[Header("Task:")]
	public SimpleTaskTrigger taskTrig;

	[Header("Fact:")]
	public string factToSet;

	public bool setFactToThis;

	[Header("Can Set World State on Activate:")]
	public bool setsNewWorldState;

	public CharWorldState newCharWorldState;

	[Header("Will send messages to obj:")]
	public GameObject objToMessage;

	[Header("Death Respawn Point.")]
	public DeathRespawnPoint deathRespawnPoint;

	public bool deathRespawnResets;

	[Header("Performance")]
	[Tooltip("Operates on AnimatorsToSetBool, disables them on startup and turns them on for the animation trigger.  Does NOT disable them again.")]
	public bool doLazyAnimatorDisable;

	private bool isListeningToItemUse;

	private void Start()
	{
		if (doLazyAnimatorDisable && animatorsToSetBool != null)
		{
			foreach (var anim in animatorsToSetBool)
			{
				if (anim != null)
				{
					anim.enabled = false;
				}
			}
		}
	}

	private static bool IsPlayer(Collider other)
	{
		return other != null && other.GetComponentInParent<PlayerMove>() != null;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!IsPlayer(other))
		{
			return;
		}
		if (!string.IsNullOrEmpty(needsItemUsedID))
		{
			isListeningToItemUse = true;
			Debug.Log($"[TriggerEnter] '{name}' waiting for item '{needsItemUsedID}'");
			return;
		}
		Activate();
	}

	private void OnTriggerExit(Collider other)
	{
		if (!IsPlayer(other) || staysActivated)
		{
			return;
		}
		Deactivate();
	}

	private void OnTriggerStay(Collider other)
	{
	if (!other.CompareTag("Player") && !other.CompareTag("RegionTrigger")) return;
	ConstantActivateOnStay();
	if (string.IsNullOrWhiteSpace(needsItemUsedID)) return;
	if (isListeningToItemUse) return;
	var actions = DelusionPlayerActions.Instance;
	if (actions == null) return;
	actions.OnItemUsed += ItemUsed;
	isListeningToItemUse = true;
	}

	private void OnDestroy()
	{
	}

	private void ItemUsed()
	{
		if (isListeningToItemUse)
		{
			isListeningToItemUse = false;
			Activate();
		}
	}

	private void ConstantActivateOnStay()
	{
	if (deathRespawnPoint == null) return;
	if (deathRespawnPoint.savesActivation)
	{
		deathRespawnPoint.playerInside = true;
		return;
	}
	deathRespawnPoint.pointActive = true;
	deathRespawnPoint.hasBeenActivated = true;
	}

	private void Activate()
	{
		Debug.Log($"[TriggerEnter] Activate '{name}' fact='{factToSet}'");
		var qo = GetComponent<QuestObject>();
		if (qo != null)
		{
			qo.CallApproached();
		}
		if (objectsToTurnOn != null)
		{
			foreach (var go in objectsToTurnOn)
			{
				if (go != null) go.SetActive(true);
			}
		}
		if (objectsToTurnOff != null)
		{
			foreach (var go in objectsToTurnOff)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (animatorsToSetBool != null)
		{
			foreach (var anim in animatorsToSetBool)
			{
				if (anim == null) continue;
				anim.enabled = true;
				if (!string.IsNullOrEmpty(animBoolOrTriggerString))
				{
					if (boolOrTrigger == BoolOrTrigger.Bool)
					{
						anim.SetBool(animBoolOrTriggerString, true);
					}
					else
					{
						anim.SetTrigger(animBoolOrTriggerString);
					}
				}
			}
		}
		var save = DelusionSave.Instance;
		if (save != null && !string.IsNullOrEmpty(factToSet))
		{
			save.Facts.SetFact(factToSet, setFactToThis);
			save.TriggerFactEvent();
		}
		if (setsNewWorldState)
		{
			Debug.Log($"[TriggerEnter] '{name}' sets world state {newCharWorldState} (not applied in port slice)");
		}
		if (objToMessage != null)
		{
			objToMessage.SendMessage("ActivateObject", SendMessageOptions.DontRequireReceiver);
		}
		if (deathRespawnPoint != null)
		{
			Debug.Log($"[TriggerEnter] '{name}' death respawn point touched (resets={deathRespawnResets})");
		}
		if (taskTrig != null)
		{
			taskTrig.ActivateTask();
		}
	}

	private void Deactivate()
	{
		if (objectsToTurnOn != null)
		{
			foreach (var go in objectsToTurnOn)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (objectsToTurnOff != null)
		{
			foreach (var go in objectsToTurnOff)
			{
				if (go != null) go.SetActive(true);
			}
		}
	}
}
