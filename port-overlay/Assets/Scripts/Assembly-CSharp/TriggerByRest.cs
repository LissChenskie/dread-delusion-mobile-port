using UnityEngine;

[RequireComponent(typeof(SaveableObject))]
public class TriggerByRest : MonoBehaviour, ISaveable
{
	public TriggerByRestData triggerRestData;

	public TriggerByFactOrTask triggerByFactOrTask;

	// Порт (batch66): триггер, срабатывающий после отдыха (сон до рассвета).
	private bool m_subscribed;

	private void Start()
	{
		if (triggerRestData == null)
		{
			triggerRestData = new TriggerByRestData();
		}
		if (triggerByFactOrTask == null)
		{
			triggerByFactOrTask = GetComponent<TriggerByFactOrTask>();
		}
		SubscribeRest();
	}

	private void SubscribeRest()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && !m_subscribed)
		{
			dn.OnRest += OnRestReceived;
			m_subscribed = true;
		}
	}

	private void OnRestReceived()
	{
		if (triggerRestData != null && triggerRestData.waitingForRest)
		{
			triggerRestData.ChangeRestCompleted(true);
			triggerRestData.ChangeWaitingForRest(false);
			ActivateTrigger();
		}
	}

	private void OnDestroy()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribed)
		{
			dn.OnRest -= OnRestReceived;
			m_subscribed = false;
		}
	}

	private void OnEnable()
	{
		SubscribeRest();
	}

	public void SetWaitingForRest()
	{
		if (triggerRestData == null)
		{
			triggerRestData = new TriggerByRestData();
		}
		triggerRestData.ChangeWaitingForRest(true);
		triggerRestData.ChangeRestCompleted(false);
	}

	public bool CheckRested()
	{
		return triggerRestData != null && triggerRestData.restCompleted;
	}

	private void ActivateTrigger()
	{
		if (triggerByFactOrTask == null)
		{
			triggerByFactOrTask = GetComponent<TriggerByFactOrTask>();
		}
		if (triggerByFactOrTask != null)
		{
			triggerByFactOrTask.CheckTrigger();
		}
		UnityEngine.Debug.Log($"[TriggerByRest] activated on '{name}'");
	}

	object ISaveable.CaptureState()
	{
	if (triggerRestData == null) return null;
	if (triggerRestData.CheckDefaultChanged()) return triggerRestData;
	var mgr = DelusionManager.Instance;
	if (mgr != null && mgr.debugMode) UnityEngine.Debug.Log("[Saving] " + gameObject.name + " has not had default data changed, so is not saving.");
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (state is TriggerByRestData restored) triggerRestData = restored;
	}
}
