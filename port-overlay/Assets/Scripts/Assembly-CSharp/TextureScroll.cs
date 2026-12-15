using UnityEngine;

public class TextureScroll : MonoBehaviour
{
	public float ScrollX;

	public float ScrollY;

	[HideInInspector]
	public float[] defaultValues;

	private bool defaultValuesObtained;

	private Material mat;

	[SerializeField]
	private bool useShader;

	// Порт (batch79): прокрутка UV-офсета материала конвейеров/потоков.
	private bool m_paused;

	private void Start()
	{
		var rend = GetComponent<Renderer>();
		mat = rend != null ? rend.material : null;
		GetDefaultValues();
	}

	private void Update()
	{
		if (m_paused || mat == null)
		{
			return;
		}
		Vector2 offset = mat.GetTextureOffset("_MainTex");
		offset.x += ScrollX * Time.unscaledDeltaTime;
		offset.y += ScrollY * Time.unscaledDeltaTime;
		mat.SetTextureOffset("_MainTex", offset);
	}

	private void GetDefaultValues()
	{
		if (defaultValuesObtained)
		{
			return;
		}
		defaultValuesObtained = true;
		if (mat != null && mat.HasProperty("_MainTex"))
		{
			Vector2 offset = mat.GetTextureOffset("_MainTex");
			defaultValues = new float[] { offset.x, offset.y };
		}
	}

	public void PauseScroll()
	{
		m_paused = true;
	}

	public void RestartScroll()
	{
		m_paused = false;
	}

	public void ResetScrollValues()
	{
		if (defaultValues != null && defaultValues.Length >= 2)
		{
			ScrollX = defaultValues[0];
			ScrollY = defaultValues[1];
		}
	}
}
