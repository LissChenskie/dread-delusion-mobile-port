using UnityEngine;

public class MusicSubregionTrigger : MonoBehaviour
{
	public int SubregionTrack;

	private bool someoneIsInsideMe;

	// Порт (batch59): вход игрока в триггер — саб-регион музыки.
	public void OnTriggerEnter(Collider other)
	{
		if (other == null || someoneIsInsideMe)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		someoneIsInsideMe = true;
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.EnterSubRegion(SubregionTrack);
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other == null || !someoneIsInsideMe)
		{
			return;
		}
		var pm = PlayerMove.instance;
		bool isPlayer = pm != null && (other.transform == pm.transform || other.transform.IsChildOf(pm.transform));
		if (!isPlayer && !other.CompareTag("Player"))
		{
			return;
		}
		someoneIsInsideMe = false;
		if (MusicMommy.instance != null)
		{
			MusicMommy.instance.ExitSubRegion(SubregionTrack);
		}
	}

	private void OnDisable()
	{
		if (someoneIsInsideMe)
		{
			someoneIsInsideMe = false;
			if (MusicMommy.instance != null)
			{
				MusicMommy.instance.ForceExitSubRegion(SubregionTrack);
			}
		}
	}
}
