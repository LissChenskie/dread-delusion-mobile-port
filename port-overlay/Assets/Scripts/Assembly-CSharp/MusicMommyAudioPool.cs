using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class MusicMommyAudioPool : MonoBehaviour
{
	private List<MusicMommyAudioPoolSource> srcs;

	private MusicMommyAudioPoolSource baseSource;

	// Порт (batch59): пул луповых источников музыки с кроссфейдами и синхронизацией по базовой дорожке.
	private MusicMommyAudioPoolSource EnsureBaseSource()
	{
		if (baseSource == null)
		{
			baseSource = AddNewSource();
		}
		return baseSource;
	}

	public void SetBase(AudioClip clip, float vol, float fadeTime, float fadeInDelay, AudioMixerGroup mixerGroup, bool sync)
	{
		if (clip == null)
		{
			KillBase(fadeTime);
			return;
		}
		var src = EnsureBaseSource();
		if (src == null || src.asrc == null)
		{
			return;
		}
		if (src.asrc.clip == clip && src.isOn)
		{
			return;
		}
		float offset = sync ? GetBaseLayerOffset() : 0f;
		if (fadeInDelay > 0.01f)
		{
			src.PlayWDelay(clip, offset, vol, fadeTime, mixerGroup, fadeInDelay);
		}
		else
		{
			src.Play(clip, offset, vol, fadeTime, mixerGroup);
		}
	}

	public void KillBase(float fadeTime)
	{
		if (baseSource != null)
		{
			baseSource.FadeOut(fadeTime);
		}
	}

	public void StartSound(AudioClip clip, bool sync, float vol, float fadeInTime, AudioMixerGroup mixerGroup)
	{
		if (clip == null)
		{
			return;
		}
		int existing = GetSourceWithClip(clip);
		if (existing >= 0)
		{
			return;
		}
		var src = GetSourceFromPool();
		if (src == null)
		{
			return;
		}
		src.Play(clip, sync ? GetBaseLayerOffset() : 0f, vol, fadeInTime, mixerGroup);
	}

	public void EndSound(AudioClip clip, float fadeOutTime)
	{
		int idx = GetSourceWithClip(clip);
		if (idx >= 0 && srcs != null && idx < srcs.Count)
		{
			srcs[idx].FadeOut(fadeOutTime);
		}
	}

	public void CrossFade(AudioClip clipIn, AudioClip clipOut, float fadeTime, float mVol, AudioMixerGroup mGroup)
	{
		StartSound(clipIn, true, mVol, fadeTime, mGroup);
		EndSound(clipOut, fadeTime);
	}

	public void SetMute(AudioClip clip, float fadeTime, bool muteOn)
	{
		if (clip == null)
		{
			return;
		}
		if (baseSource != null && baseSource.asrc != null && baseSource.asrc.clip == clip)
		{
			baseSource.SetMute(muteOn, fadeTime);
			return;
		}
		int idx = GetSourceWithClip(clip);
		if (idx >= 0 && srcs != null && idx < srcs.Count)
		{
			srcs[idx].SetMute(muteOn, fadeTime);
		}
	}

	private void Awake()
	{
		if (srcs == null)
		{
			srcs = new List<MusicMommyAudioPoolSource>();
		}
		EnsureBaseSource();
	}

	private void Update()
	{
		if (srcs != null)
		{
			foreach (var s in srcs)
			{
				if (s != null)
				{
					s.Update();
				}
			}
		}
	}

	private int GetSourceWithClip(AudioClip clipToMatch)
	{
		if (clipToMatch == null || srcs == null)
		{
			return -1;
		}
		for (int i = 0; i < srcs.Count; i++)
		{
			var s = srcs[i];
			if (s != null && s.asrc != null && s.asrc.clip == clipToMatch && s.isOn)
			{
				return i;
			}
		}
		return -1;
	}

	private MusicMommyAudioPoolSource GetSourceFromPool()
	{
		if (srcs != null)
		{
			foreach (var s in srcs)
			{
				if (s != null && !s.isOn)
				{
					return s;
				}
			}
		}
		return AddNewSource();
	}

	private float GetBaseLayerOffset()
	{
		if (baseSource != null && baseSource.asrc != null && baseSource.asrc.isPlaying)
		{
			return baseSource.asrc.time;
		}
		return 0f;
	}

	private MusicMommyAudioPoolSource AddNewSource()
	{
		if (srcs == null)
		{
			srcs = new List<MusicMommyAudioPoolSource>();
		}
		var go = new GameObject("PortMusicSrc_" + srcs.Count);
		go.transform.SetParent(transform, false);
		var audioSrc = go.AddComponent<AudioSource>();
		audioSrc.loop = true;
		audioSrc.playOnAwake = false;
		var source = new MusicMommyAudioPoolSource(audioSrc, false, 0f, this);
		srcs.Add(source);
		return source;
	}

	private void DumpAll(float fadeTime)
	{
		DumpAllExcept(fadeTime, -1);
		if (baseSource != null)
		{
			baseSource.FadeOut(fadeTime);
		}
	}

	private void DumpAllExcept(float fadeTime, int exception)
	{
		if (srcs == null)
		{
			return;
		}
		for (int i = 0; i < srcs.Count; i++)
		{
			if (i != exception && srcs[i] != null)
			{
				srcs[i].FadeOut(fadeTime);
			}
		}
	}
}
