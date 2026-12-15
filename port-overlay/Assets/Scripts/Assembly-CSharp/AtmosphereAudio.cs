using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AtmosphereAudio : MonoBehaviour
{
	public float masterVolume;

	public AtmosphereStyle[] atmosphereDatabase;

	private List<AtmosphereSource> srcs;

	[Tooltip("AudioMixerGroup group which envnt audio routes out of")]
	public AudioMixerGroup mixerGroup;

	[Tooltip("AudioMixer with attached reverb effect. Used only to adjust reverb settings")]
	public AudioMixer mixer;

	private AtmosphereType currentType;

	private float reverbMixCurrent;

	private float reverbMixTarget;

	private float reverbSmoothVel;

	private const float reverbSmoothTime = 1f;

	private List<AtmosphereType> triggersImInside;

	public static AtmosphereAudio instance;

	// Порт (batch72): атмосферные зоны — лупы по AtmosphereType с кроссфейдами и ревербом микшера.
	private float m_currentDecay;

	private AtmosphereStyle StyleFor(AtmosphereType a)
	{
		if (atmosphereDatabase == null)
		{
			return null;
		}
		int idx = (int)a;
		return idx >= 0 && idx < atmosphereDatabase.Length ? atmosphereDatabase[idx] : null;
	}

	private void Awake()
	{
		instance = this;
		if (srcs == null) srcs = new List<AtmosphereSource>();
		if (triggersImInside == null) triggersImInside = new List<AtmosphereType>();
	}

	private void Update()
	{
		if (srcs != null)
		{
			foreach (var s in srcs)
			{
				if (s != null) s.Update();
			}
		}
		SmoothReverb();
	}

	public void EnterZone(AtmosphereType a)
	{
		if (triggersImInside == null) triggersImInside = new List<AtmosphereType>();
		if (!triggersImInside.Contains(a))
		{
			triggersImInside.Add(a);
		}
		SetZone(a);
	}

	private void SetZone(AtmosphereType a)
	{
		if (srcs != null)
		{
			for (int i = 0; i < srcs.Count; i++)
			{
				if (srcs[i] != null && srcs[i].isOn && srcs[i].atype == a)
				{
					FadeOut(i);
					return;
				}
			}
		}
		int freeIndex = -1;
		if (srcs != null)
		{
			for (int i = 0; i < srcs.Count; i++)
			{
				if (srcs[i] != null && !srcs[i].isOn)
				{
					freeIndex = i;
					break;
				}
			}
		}
		if (freeIndex < 0)
		{
			AddNewSource();
			freeIndex = srcs.Count - 1;
		}
		SetAtmosphere(a, freeIndex);
		FadeOut(freeIndex);
	}

	public void ExitZone(AtmosphereType a)
	{
		if (triggersImInside != null)
		{
			triggersImInside.Remove(a);
		}
		if (triggersImInside != null && triggersImInside.Count > 0)
		{
			SetZone(triggersImInside[triggersImInside.Count - 1]);
		}
		else
		{
			FadeOut(-1);
			reverbMixTarget = 0f;
		}
	}

	private void SetAtmosphere(AtmosphereType a, int aSrcIndex)
	{
		if (srcs == null || aSrcIndex < 0 || aSrcIndex >= srcs.Count)
		{
			return;
		}
		var style = StyleFor(a);
		if (style == null)
		{
			UnityEngine.Debug.LogWarning($"[AtmosphereAudio] SetAtmosphere: no style for {a}");
			return;
		}
		srcs[aSrcIndex].StartAtmosphere(a, style);
		reverbMixTarget = style.reverbVol;
		m_currentDecay = style.reverbDecay;
	}

	private void AddNewSource()
	{
		if (srcs == null) srcs = new List<AtmosphereSource>();
		var go = new GameObject("PortAtmoSrc_" + srcs.Count);
		go.transform.SetParent(transform, false);
		var audioSrc = go.AddComponent<AudioSource>();
		audioSrc.loop = true;
		audioSrc.playOnAwake = false;
		if (mixerGroup != null)
		{
			audioSrc.outputAudioMixerGroup = mixerGroup;
		}
		var source = new AtmosphereSource(audioSrc);
		source.daddy = this;
		srcs.Add(source);
	}

	private void FadeOut(int exception)
	{
		if (srcs == null)
		{
			return;
		}
		for (int i = 0; i < srcs.Count; i++)
		{
			if (i != exception && srcs[i] != null)
			{
				srcs[i].FadeOut();
			}
		}
	}

	private void SmoothReverb()
	{
		reverbMixCurrent = Mathf.SmoothDamp(reverbMixCurrent, reverbMixTarget, ref reverbSmoothVel, reverbSmoothTime, Mathf.Infinity, Time.unscaledDeltaTime);
		SetReverb(reverbMixCurrent, m_currentDecay);
	}

	private float m_lastReverbVol = float.NaN;
	private float m_lastReverbDecay = float.NaN;
	private bool m_reverbUnavailable;

	private void SetReverb(float vol, float decay)
	{
		if (mixer == null || m_reverbUnavailable)
		{
			return;
		}
		// SmoothReverb зовёт каждый кадр: без кэша SetFloat спамит ворнингами микшера,
		// а exposed-параметров ReverbLevel/ReverbDecay в портовом микшере нет — отключаемся после первого отказа.
		if (!float.IsNaN(m_lastReverbVol) && Mathf.Abs(vol - m_lastReverbVol) < 0.001f && Mathf.Abs(decay - m_lastReverbDecay) < 0.001f)
		{
			return;
		}
		bool okLevel = mixer.SetFloat("ReverbLevel", vol);
		bool okDecay = mixer.SetFloat("ReverbDecay", decay);
		if (!okLevel || !okDecay)
		{
			m_reverbUnavailable = true;
			UnityEngine.Debug.LogWarning("[AtmosphereAudio] reverb exposed params missing in mixer — reverb control disabled");
			return;
		}
		m_lastReverbVol = vol;
		m_lastReverbDecay = decay;
	}
}
