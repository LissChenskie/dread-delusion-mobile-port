using UnityEngine;

public class AutoEnableDepth : MonoBehaviour
{
	private void OnEnable()
	{
		var cameras = FindObjectsOfType<Camera>();
				foreach (var cam in cameras)
				{
					if (cam != null)
					{
						cam.depthTextureMode |= UnityEngine.DepthTextureMode.Depth;
					}
				}
	}
}
