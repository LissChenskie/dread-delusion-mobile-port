using System;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
internal class MusicMommyAudioPoolSource
{
	public AudioSource asrc;

	public bool isOn;

	private float f;

	public float maxVol;

	private float fadeRate;

	private MusicMommyAudioPool daddy;

	private MommySourceState st8;

	private float delayRemaining;

	private bool muted;

	private float mutedF;

	private float mutedFadeRate;

	private const float maximumFrameStep = 0.15f;

	// Порт (batch59): источник пула с фейдамиin/out и мьют-фейдом (состояния MommySourceState).
	public MusicMommyAudioPoolSource(AudioSource audioSrc, bool ignoreListenerPause, float spatialBlend, MusicMommyAudioPool myDad)
	{
		asrc = audioSrc;
		daddy = myDad;
		st8 = MommySourceState.Off;
		mutedF = 1f;
		mutedFadeRate = 4f;
		if (asrc != null)
		{
			asrc.ignoreListenerPause = ignoreListenerPause;
			asrc.spatialBlend = spatialBlend;
			asrc.loop = true;
			asrc.playOnAwake = false;
		}
	}

	public void FadeIn(float fadeInTime)
	{
		if (asrc == null)
		{
			return;
		}
		st8 = MommySourceState.FadeIn;
		fadeRate = fadeInTime > 0.01f ? maxVol / fadeInTime : 1000f;
		if (!asrc.isPlaying && asrc.clip != null)
		{
			asrc.Play();
		}
		isOn = true;
	}

	public void FadeOut(float fadeOutTime)
	{
		if (asrc == null)
		{
			st8 = MommySourceState.Off;
			isOn = false;
			return;
		}
		st8 = MommySourceState.FadeOut;
		fadeRate = fadeOutTime > 0.01f ? maxVol / fadeOutTime : 1000f;
	}

	public void Play(AudioClip clip, float offset, float vol, float fadeInTime, AudioMixerGroup mixerGroup)
	{
		if (asrc == null || clip == null)
		{
			return;
		}
		asrc.clip = clip;
		if (mixerGroup != null)
		{
			asrc.outputAudioMixerGroup = mixerGroup;
		}
		maxVol = vol;
		asrc.volume = vol;
		if (offset > 0f && clip.length > 0.1f)
		{
			asrc.time = Mathf.Min(offset % clip.length, clip.length - 0.05f);
		}
		asrc.Play();
		isOn = true;
		delayRemaining = 0f;
		if (fadeInTime > 0.01f)
		{
			asrc.volume = 0f;
			f = 0f;
			FadeIn(fadeInTime);
		}
		else
		{
			st8 = MommySourceState.Hold;
			asrc.volume = GetEffectiveVolume(vol);
		}
	}

	private float GetEffectiveVolume(float vol)
	{
		return muted ? vol * mutedF : vol;
	}

	public void PlayWDelay(AudioClip clip, float offset, float vol, float fadeInTime, AudioMixerGroup mixerGroup, float delay)
	{
		if (asrc == null || clip == null)
		{
			return;
		}
		asrc.clip = clip;
		if (mixerGroup != null)
		{
			asrc.outputAudioMixerGroup = mixerGroup;
		}
		maxVol = vol;
		asrc.volume = 0f;
		if (offset > 0f && clip.length > 0.1f)
		{
			asrc.time = Mathf.Min(offset % clip.length, clip.length - 0.05f);
		}
		delayRemaining = delay;
		st8 = MommySourceState.Delay;
		// fadeInTime применяется после задержки в Update (FadeIn вызывается там).
		fadeRate = fadeInTime;
		isOn = true;
	}

	public void Update()
	{
		if (asrc == null)
		{
			return;
		}
		float dt = GetDeltaTime();
		switch (st8)
		{
			case MommySourceState.Delay:
				delayRemaining -= dt;
				if (delayRemaining <= 0f)
				{
					asrc.Play();
					float fadeInTime = fadeRate;
					if (fadeInTime > 0.01f)
					{
						FadeIn(fadeInTime);
					}
					else
					{
						st8 = MommySourceState.Hold;
						asrc.volume = GetEffectiveVolume(maxVol);
					}
				}
				break;
			case MommySourceState.FadeIn:
				f += dt * fadeRate;
				asrc.volume = GetEffectiveVolume(Mathf.Min(maxVol, f));
				if (f >= maxVol)
				{
					st8 = MommySourceState.Hold;
					asrc.volume = GetEffectiveVolume(maxVol);
				}
				break;
			case MommySourceState.FadeOut:
				f -= dt * fadeRate;
				asrc.volume = GetEffectiveVolume(Mathf.Max(0f, f));
				if (f <= 0f)
				{
					asrc.Stop();
					asrc.volume = 0f;
					isOn = false;
					st8 = MommySourceState.Off;
				}
				break;
		}
		UpdateMute(true);
	}

	private float GetDeltaTime()
	{
		float dt = Time.unscaledDeltaTime;
		return dt > 0.15f ? 0.15f : dt;
	}

	private float GetMuteDeltaTime()
	{
		return GetDeltaTime();
	}

	public void SetMute(bool muteOn, float fadeTime)
	{
		muted = muteOn;
		mutedFadeRate = fadeTime > 0.01f ? 1f / fadeTime : 1000f;
		if (!muteOn && mutedF <= 0f)
		{
			mutedF = 0f;
		}
	}

	private void UpdateMute(bool applyToSource)
	{
		float target = muted ? 0f : 1f;
		if (Mathf.Abs(mutedF - target) > 0.001f)
		{
			float step = GetMuteDeltaTime() * mutedFadeRate;
			mutedF = Mathf.MoveTowards(mutedF, target, step);
		}
		else
		{
			mutedF = target;
		}
		if (applyToSource && asrc != null && st8 == MommySourceState.Hold)
		{
			asrc.volume = maxVol * mutedF;
		}
	}
}
