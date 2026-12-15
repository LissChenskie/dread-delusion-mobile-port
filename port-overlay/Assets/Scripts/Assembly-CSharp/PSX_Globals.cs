using UnityEngine;

[ExecuteInEditMode]
public class PSX_Globals : MonoBehaviour
{
	public int framerateLimit;

	public float Global_CutoutDistance;

	[Range(0.01f, 3f)]
	public float Global_AffineMultiplier;

	[Range(0.01f, 3f)]
	public float Global_WobbleMultiplier;

	private bool wobbleGraphics;

	private bool wobbleTextures;

	private void OnValidate()
	{
		if (framerateLimit > 0)
				{
					Application.targetFrameRate = framerateLimit;
				}
	}

	private void Start()
	{
		ApplyGlobals();
	}

	private void Update()
	{
		ApplyGlobals();
	}

	private void UpdateSettings()
	{
	}

	public void UpdateGlobals()
	{
	}
	private void ApplyGlobals()
	{
		Shader.SetGlobalFloat("_PSXCutoutDistance", Global_CutoutDistance);
		Shader.SetGlobalFloat("_PSXAffineMultiplier", Global_AffineMultiplier);
		Shader.SetGlobalFloat("_PSXWobbleMultiplier", Global_WobbleMultiplier);
		Shader.SetGlobalFloat("_PSXWobbleGraphics", wobbleGraphics ? 1f : 0f);
		Shader.SetGlobalFloat("_PSXWobbleTextures", wobbleTextures ? 1f : 0f);
		if (framerateLimit > 0 && Application.targetFrameRate != framerateLimit)
		{
			Application.targetFrameRate = framerateLimit;
		}
	}
}
