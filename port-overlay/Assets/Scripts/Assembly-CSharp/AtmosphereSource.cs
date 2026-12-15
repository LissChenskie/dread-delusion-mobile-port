using UnityEngine;

public class AtmosphereSource
{
	public AudioSource asrc;

	public AtmosphereType atype;

	public AtmosphereAudio daddy;

	public bool isOn;

	private float f;

	private float maxVol;

	private bool fadingIn;

	private const float fadeRate = 0.5f;

	// Порт (batch72): источник атмосферы с фейдом громкости.
	public AtmosphereSource(AudioSource audioSrc)
	{
		asrc = audioSrc;
		isOn = false;
		if (asrc != null)
		{
			asrc.loop = true;
			asrc.playOnAwake = false;
		}
	}

	public void StartAtmosphere(AtmosphereType a, AtmosphereStyle s)
	{
		atype = a;
		if (asrc == null || s == null || s.clip == null)
		{
			return;
		}
		asrc.clip = s.clip;
		float master = daddy != null ? daddy.masterVolume : 1f;
		maxVol = Mathf.Clamp01(s.vol) * (master > 0f ? master : 1f);
		asrc.volume = 0f;
		f = 0f;
		asrc.Play();
		isOn = true;
		FadeIn();
	}

	public void FadeIn()
	{
		fadingIn = true;
	}

	public void FadeOut()
	{
		fadingIn = false;
	}

	public void Update()
	{
		UpdateVolume();
	}

	private void UpdateVolume()
	{
		if (asrc == null)
		{
			return;
		}
		float target = fadingIn ? maxVol : 0f;
		f = Mathf.MoveTowards(f, target, fadeRate * Time.unscaledDeltaTime);
		asrc.volume = f;
		if (!fadingIn && f <= 0f && isOn)
		{
			asrc.Stop();
			isOn = false;
		}
	}
}
