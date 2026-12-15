using UnityEngine;

public class AnticipateFade : MonoBehaviour
{
	private void OnEnable()
	{
		var fade = GetComponentInParent<EPTransition_Fade>();
				if (fade != null)
				{
					fade.CompleteFadeOut();
				}
				UnityEngine.Debug.Log($"[AnticipateFade] '{name}': anticipatory fade applied");
	}
}
