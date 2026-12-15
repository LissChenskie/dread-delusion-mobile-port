using UnityEngine;

public class RotationConstant : MonoBehaviour
{
	private enum ShaderRotationAxis
	{
		X = 0,
		Y = 1,
		Z = 2
	}

	private enum ShaderTimeScaling
	{
		TimeX = 0,
		TimeY = 1,
		TimeZ = 2,
		TimeW = 3
	}

	[Tooltip("X rotation in **degrees per frame**, so a value of 1 = 60 degrees/second = 6 seconds to rotate fully")]
	[SerializeField]
	private float rotateSpeedX;

	[SerializeField]
	[Tooltip("Y rotation in **degrees per frame**, so a value of 1 = 60 degrees/second = 6 seconds to rotate fully")]
	private float rotateSpeedY;

	[SerializeField]
	[Tooltip("Z rotation in **degrees per frame**, so a value of 1 = 60 degrees/second = 6 seconds to rotate fully")]
	private float rotateSpeedZ;

	[Header("Shader")]
	[SerializeField]
	private bool useShader;

	[SerializeField]
	private ShaderRotationAxis rotationAxis;

	[SerializeField]
	private string shaderParamName;

	[SerializeField]
	private ShaderTimeScaling shaderTimeScaling;

	[SerializeField]
	private bool allMaterials;

	[SerializeField]
	private Renderer myRenderer;

	private Transform xform;

	private Material mat;

	private Material[] mats;

	private float shaderRotationSpeed;

	// Порт (batch79): постоянное вращение трансформа (или шейдера) с паузой.
	private bool m_paused;

	private void Awake()
	{
		xform = transform;
		if (myRenderer != null)
		{
			mat = myRenderer.material;
			mats = myRenderer.materials;
		}
		shaderRotationSpeed = GetRotationSpeed();
	}

	public void PauseRotate()
	{
		m_paused = true;
	}

	public void RestartRotate()
	{
		m_paused = false;
	}

	private void Update()
	{
		if (m_paused)
		{
			return;
		}
		if (useShader)
		{
			float value = Time.unscaledTime * shaderRotationSpeed * GetShaderTimeScaleMultiplier(shaderTimeScaling);
			if (allMaterials && mats != null)
			{
				foreach (var m in mats)
				{
					if (m != null && !string.IsNullOrEmpty(shaderParamName) && m.HasProperty(shaderParamName))
					{
						m.SetFloat(shaderParamName, value);
					}
				}
			}
			else if (mat != null && !string.IsNullOrEmpty(shaderParamName) && mat.HasProperty(shaderParamName))
			{
				mat.SetFloat(shaderParamName, value);
			}
			return;
		}
		if (xform != null)
		{
			xform.Rotate(rotateSpeedX * 60f * Time.unscaledDeltaTime, rotateSpeedY * 60f * Time.unscaledDeltaTime, rotateSpeedZ * 60f * Time.unscaledDeltaTime, Space.Self);
		}
	}

	private float GetRotationSpeed()
	{
		switch (rotationAxis)
		{
			case ShaderRotationAxis.X: return rotateSpeedX;
			case ShaderRotationAxis.Y: return rotateSpeedY;
			case ShaderRotationAxis.Z: return rotateSpeedZ;
			default: return rotateSpeedX;
		}
	}

	private float GetShaderTimeScaleMultiplier(ShaderTimeScaling timeScaling)
	{
		// Компоненты _Time: x=секунды, y=минуты, z=часы, w=секунды/20 — множители для совместимости масштаба.
		switch (timeScaling)
		{
			case ShaderTimeScaling.TimeY: return 60f;
			case ShaderTimeScaling.TimeZ: return 3600f;
			case ShaderTimeScaling.TimeW: return 0.05f;
			default: return 1f;
		}
	}
}
