using System;

[Serializable]
public class GameSettings
{
	public const int AUTO_LANGUAGE_INDEX = -1;

	public int currentSettingLanguage;

	public DelusionLanguage currentLanguage;

	public int currentResWidth;

	public int currentResHeight;

	public bool isFullscreen;

	public float brightness;

	public int targetFrameRate;

	public bool vSynch;

	public float lookSensitivity;

	public bool invertY;

	public float defaultFieldOfView;

	public float currentCameraMotion;

	public float musicVolume;

	public float effectsVolume;

	public float voiceoverVolume;

	public bool wobblyGraphics;

	public bool wobblyTextures;

	public bool retroResolution;

	public GameSettings()
	{
		currentSettingLanguage = -1;
		isFullscreen = true;
		targetFrameRate = 120;
		vSynch = true;
		lookSensitivity = 1.5f;
		defaultFieldOfView = 58f;
		currentCameraMotion = 0.75f;
		musicVolume = 0.6f;
		effectsVolume = 0.6f;
		voiceoverVolume = 0.8f;
		wobblyGraphics = true;
		wobblyTextures = true;
		retroResolution = true;
	}
}
