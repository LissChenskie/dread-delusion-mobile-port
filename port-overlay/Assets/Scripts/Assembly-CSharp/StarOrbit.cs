using UnityEngine;

public class StarOrbit : MonoBehaviour, ISaveable
{
	public GameObject starParent;

	public GameObject star;

	public Light mainLight;

	private Transform defaultTransform;

	private float rotateAmount;

	[Header("Values")]
	public float noonLight;

	public float nightLight;

	public float maxAmbient;

	public float minAmbientRed;

	public float minAmbientGreen;

	public float minAmbientBlue;

	private void Start()
	{
		if (starParent == null)
				{
					starParent = gameObject;
				}
				defaultTransform = starParent.transform;
	}

	private void OnEnable()
	{
		var dn = DelusionDayNight.Instance;
				if (dn != null)
				{
					dn.starIsActive = true;
				}
	}

	private void OnDisable()
	{
		var dn = DelusionDayNight.Instance;
				if (dn != null)
				{
					dn.starIsActive = false;
				}
	}

	private void Update()
	{
		RotateStar();
				SetStarScale();
				CalculateLight();
	}

	private void ResetRotation()
	{
		if (starParent != null && defaultTransform != null)
				{
					starParent.transform.SetPositionAndRotation(defaultTransform.position, defaultTransform.rotation);
				}
	}

	private void RotateStar()
	{
		var dn = DelusionDayNight.Instance;
				if (dn == null || starParent == null)
				{
					return;
				}
				float sec = dn.starTimeSeconds;
				rotateAmount = sec * 0.25f;
				starParent.transform.rotation = Quaternion.Euler(ReturnTilt(), rotateAmount, 0f);
	}

	private float ReturnTilt()
	{
		var dn = DelusionDayNight.Instance;
				if (dn == null)
				{
					return 0f;
				}
				float sec = dn.starTimeSeconds;
				if (sec < 720f)
				{
					return 15f - sec / 24f;
				}
				return (sec - 720f) / 24f - 15f;
	}

	private void CalculateLight()
	{
		var dn = DelusionDayNight.Instance;
				if (dn == null)
				{
					return;
				}
				// Оригинал (batch104, декомпиляция Cpp2IL): ветка по sec>=720, каналы через Add/Subtract-хелперы,
				// итог — RenderSettings.ambientLight (НЕ ambientIntensity/SkyColor), цвет делится на 255.
				float sec = dn.starTimeSeconds;
				float light;
				Color amb;
				if (sec >= 720f)
				{
					float adj = sec - 720f;
					light = CalcDifferenceAdd(noonLight, nightLight, adj);
					float r = CalcDifferenceAdd(maxAmbient, minAmbientRed, adj);
					float g = CalcDifferenceAdd(maxAmbient, minAmbientBlue, adj);
					float b = CalcDifferenceSubtract(maxAmbient, minAmbientGreen, adj);
					amb = new Color(r / 255f, g / 255f, b / 255f, 0f);
				}
				else
				{
					light = CalcDifferenceSubtract(noonLight, nightLight, sec);
					float r = CalcDifferenceSubtract(maxAmbient, minAmbientRed, sec);
					float g = CalcDifferenceSubtract(maxAmbient, minAmbientBlue, sec);
					float b = CalcDifferenceSubtract(maxAmbient, minAmbientGreen, sec);
					amb = new Color(r / 255f, g / 255f, b / 255f, 0f);
				}
				if (mainLight != null)
				{
					mainLight.intensity = light;
				}
				RenderSettings.ambientLight = amb;
	}

	private float CalculateDifference(float maxValue, float minValue, float seconds)
	{
		return (maxValue - minValue) * (seconds / 720f);
	}

	private float CalcDifferenceSubtract(float maxValue, float minValue, float seconds)
	{
		float v = maxValue - CalculateDifference(maxValue, minValue, seconds);
				v *= 1.5f;
				return Mathf.Clamp(v, minValue, maxValue);
	}

	private float CalcDifferenceAdd(float maxValue, float minValue, float seconds)
	{
		float v = minValue + CalculateDifference(maxValue, minValue, seconds);
				v *= 1.5f;
				return Mathf.Clamp(v, minValue, maxValue);
	}

	private float MultiplyValue(float value, float maxValue, float minValue)
	{
		float v = value * 1.5f;
				return Mathf.Clamp(v, minValue, maxValue);
	}

	private void SetStarScale()
	{
		var dn = DelusionDayNight.Instance;
				if (dn == null || star == null)
				{
					return;
				}
				float sec = dn.starTimeSeconds;
				float s = sec >= 720f ? (sec - 720f) / 360f + 1f : 3f - sec / 360f;
				star.transform.localScale = new Vector3(s, s, s);
	}

	public object CaptureState()
	{
		var dn = DelusionDayNight.Instance;
				return dn != null ? (object)dn.starTimeSeconds : 0f;
	}

	public void RestoreState(object state)
	{
		if (state is float sec)
				{
					var dn = DelusionDayNight.Instance;
					if (dn != null)
					{
						dn.SetSeconds(sec);
					}
				}
	}
}
