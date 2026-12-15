using System;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public class MommySubRegionData
{
	[Tooltip("label for your convenience. Does nothing and can be left blank")]
	public string subRegionLabel;

	[Tooltip("defines layer behavior\n> Add plays the clip on top, synced to the base music\n> AddIgnoreOverride same as add but does not mute when an override track plays\n> OverrideSync overrides the base music and any other layers. Still tempo-synced tho.\n> OverrideFromStart same but plays the new clip from its beginning\n> Silence overrides ... with silence")]
	[Header("    ★  Sub-Region Data  ★")]
	public MommySubBlendMode blendType;

	[Tooltip("audio clip for this subregion")]
	public AudioClip clip;

	[Tooltip("optional night-time variant")]
	public AudioClip clipNight;

	[Header("    ☆  Sub-Region Overrides  ☆")]
	[Tooltip("the volume for this part. If left at 0, it will use the default region's default volume")]
	public float volumeOverride;

	[Tooltip("override the region default fade in time. (leave at 0 for default)")]
	public float fadeInTimeOverride;

	[Tooltip("override the region default fade out time. (leave at 0 for default)")]
	public float fadeOutTimeOverride;

	[Tooltip("how many seconds to blend between day and night versions (only if a clipNight has been assigned)")]
	public float dayNightFadeTimeOverride;

	[Tooltip("AudioMixerSnapshot to override the base mixer snapshot with")]
	public AudioMixerSnapshot snapshotOverride;

	[Tooltip("AudioMixerGroup to override the base mixer group with")]
	public AudioMixerGroup mixerGroupOverride;

	public MommySubRegionData(string subRegionL, MommySubBlendMode blendT, AudioClip c, AudioClip cNight, float vol, float fadeInTimeO, float fadeOutTimeO, float dayNightFadeTimeO, AudioMixerSnapshot snapshotO, AudioMixerGroup mixerGroupO)
	{
		subRegionLabel = subRegionL;
				blendType = blendT;
				clip = c;
				clipNight = cNight;
				volumeOverride = vol;
				fadeInTimeOverride = fadeInTimeO;
				fadeOutTimeOverride = fadeOutTimeO;
				dayNightFadeTimeOverride = dayNightFadeTimeO;
				snapshotOverride = snapshotO;
				mixerGroupOverride = mixerGroupO;
	}

	public MommySubRegionData(MommySubRegionData old)
	{
		if (old != null)
				{
					subRegionLabel = old.subRegionLabel;
					blendType = old.blendType;
					clip = old.clip;
					clipNight = old.clipNight;
					volumeOverride = old.volumeOverride;
					fadeInTimeOverride = old.fadeInTimeOverride;
					fadeOutTimeOverride = old.fadeOutTimeOverride;
					dayNightFadeTimeOverride = old.dayNightFadeTimeOverride;
					snapshotOverride = old.snapshotOverride;
					mixerGroupOverride = old.mixerGroupOverride;
				}
	}
}
