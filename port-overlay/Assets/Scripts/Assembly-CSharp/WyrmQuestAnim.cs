using UnityEngine;

public class WyrmQuestAnim : StateMachineBehaviour
{
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var wyrm = animator != null ? animator.GetComponentInParent<CryptWyrm>() : null;
				if (wyrm == null)
				{
					return;
				}
				string stateName = stateInfo.IsName("Landed") || stateInfo.IsTag("Landed") ? "Landed" : stateInfo.shortNameHash.ToString();
				if (stateInfo.IsName("Landed") || stateInfo.IsTag("Landed"))
				{
					wyrm.WyrmLanded();
				}
				else if (stateInfo.IsName("Fly") || stateInfo.IsTag("Flying"))
				{
					wyrm.WyrmFlying();
				}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
	var wyrm = animator.transform.parent.GetComponent<CryptWyrm>();
	if (wyrm != null) wyrm.WyrmFlying();
	}
}
