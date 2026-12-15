using UnityEngine;

public class TundraSnowTrigger : MonoBehaviour
{
	public TundraSnow.SnowLevel snowLevel;

	public TundraSnow snowScript;

	public void PlayerUse()
	{
		if (snowScript == null)
				{
					snowScript = FindObjectOfType<TundraSnow>();
				}
				if (snowScript != null)
				{
					snowScript.ChangeSnowLevel(snowLevel);
				}
				UnityEngine.Debug.Log($"[TundraSnowTrigger] '{name}': snow level -> {snowLevel}");
	}
}
