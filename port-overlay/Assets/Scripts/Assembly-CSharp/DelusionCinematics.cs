using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;

public class DelusionCinematics : MonoSingleton<DelusionCinematics>
{
	public enum CinemaState
	{
		Inactive = 0,
		BootCinematic = 1,
		WorldCinematic = 2,
		DialogueCinematic = 3,
		CreditsCinematic = 4,
		IntroVideo = 5
	}

	[CompilerGenerated]
	private sealed class _003CDelayedEndCall_003Ed__54 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCinematics _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedEndCall_003Ed__54(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDelayedLogoStart_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCinematics _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedLogoStart_003Ed__33(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CDelayedWorldCutscene_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCinematics _003C_003E4__this;

		public string cutsceneID;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CDelayedWorldCutscene_003Ed__57(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CEndWorldCinematic_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCinematics _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEndWorldCinematic_003Ed__53(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CFadeMusicBackIn_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCinematics _003C_003E4__this;

		private float _003Cv_003E5__2;

		private float _003Ct_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CFadeMusicBackIn_003Ed__42(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CIntroVideoPlaying_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionCinematics _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CIntroVideoPlaying_003Ed__40(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public Canvas CinematicsCanvas;

	public Animator startupLogosAnim;

	public CanvasGroup demoCTA;

	public DelusionGUI.MenuState nextState;

	public VideoPlayer videoPlayer;

	public RawImage videoPlayerImage;

	public AudioMixer mixer;

	public Action OnCinematicComplete;

	public CinemaState cinemaState;

	private CinematicsManager worldCinemaManager;

	[Header("Video Files")]
	public VideoClip introVideo1080p;

	public VideoClip introVideo4K;

	[Header("Dialogue Cinematics")]
	public CanvasGroup dialogueCutscenesCanvas;

	public PlayableDirector dialogueCutscenesAnim;

	public Vector3 fullsizeScale;

	public Vector3 smallScale;

	public Vector3 fullsizePos;

	public Vector3 smallPos;

	public RectTransform midgroundGroup;

	public Image cinematicBG;

	public Image cinematicMG;

	public Image cinematicFG;

	public Image cinematicChar;

	public Sprite blankSprite;

	private float oldMusicVolume;

	public DialogueCinematic[] dialogueCinematics;

	private Coroutine endCinematicInProgress;

	[CompilerGenerated]
	private static Action m_RestoreAudioSources;

	// Порт (batch69): статическое событие восстановления аудио.
	public static event Action RestoreAudioSources
	{
		[CompilerGenerated]
		add { m_RestoreAudioSources += value; }
		[CompilerGenerated]
		remove { m_RestoreAudioSources -= value; }
	}

	// Порт (batch69): катсцены — boot-логотипы, интро-видео, мировые Timeline, диалоговые спрайт-сцены, кредиты.
	private bool m_videoInit;

	public override void Init()
	{
		InitVideoPlayer();
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(false);
		}
		if (dialogueCutscenesCanvas != null)
		{
			dialogueCutscenesCanvas.alpha = 0f;
			dialogueCutscenesCanvas.gameObject.SetActive(false);
		}
		cinemaState = CinemaState.Inactive;
		UnityEngine.Debug.Log("[DelusionCinematics] Init (port)");
	}

	private void InitVideoPlayer()
	{
		if (videoPlayer == null || m_videoInit)
		{
			return;
		}
		m_videoInit = true;
		videoPlayer.loopPointReached += OnVideoEnd;
		videoPlayer.prepareCompleted += vp =>
		{
			if (videoPlayerImage != null)
			{
				videoPlayerImage.texture = vp.texture;
			}
		};
	}

	private IEnumerator DelayedLogoStart()
	{
		return null;
	}

	public override void OnDestroy()
	{
		if (videoPlayer != null)
		{
			videoPlayer.loopPointReached -= OnVideoEnd;
		}
	}

	public void ResetBootCinematics()
	{
		DisableAllBootCinematicObjs();
		cinemaState = CinemaState.Inactive;
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(false);
		}
	}

	public void StartBootCinematic(DelusionGUI.MenuState nextMenuState)
	{
		nextState = nextMenuState;
		cinemaState = CinemaState.BootCinematic;
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(true);
		}
		StartLogoAnimation();
	}

	public void EndBootCinematic()
	{
		if (cinemaState != CinemaState.BootCinematic)
		{
			return;
		}
		cinemaState = CinemaState.Inactive;
		DisableAllBootCinematicObjs();
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(false);
		}
		try
		{
			OnCinematicComplete?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionCinematics] OnCinematicComplete failed: {ex.Message}");
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleMenuCanvas(nextState, false);
		}
		UnityEngine.Debug.Log("[DelusionCinematics] EndBootCinematic");
	}

	public void StartIntroVideo()
	{
		InitVideoPlayer();
		if (videoPlayer == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionCinematics] StartIntroVideo: no VideoPlayer assigned");
			EndIntroVideo();
			return;
		}
		videoPlayer.clip = introVideo1080p != null ? introVideo1080p : introVideo4K;
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(true);
		}
		if (videoPlayerImage != null)
		{
			videoPlayerImage.gameObject.SetActive(true);
		}
		cinemaState = CinemaState.IntroVideo;
		videoPlayer.Prepare();
		videoPlayer.Play();
		UnityEngine.Debug.Log("[DelusionCinematics] StartIntroVideo (1080p on A51)");
	}

	private void OnVideoEnd(VideoPlayer vp)
	{
		EndIntroVideo();
	}

	private IEnumerator IntroVideoPlaying()
	{
		return null;
	}

	public void EndIntroVideo()
	{
		if (videoPlayer != null)
		{
			videoPlayer.Stop();
		}
		if (videoPlayerImage != null)
		{
			videoPlayerImage.gameObject.SetActive(false);
		}
		bool wasActive = cinemaState == CinemaState.IntroVideo;
		cinemaState = CinemaState.Inactive;
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(false);
		}
		if (wasActive)
		{
			try
			{
				OnCinematicComplete?.Invoke();
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning($"[DelusionCinematics] OnCinematicComplete failed: {ex.Message}");
			}
		}
	}

	private IEnumerator FadeMusicBackIn()
	{
		return null;
	}

	public void StartCredits()
	{
		cinemaState = CinemaState.CreditsCinematic;
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(true);
		}
		var sc = DelusionSceneControl.Instance;
		if (sc != null && !string.IsNullOrEmpty(sc.creditsScene))
		{
			sc.FadeAndLoadScene(sc.creditsScene);
		}
		UnityEngine.Debug.Log("[DelusionCinematics] StartCredits");
	}

	public void EndCredits()
	{
		cinemaState = CinemaState.Inactive;
		if (CinematicsCanvas != null)
		{
			CinematicsCanvas.gameObject.SetActive(false);
		}
		try
		{
			OnCinematicComplete?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionCinematics] EndCredits failed: {ex.Message}");
		}
	}

	private void DisableAllBootCinematicObjs()
	{
		if (startupLogosAnim != null)
		{
			startupLogosAnim.gameObject.SetActive(false);
		}
		if (demoCTA != null)
		{
			demoCTA.alpha = 0f;
			demoCTA.gameObject.SetActive(false);
		}
		if (videoPlayerImage != null)
		{
			videoPlayerImage.gameObject.SetActive(false);
		}
	}

	public void TrySkipCinematic()
	{
		switch (cinemaState)
		{
			case CinemaState.BootCinematic:
				EndBootCinematic();
				break;
			case CinemaState.IntroVideo:
				EndIntroVideo();
				break;
			case CinemaState.WorldCinematic:
				WorldCinematicEnded();
				break;
			case CinemaState.DialogueCinematic:
				EndDialogueCinematic();
				break;
			case CinemaState.CreditsCinematic:
				EndCredits();
				break;
			default:
				break;
		}
	}

	private void StartAnimation(Animator anim, DelusionGUI.MenuState nextMenuState)
	{
		nextState = nextMenuState;
		if (anim == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionCinematics] StartAnimation: null animator");
			return;
		}
		anim.gameObject.SetActive(true);
		if (anim.runtimeAnimatorController != null)
		{
			foreach (var p in anim.parameters)
			{
				if (p.name == "Start" && p.type == AnimatorControllerParameterType.Trigger)
				{
					anim.SetTrigger("Start");
					break;
				}
			}
		}
	}

	public void StartLogoAnimation()
	{
		cinemaState = CinemaState.BootCinematic;
		StartAnimation(startupLogosAnim, nextState);
	}

	public void StartDemoCTA()
	{
		cinemaState = CinemaState.BootCinematic;
		if (demoCTA != null)
		{
			demoCTA.gameObject.SetActive(true);
			demoCTA.alpha = 1f;
		}
		UnityEngine.Debug.Log("[DelusionCinematics] StartDemoCTA");
	}

	private bool FindWorldCinemaManager()
	{
		if (worldCinemaManager == null)
		{
			worldCinemaManager = FindObjectOfType<CinematicsManager>();
		}
		return worldCinemaManager != null;
	}

	private void WorldCinematicStarted(bool isFullspeed, bool canSkip, bool blocksRegionLoading)
	{
		cinemaState = CinemaState.WorldCinematic;
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.EnableWorldCinematics(true, isFullspeed, blocksRegionLoading);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCinematics(true, DelusionGUI.MenuState.cinematic);
		}
		UnityEngine.Debug.Log($"[DelusionCinematics] WorldCinematicStarted fullspeed={isFullspeed} canSkip={canSkip} blocksLoading={blocksRegionLoading}");
	}

	public void WorldCinematicEnded()
	{
		if (cinemaState != CinemaState.WorldCinematic)
		{
			return;
		}
		cinemaState = CinemaState.Inactive;
		endCinematicInProgress = null;
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.EnableWorldCinematics(false, false, false);
		}
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCinematics(false, DelusionGUI.MenuState.inactive);
		}
		try
		{
			OnCinematicComplete?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionCinematics] OnCinematicComplete failed: {ex.Message}");
		}
		UnityEngine.Debug.Log("[DelusionCinematics] WorldCinematicEnded");
	}

	private IEnumerator EndWorldCinematic()
	{
		return null;
	}

	private IEnumerator DelayedEndCall()
	{
		return null;
	}

	private bool CheckCinemaManager()
	{
		return FindWorldCinemaManager();
	}

	public void StartWorldCutsceneFromDialogue(string cutsceneID)
	{
		StartWorldCutscene(cutsceneID);
	}

	private IEnumerator DelayedWorldCutscene(string cutsceneID)
	{
		return null;
	}

	public void StartWorldCutscene(string cutsceneID)
	{
		if (!FindWorldCinemaManager())
		{
			UnityEngine.Debug.LogWarning("[DelusionCinematics] StartWorldCutscene: no CinematicsManager in scene");
			return;
		}
		string id = (cutsceneID ?? "").ToLowerInvariant();
		if (id.Contains("fortress"))
		{
			WorldCutscene_FortressCinematic();
		}
		else if (id.Contains("cutter"))
		{
			WorldCutscene_CutterCinematic();
		}
		else if (id.Contains("angel"))
		{
			WorldCutscene_AngelAwaken();
		}
		else if (id.Contains("vela"))
		{
			WorldCutscene_VelaKillPlayer();
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[DelusionCinematics] StartWorldCutscene: unknown id '{cutsceneID}'");
		}
	}

	public void WorldCutscene(PlayableDirector sceneToPlay, bool canSkip, bool blocksRegionLoading)
	{
		if (!FindWorldCinemaManager() || sceneToPlay == null)
		{
			UnityEngine.Debug.LogWarning("[DelusionCinematics] WorldCutscene: no manager/director");
			return;
		}
		worldCinemaManager.PlayScene(sceneToPlay);
		WorldCinematicStarted(false, canSkip, blocksRegionLoading);
	}

	public void WorldCutscene_FortressCinematic()
	{
		if (FindWorldCinemaManager()) WorldCutscene(worldCinemaManager.fortressScene, true, false);
	}

	public void WorldCutscene_CutterCinematic()
	{
		if (FindWorldCinemaManager()) WorldCutscene(worldCinemaManager.cutterLiftoff, true, false);
	}

	public void WorldCutscene_AngelAwaken()
	{
		if (FindWorldCinemaManager()) WorldCutscene(worldCinemaManager.angelAwaken, true, false);
	}

	public void WorldCutscene_VelaKillPlayer()
	{
		if (FindWorldCinemaManager()) WorldCutscene(worldCinemaManager.velaKillPlayer, true, false);
	}

	public void StartDialogueCinematic(string cinemaID)
	{
		var assets = GetDialogueCinemaAssets(cinemaID);
		if (assets == null)
		{
			UnityEngine.Debug.LogWarning($"[DelusionCinematics] StartDialogueCinematic: no assets for '{cinemaID}'");
			return;
		}
		cinemaState = CinemaState.DialogueCinematic;
		if (dialogueCutscenesCanvas != null)
		{
			dialogueCutscenesCanvas.gameObject.SetActive(true);
			dialogueCutscenesCanvas.alpha = 1f;
		}
		CalculateAssetPositions(assets.offsetMidground);
		if (cinematicBG != null) { cinematicBG.sprite = assets.backgroundSpite; cinematicBG.enabled = assets.backgroundSpite != null; }
		if (cinematicMG != null) { cinematicMG.sprite = assets.midgroundSprite; cinematicMG.enabled = assets.midgroundSprite != null; }
		if (cinematicFG != null) { cinematicFG.sprite = assets.foregroundSprite; cinematicFG.enabled = assets.foregroundSprite != null; }
		if (cinematicChar != null) { cinematicChar.sprite = assets.characterSprite; cinematicChar.enabled = assets.characterSprite != null; }
		if (dialogueCutscenesAnim != null)
		{
			dialogueCutscenesAnim.enabled = true;
			dialogueCutscenesAnim.time = 0;
			dialogueCutscenesAnim.Play();
		}
		WorldCinematicStarted(false, true, false);
		cinemaState = CinemaState.DialogueCinematic;
		UnityEngine.Debug.Log($"[DelusionCinematics] StartDialogueCinematic '{cinemaID}'");
	}

	public void ContinueDialogueCinematic(string cinemaID)
	{
	DialogueCinematic found = null;
	if (dialogueCinematics != null)
	{
		foreach (var a in dialogueCinematics)
		{
			if (a != null && a.cinematicID != null && a.cinematicID.Contains(cinemaID)) { found = a; break; }
		}
	}
	if (found == null)
	{
		UnityEngine.Debug.LogError("[DIALOGUE CINEMATIC] - Couldn't find CinemaID: " + cinemaID);
		return;
	}
	cinemaState = CinemaState.DialogueCinematic;
	if (dialogueCutscenesCanvas != null)
	{
		var child = dialogueCutscenesCanvas.transform.GetChild(0);
		if (child != null) child.gameObject.SetActive(true);
		dialogueCutscenesCanvas.gameObject.SetActive(true);
	}
	if (cinematicBG != null) cinematicBG.sprite = found.backgroundSpite;
	if (cinematicMG != null) cinematicMG.sprite = found.midgroundSprite != null ? found.midgroundSprite : blankSprite;
	if (cinematicFG != null) cinematicFG.sprite = found.foregroundSprite != null ? found.foregroundSprite : blankSprite;
	if (cinematicChar != null)
	{
		if (found.characterSprite == null)
		{
			cinematicChar.sprite = found.characterSprite;
			cinematicChar.gameObject.SetActive(true);
		}
		else cinematicChar.gameObject.SetActive(false);
	}
	if (midgroundGroup != null)
	{
		if (!found.offsetMidground)
		{
			midgroundGroup.sizeDelta = fullsizeScale;
			midgroundGroup.localPosition = fullsizePos;
		}
		else
		{
			midgroundGroup.sizeDelta = smallScale;
			midgroundGroup.localPosition = smallPos;
		}
	}
	if (dialogueCutscenesCanvas != null)
	{
		dialogueCutscenesCanvas.gameObject.SetActive(true);
		dialogueCutscenesCanvas.alpha = 1f;
	}
	if (dialogueCutscenesAnim != null) dialogueCutscenesAnim.Play();
	}

	private void CalculateAssetPositions(bool isOffset)
	{
		if (midgroundGroup == null)
		{
			return;
		}
		if (isOffset)
		{
			midgroundGroup.localScale = smallScale == Vector3.zero ? Vector3.one : smallScale;
			midgroundGroup.anchoredPosition = new Vector2(smallPos.x, smallPos.y);
		}
		else
		{
			midgroundGroup.localScale = fullsizeScale == Vector3.zero ? Vector3.one : fullsizeScale;
			midgroundGroup.anchoredPosition = new Vector2(fullsizePos.x, fullsizePos.y);
		}
	}

	public DialogueCinematic GetDialogueCinemaAssets(string cinemaID)
	{
		if (dialogueCinematics == null || string.IsNullOrEmpty(cinemaID))
		{
			return null;
		}
		foreach (var asset in dialogueCinematics)
		{
			if (asset != null && asset.cinematicID == cinemaID)
			{
				return asset;
			}
		}
		return null;
	}

	public void EndDialogueCinematic()
	{
		if (dialogueCutscenesAnim != null)
		{
			dialogueCutscenesAnim.Stop();
			dialogueCutscenesAnim.enabled = false;
		}
		if (dialogueCutscenesCanvas != null)
		{
			dialogueCutscenesCanvas.alpha = 0f;
			dialogueCutscenesCanvas.gameObject.SetActive(false);
		}
		if (cinemaState == CinemaState.DialogueCinematic)
		{
			cinemaState = CinemaState.WorldCinematic;
			WorldCinematicEnded();
		}
	}
}
