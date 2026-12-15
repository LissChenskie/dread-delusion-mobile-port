using UnityEngine;

[RequireComponent(typeof(QuestObject))]
public class UsableBase : MonoBehaviour
{
	protected QuestObject QuestObjectRef;

	public void Start()
	{
	if (QuestObjectRef == null) QuestObjectRef = GetComponent<QuestObject>();
	if (QuestObjectRef == null) QuestObjectRef = GetComponentInParent<QuestObject>();
	OnStart();
	}

	public virtual void OnStart()
	{
	}

	public virtual void PlayerUse()
	{
	}

	public virtual void ActivateObject()
	{
	if (QuestObjectRef != null) QuestObjectRef.CallUsed();
	if (QuestObjectRef != null) QuestObjectRef.TriggerTask();
	}
}
