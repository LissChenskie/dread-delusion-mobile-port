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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
			throw new System.NotSupportedException();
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
		var mgr = DelusionManager.Instance;
		if (mgr != null) mgr.OnGameReset += ResetBootCinematics;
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
	if (videoPlayer == null || m_videoInit) return;
	m_videoInit = true;
	videoPlayer.clip = UnityEngine.Screen.height >= 2160 ? introVideo4K : introVideo1080p;
	int rtW = 1920;
	int rtH = 1080;
	if (UnityEngine.Screen.height >= 2160) { rtW = 3840; rtH = 2160; }
	var rt = new RenderTexture(rtW, rtH, 0);
	rt.depthStencilFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.D24_UNorm_S8_UInt;
	if (rt.IsCreated()) rt.Release();
	rt.Create();
	videoPlayer.targetTexture = rt;
	GL.Clear(true, true, Color.black);
	if (videoPlayerImage != null) videoPlayerImage.texture = rt;
	videoPlayer.Prepare();
	}

	private IEnumerator DelayedLogoStart()
	{
	yield return null;
	StartLogoAnimation();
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
	cinemaState = CinemaState.BootCinematic;
	if (mixer != null)
	{
		float v;
		mixer.GetFloat("musicVolume", out v);
		oldMusicVolume = v;
		// Константа [0x181DAFF48] не разрешена; принято -80 (mute).
		mixer.SetFloat("musicVolume", -80f);
	}
	nextState = nextMenuState;
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ToggleCinematics(true, DelusionGUI.MenuState.cinematic);
	if (CinematicsCanvas != null) CinematicsCanvas.gameObject.SetActive(true);
	}

	public void EndBootCinematic()
	{
	StartIntroVideo();
	}

	public void StartIntroVideo()
	{
	if (videoPlayer == null) return;
	videoPlayer.skipOnDrop = false;
	cinemaState = CinemaState.IntroVideo;
	var child = videoPlayer.transform.GetChild(0);
	if (child != null) child.gameObject.SetActive(true);
	videoPlayer.gameObject.SetActive(true);
	videoPlayer.Play();
	videoPlayer.loopPointReached += OnVideoEnd;
	}

	private void OnVideoEnd(VideoPlayer vp)
	{
		EndIntroVideo();
	}

	private IEnumerator IntroVideoPlaying()
	{
	while (videoPlayer != null && videoPlayer.isPlaying) yield return null;
	EndIntroVideo();
	}

	public void EndIntroVideo()
	{
	cinemaState = CinemaState.Inactive;
	StartCoroutine(FadeMusicBackIn());
	UnityEngine.Debug.Log("[CINEMATICS] (1) Disabling Cinematics.");
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ToggleCinematics(false, nextState);
	DisableAllBootCinematicObjs();
	if (OnCinematicComplete != null) OnCinematicComplete.Invoke();
	if (m_RestoreAudioSources != null) m_RestoreAudioSources.Invoke();
	}

	private IEnumerator FadeMusicBackIn()
	{
	float t = 0f;
	float startVol = -80f;
	while (mixer != null)
	{
		float cur;
		mixer.GetFloat("musicVolume", out cur);
		if (cur >= oldMusicVolume) { mixer.SetFloat("musicVolume", oldMusicVolume); yield break; }
		t += Time.deltaTime;
		// Константа [0x181DAFC1C] не разрешена; принята 0.5.
		float v = Mathf.Lerp(startVol, oldMusicVolume, Mathf.Clamp01(t * 0.5f));
		mixer.SetFloat("musicVolume", v);
		yield return null;
	}
	}

	public void StartCredits()
	{
	cinemaState = CinemaState.CreditsCinematic;
	var gui = DelusionGUI.Instance;
	if (gui != null) gui.ToggleCinematics(true, DelusionGUI.MenuState.cinematic);
	}

	public void EndCredits()
	{
	cinemaState = CinemaState.Inactive;
	if (OnCinematicComplete != null) OnCinematicComplete.Invoke();
	var dm = DelusionManager.Instance;
	if (dm != null) dm.ReturnToTitle();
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
	StartBootCinematic(nextMenuState);
	if (anim == null) return;
	anim.gameObject.SetActive(true);
	anim.SetTrigger("activate");
	anim.Play("CinematicStart");
	}

	public void StartLogoAnimation()
	{
		StartAnimation(startupLogosAnim, DelusionGUI.MenuState.title);
	}

	public void StartDemoCTA()
	{
	StartBootCinematic(DelusionGUI.MenuState.inactive);
	if (demoCTA != null)
	{
		demoCTA.gameObject.SetActive(true);
		demoCTA.alpha = 1f;
	}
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
	var rsm = RegionSceneManager.Instance;
	System.Func<bool> ready = () => rsm == null || !rsm.IsLoadingOrUnloading();
	yield return new WaitUntil(ready);
	var dm = DelusionManager.Instance;
	if (dm != null) dm.UpdateState((DelusionManager.GameState)9);
	var actions = DelusionPlayerActions.Instance;
	if (actions != null) actions.playerState = DelusionPlayerActions.PlayerState.ScreenFade;
	var gui = DelusionGUI.Instance;
	if (gui != null && gui.fadeCanvasScript != null)
	{
		gui.fadeCanvasScript.gameObject.SetActive(true);
		gui.fadeCanvasScript.StartScreenFadeWhile(1f, ready, false, false);
	}
	yield return new WaitForSecondsRealtime(1f);
	if (dm != null) dm.EnableWorldCinematics(false, true, false);
	cinemaState = CinemaState.Inactive;
	CheckCinemaManager();
	StopCoroutine("DelayedEndCall");
	StartCoroutine("DelayedEndCall");
	if (gui != null) gui.ToggleCinematics(false, nextState);
	}

	private IEnumerator DelayedEndCall()
	{
	var note = DelusionNote.Instance;
	if (note != null) note.DebugAndConsole("[CINEMATICS] - OnCinematicComplete");
	yield return null;
	if (OnCinematicComplete != null) OnCinematicComplete.Invoke();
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
	yield return null;
	if (cutsceneID != null && cutsceneID.Contains("angelAwaken"))
	{
		if (CheckCinemaManager() && worldCinemaManager != null && worldCinemaManager.angelAwaken != null)
		{
			worldCinemaManager.PlayScene(worldCinemaManager.angelAwaken);
			WorldCinematicStarted(true, true, false);
		}
		yield break;
	}
	if (cutsceneID != null && cutsceneID.Contains("velaKillPlayer"))
	{
		if (CheckCinemaManager() && worldCinemaManager != null && worldCinemaManager.velaKillPlayer != null)
		{
			worldCinemaManager.PlayScene(worldCinemaManager.velaKillPlayer);
			WorldCinematicStarted(true, true, false);
		}
		yield break;
	}
	UnityEngine.Debug.LogError("[WRONG CUTSCENE ID");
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
	if (dialogueCutscenesAnim != null) dialogueCutscenesAnim.Stop();
	ContinueDialogueCinematic(cinemaID);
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
	if (cinemaState != CinemaState.DialogueCinematic) return;
	cinemaState = CinemaState.Inactive;
	UnityEngine.Debug.Log("[CINEMATICS] (1) Disabling Cinematics.");
	if (dialogueCutscenesCanvas != null)
	{
		dialogueCutscenesCanvas.alpha = 0f;
		dialogueCutscenesCanvas.gameObject.SetActive(false);
		var child = dialogueCutscenesCanvas.transform.GetChild(0);
		if (child != null) child.gameObject.SetActive(false);
	}
	if (OnCinematicComplete != null) OnCinematicComplete.Invoke();
	}
}
