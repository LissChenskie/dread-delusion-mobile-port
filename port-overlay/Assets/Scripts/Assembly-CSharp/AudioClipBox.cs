using System;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public class AudioClipBox
{
	[Tooltip("clip is selected at random")]
	public AudioClip[] audioClips;

	[Tooltip("pitch multiplier")]
	public Vector2 pitchRange;

	[Tooltip("volume 0-1")]
	public Vector2 volumeRange;

	[Tooltip("start time in seconds")]
	public Vector2 startTimeRange;

	[Tooltip("mixer group. Leave blank to use audioSource default")]
	public AudioMixerGroup mixerGroup;

	public void Play(AudioSource aSrc)
	{
		// Порт (batch41): случайный клип из коробки с диапазонами pitch/volume/startTime
		// как в оригинале; нулевые диапазоны в ассетах трактуем как 1/1/0.
		if (aSrc == null || audioClips == null || audioClips.Length == 0)
		{
			return;
		}
		AudioClip clip = audioClips[UnityEngine.Random.Range(0, audioClips.Length)];
		if (clip == null)
		{
			return;
		}
		aSrc.clip = clip;
		float pitch = pitchRange == Vector2.zero ? 1f : UnityEngine.Random.Range(pitchRange.x, pitchRange.y);
		aSrc.pitch = pitch != 0f ? pitch : 1f;
		aSrc.volume = volumeRange == Vector2.zero ? 1f : UnityEngine.Random.Range(volumeRange.x, volumeRange.y);
		if (mixerGroup != null)
		{
			aSrc.outputAudioMixerGroup = mixerGroup;
		}
		float start = startTimeRange == Vector2.zero ? 0f : UnityEngine.Random.Range(startTimeRange.x, startTimeRange.y);
		if (start > 0f)
		{
			aSrc.time = Mathf.Min(start, clip.length > 0.1f ? clip.length - 0.05f : 0f);
		}
		aSrc.Play();
	}
}
