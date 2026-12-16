using UnityEngine;

public class ItemAnimationComplete : StateMachineBehaviour
{
	public ItemAnimationType animationType;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		NotifyItemAnimComplete(animator);
	}

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	if (animationType == ItemAnimationType.equipmentOut)
	{
		DelusionPlayerActions.Instance.EquipmentOut();
	}
	}
	private void NotifyItemAnimComplete(Animator animator)
	{
		UnityEngine.Debug.Log($"[ItemAnimationComplete] item animation finished type={animationType}");
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null)
		{
			UnityEngine.Debug.Log("[ItemAnimationComplete] player weapons present");
		}
	}
}
