using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

[Serializable]
public class DelusionSettings : MonoSingleton<DelusionSettings>
{
	[CompilerGenerated]
	private sealed class _003CWaitForFiveSeconds_003Ed__69 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionSettings _003C_003E4__this;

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
		public _003CWaitForFiveSeconds_003Ed__69(int _003C_003E1__state)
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

	public GameSettings settings;

	public AudioMixer masterMixer;

	public Volume volumeURP;

	private ColorAdjustments colorAdjustments;

	private UnityEngine.Rendering.Universal.MotionBlur motionBlur;

	private UnityEngine.Rendering.Universal.Bloom bloom;

	private UnityEngine.Rendering.Universal.LensDistortion lensDistortion;

	private UnityEngine.Rendering.Universal.DepthOfField depthOfField;

	public Slider brightnessSlider;

	public Slider sensitivitySlider;

	public Slider fovSlider;

	public Slider musicVolSlider;

	public Slider voiceVolSlider;

	public Slider effectsVolSlider;

	public Slider cameraMotionSlider;

	public Text brightnessNUM;

	public Text sensitivityNUM;

	public Text fovNUM;

	public Text musicVolNUM;

	public Text effectsVolNUM;

	public LocalisedMenuText settingLanguageName;

	public Toggle fullScreenToggle;

	public LocalisedMenuText vSynchTextLabel;

	public Toggle vSynchToggle;

	public Toggle invertYToggle;

	public Toggle wobblyGraphics;

	public Toggle wobblyTextures;

	public Toggle retroResolution;

	private Resolution[] resolutions;

	public Resolution newResolution;

	public Resolution oldResolution;

	public Dropdown resolutionDropdown;

	public GameObject resolutionButtonPrefab;

	public GameObject resButtonParent;

	public ButtonResolution resMenuButton;

	public GameObject languageParent;

	public GameObject screenOptionsParent;

	public GameObject vSynchParent;

	[CompilerGenerated]
	private Action m_OnSettingsChanged;

	private const string DelusionSettingsKey = "DelusionSettings";

	public const float LookSensitivityMultiplier = 1f;

	// Порт (batch49): рабочие события + PlayerPrefs JSON по ключу "DelusionSettings" (константа базы).
	// Android: fullscreen/resolution — no-op; vSync, яркость, громкости микшера, FOV — применяем.
	public event Action OnSettingsChanged
	{
		[CompilerGenerated]
		add { m_OnSettingsChanged += value; }
		[CompilerGenerated]
		remove { m_OnSettingsChanged -= value; }
	}

	public override void Init()
	{
		TryGetEffectsSettings();
		if (settings == null)
		{
			settings = new GameSettings();
		}
		if (PlayerPrefs.HasKey(DelusionSettingsKey))
		{
			LoadSettings();
		}
		else
		{
			DefaultSettings();
			SavePlayerPrefsData();
		}
		ApplyBrightness();
		ApplyEffectsVolume();
		ApplyMusicVolume();
		ApplyVoiceoverVolume();
		ApplyFOV();
		ApplyVsynch();
		UnityEngine.Debug.Log($"[DelusionSettings] Init (port): lang={settings.currentLanguage} fx={settings.effectsVolume:F2} music={settings.musicVolume:F2} voice={settings.voiceoverVolume:F2} bright={settings.brightness:F2} fov={settings.defaultFieldOfView:F0}");
	}

	private void TryGetEffectsSettings()
	{
		if (volumeURP != null && volumeURP.profile != null)
		{
			volumeURP.profile.TryGet(out colorAdjustments);
			volumeURP.profile.TryGet(out motionBlur);
			volumeURP.profile.TryGet(out bloom);
			volumeURP.profile.TryGet(out lensDistortion);
			volumeURP.profile.TryGet(out depthOfField);
		}
	}

	public void OnMenuEnabled()
	{
	UnityEngine.Debug.Log("OnMenuEnabled");
	GetPlayerPrefsData();
	RefreshSettings();
	ResolutionStartup();
	}

	private void SetMenuLayout(DelusionGUI.MenuState menuState, bool console)
	{
	languageParent.SetActive(false);
	screenOptionsParent.SetActive(!console);
	if (menuState != DelusionGUI.MenuState.inactive)
	{
		vSynchTextLabel.key = "CAPFRAMERATE";
	}
	vSynchParent.SetActive(true);
	}

	public void SaveSettings()
	{
		SavePlayerPrefsData();
		try
		{
			m_OnSettingsChanged?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSettings] OnSettingsChanged failed: {ex.Message}");
		}
	}

	public void LoadSettings()
	{
	GetPlayerPrefsData();
	RefreshSettings();
	}

	public void RefreshSettings()
	{
	UnityEngine.Debug.Log("-- RefreshSettings --");
	UnityEngine.Application.targetFrameRate = settings.targetFrameRate;
	UnityEngine.Screen.fullScreen = settings.isFullscreen;
	if (fullScreenToggle != null)
	{
		UnityEngine.Debug.Log("fullScreenToggle.isOn:" + fullScreenToggle.isOn.ToString());
		fullScreenToggle.SetIsOnWithoutNotify(settings.isFullscreen);
	}
	UnityEngine.QualitySettings.vSyncCount = settings.vSynch ? 1 : 0;
	vSynchToggle.SetIsOnWithoutNotify(settings.vSynch);
	invertYToggle.SetIsOnWithoutNotify(settings.invertY);
	ApplyBrightness();
	sensitivitySlider.SetValueWithoutNotify(settings.lookSensitivity * 10f);
	sensitivityNUM.text = settings.lookSensitivity.ToString("0.0");
	settings.musicVolume = Mathf.Clamp(settings.musicVolume, 0f, 1f);
	masterMixer.SetFloat("musicVolume", Mathf.Log10(settings.musicVolume) * 20f);
	musicVolSlider.SetValueWithoutNotify(settings.musicVolume * 0.2f);
	settings.effectsVolume = Mathf.Clamp(settings.effectsVolume, 0f, 1f);
	masterMixer.SetFloat("effectsVolume", Mathf.Log10(settings.effectsVolume) * 20f);
	effectsVolSlider.SetValueWithoutNotify(settings.effectsVolume * 0.2f);
	settings.voiceoverVolume = Mathf.Clamp(settings.voiceoverVolume, 0f, 1f);
	masterMixer.SetFloat("voiceoverVolume", Mathf.Log10(settings.voiceoverVolume) * 20f);
	voiceVolSlider.SetValueWithoutNotify(settings.voiceoverVolume * 0.2f);
	fovSlider.SetValueWithoutNotify(settings.defaultFieldOfView);
	fovNUM.text = settings.defaultFieldOfView.ToString();
	wobblyGraphics.SetIsOnWithoutNotify(settings.wobblyGraphics);
	wobblyTextures.SetIsOnWithoutNotify(settings.wobblyTextures);
	RetroRenderFeature.enabled = settings.retroResolution;
	retroResolution.SetIsOnWithoutNotify(settings.retroResolution);
	cameraMotionSlider.SetValueWithoutNotify(settings.currentCameraMotion);
	UpdateLanguageLabel(settings.currentSettingLanguage);
	OnSettingsChanged?.Invoke();
	}

	public void DefaultSettings()
	{
	settings = new GameSettings();
	settings.currentSettingLanguage = -1;
	settings.isFullscreen = true;
	settings.targetFrameRate = 120;
	settings.vSynch = true;
	settings.lookSensitivity = 1.5f;
	settings.defaultFieldOfView = 60f;
	settings.currentCameraMotion = 0.75f;
	settings.musicVolume = 0.6f;
	settings.effectsVolume = 0.6f;
	settings.voiceoverVolume = 0.8f;
	settings.wobblyGraphics = true;
	settings.wobblyTextures = true;
	settings.retroResolution = true;
	HandleLanguageIndex(settings.currentSettingLanguage);
	PlayerPrefs.SetString("DelusionSettings", JsonUtility.ToJson(settings));
	PlayerPrefs.Save();
	RefreshSettings();
	var audio = DelusionAudio.Instance;
	if (audio != null) audio.PlayAudio(audio.menuClick);
	}

	private void GetPlayerPrefsData()
	{
		string json = ReadSettingsData();
		if (string.IsNullOrEmpty(json))
		{
			DefaultSettings();
			return;
		}
		try
		{
			var loaded = JsonUtility.FromJson<GameSettings>(json);
			if (loaded != null)
			{
				settings = loaded;
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionSettings] LoadSettings (port) failed, using defaults: {ex.Message}");
			DefaultSettings();
		}
	}

	private string ReadSettingsData()
	{
		return PlayerPrefs.GetString(DelusionSettingsKey, null);
	}

	private void SavePlayerPrefsData()
	{
		if (settings == null)
		{
			return;
		}
		PlayerPrefs.SetString(DelusionSettingsKey, JsonUtility.ToJson(settings));
		PlayerPrefs.Save();
	}

	private int ReturnLanguagesAmt()
	{
		return Enum.GetValues(typeof(DelusionLanguage)).Length;
	}

	public void SetLanguageAutomatic()
	{
		if (settings == null) settings = new GameSettings();
		settings.currentSettingLanguage = GameSettings.AUTO_LANGUAGE_INDEX;
		HandleLanguageIndex(GameSettings.AUTO_LANGUAGE_INDEX);
		SaveSettings();
	}

	public void ChangeLanguageRight()
	{
		if (settings == null) settings = new GameSettings();
		int amt = ReturnLanguagesAmt();
		int next = settings.currentSettingLanguage + 1;
		if (next >= amt) next = 0;
		HandleLanguageIndex(next);
		SaveSettings();
	}

	public void ChangeLanguageLeft()
	{
		if (settings == null) settings = new GameSettings();
		int amt = ReturnLanguagesAmt();
		int next = settings.currentSettingLanguage - 1;
		if (next < 0) next = amt - 1;
		HandleLanguageIndex(next);
		SaveSettings();
	}

	private void HandleLanguageIndex(int langIndex)
	{
		if (settings == null) settings = new GameSettings();
		settings.currentSettingLanguage = langIndex;
		settings.currentLanguage = langIndex == GameSettings.AUTO_LANGUAGE_INDEX
			? SystemLanguageToDelusionLanguage()
			: (DelusionLanguage)Mathf.Clamp(langIndex, 0, ReturnLanguagesAmt() - 1);
		UpdateLanguageLabel(langIndex);
		UnityEngine.Debug.Log($"[DelusionSettings] language index={langIndex} -> {settings.currentLanguage} (localization switch pending, EN texts in port)");
	}

	private void UpdateLanguageLabel(int langIndex)
	{
	if (langIndex == -1) settingLanguageName.key = "AUTOMATIC_LANGUAGE";
	else settingLanguageName.key = "THIS_LANGUAGE";
	}

	private DelusionLanguage SystemLanguageToDelusionLanguage()
	{
		switch (Application.systemLanguage)
		{
			case SystemLanguage.French: return DelusionLanguage.French;
			case SystemLanguage.German: return DelusionLanguage.German;
			case SystemLanguage.Spanish: return DelusionLanguage.Spanish;
			default: return DelusionLanguage.English;
		}
	}

	private void CheckFullscreen()
	{
	settings.isFullscreen = Screen.fullScreen;
	fullScreenToggle.isOn = Screen.fullScreen;
	}

	public void FillResolutionPanel()
	{
	if (resolutions == null) return;
	for (int i = 0; i < resolutions.Length; i++)
	{
		var instance = Instantiate<GameObject>(resolutionButtonPrefab, transform.position, transform.rotation);
		instance.transform.SetParent(resButtonParent.transform, false);
		var btn = instance.GetComponent<ButtonResolution>();
		btn.resolution = resolutions[i];
		btn.GenerateText();
	}
	}

	private bool CheckResolutionIsValid()
	{
		return newResolution.width > 0 && newResolution.height > 0;
	}

	private void ResolutionStartup()
	{
	var current = Screen.currentResolution;
	if (current.width < 10 || current.height < 10)
	{
		var main = Display.main;
		Screen.SetResolution(main.systemWidth, main.systemHeight, Screen.fullScreen);
	}
	resolutions = Screen.resolutions.Select(r => new Resolution { width = r.width, height = r.height }).Distinct().ToArray();
	foreach (var res in resolutions)
	{
		if (res.width == Screen.width && res.height == Screen.height)
		{
			UnityEngine.Debug.Log("Resolution Match Found" + res.ToString());
			settings.currentResWidth = res.width;
			settings.currentResHeight = res.height;
		}
	}
	}

	private void ResolutionStartupConsole()
	{
	Screen.SetResolution(1920, 1080, true);
	}

	private Resolution FindResolution(int width, int height)
	{
		foreach (var res in Screen.resolutions)
		{
			if (res.width == width && res.height == height)
			{
				return res;
			}
		}
		return Screen.currentResolution;
	}

	public void SetResolution(Resolution newRes)
	{
	StopAllCoroutines();
	oldResolution = Screen.currentResolution;
	newResolution = newRes;
	UnityEngine.Debug.Log("setting new resolution: " + newResolution.ToString());
	Screen.SetResolution(newResolution.width, newResolution.height, Screen.fullScreen);
	DelusionMenu.Instance.ActivateConfirm_ChangeResolution();
	StartCoroutine(WaitForFiveSeconds());
	}

	private void SetResolutionInstant(Resolution newRes)
	{
	newResolution = newRes;
	UnityEngine.Debug.Log("setting new resolution: " + newResolution.ToString());
	Screen.SetResolution(newResolution.width, newResolution.height, Screen.fullScreen);
	}

	[IteratorStateMachine(typeof(_003CWaitForFiveSeconds_003Ed__69))]
	private IEnumerator WaitForFiveSeconds()
	{
	yield return new WaitForSecondsRealtime(5f);
	TimerFinished();
	}

	private void TimerFinished()
	{
	var menu = DelusionMenu.Instance;
	if (menu != null && menu.confirmScreenActive) menu.DeactivateConfirmScreen();
	Screen.SetResolution(oldResolution.width, oldResolution.height, Screen.fullScreen);
	StopAllCoroutines();
	}

	public void RevertResolution()
	{
	Screen.SetResolution(oldResolution.width, oldResolution.height, Screen.fullScreen);
	StopAllCoroutines();
	}

	public void KeepResolution()
	{
	settings.currentResWidth = newResolution.width;
	settings.currentResHeight = newResolution.height;
	StopAllCoroutines();
	}

	public void ToggleFullscreen()
	{
	settings.isFullscreen = !settings.isFullscreen;
	PlayerPrefs.SetString("DelusionSettings", JsonUtility.ToJson(settings));
	PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyFullscreen()
	{
	Screen.fullScreen = settings.isFullscreen;
	if (fullScreenToggle != null)
	{
		UnityEngine.Debug.Log("fullScreenToggle.isOn:" + fullScreenToggle.isOn.ToString());
		fullScreenToggle.SetIsOnWithoutNotify(settings.isFullscreen);
	}
	}

	public void ToggleVSynch()
	{
	settings.vSynch = !settings.vSynch;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyVsynch()
	{
	UnityEngine.QualitySettings.vSyncCount = settings.vSynch ? 1 : 0;
	vSynchToggle.SetIsOnWithoutNotify(settings.vSynch);
	}

	public void ToggleInvertY()
	{
	settings.invertY = !settings.invertY;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyInvertY()
	{
		// Инверсия Y применяется в PlayerLook при порте инпута (поле invertY читает DelusionInput-мост).
		var look = FindObjectOfType<PlayerLook>();
		UnityEngine.Debug.Log($"[DelusionSettings] ApplyInvertY={(settings != null && settings.invertY)} lookFound={look != null}");
	}

	public void SetBrightness()
	{
	settings.brightness = brightnessSlider.value * 10f;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	public void ApplyBrightness()
	{
		if (settings == null)
		{
			return;
		}
		TryGetEffectsSettings();
		if (colorAdjustments != null)
		{
			// brightness 1 = нейтрально; диапазон примерно 0..2.
			colorAdjustments.postExposure.value = settings.brightness - 1f;
		}
	}

	public void SetMouseSensitivity()
	{
	settings.lookSensitivity = sensitivitySlider.value * 0.1f;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	public void ApplyMouseSensitivity()
	{
	sensitivitySlider.value = settings.lookSensitivity * 10f;
	sensitivityNUM.text = settings.lookSensitivity.ToString("0.0");
	}

	public void SetCameraMotion()
	{
	settings.currentCameraMotion = Mathf.Clamp01(cameraMotionSlider.value);
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	public void ApplyCameraMotion()
	{
	cameraMotionSlider.value = settings.currentCameraMotion;
	}

	public void SetEffectsVolume()
	{
	settings.effectsVolume = effectsVolSlider.value * 5f;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyEffectsVolume()
	{
	settings.effectsVolume = Mathf.Clamp(settings.effectsVolume, 0f, 1f);
	masterMixer.SetFloat("effectsVolume", Mathf.Log10(settings.effectsVolume) * 20f);
	}

	public void SetMusicVolume()
	{
	settings.musicVolume = musicVolSlider.value * 5f;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyMusicVolume()
	{
	settings.musicVolume = Mathf.Clamp(settings.musicVolume, 0f, 1f);
	masterMixer.SetFloat("musicVolume", Mathf.Log10(settings.musicVolume) * 20f);
	}

	public void SetVoiceoverVolume()
	{
	settings.voiceoverVolume = voiceVolSlider.value * 5f;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyVoiceoverVolume()
	{
	settings.voiceoverVolume = Mathf.Clamp(settings.voiceoverVolume, 0f, 1f);
	masterMixer.SetFloat("voiceoverVolume", Mathf.Log10(settings.voiceoverVolume) * 20f);
	}

	public void SetFOV()
	{
	settings.defaultFieldOfView = fovSlider.value;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyFOV()
	{
		if (settings == null || settings.defaultFieldOfView <= 0f)
		{
			return;
		}
		var dm = DelusionManager.Instance;
		if (dm != null)
		{
			dm.SetPlayerFOV(settings.defaultFieldOfView);
		}
	}

	public void SetWobblyGraphics()
	{
	settings.wobblyGraphics = !settings.wobblyGraphics;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyWobblyGraphics()
	{
	wobblyGraphics.SetIsOnWithoutNotify(settings.wobblyGraphics);
	}

	public void SetWobblyTextures()
	{
	settings.wobblyTextures = !settings.wobblyTextures;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyWobblyTextures()
	{
	wobblyTextures.SetIsOnWithoutNotify(settings.wobblyTextures);
	}

	public void SetRetroResolution()
	{
	settings.retroResolution = !settings.retroResolution;
	UnityEngine.PlayerPrefs.SetString("DelusionSettings", UnityEngine.JsonUtility.ToJson(settings));
	UnityEngine.PlayerPrefs.Save();
	RefreshSettings();
	}

	private void ApplyRetroResolution()
	{
	if (settings == null) return;
	RetroRenderFeature.enabled = settings.retroResolution;
	if (retroResolution != null) retroResolution.SetIsOnWithoutNotify(settings.retroResolution);
	}

	public void DrunkFilters(int amount)
	{
	if (motionBlur == null || bloom == null || lensDistortion == null || depthOfField == null) TryGetEffectsSettings();
	if (amount >= 1)
	{
		motionBlur.active = true;
		bloom.active = true;
		lensDistortion.active = true;
		depthOfField.active = true;
		bloom.intensity.Override(amount * 15f);
		lensDistortion.intensity.Override(amount * 0.1f);
		depthOfField.focusDistance.Override(amount == 2 ? 1f : 1.25f);
		depthOfField.aperture.Override(1f);
		motionBlur.intensity.Override(amount * 0.27777779f);
	}
	else
	{
		motionBlur.active = false;
		bloom.active = false;
		lensDistortion.active = false;
		depthOfField.active = false;
	}
	}

	public void ColorFilter_Enable(UnityEngine.Rendering.PostProcessing.ColorParameter newColor)
	{
		TryGetEffectsSettings();
		if (colorAdjustments != null && newColor != null)
		{
			colorAdjustments.colorFilter.value = newColor.value;
			colorAdjustments.colorFilter.overrideState = true;
		}
	}
}
