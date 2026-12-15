using UnityEngine;

public class TundraSnow : MonoBehaviour
{
	public enum SnowLevel
	{
		snow0 = 0,
		snow1 = 1,
		snow2 = 2,
		snow3 = 3
	}

	public DisableSnowControl[] snowControllers;

	public ParticleSystem[] lightSnow;

	public ParticleSystem[] midSnow;

	public ParticleSystem[] heavySnow;

	// Порт (batch82): уровни снега тундры по факту CWKSnowLevel (DelusionDayNight).
	private bool m_subscribed;

	private void Start()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && !m_subscribed)
		{
			dn.CWKSnowChanged += CheckSnowLevel;
			m_subscribed = true;
		}
		CheckSnowLevel();
	}

	private void OnDestroy()
	{
		var dn = DelusionDayNight.Instance;
		if (dn != null && m_subscribed)
		{
			dn.CWKSnowChanged -= CheckSnowLevel;
			m_subscribed = false;
		}
	}

	private void OnEnable()
	{
		CheckSnowLevel();
	}

	private void CheckSnowLevel()
	{
		var save = DelusionSave.Instance;
		int level = 0;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("CWKSnowLevel", out level);
		}
		ChangeSnowLevel((SnowLevel)Mathf.Clamp(level, 0, 3));
	}

	public void ChangeSnowLevel(SnowLevel newLevel)
	{
		switch (newLevel)
		{
			case SnowLevel.snow1: SnowOne(); break;
			case SnowLevel.snow2: SnowTwo(); break;
			case SnowLevel.snow3: SnowThree(); break;
			default: SnowZero(); break;
		}
		UnityEngine.Debug.Log($"[TundraSnow] snow level -> {newLevel}");
	}

	private void ToggleSnowControllers(bool isActive)
	{
		if (snowControllers == null)
		{
			return;
		}
		foreach (var controller in snowControllers)
		{
			if (controller != null)
			{
				controller.ToggleSnow(isActive);
			}
		}
	}

	private void ToggleSnowParticles(ParticleSystem[] snowParticles, bool isActive)
	{
		if (snowParticles == null)
		{
			return;
		}
		foreach (var ps in snowParticles)
		{
			if (ps == null)
			{
				continue;
			}
			ps.gameObject.SetActive(isActive);
			if (isActive) ps.Play();
			else ps.Stop();
		}
	}

	private void SnowZero()
	{
		ToggleSnowControllers(false);
		ToggleSnowParticles(lightSnow, false);
		ToggleSnowParticles(midSnow, false);
		ToggleSnowParticles(heavySnow, false);
	}

	private void SnowOne()
	{
		ToggleSnowControllers(true);
		ToggleSnowParticles(lightSnow, true);
		ToggleSnowParticles(midSnow, false);
		ToggleSnowParticles(heavySnow, false);
	}

	private void SnowTwo()
	{
		ToggleSnowControllers(true);
		ToggleSnowParticles(lightSnow, false);
		ToggleSnowParticles(midSnow, true);
		ToggleSnowParticles(heavySnow, false);
	}

	private void SnowThree()
	{
		ToggleSnowControllers(true);
		ToggleSnowParticles(lightSnow, false);
		ToggleSnowParticles(midSnow, false);
		ToggleSnowParticles(heavySnow, true);
	}
}
