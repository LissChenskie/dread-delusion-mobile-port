using UnityEngine;
using UnityEngine.Playables;

public class CinematicsManager : MonoBehaviour
{
	public GameObject cinemachineCamera;

	private PlayableDirector currentlyPlaying;

	[Header("Cinematic Scenes")]
	public PlayableDirector fortressScene;

	public PlayableDirector cutterLiftoff;

	public PlayableDirector angelAwaken;

	public PlayableDirector velaKillPlayer;

	// Порт (batch69): менеджер мировых катсцен (Timeline-директоры сцен).
	private void Start()
	{
		DisableAllScenes();
	}

	public void DisableAllScenes()
	{
		ResetScene(fortressScene);
		ResetScene(cutterLiftoff);
		ResetScene(angelAwaken);
		ResetScene(velaKillPlayer);
		currentlyPlaying = null;
		if (cinemachineCamera != null)
		{
			cinemachineCamera.SetActive(false);
		}
	}

	private void ResetScene(PlayableDirector director)
	{
		if (director == null)
		{
			return;
		}
		director.Stop();
		director.enabled = false;
	}

	public void PlayScene(PlayableDirector sceneToPlay)
	{
		if (sceneToPlay == null)
		{
			UnityEngine.Debug.LogWarning("[CinematicsManager] PlayScene: null director");
			return;
		}
		if (currentlyPlaying != null && currentlyPlaying != sceneToPlay)
		{
			ResetScene(currentlyPlaying);
		}
		currentlyPlaying = sceneToPlay;
		sceneToPlay.enabled = true;
		sceneToPlay.time = 0;
		sceneToPlay.Play();
		if (cinemachineCamera != null)
		{
			cinemachineCamera.SetActive(true);
		}
		UnityEngine.Debug.Log($"[CinematicsManager] PlayScene '{sceneToPlay.name}'");
	}

	public void SceneHasStopped(PlayableDirector directorStopped)
	{
		if (currentlyPlaying != directorStopped)
		{
			return;
		}
		currentlyPlaying = null;
		if (directorStopped != null)
		{
			directorStopped.enabled = false;
		}
		if (cinemachineCamera != null)
		{
			cinemachineCamera.SetActive(false);
		}
		var cinematics = FindObjectOfType<DelusionCinematics>();
		if (cinematics != null)
		{
			cinematics.WorldCinematicEnded();
		}
	}
}
