using UnityEngine;
using UnityEngine.Playables;

public class CreditsManager : MonoBehaviour
{
	public PlayableDirector director;

	private void OnEnable()
	{
		if (director != null)
				{
					director.stopped += SceneHasStopped;
				}
	}

	private void OnDisable()
	{
		if (director != null)
				{
					director.stopped -= SceneHasStopped;
				}
	}

	public void PlayScene()
	{
		if (director != null)
				{
					director.Play();
					UnityEngine.Debug.Log("[CreditsManager] credits timeline playing");
				}
	}

	public void SceneHasStopped(PlayableDirector directorStopped)
	{
		UnityEngine.Debug.Log("[CreditsManager] credits finished - returning to menu");
				var sc = DelusionSceneControl.Instance;
				if (sc != null)
				{
					sc.FadeAndLoadScene("DelusionMenu");
				}
	}
}
