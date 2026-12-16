using UnityEngine;

public class ItemAnimationNearEnd : StateMachineBehaviour
{
	public ItemAnimationType animationType;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	switch (animationType)
	{
		case ItemAnimationType.spell:
			DelusionPlayerSpell.Instance.SpellBookClosing();
			break;
		case ItemAnimationType.equipmentOut:
			DelusionPlayerActions.Instance.EquipmentOut();
			break;
	}
	}
}
