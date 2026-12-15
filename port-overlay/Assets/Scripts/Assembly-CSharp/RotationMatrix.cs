using UnityEngine;

public class RotationMatrix : MonoBehaviour
{
	public Vector3 eulerAngleSpeeds;

	private void Start()
	{
		m_cachedEuler = eulerAngleSpeeds;
				UnityEngine.Debug.Log($"[RotationMatrix] speeds={eulerAngleSpeeds}");
	}
	private Vector3 m_cachedEuler;

	private void Update()
	{
		transform.Rotate(eulerAngleSpeeds.x * Time.deltaTime, eulerAngleSpeeds.y * Time.deltaTime, eulerAngleSpeeds.z * Time.deltaTime);
	}
}
