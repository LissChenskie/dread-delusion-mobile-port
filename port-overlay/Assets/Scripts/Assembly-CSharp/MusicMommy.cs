using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(MusicMommyAudioPool))]
public class MusicMommy : MonoBehaviour
{
	[Tooltip("How many seconds an inter-region crossfade takes. (This is the same for all regions, since crossfading between two regions with variable rates will usually result in ")]
	[Header("    ♥  Global Settings  ♥")]
	public float regionFadeTime;

	[Tooltip("scale 0-to-1: How much of a gap to leave between the region areas.\n0=directly crossfade [old] to [new]\n1=fade [old] all the way out, then fade [new] in\n2=fade out [old], wait in silence for [regionFadeTime] seconds, then fade in [new] ")]
	public float regionFadeGapRatio;

	[Tooltip("Fade-in/out curve for all region and sub-region transitions")]
	public AnimationCurve fadeCurve;

	private bool nightTime;

	private bool inCombat;

	private List<int> currentSubs;

	private List<int> currentSubTriggers;

	[Header("    ♥  Data  ♥")]
	[Tooltip("Delusion Region has a an enum for the different regions. This array tells you which MusicMommyRegionData entry to use for each. :\n0=None\n1=Hallowshire\n2=Endless\n3=Clockwork\n4=Starting\n5=Underlands\n6=VelaShip\n7=MushroomIsle\n8=ObservatoryIsle\n9=DemoIsle\n10=WikkanIsle\n11=MinesHallow\n12=MinesEndless\n13=MinesClockwork\n14=PlayerHouse\n15=DungeonEmberian\n16=DungeonEndless\n17 = DungeonClockwork\n18 = DesertIsland\n19 = GodWarIsland\n20 = CreatureIsland\n21 = Cradle")]
	public MusicMommyRegionData[] regionDatabase;

	[Tooltip("Delusion Region has a an enum for the different nested regions. THEY ARE COMPLETELY UNRELATED TO MY MUSIC SUBREGION SYSTEM; THEY ARE TREATED AS REGIONS WITHIN MUSICMOMMY. This array tells you which regionDatabase entry to use for each:\n0=HallowTown\n1=EndlessTown\n2=ClockworkTown\n3=HallowCastle\n4=PaeguthRuins")]
	public MusicMommyRegionData[] regionNestedDatabase;

	[Tooltip("this region is used when in an airship, regardless of the region you're in")]
	public MusicMommyRegionData regionAirship;

	private int currentRegion;

	private int currentNestRegion;

	private MusicMommyAudioPool pool;

	private MusicMommyRegionData mommyData;

	private DelusionDayNight delusionDayNight;

	private DelusionRegions delusionRegions;

	private DreadMasterRegions delusionR_Master;

	private DreadSubRegions delusionR_Sub;

	private bool firstFrame;

	private bool isInAirship;

	public static MusicMommy instance;

	// Порт (batch59): региональная музыка — база региона + саб-слои + combat, кроссфейды день/ночь.
	private AudioClip CurrentBaseClip()
	{
		if (mommyData == null)
		{
			return null;
		}
		if (nightTime && mommyData.baseClipNight != null)
		{
			return mommyData.baseClipNight;
		}
		return mommyData.baseClip;
	}

	private AudioClip CurrentSubClip(MommySubRegionData srData)
	{
		if (srData == null)
		{
			return null;
		}
		if (nightTime && srData.clipNight != null)
		{
			return srData.clipNight;
		}
		return srData.clip;
	}

	private float SubVolume(MommySubRegionData srData)
	{
		if (srData != null && srData.volumeOverride > 0f)
		{
			return srData.volumeOverride;
		}
		return mommyData != null ? mommyData.subRDefaultVolume : 0.8f;
	}

	private float SubFadeIn(MommySubRegionData srData)
	{
		if (srData != null && srData.fadeInTimeOverride > 0f)
		{
			return srData.fadeInTimeOverride;
		}
		return mommyData != null && mommyData.subRDefaultFadeInTime > 0f ? mommyData.subRDefaultFadeInTime : regionFadeTime;
	}

	private float SubFadeOut(MommySubRegionData srData)
	{
		if (srData != null && srData.fadeOutTimeOverride > 0f)
		{
			return srData.fadeOutTimeOverride;
		}
		return mommyData != null && mommyData.subRDefaultFadeOutTime > 0f ? mommyData.subRDefaultFadeOutTime : regionFadeTime;
	}

	private AudioMixerGroup SubGroup(MommySubRegionData srData)
	{
		if (srData != null && srData.mixerGroupOverride != null)
		{
			return srData.mixerGroupOverride;
		}
		return mommyData != null ? mommyData.baseMixerGroup : null;
	}

	public void EnterAirship()
	{
		isInAirship = true;
		PickRegionFromDB();
		EnterRegion(mommyData);
	}

	public void ExitAirship()
	{
		isInAirship = false;
		PickRegionFromDB();
		EnterRegion(mommyData);
	}

	public void ChangeRegions(int rIndex, int rNestedIndex)
	{
		currentRegion = rIndex;
		currentNestRegion = rNestedIndex;
		PickRegionFromDB();
		EnterRegion(mommyData);
		UnityEngine.Debug.Log($"[MusicMommy] ChangeRegions region={rIndex} nested={rNestedIndex} data={(mommyData != null ? mommyData.regionLabel : "null")}");
	}

	public void EnterSubRegion(int layerIndex)
	{
		AddSub(layerIndex);
	}

	public void ExitSubRegion(int layerIndex)
	{
		RemoveSub(layerIndex);
	}

	public void ForceExitSubRegion(int layerIndex)
	{
		DumpSub(layerIndex, true);
		if (currentSubs != null)
		{
			currentSubs.Remove(layerIndex);
		}
		SquishSubs();
	}

	public void SetCombat(bool b)
	{
		if (inCombat == b)
		{
			return;
		}
		inCombat = b;
		if (mommyData == null || mommyData.combatLayer == null)
		{
			return;
		}
		if (b)
		{
			PlaySub(mommyData.combatLayer, false);
		}
		else
		{
			KillSub(mommyData.combatLayer, false);
		}
	}

	public void SetNight(bool isNight)
	{
		if (nightTime == isNight || mommyData == null)
		{
			nightTime = isNight;
			return;
		}
		nightTime = isNight;
		if (pool == null)
		{
			return;
		}
		float fade = mommyData.dayNightFadeTime > 0f ? mommyData.dayNightFadeTime : regionFadeTime;
		AudioClip newClip = CurrentBaseClip();
		AudioClip oldClip = nightTime ? mommyData.baseClip : mommyData.baseClipNight;
		if (newClip != null && oldClip != null && newClip != oldClip)
		{
			pool.CrossFade(newClip, oldClip, fade, mommyData.baseVolume, mommyData.baseMixerGroup);
		}
		if (currentSubs != null)
		{
			foreach (int idx in currentSubs)
			{
				if (mommyData.subRegionLayers != null && idx >= 0 && idx < mommyData.subRegionLayers.Length)
				{
					NightXFadeSub(mommyData.subRegionLayers[idx]);
				}
			}
		}
		UnityEngine.Debug.Log($"[MusicMommy] SetNight={isNight}");
	}

	private void Awake()
	{
		instance = this;
		pool = GetComponent<MusicMommyAudioPool>();
		if (currentSubs == null) currentSubs = new List<int>();
		if (currentSubTriggers == null) currentSubTriggers = new List<int>();
		delusionDayNight = DelusionDayNight.Instance;
		if (delusionDayNight == null)
		{
			delusionDayNight = FindObjectOfType<DelusionDayNight>();
		}
		firstFrame = true;
	}

	private void Start()
	{
		PickRegionFromDB();
		EnterRegion(mommyData);
	}

	private void Update()
	{
		if (delusionDayNight == null)
		{
			delusionDayNight = DelusionDayNight.Instance;
			if (delusionDayNight == null)
			{
				delusionDayNight = FindObjectOfType<DelusionDayNight>();
			}
		}
		if (delusionDayNight != null)
		{
			bool isNight = delusionDayNight.typeOfDay == TypeOfDay.Night || delusionDayNight.typeOfDay == TypeOfDay.Dawn;
			if (isNight != nightTime)
			{
				SetNight(isNight);
			}
		}
		UpdateSoloingState();
	}

	private void PickRegionFromDB()
	{
		mommyData = null;
		if (isInAirship && regionAirship != null)
		{
			mommyData = regionAirship;
			return;
		}
		if (currentNestRegion > 0 && regionNestedDatabase != null && currentNestRegion < regionNestedDatabase.Length && regionNestedDatabase[currentNestRegion] != null)
		{
			mommyData = regionNestedDatabase[currentNestRegion];
			return;
		}
		if (regionDatabase != null && currentRegion >= 0 && currentRegion < regionDatabase.Length)
		{
			mommyData = regionDatabase[currentRegion];
		}
	}

	private void EnterRegion(MusicMommyRegionData myMom)
	{
		if (myMom == null)
		{
			EnterNullRegion();
			return;
		}
		mommyData = myMom;
		DumpAllSubs(false);
		if (pool == null)
		{
			pool = GetComponent<MusicMommyAudioPool>();
		}
		if (pool == null)
		{
			return;
		}
		float fadeOut = regionFadeTime > 0f ? regionFadeTime : 2f;
		float gapDelay = fadeOut * Mathf.Clamp01(regionFadeGapRatio);
		pool.KillBase(fadeOut);
		AudioClip clip = CurrentBaseClip();
		if (clip != null)
		{
			pool.SetBase(clip, myMom.baseVolume, fadeOut, gapDelay, myMom.baseMixerGroup, false);
		}
		UnityEngine.Debug.Log($"[MusicMommy] EnterRegion '{myMom.regionLabel}' clip={(clip != null ? clip.name : "none")}");
	}

	private void EnterNullRegion()
	{
		DumpAllSubs(true);
		if (pool != null)
		{
			pool.KillBase(regionFadeTime > 0f ? regionFadeTime : 2f);
		}
	}

	private void AddSub(int i)
	{
		if (currentSubs == null) currentSubs = new List<int>();
		if (currentSubs.Contains(i))
		{
			return;
		}
		if (mommyData == null || mommyData.subRegionLayers == null || i < 0 || i >= mommyData.subRegionLayers.Length)
		{
			UnityEngine.Debug.LogWarning($"[MusicMommy] AddSub {i}: no sub-region data");
			return;
		}
		currentSubs.Add(i);
		PlaySub(mommyData.subRegionLayers[i], false);
		SquishSubs();
	}

	private void RemoveSub(int i)
	{
		if (mommyData != null && mommyData.subRegionLayers != null && i >= 0 && i < mommyData.subRegionLayers.Length)
		{
			KillSub(mommyData.subRegionLayers[i], false);
		}
		if (currentSubs != null)
		{
			currentSubs.Remove(i);
		}
		SquishSubs();
	}

	private void DumpSub(int i, bool fromBase)
	{
		MommySubRegionData data = null;
		if (mommyData != null && mommyData.subRegionLayers != null && i >= 0 && i < mommyData.subRegionLayers.Length)
		{
			data = mommyData.subRegionLayers[i];
		}
		if (data != null)
		{
			KillSub(data, fromBase);
		}
	}

	private void DumpAllSubs(bool fromBase)
	{
		if (currentSubs == null)
		{
			return;
		}
		foreach (int idx in currentSubs)
		{
			DumpSub(idx, fromBase);
		}
		currentSubs.Clear();
	}

	private void FadeOutSubRegion(int i, bool fromBase)
	{
		DumpSub(i, fromBase);
	}

	private void FadeInSubRegion(int i, bool fromBase)
	{
		if (mommyData != null && mommyData.subRegionLayers != null && i >= 0 && i < mommyData.subRegionLayers.Length)
		{
			PlaySub(mommyData.subRegionLayers[i], fromBase);
		}
	}

	private void PlaySub(MommySubRegionData srData, bool fadeRateFromBase)
	{
		if (srData == null || pool == null)
		{
			return;
		}
		AudioClip clip = CurrentSubClip(srData);
		if (clip == null || srData.blendType == MommySubBlendMode.Silence)
		{
			return;
		}
		bool sync = srData.blendType != MommySubBlendMode.OverrideFromStart;
		float fadeIn = fadeRateFromBase ? SubFadeIn(srData) : SubFadeIn(srData);
		pool.StartSound(clip, sync, SubVolume(srData), fadeIn, SubGroup(srData));
	}

	private void KillSub(MommySubRegionData srData, bool fadeRateFromBase)
	{
		if (srData == null || pool == null)
		{
			return;
		}
		AudioClip clip = CurrentSubClip(srData);
		if (clip != null)
		{
			pool.EndSound(clip, SubFadeOut(srData));
		}
	}

	private void NightXFadeSub(MommySubRegionData srData)
	{
		if (srData == null || pool == null)
		{
			return;
		}
		AudioClip newClip = CurrentSubClip(srData);
		AudioClip oldClip = nightTime ? srData.clip : srData.clipNight;
		if (newClip == null || oldClip == null || newClip == oldClip)
		{
			return;
		}
		float fade = srData.dayNightFadeTimeOverride > 0f ? srData.dayNightFadeTimeOverride : (mommyData != null ? mommyData.dayNightFadeTime : regionFadeTime);
		pool.CrossFade(newClip, oldClip, fade, SubVolume(srData), SubGroup(srData));
	}

	private void UpdateSoloingState()
	{
		SquishSubs();
	}

	private void SquishSubs()
	{
		// Override-слои глушат базу (кроме AddIgnoreOverride).
		if (pool == null || mommyData == null || mommyData.subRegionLayers == null || currentSubs == null)
		{
			return;
		}
		bool overrideActive = false;
		foreach (int idx in currentSubs)
		{
			if (idx < 0 || idx >= mommyData.subRegionLayers.Length)
			{
				continue;
			}
			var data = mommyData.subRegionLayers[idx];
			if (data != null && (data.blendType == MommySubBlendMode.OverrideSync || data.blendType == MommySubBlendMode.OverrideFromStart || data.blendType == MommySubBlendMode.Silence))
			{
				overrideActive = true;
				break;
			}
		}
		if (inCombat && mommyData.combatLayer != null && mommyData.combatLayer.blendType == MommySubBlendMode.OverrideSync)
		{
			overrideActive = true;
		}
		AudioClip baseClip = CurrentBaseClip();
		if (baseClip != null)
		{
			pool.SetMute(baseClip, 0.25f, overrideActive);
		}
	}
}
