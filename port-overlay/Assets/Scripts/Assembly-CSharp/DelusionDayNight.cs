using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class DelusionDayNight : MonoSingleton<DelusionDayNight>
{
	public enum SkyboxType
	{
		Skyrealms = 0,
		Underlands = 1
	}

	private float _starTimeSeconds;

	private float _starTimeHours;

	public bool starIsActive;

	private bool manualChange;

	public Events.NewDay OnNewDay;

	[CompilerGenerated]
	private Action m_DayPassed;

	[CompilerGenerated]
	private Action m_OnTypeOfDayChanged;

	[CompilerGenerated]
	private Action m_OnRest;

	[CompilerGenerated]
	private Action m_CWKSnowChanged;

	private int hourAfterScreenFade;

	public TypeOfDay typeOfDay;

	private TypeOfDay newTypeOfDay;

	public bool restingInBed;

	public bool badSleep;

	public bool playerCannotRest;

	public Material skyrealmsSkybox;

	public Material skyrealmsSkybox_Truth;

	public Material underlandsSkybox;

	public Material underlandsSkybox_Truth;

	public ColorParameter defaultColorFilter;

	public SkyboxType activeSkybox;

	private bool waitingForScreenFade;

	[Header("FOG SETTINGS:")]
	private float currentFogStart;

	private float currentFogDistance;

	private Color currentFogColor;

	private bool fogSettingsSet;

	[Header("FOG DEFAULTS:")]
	public FogSettings defaultFog;

	private bool scopeFogActive;

	private bool lightningFogActive;

	// Порт (batch50): модель времени — секунды в сутках (0..86400), 1 игровая секунда = 1/60 реальной
	// при обычном ходе (полный день ≈ 24 мин), PassTime(amount) — amount в ИГРОВЫХ ЧАСАХ.
	// Точные константы оригинала не подтверждены дампом; SleepUntil* ставят час напрямую и от константы не зависят.
	private const float SecondsPerDay = 1440f;

	public float starTimeSeconds => _starTimeSeconds;

	public float starTimeHours => _starTimeHours;

	// Порт: рабочие аксессоры событий (в базе пусты).
	public event Action DayPassed
	{
		[CompilerGenerated]
		add { m_DayPassed += value; }
		[CompilerGenerated]
		remove { m_DayPassed -= value; }
	}

	public event Action OnTypeOfDayChanged
	{
		[CompilerGenerated]
		add { m_OnTypeOfDayChanged += value; }
		[CompilerGenerated]
		remove { m_OnTypeOfDayChanged -= value; }
	}

	public event Action OnRest
	{
		[CompilerGenerated]
		add { m_OnRest += value; }
		[CompilerGenerated]
		remove { m_OnRest -= value; }
	}

	public event Action CWKSnowChanged
	{
		[CompilerGenerated]
		add { m_CWKSnowChanged += value; }
		[CompilerGenerated]
		remove { m_CWKSnowChanged -= value; }
	}

	public override void Init()
	{
		_starTimeHours = _starTimeSeconds / 120f;
		CalculateTypeOfDay();
		newTypeOfDay = typeOfDay;
		starIsActive = true;
		if (defaultFog != null)
		{
			DefaultFogSettings_Reset();
		}
		DisplayTimeInLog();
		UnityEngine.Debug.Log("[DelusionDayNight] Init (port)");
	}

	private void OnEnable()
	{
	if (DelusionGUI.Instance != null)
	{
		DelusionGUI.Instance.OnScreenFadeComplete += ScreenFadeEnded;
	}
	}

	private void OnDisable()
	{
	if (DelusionGUI.Instance != null)
	{
		DelusionGUI.Instance.OnScreenFadeComplete -= ScreenFadeEnded;
	}
	}

	public void ResetDayNight()
	{
		// Оригинал (batch104, декомпиляция): только сброс color-фильтра к дефолтному, время не трогает.
		ColorFilter_Change(defaultColorFilter);
	}

	private void Update()
	{
		// Оригинал (batch104): при manualChange кадр пропускается и флаг сбрасывается;
		// иначе seconds += Time.deltaTime (день = 1440с, час = 120с).
		if (!starIsActive)
		{
			return;
		}
		if (manualChange)
		{
			manualChange = false;
			return;
		}
		var regions = DelusionRegions.Instance;
		if (regions == null || !regions.playerInSubRegion)
		{
			_starTimeSeconds += Time.deltaTime;
		}
		if (_starTimeSeconds >= SecondsPerDay)
		{
			_starTimeSeconds -= SecondsPerDay;
			DayHasPassed();
		}
		CalculateTypeOfDay();
		if (newTypeOfDay != typeOfDay)
		{
			TypeOfDayHasChanged();
		}
		_starTimeHours = _starTimeSeconds / 120f;
	}

	private void AdvanceSeconds(float delta)
	{
		_starTimeSeconds += delta;
		while (_starTimeSeconds >= SecondsPerDay)
		{
			_starTimeSeconds -= SecondsPerDay;
			DayHasPassed();
		}
		if (_starTimeSeconds < 0f)
		{
			_starTimeSeconds = 0f;
		}
		_starTimeHours = _starTimeSeconds / 120f;
		CalculateTypeOfDay();
		if (newTypeOfDay != typeOfDay)
		{
			TypeOfDayHasChanged();
		}
	}

	public void ResetTimeWithoutEvents()
	{
		// Сброс без событий — время ставится прямыми вызовами SetHour/SetSeconds дальше.
		manualChange = false;
	}

	public void DisplayTimeInLog()
	{
	UnityEngine.Debug.Log("Time in seconds: " + _starTimeSeconds.ToString());
	UnityEngine.Debug.Log("Time in hours: " + _starTimeSeconds.ToString());
	}

	public void PassTime(float increaseAmount)
	{
		// Оригинал (batch104): amount — секунды, прибавляются напрямую, wrap один раз.
		_starTimeSeconds += increaseAmount;
		if (_starTimeSeconds >= SecondsPerDay)
		{
			_starTimeSeconds -= SecondsPerDay;
			DayHasPassed();
		}
		CalculateTypeOfDay();
		if (newTypeOfDay != typeOfDay)
		{
			TypeOfDayHasChanged();
		}
		DisplayTimeInLog();
	}

	private void CalculateTypeOfDay()
	{
		// Оригинал (batch104): Noon при sec<180 или sec>1260; Dusk <540; Night <900; иначе Dawn.
		float sec = _starTimeSeconds;
		if (sec < 180f || sec > 1260f)
		{
			newTypeOfDay = TypeOfDay.Noon;
		}
		else if (sec < 540f)
		{
			newTypeOfDay = TypeOfDay.Dusk;
		}
		else if (sec < 900f)
		{
			newTypeOfDay = TypeOfDay.Night;
		}
		else
		{
			newTypeOfDay = TypeOfDay.Dawn;
		}
	}

	private void TypeOfDayHasChanged()
	{
		typeOfDay = newTypeOfDay;
		UnityEngine.Debug.Log($"[DelusionDayNight] type of day -> {typeOfDay} at {_starTimeHours:F1}h");
		try
		{
			m_OnTypeOfDayChanged?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionDayNight] OnTypeOfDayChanged failed: {ex.Message}");
		}
		if (fogSettingsSet)
		{
			DefaultFogSettings_Reset();
		}
	}

	public void WaitHours(int hours)
	{
		// Оригинал (batch104): manualChange=true, target=(int)floor(hours)+hours, wrap >12 одним вычитанием, SetHour(target,true).
		manualChange = true;
		int currentHour = Mathf.FloorToInt(_starTimeHours);
		UnityEngine.Debug.Log("currentHour:" + currentHour);
		int target = currentHour + hours;
		if (target > 12)
		{
			target -= 12;
		}
		SetHour(target, true);
	}

	public void SetSeconds(float seconds)
	{
		_starTimeSeconds = Mathf.Repeat(seconds, SecondsPerDay);
		_starTimeHours = _starTimeSeconds / 120f;
		CalculateTypeOfDay();
		if (newTypeOfDay != typeOfDay)
		{
			TypeOfDayHasChanged();
		}
	}

	public void SetHour(int hour, bool timeIsPassing)
	{
		// Оригинал (batch104): manualChange=true; если часы назад и timeIsPassing — DayHasPassed; sec = hour*120.
		UnityEngine.Debug.Log("Setting Hour");
		manualChange = true;
		if (_starTimeHours > hour && timeIsPassing)
		{
			DayHasPassed();
		}
		_starTimeSeconds = hour * 120f;
	}

	private void DayHasPassed()
	{
		int days = 1;
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			ds.characterStats.daysPlayed++;
			days = ds.characterStats.daysPlayed;
			// ISIL DayHasPassed: больше 9 прожитых дней — ачивка "37_DAYS" и факт "StayTenDays".
			var dmDays = DelusionManager.Instance;
			if (days > 9 && dmDays != null)
			{
				dmDays.TriggerSteamAchievement_AndFact("37_DAYS", "StayTenDays");
			}
		}
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			int factDays;
			save.Facts.GetFact("daysPlayed", out factDays);
			factDays++;
			save.Facts.SetFact("daysPlayed", factDays);
			days = Mathf.Max(days, factDays);
			save.TriggerFactEvent();
		}
		UnityEngine.Debug.Log($"[DelusionDayNight] day passed! total days={days}");
		try
		{
			if (OnNewDay != null)
			{
				OnNewDay.Invoke(days);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionDayNight] OnNewDay failed: {ex.Message}");
		}
		try
		{
			m_DayPassed?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionDayNight] DayPassed failed: {ex.Message}");
		}
	}

	public bool RootPassTime(bool isRestingInBed, bool isBadSleep)
	{
		// Порт (batch50): корневой проход времени при отдыхе в кровати.
		if (playerCannotRest && isRestingInBed)
		{
			UnityEngine.Debug.LogWarning("[DelusionDayNight] RootPassTime: playerCannotRest");
			return false;
		}
		restingInBed = isRestingInBed;
		badSleep = isBadSleep;
		if (isRestingInBed)
		{
			PassTimeResting();
		}
		return true;
	}

	private void SleepUntilHour(float targetHour)
	{
		float current = _starTimeSeconds;
		float target = targetHour * 120f;
		float delta = target - current;
		if (delta <= 0f)
		{
			delta += SecondsPerDay;
		}
		waitingForScreenFade = true;
		AdvanceSeconds(delta);
		hourAfterScreenFade = Mathf.FloorToInt(_starTimeHours);
		ScreenFadeEnded();
	}

	public void SleepUntilDawn()
	{
		SleepUntilHour(9f);
	}

	public void SleepUntilNoon()
	{
		SleepUntilHour(11f);
	}

	public void SleepUntilDusk()
	{
		SleepUntilHour(3f);
	}

	public void SleepUntilNight()
	{
		SleepUntilHour(6f);
	}

	private void PassTimeResting()
	{
		// Сон в кровати — до рассвета (6:00 следующих суток, если уже позже).
		SleepUntilDawn();
		try
		{
			m_OnRest?.Invoke();
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning($"[DelusionDayNight] OnRest failed: {ex.Message}");
		}
	}

	private void ScreenFadeEnded()
	{
		if (!waitingForScreenFade)
		{
			return;
		}
		if (Mathf.FloorToInt(_starTimeHours) != hourAfterScreenFade)
		{
			return;
		}
		waitingForScreenFade = false;
		// по ISIL ScreenFadeEnded: плохой сон даёт половину, обычный сон в кровати восстанавливает всё
		if (restingInBed)
		{
			var stats = DelusionStats.Instance;
			if (stats != null)
			{
				if (badSleep) stats.RestoreHalfStats();
				else stats.RestoreAllStats();
			}
			restingInBed = false;
			var gui = DelusionGUI.instance;
			if (gui != null && gui.gamePanelState == DelusionGUI.GamePanelState.activeRest) gui.DeactivateGUI();
		}
		UnityEngine.Debug.Log($"[DelusionDayNight] screen fade ended at {_starTimeHours:F1}h type={typeOfDay}");
	}

	public void CancelRest()
	{
		restingInBed = false;
		waitingForScreenFade = false;
		UnityEngine.Debug.Log("[DelusionDayNight] CancelRest");
	}

	private void ApplyFogValues()
	{
		RenderSettings.fog = true;
		RenderSettings.fogStartDistance = currentFogStart;
		RenderSettings.fogEndDistance = currentFogDistance;
		RenderSettings.fogColor = currentFogColor;
		fogSettingsSet = true;
	}

	public void DefaultFogSettings_Reset()
	{
		if (defaultFog == null)
		{
			return;
		}
		currentFogStart = defaultFog.fogStart;
		currentFogDistance = defaultFog.fogDistance;
		currentFogColor = defaultFog.fogColor;
		ApplyFogValues();
	}

	public void DefaultFogSettings_Change(FogSettings newSettings)
	{
		if (newSettings == null)
		{
			return;
		}
		defaultFog = newSettings;
		DefaultFogSettings_Reset();
	}

	public void ChangeFog(bool overrideCurrent, float newEndDist)
	{
		ChangeFog(overrideCurrent, newEndDist, currentFogStart, currentFogColor);
	}

	public void ChangeFog(bool overrideCurrent, float newEndDist, float newStartDist)
	{
		ChangeFog(overrideCurrent, newEndDist, newStartDist, currentFogColor);
	}

	public void ChangeFog(bool overrideCurrent, float newEndDist, Color newColor)
	{
		ChangeFog(overrideCurrent, newEndDist, currentFogStart, newColor);
	}

	public void ChangeFog(bool overrideCurrent, float newEndDist, float newStartDist, Color newColor)
	{
		if (!overrideCurrent && (scopeFogActive || lightningFogActive))
		{
			UnityEngine.Debug.Log("[DelusionDayNight] ChangeFog ignored: scope/lightning fog active");
			return;
		}
		currentFogDistance = newEndDist;
		currentFogStart = newStartDist;
		currentFogColor = newColor;
		ApplyFogValues();
	}

	public void ReturnCurrentFog()
	{
		if (fogSettingsSet)
		{
			ApplyFogValues();
		}
	}

	public void ScopeFog()
	{
		scopeFogActive = true;
		float far = currentFogDistance > 0f ? currentFogDistance * 3f : 1500f;
		RenderSettings.fogEndDistance = far;
		UnityEngine.Debug.Log($"[DelusionDayNight] ScopeFog far={far:F0}");
	}

	public void ScopeFog_End()
	{
		scopeFogActive = false;
		ReturnCurrentFog();
	}

	public void LightningFog()
	{
		lightningFogActive = true;
		RenderSettings.fogColor = Color.Lerp(currentFogColor, Color.white, 0.5f);
		if (currentFogDistance > 0f)
		{
			RenderSettings.fogEndDistance = currentFogDistance * 0.5f;
		}
	}

	public void LightningFog_End()
	{
		lightningFogActive = false;
		ReturnCurrentFog();
	}

	public void SkyboxChange(SkyboxType sky)
	{
		activeSkybox = sky;
		Material mat = sky == SkyboxType.Underlands ? underlandsSkybox : skyrealmsSkybox;
		if (mat != null)
		{
			RenderSettings.skybox = mat;
		}
		UnityEngine.Debug.Log($"[DelusionDayNight] SkyboxChange -> {sky}");
	}

	public void SkyboxDefault()
	{
		SkyboxChange(activeSkybox);
	}

	public void SkyboxTruth(bool isActive)
	{
		Material mat;
		if (activeSkybox == SkyboxType.Underlands)
		{
			mat = isActive ? underlandsSkybox_Truth : underlandsSkybox;
		}
		else
		{
			mat = isActive ? skyrealmsSkybox_Truth : skyrealmsSkybox;
		}
		if (mat != null)
		{
			RenderSettings.skybox = mat;
		}
		UnityEngine.Debug.Log($"[DelusionDayNight] SkyboxTruth active={isActive}");
	}

	public void ColorFilter_Change(ColorParameter colorParam)
	{
		var settings = DelusionSettings.Instance;
		if (settings != null)
		{
			settings.ColorFilter_Enable(colorParam);
		}
	}

	public void ColorFilter_Disable()
	{
		ColorFilter_Change(defaultColorFilter);
	}

	public void ChangeCWKSnowLevel(int level)
	{
	DelusionSave.Instance.Facts.SetFact("CWK_SnowLevel", level);
	m_CWKSnowChanged?.Invoke();
	}
}
