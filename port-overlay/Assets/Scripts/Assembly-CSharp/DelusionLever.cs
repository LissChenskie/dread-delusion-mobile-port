using UnityEngine;

public class DelusionLever : UsableBase
{
	public enum LeverResetType
	{
		ResetThroughScript = 0,
		ResetsAutomatically = 1,
		PlayerCanToggle = 2
	}

	public enum LeverState
	{
		Ready = 0,
		Animating = 1,
		Pulled = 2
	}

	public LeverResetType leverResetType;

	public bool hasNotification;

	[Header("Animations")]
	[Tooltip("e.g. no reset animation needed")]
	public bool hasResetAnim;

	public string boolString;

	public string triggerString;

	[Header("Assignments.")]
	public Animator leverAnim;

	public AudioSource leverAudio;

	public LeverState currentLeverState;

	[Header("Optional script activator.")]
	public TriggerWithScript triggerWithScript;

	// Порт (batch79): рычаг — PullLever с анимацией, триггером脚本-подписки и уведомлениями.
	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		currentLeverState = LeverState.Ready;
	}

	public override void PlayerUse()
	{
		PullLever();
	}

	private void DisplayNote()
	{
		var note = DelusionNote.Instance;
		if (note != null)
		{
			note.StartSimpleNote(null, "LEVER_PULLED", false);
		}
	}

	private void AnimTrigger(bool isTrue)
	{
		if (leverAnim == null || leverAnim.runtimeAnimatorController == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(boolString))
		{
			foreach (var p in leverAnim.parameters)
			{
				if (p.name == boolString && p.type == AnimatorControllerParameterType.Bool)
				{
					leverAnim.SetBool(boolString, isTrue);
					return;
				}
			}
		}
		if (!string.IsNullOrEmpty(triggerString) && isTrue)
		{
			foreach (var p in leverAnim.parameters)
			{
				if (p.name == triggerString && p.type == AnimatorControllerParameterType.Trigger)
				{
					leverAnim.SetTrigger(triggerString);
					return;
				}
			}
		}
	}

	public void PullLever()
	{
		if (currentLeverState != LeverState.Ready)
		{
			return;
		}
		currentLeverState = LeverState.Animating;
		AnimTrigger(true);
		if (leverAudio != null)
		{
			leverAudio.Play();
		}
		if (hasNotification)
		{
			DisplayNote();
		}
		if (triggerWithScript != null)
		{
			triggerWithScript.Activate(false, false);
		}
		if (QuestObjectRef != null)
		{
			QuestObjectRef.CallUsed();
		}
		LeverPullAnimComplete();
	}

	public void LeverPullAnimComplete()
	{
		currentLeverState = LeverState.Pulled;
		if (leverResetType == LeverResetType.ResetsAutomatically)
		{
			ResetLever();
		}
	}

	public void LeverResetAnimComplete()
	{
		currentLeverState = LeverState.Ready;
	}

	public void ResetLever()
	{
		if (currentLeverState == LeverState.Ready)
		{
			return;
		}
		if (hasResetAnim)
		{
			currentLeverState = LeverState.Animating;
			AnimTrigger(false);
			LeverResetAnimComplete();
		}
		else
		{
			ResetLeverInstant();
		}
	}

	public void ResetLeverInstant()
	{
		currentLeverState = LeverState.Ready;
		AnimTrigger(false);
		if (triggerWithScript != null)
		{
			triggerWithScript.Deactivate();
		}
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	public void Deactivate()
	{
		ResetLeverInstant();
	}

	public LeverState ReturnLeverState()
	{
		return currentLeverState;
	}
}
