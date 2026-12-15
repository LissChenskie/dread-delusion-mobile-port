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
		defaultTransform = transform;
				ResetRotation();
	}

	private void OnEnable()
	{
		ResetRotation();
	}

	private void OnDisable()
	{
		
	}

	private void Update()
	{
		RotateStar();
				CalculateLight();
				SetStarScale();
	}

	private void ResetRotation()
	{
		if (starParent != null && defaultTransform != null)
				{
					starParent.transform.rotation = defaultTransform.rotation;
				}
				rotateAmount = 0f;
	}

	private void RotateStar()
	{
		if (starParent == null)
				{
					return;
				}
				var dn = DelusionDayNight.Instance;
				float hours = dn != null ? dn.starTimeHours : 12f;
				starParent.transform.rotation = Quaternion.Euler(hours * 15f - 90f, 0f, ReturnTilt());
	}

	private float ReturnTilt()
	{
		return 23.4f;
	}

	private void CalculateLight()
	{
		var dn = DelusionDayNight.Instance;
				float seconds = dn != null ? dn.starTimeSeconds : 43200f;
				if (mainLight != null)
				{
					mainLight.intensity = CalcDifferenceAdd(noonLight, nightLight, seconds);
				}
				float daylight = CalcDifferenceSubtract(1f, 0f, seconds);
				// Серийные значения сцены — на шкале 0-255 (maxAmbient=240, minAmbientRGB=45/65/110):
				// оригинал делит на 255. Сырые значения давали ambientIntensity ~200 и выбивали экспозицию в белое.
				float maxAmb = NormalizeAmbient(maxAmbient);
				if (maxAmb <= 0f)
				{
					maxAmb = 1f;
				}
				RenderSettings.ambientIntensity = Mathf.Lerp(0.25f, maxAmb, daylight);
				Color minCol = new Color(
					NormalizeAmbient(minAmbientRed),
					NormalizeAmbient(minAmbientGreen),
					NormalizeAmbient(minAmbientBlue), 1f);
				RenderSettings.ambientSkyColor = Color.Lerp(minCol, Color.white, daylight);
	}

	private float NormalizeAmbient(float value)
	{
		return value > 1f ? value / 255f : value;
	}

	private float CalculateDifference(float maxValue, float minValue, float seconds)
	{
		return maxValue - minValue;
	}

	private float CalcDifferenceSubtract(float maxValue, float minValue, float seconds)
	{
		float daylight = Mathf.Clamp01(Mathf.Sin((seconds - 21600f) / 43200f * Mathf.PI));
		return daylight * CalculateDifference(maxValue, minValue, seconds);
	}

	private float CalcDifferenceAdd(float maxValue, float minValue, float seconds)
	{
		return minValue + CalcDifferenceSubtract(maxValue, minValue, seconds);
	}

	private float MultiplyValue(float value, float maxValue, float minValue)
	{
		return Mathf.Lerp(minValue, maxValue, Mathf.Clamp01(value));
	}

	private void SetStarScale()
	{
		if (star == null)
				{
					return;
				}
				var dn = DelusionDayNight.Instance;
				float seconds = dn != null ? dn.starTimeSeconds : 43200f;
				float daylight = CalcDifferenceSubtract(1f, 0f, seconds);
				float scale = MultiplyValue(daylight, 1.2f, 0.7f);
				star.transform.localScale = new Vector3(scale, scale, scale);
	}

	public object CaptureState()
	{
		return starParent != null ? starParent.transform.eulerAngles : Vector3.zero;
	}

	public void RestoreState(object state)
	{
		if (starParent != null && state is Vector3 euler)
				{
					starParent.transform.rotation = Quaternion.Euler(euler);
				}
	}
}
