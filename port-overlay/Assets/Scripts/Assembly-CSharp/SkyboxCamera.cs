using UnityEngine;

public class SkyboxCamera : MonoBehaviour
{
	public Transform playerCamera;

	public Camera playerCameraCam;

	public float skyboxScale;

	public Camera airshipCamera;

	public Camera sceneryCamera;

	private void Start()
	{
		GetPlayerCamera();
				if (playerCamera != null)
				{
					gameObject.SetActive(true);
				}
	}

	public void GetPlayerCamera()
	{
		var cam = PortBootstrap.PlayerCam;
				if (cam != null)
				{
					playerCameraCam = cam;
					playerCamera = cam.transform;
				}
				else
				{
					playerCameraCam = Camera.main;
					playerCamera = playerCameraCam != null ? playerCameraCam.transform : null;
				}
	}

	private void LateUpdate()
	{
		Transform source = playerCameraCam != null ? playerCameraCam.transform : playerCamera;
				if (source == null)
				{
					GetPlayerCamera();
					source = playerCameraCam != null ? playerCameraCam.transform : playerCamera;
					if (source == null)
					{
						return;
					}
				}
				float scale = skyboxScale > 0f ? skyboxScale : 10f;
				if (sceneryCamera != null)
				{
					Vector3 target = PlayerMove.instance != null ? PlayerMove.instance.transform.position : source.position;
					Vector3 offset = (source.position - target) * scale;
					sceneryCamera.transform.SetPositionAndRotation(target + offset, source.rotation);
				}
				if (airshipCamera != null)
				{
					airshipCamera.transform.SetPositionAndRotation(source.position, source.rotation);
				}
	}
}
