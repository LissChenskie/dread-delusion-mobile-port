using System.Collections.Generic;
using UnityEngine;

public class DelusionAudio : MonoSingleton<DelusionAudio>
{
	private List<AudioSource> srcs;

	public AudioSource voiceOverAudio;

	[Header("Looping Audio Sources")]
	public AudioSource spellCast;

	[Header("Player Audio Clips")]
	public AudioClipBox jump;

	public AudioClipBox sprint;

	public AudioClipBox spellTeleport;

	public AudioClipBox spellFire;

	public AudioClipBox spellLightning;

	public AudioClipBox spellFireHit;

	public AudioClipBox spellCrit;

	[Header("Menu Audio Clips")]
	public AudioClipBox gameStart;

	public AudioClipBox menuBack;

	public AudioClipBox menuClick;

	public AudioClipBox menuSelect;

	public AudioClipBox journalOpen;

	public AudioClipBox journalClose;

	public AudioClipBox stainGlassButtons;

	public AudioClipBox speechOpen;

	public AudioClipBox speechSkip;

	public AudioClipBox speechNext;

	public AudioClipBox speechExit;

	public AudioClipBox speechChoice;

	public AudioClipBox speechScroll;

	public AudioClipBox invScroll;

	public AudioClipBox contextUpdate;

	public AudioClipBox equipSlot;

	public AudioClipBox equipSelect;

	public AudioClipBox itemSwitch;

	public AudioClipBox spellSwitch;

	public AudioClipBox itemSelect;

	[Header("Inventory Audio Clips")]
	public AudioClipBox inventory;

	public AudioClipBox itemClose;

	public AudioClipBox pageBack;

	public AudioClipBox pageTurn;

	public AudioClipBox cancelSpell;

	public AudioClip magicShieldBlock;

	public AudioClipBox lockpickStart;

	public AudioClipBox lockpickSucceed;

	public AudioClipBox lockpickFail;

	[Header("Item Audio Clips")]
	public AudioClipBox coinJingle;

	public AudioClipBox potionDrink;

	public AudioClipBox unlock;

	public AudioClipBox locked;

	public AudioClipBox glimmerGet;

	public AudioClipBox delusionGet;

	[Header("Weapon Audio Clips")]
	public AudioClipBox outOfBreath;

	public AudioClipBox weaponSwitch;

	public AudioClipBox weaponSlash;

	public AudioClipBox weaponSlash_Instant;

	public AudioClipBox weaponParry;

	public AudioClipBox weaponClash;

	public AudioClipBox weaponDraw;

	public AudioClipBox bowDraw;

	public AudioClipBox bowFire;

	public AudioClipBox cwkTransform;

	public AudioClipBox cwkGunFire;

	public AudioClipBox bluntFleshHits;

	public AudioClipBox swordFleshHits;

	public AudioClipBox etherealHits;

	[Header("Other Clips")]
	public AudioClipBox boneCrunch;

	public AudioClipBox earthQuake;

	[Header("Voiceover")]
	public AudioClipBox vo_GameStart;

	public AudioClipBox vo_Youth;

	public AudioClipBox vo_Career;

	public AudioClipBox vo_Downfall;

	// Порт (batch41): пул AudioSource'ов как в оригинале (srcs + GetFirstAvailable/AddNew).
	private void Start()
	{
		if (srcs == null)
		{
			srcs = new List<AudioSource>();
		}
		Debug.Log("[DelusionAudio] Start (port): audio pool ready");
	}

	private void GameStateChanged(DelusionManager.GameState currentGameState, DelusionManager.GameState previousGameState)
	{
		if (currentGameState == DelusionManager.GameState.PAUSED && spellCast != null && spellCast.isPlaying)
		{
			spellCast.Stop();
		}
	}

	public void PlayAudio(AudioClip clip)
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
		src.pitch = 1f;
		src.volume = 1f;
		src.Play();
	}

	public void PlayAudio(AudioClipBox clipBox)
	{
		if (clipBox == null || clipBox.audioClips == null || clipBox.audioClips.Length == 0)
		{
			return;
		}
		var src = GetFirstAvailableAudioSource();
		if (src == null)
		{
			return;
		}
		clipBox.Play(src);
	}

	public void PlayVoiceover(AudioClipBox clipBox)
	{
		if (clipBox == null)
		{
			return;
		}
		if (voiceOverAudio != null)
		{
			clipBox.Play(voiceOverAudio);
		}
		else
		{
			PlayAudio(clipBox);
		}
	}

	public void SpellCasting(bool start)
	{
		if (spellCast == null)
		{
			return;
		}
		if (start)
		{
			if (!spellCast.isPlaying)
			{
				spellCast.Play();
			}
		}
		else if (spellCast.isPlaying)
		{
			spellCast.Stop();
		}
	}

	internal AudioSource GetFirstAvailableAudioSource()
	{
		if (srcs == null)
		{
			srcs = new List<AudioSource>();
		}
		for (int i = 0; i < srcs.Count; i++)
		{
			if (srcs[i] != null && !srcs[i].isPlaying)
			{
				return srcs[i];
			}
		}
		return AddNewAudioSource();
	}

	private AudioSource AddNewAudioSource()
	{
		if (srcs == null)
		{
			srcs = new List<AudioSource>();
		}
		var go = new GameObject("PortAudioSrc_" + srcs.Count);
		go.transform.SetParent(transform, false);
		var src = go.AddComponent<AudioSource>();
		src.playOnAwake = false;
		srcs.Add(src);
		return src;
	}
}
