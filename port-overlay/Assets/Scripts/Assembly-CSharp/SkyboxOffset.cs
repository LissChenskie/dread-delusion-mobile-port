using UnityEngine;

public class SkyboxOffset : MonoBehaviour
{
	public Transform playerCameraXform;

	public Transform airshipCameraXform;

	public Transform cinematicCameraXform;

	public float skyboxScale;

	private void LateUpdate()
	{
		Transform source = playerCameraXform;
				if (source == null)
				{
					var cam = PortBootstrap.PlayerCam;
					source = cam != null ? cam.transform : null;
				}
				if (source == null)
				{
					return;
				}
				float scale = skyboxScale > 0f ? skyboxScale : 10f;
				Vector3 anchor = PlayerMove.instance != null ? PlayerMove.instance.transform.position : source.position;
				Vector3 offsetPos = anchor + (source.position - anchor) * scale;
				if (airshipCameraXform != null)
				{
					airshipCameraXform.SetPositionAndRotation(offsetPos, source.rotation);
				}
				if (cinematicCameraXform != null)
				{
					cinematicalFixme = cinematicCameraXform;
					cinematicalFixme.SetPositionAndRotation(offsetPos, source.rotation);
				}
	}
}
