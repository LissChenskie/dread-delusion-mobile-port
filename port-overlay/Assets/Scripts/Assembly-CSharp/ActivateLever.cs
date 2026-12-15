using UnityEngine;

public class ActivateLever : MonoBehaviour
{
	public DelusionLever lever;

	public void ActivateLeverImmediate()
	{
		if (lever == null)
				{
					lever = GetComponent<DelusionLever>();
				}
				if (lever != null)
				{
					lever.PullLever();
				}
				else
				{
					UnityEngine.Debug.LogWarning($"[ActivateLever] '{name}': no DelusionLever assigned");
				}
	}
}
