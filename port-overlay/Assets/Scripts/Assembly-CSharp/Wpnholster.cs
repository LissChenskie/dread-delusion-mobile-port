using UnityEngine;

public class Wpnholster : StateMachineBehaviour
{
	public bool Holsted;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		UnityEngine.Debug.Log($"[Wpnholster] weapon holster state Holsted={Holsted}");
				if (animator == null || animator.runtimeAnimatorController == null)
				{
					return;
				}
				foreach (var prm in animator.parameters)
				{
					if (prm.name == "Holstered" && prm.type == AnimatorControllerParameterType.Bool)
					{
						animator.SetBool("Holstered", Holsted);
						break;
					}
				}
	}
}
