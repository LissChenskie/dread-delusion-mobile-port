using UnityEngine;

public class LibraryUse : UsableBase
{
	public BookState bookState;

	public Animator bookAnim;

	public Transform lookTarget;

	private bool bookIsActive;

	private bool hasBeenInitialized;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				hasBeenInitialized = true;
	}

	private void OnEnable()
	{
		if (!hasBeenInitialized)
				{
					hasBeenInitialized = true;
				}
	}

	private void OnDisable()
	{
		GUIExit();
	}

	public override void PlayerUse()
	{
		StartLibraryUI();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void StartLibraryUI()
	{
		StartBookOpen();
				var panels = DelusionCharPanels.Instance;
				if (panels != null)
				{
					panels.ActivateBook();
				}
				var gui = DelusionGUI.instance;
				if (gui != null)
				{
					gui.ActivateLibraryPanel();
				}
				bookIsActive = true;
				if (lookTarget != null)
				{
					var dm = DelusionManager.Instance;
					if (dm != null)
					{
						dm.PlayerForcedLook(lookTarget);
					}
				}
				var pm = PlayerMove.instance;
				if (pm != null)
				{
					pm.SetFreezeAllMovement(true);
				}
	}

	private void GUIExit()
	{
		if (!bookIsActive)
				{
					return;
				}
				bookIsActive = false;
				var pm = PlayerMove.instance;
				if (pm != null)
				{
					pm.SetFreezeAllMovement(false);
				}
				var dm = DelusionManager.Instance;
				if (dm != null)
				{
					dm.CancelPlayerForcedLook();
				}
	}

	private void StartBookOpen()
	{
		if (bookAnim != null && bookAnim.runtimeAnimatorController != null)
				{
					foreach (var p in bookAnim.parameters)
					{
						if (p.name == "Open" && p.type == AnimatorControllerParameterType.Trigger)
						{
							bookAnim.SetTrigger("Open");
							break;
						}
					}
				}
	}
}
