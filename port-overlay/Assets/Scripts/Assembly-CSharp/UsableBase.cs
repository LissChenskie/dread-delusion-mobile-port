using UnityEngine;

[RequireComponent(typeof(QuestObject))]
public class UsableBase : MonoBehaviour
{
	protected QuestObject QuestObjectRef;

	public void Start()
	{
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
	}
}
