using UnityEngine;

public class DisableOnAnimEnd : StateMachineBehaviour
{
	public enum DisableType
	{
		DisableThisObj = 0,
		DisableParentObj = 1
	}

	public DisableType disableType;

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		switch (disableType)
				{
					case DisableType.DisableParentObj:
						if (animator != null && animator.transform.parent != null)
						{
							animator.transform.parent.gameObject.SetActive(false);
						}
						break;
					default:
						if (animator != null)
						{
							animator.gameObject.SetActive(false);
						}
						break;
				}
	}
}
