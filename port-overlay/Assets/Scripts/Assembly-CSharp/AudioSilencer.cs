using UnityEngine;

public class AudioSilencer : MonoBehaviour
{
	public AudioSource target;

	private bool subscribed;

	// Порт (batch72): глушитель источника на катсцены; восстановление по RestoreAudioSources.
	private void Awake()
	{
		if (!subscribed)
		{
			DelusionCinematics.RestoreAudioSources += DelusionCinematics_RestoreAudioSources;
			subscribed = true;
		}
		if (target != null)
		{
			target.mute = true;
		}
	}

	private void OnDestroy()
	{
		if (subscribed)
		{
			DelusionCinematics.RestoreAudioSources -= DelusionCinematics_RestoreAudioSources;
			subscribed = false;
		}
	}

	private void DelusionCinematics_RestoreAudioSources()
	{
		if (target != null)
		{
			target.mute = false;
			UnityEngine.Debug.Log($"[AudioSilencer] restored '{target.gameObject.name}'");
		}
	}
}
