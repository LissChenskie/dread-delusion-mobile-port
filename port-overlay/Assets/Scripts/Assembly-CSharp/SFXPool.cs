using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SFXPool : MonoBehaviour
{
	[Tooltip("AudioSource setting. 0 is 2D, 1 is 3D")]
	public float spatialBlend;

	public float minDistance;

	public float maxDistance;

	public bool logarithmicRolloff;

	public float doppler;

	public AudioMixerGroup audioMixerGroup;

	private List<AudioSource> srcs;

	// Порт (batch85): пул 2D/3D источников SFX с настройками полей сцены.
	private void PlayInternal(AudioClip clip, float volume, float minPitch, float maxPitch, float delay)
	{
		if (clip == null)
		{
			return;
		}
		var src = GetFirstAvailableAudioSource();
		if (src == null)
		{
			return;
		}
		src.clip = clip;
		src.volume = volume;
		src.pitch = minPitch == maxPitch ? minPitch : Random.Range(minPitch, maxPitch);
		if (audioMixerGroup != null)
		{
			src.outputAudioMixerGroup = audioMixerGroup;
		}
		if (delay > 0f)
		{
			src.PlayDelayed(delay);
		}
		else
		{
			src.Play();
		}
	}

	private AudioClip PickClip(AudioClip[] clipz)
	{
		if (clipz == null || clipz.Length == 0)
		{
			return null;
		}
		return clipz[Random.Range(0, clipz.Length)];
	}

	public void Play(AudioClip clip, float volume, float pitch)
	{
		PlayInternal(clip, volume, pitch, pitch, 0f);
	}

	public void Play(AudioClip clip, float volume)
	{
		PlayInternal(clip, volume, 1f, 1f, 0f);
	}

	public void Play(AudioClip clip, float volume, float minPitch, float maxPitch)
	{
		PlayInternal(clip, volume, minPitch, maxPitch, 0f);
	}

	public void Play(AudioClip[] clipz, float volume)
	{
		PlayInternal(PickClip(clipz), volume, 1f, 1f, 0f);
	}

	public void Play(AudioClip[] clipz, float volume, float pitch)
	{
		PlayInternal(PickClip(clipz), volume, pitch, pitch, 0f);
	}

	public void Play(AudioClip[] clipz, float volume, float minPitch, float maxPitch)
	{
		PlayInternal(PickClip(clipz), volume, minPitch, maxPitch, 0f);
	}

	public void PlayDelayed(AudioClip clip, float delay, float volume, float pitch)
	{
		PlayInternal(clip, volume, pitch, pitch, delay);
	}

	public void PlayDelayed(AudioClip clip, float delay, float volume)
	{
		PlayInternal(clip, volume, 1f, 1f, delay);
	}

	public void PlayDelayed(AudioClip clip, float delay, float volume, float minPitch, float maxPitch)
	{
		PlayInternal(clip, volume, minPitch, maxPitch, delay);
	}

	public void PlayDelayed(AudioClip[] clipz, float delay, float volume)
	{
		PlayInternal(PickClip(clipz), volume, 1f, 1f, delay);
	}

	public void PlayDelayed(AudioClip[] clipz, float delay, float volume, float pitch)
	{
		PlayInternal(PickClip(clipz), volume, pitch, pitch, delay);
	}

	public void PlayDelayed(AudioClip[] clipz, float delay, float volume, float minPitch, float maxPitch)
	{
		PlayInternal(PickClip(clipz), volume, minPitch, maxPitch, delay);
	}

	private AudioSource GetFirstAvailableAudioSource()
	{
		if (srcs == null)
		{
			srcs = new System.Collections.Generic.List<AudioSource>();
		}
		foreach (var src in srcs)
		{
			if (src != null && !src.isPlaying)
			{
				return src;
			}
		}
		return AddNewAudioSource();
	}

	private AudioSource AddNewAudioSource()
	{
		if (srcs == null)
		{
			srcs = new System.Collections.Generic.List<AudioSource>();
		}
		var go = new GameObject("PortSFX_" + srcs.Count);
		go.transform.SetParent(transform, false);
		var src = go.AddComponent<AudioSource>();
		src.playOnAwake = false;
		src.spatialBlend = spatialBlend;
		src.minDistance = minDistance;
		src.maxDistance = maxDistance;
		src.rolloffMode = logarithmicRolloff ? AudioRolloffMode.Logarithmic : AudioRolloffMode.Linear;
		src.dopplerLevel = doppler;
		if (audioMixerGroup != null)
		{
			src.outputAudioMixerGroup = audioMixerGroup;
		}
		srcs.Add(src);
		return src;
	}
}
