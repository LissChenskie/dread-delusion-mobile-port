using UnityEngine;

public class DoorDelusionClosed : StateMachineBehaviour
{
	public enum DoorAnimationType
	{
		DoorClosed = 0,
		DoorOpenFront = 1,
		DoorOpenBack = 2,
		DoorUnbarred = 3,
		DrawbridgeOpen = 4
	}

	public DoorAnimationType doorAnimType;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		ApplyDoorState(animator, true);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		ApplyDoorState(animator, false);
	}
	private void ApplyDoorState(Animator animator, bool entering)
	{
		if (!entering)
		{
			return;
		}
		var door = animator != null ? animator.GetComponentInParent<DoorsDelusion>() : null;
		if (door == null)
		{
			return;
		}
		switch (doorAnimType)
		{
			case DoorAnimationType.DoorClosed:
				door.DoorClosed();
				break;
			case DoorAnimationType.DoorOpenFront:
				door.DoorOpenFront();
				break;
			case DoorAnimationType.DoorOpenBack:
				door.DoorOpenBack();
				break;
		}
	}
}
