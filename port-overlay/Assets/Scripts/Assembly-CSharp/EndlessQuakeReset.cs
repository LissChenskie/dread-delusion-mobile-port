using UnityEngine;

public class EndlessQuakeReset : MonoBehaviour
{
	private bool quakeRecent;

	public float resetTimer;

	private void OnEnable()
	{
		ResetEarthquake();
	}

	private void OnDisable()
	{
	CancelInvoke("ResetEarthquake");
	}

	private void ResetEarthquake()
	{
		quakeRecent = false;
				if (resetTimer <= 0f)
				{
					resetTimer = 30f;
				}
				m_quakeCountdown = resetTimer;
	}

	public bool CheckEarthquakeReady()
	{
		if (quakeRecent)
				{
					return false;
				}
				quakeRecent = true;
				m_quakeCountdown = resetTimer > 0f ? resetTimer : 30f;
				UnityEngine.Debug.Log("[EndlessQuakeReset] earthquake triggered, recent=true");
				return true;
	}
	private float m_quakeCountdown;

	private void Update()
	{
		if (!quakeRecent)
		{
			return;
		}
		m_quakeCountdown -= Time.deltaTime;
		if (m_quakeCountdown <= 0f)
		{
			quakeRecent = false;
		}
	}
}
