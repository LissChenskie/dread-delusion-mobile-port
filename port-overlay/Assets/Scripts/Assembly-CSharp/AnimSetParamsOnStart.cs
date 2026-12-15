using UnityEngine;

public class AnimSetParamsOnStart : MonoBehaviour
{
	public enum BoolOrTrigger
	{
		Bool = 0,
		Trigger = 1,
		Int = 2
	}

	public Animator[] animatorsToSet;

	public BoolOrTrigger boolOrTrigger;

	public string animParamName;

	public int intToSet;

	[Header("This will set an additional bool to true if not empty")]
	public string additionalBoolName;

	[Header("Disables the animator entirely, only use for things totally still")]
	public bool disableAnimatorAfterPosing;

	private bool hasApplied;

	private void Awake()
	{
		hasApplied = true;
				TriggerAnim();
	}

	private void Start()
	{
		if (!hasApplied)
				{
					hasApplied = true;
					TriggerAnim();
				}
	}

	private void OnEnable()
	{
		if (!hasApplied)
				{
					hasApplied = true;
					TriggerAnim();
				}
	}

	private void DisableAnimators()
	{
		if (animatorsToSet == null)
				{
					return;
				}
				foreach (var animator in animatorsToSet)
				{
					if (animator != null)
					{
						animator.enabled = false;
					}
				}
	}

	private void TriggerAnim()
	{
		if (animatorsToSet == null)
				{
					return;
				}
				foreach (var animator in animatorsToSet)
				{
					if (animator == null || animator.runtimeAnimatorController == null)
					{
						continue;
					}
					foreach (var prm in animator.parameters)
					{
						if (prm.name == animParamName)
						{
							if (boolOrTrigger == BoolOrTrigger.Bool && prm.type == AnimatorControllerParameterType.Bool)
							{
								animator.SetBool(animParamName, true);
							}
							else if (boolOrTrigger == BoolOrTrigger.Int && prm.type == AnimatorControllerParameterType.Integer)
							{
								animator.SetInteger(animParamName, intToSet);
							}
							else if (boolOrTrigger == BoolOrTrigger.Trigger && prm.type == AnimatorControllerParameterType.Trigger)
							{
								animator.SetTrigger(animParamName);
							}
						}
						if (!string.IsNullOrEmpty(additionalBoolName) && prm.name == additionalBoolName && prm.type == AnimatorControllerParameterType.Bool)
						{
							animator.SetBool(additionalBoolName, true);
						}
					}
				}
				if (disableAnimatorAfterPosing)
				{
					DisableAnimators();
				}
	}
}
