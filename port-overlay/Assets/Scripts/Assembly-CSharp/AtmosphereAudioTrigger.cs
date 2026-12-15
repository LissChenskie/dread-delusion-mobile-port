using UnityEngine;

public class AtmosphereAudioTrigger : MonoBehaviour
{
	public AtmosphereType sound;

	// Порт (batch72): триггер атмосферной зоны.
	public void OnTriggerEnter(Collider other)
	{
		if (other == null)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		if (AtmosphereAudio.instance != null)
		{
			AtmosphereAudio.instance.EnterZone(sound);
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other == null)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		if (AtmosphereAudio.instance != null)
		{
			AtmosphereAudio.instance.ExitZone(sound);
		}
	}
}
