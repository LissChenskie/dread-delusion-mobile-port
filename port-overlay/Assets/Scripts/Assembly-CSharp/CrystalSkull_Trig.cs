using UnityEngine;

public class CrystalSkull_Trig : UsableBase
{
	public CrystalSkull_Master masterScript;

	public GameObject closedEyes;

	public GameObject openEyes;

	public GameObject closedMind;

	public GameObject openMind;

	public CrystalSkull_Master.CrystalSkullState skullState;

	public BoxCollider boxCol;

	public bool triggersAllSkulls;

	// Порт (batch82): триггер crystal-skull — глаза/разум по состояниям мастера.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		if (masterScript == null)
		{
			masterScript = FindObjectOfType<CrystalSkull_Master>();
		}
		UpdateSkullGraphics();
	}

	public override void PlayerUse()
	{
		if (skullState != CrystalSkull_Master.CrystalSkullState.eyesOpen)
		{
			return;
		}
		if (triggersAllSkulls)
		{
			if (masterScript != null)
			{
				masterScript.SkullUpdate(true);
			}
			return;
		}
		SkullUsed();
		if (masterScript != null)
		{
			masterScript.SkullUpdate(false);
		}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	public void ResetSkull()
	{
		UpdateSkullState(CrystalSkull_Master.CrystalSkullState.inactive);
		ToggleTrigger(false);
	}

	public void SkullReady()
	{
		UpdateSkullState(CrystalSkull_Master.CrystalSkullState.eyesOpen);
		ToggleTrigger(true);
	}

	public void SkullUsed()
	{
		UpdateSkullState(CrystalSkull_Master.CrystalSkullState.mindOpen);
		ToggleTrigger(false);
	}

	public void SkullComplete()
	{
		UpdateSkullState(CrystalSkull_Master.CrystalSkullState.complete);
		ToggleTrigger(false);
	}

	private void ToggleTrigger(bool isActive)
	{
		if (boxCol != null)
		{
			boxCol.enabled = isActive;
		}
	}

	public void UpdateSkullState(CrystalSkull_Master.CrystalSkullState newSkullState)
	{
		skullState = newSkullState;
		UpdateSkullGraphics();
	}

	public void UpdateSkullGraphics()
	{
		bool eyesOpenNow = skullState == CrystalSkull_Master.CrystalSkullState.eyesOpen
			|| skullState == CrystalSkull_Master.CrystalSkullState.mindOpen
			|| skullState == CrystalSkull_Master.CrystalSkullState.complete;
		bool mindOpenNow = skullState == CrystalSkull_Master.CrystalSkullState.mindOpen
			|| skullState == CrystalSkull_Master.CrystalSkullState.complete;
		if (closedEyes != null) closedEyes.SetActive(!eyesOpenNow);
		if (openEyes != null) openEyes.SetActive(eyesOpenNow);
		if (closedMind != null) closedMind.SetActive(!mindOpenNow);
		if (openMind != null) openMind.SetActive(mindOpenNow);
	}
}
