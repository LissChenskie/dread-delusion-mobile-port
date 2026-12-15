using UnityEngine;

public class DarkCapsule : MonoBehaviour
{
	public bool letsGo;

	public bool hell;

	private void Update()
	{
		if (!letsGo)
				{
					return;
				}
				letsGo = false;
				hell = !hell;
				var rend = GetComponent<Renderer>();
				if (rend != null && rend.material != null)
				{
					rend.material.color = hell ? new Color(0.25f, 0f, 0f) : Color.black;
				}
				UnityEngine.Debug.Log($"[DarkCapsule] toggled hell={hell}");
	}
}
