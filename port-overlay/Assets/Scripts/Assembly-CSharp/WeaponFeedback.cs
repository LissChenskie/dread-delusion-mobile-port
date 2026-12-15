using UnityEngine;

public class WeaponFeedback : StateMachineBehaviour
{
	[Tooltip("x tilts -up/+down, y rotates camera -left/+right, z tilts -clockwise/+counterclockwise")]
	public Vector3 FEEDBACK;

	public bool HOLD;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (HOLD)
				{
					return;
				}
				var pa = FindObjectOfType<PlayerAnimations>();
				if (pa != null)
				{
					pa.ScreenShake(0.12f);
				}
				UnityEngine.Debug.Log($"[WeaponFeedback] FEED={FEEDBACK}");
	}
}
