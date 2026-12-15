using UnityEngine;

public class CreditScreenOption : MonoBehaviour
{
	public void RollCredits()
	{
		var cinematics = DelusionCinematics.Instance;
				if (cinematics != null)
				{
					cinematics.StartCredits();
				}
				else
				{
					UnityEngine.Debug.LogWarning("[CreditScreenOption] RollCredits: no DelusionCinematics in scene");
				}
	}
}
