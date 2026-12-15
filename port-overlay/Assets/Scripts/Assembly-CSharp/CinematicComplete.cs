using UnityEngine;

public class CinematicComplete : StateMachineBehaviour
{
	public enum CinematicType
	{
		DefaultCinematic = 0,
		StartupLogos = 1
	}

	public CinematicType cinematicType;

	// Порт (batch69): сигнал завершения анимации катсцены.
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		var cinematics = FindObjectOfType<DelusionCinematics>();
		if (cinematics == null)
		{
			return;
		}
		if (cinematicType == CinematicType.StartupLogos)
		{
			cinematics.EndBootCinematic();
		}
		else
		{
			cinematics.WorldCinematicEnded();
		}
	}
}
