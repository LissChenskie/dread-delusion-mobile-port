using UnityEngine;

public class SetFactOnAnim : StateMachineBehaviour
{
	public enum EnterOrExit
	{
		OnEnter = 0,
		OnExit = 1
	}

	public EnterOrExit enterOrExit;

	public string factToSet;

	public bool setsToTrue;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (enterOrExit == EnterOrExit.OnEnter)
				{
					ApplyFact();
				}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (enterOrExit == EnterOrExit.OnExit)
				{
					ApplyFact();
				}
	}
	private void ApplyFact()
	{
		if (string.IsNullOrEmpty(factToSet))
		{
			return;
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact(factToSet, setsToTrue);
			save.TriggerFactEvent();
		}
	}
}
