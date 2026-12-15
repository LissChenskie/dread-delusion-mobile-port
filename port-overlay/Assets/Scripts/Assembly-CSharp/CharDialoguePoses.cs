using UnityEngine;

public class CharDialoguePoses : MonoBehaviour
{
	public enum TriggerOrBool
	{
		Trigger = 0,
		Bool = 1
	}

	public Animator charAnim;

	[Header("Pose 1 data")]
	public string pose1String;

	public TriggerOrBool trigType1;

	[Header("Pose 2 data")]
	public string pose2String;

	public TriggerOrBool trigType2;

	[Header("Pose 3 data")]
	public string pose3String;

	public TriggerOrBool trigType3;

	private void Start()
	{
		if (charAnim == null)
				{
					charAnim = GetComponent<Animator>();
				}
	}

	public void AdvanceToPose(int poseInt, bool isTrue)
	{
		if (charAnim == null)
				{
					charAnim = GetComponent<Animator>();
				}
				if (charAnim == null)
				{
					return;
				}
				switch (poseInt)
				{
					case 1:
						AnimationTrigger(pose1String, trigType1, isTrue);
						break;
					case 2:
						AnimationTrigger(pose2String, trigType2, isTrue);
						break;
					case 3:
						AnimationTrigger(pose3String, trigType3, isTrue);
						break;
					default:
						UnityEngine.Debug.LogWarning($"[CharDialoguePoses] '{name}': unknown pose {poseInt}");
						break;
				}
	}

	private void AnimationTrigger(string trigString, TriggerOrBool isTrigger, bool isTrue)
	{
		if (charAnim == null || charAnim.runtimeAnimatorController == null || string.IsNullOrEmpty(trigString))
				{
					return;
				}
				foreach (var prm in charAnim.parameters)
				{
					if (prm.name != trigString)
					{
						continue;
					}
					if (isTrigger == TriggerOrBool.Trigger && isTrue && prm.type == AnimatorControllerParameterType.Trigger)
					{
						charAnim.SetTrigger(trigString);
					}
					else if (isTrigger == TriggerOrBool.Bool && prm.type == AnimatorControllerParameterType.Bool)
					{
						charAnim.SetBool(trigString, isTrue);
					}
				}
	}
}
