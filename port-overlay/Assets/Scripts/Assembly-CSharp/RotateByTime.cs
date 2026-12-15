using UnityEngine;

public class RotateByTime : MonoBehaviour
{
	public enum RotationAngle
	{
		x = 0,
		y = 1,
		z = 2
	}

	public RotationAngle rotationAngle;

	private float xAngle;

	private float yAngle;

	private float zAngle;

	public GameObject objectToRotate;

	private void Start()
	{
		var target = objectToRotate != null ? objectToRotate : gameObject;
				Vector3 euler = target.transform.eulerAngles;
				xAngle = euler.x;
				yAngle = euler.y;
				zAngle = euler.z;
	}

	private void Update()
	{
		var target = objectToRotate != null ? objectToRotate : gameObject;
				var dn = DelusionDayNight.Instance;
				float gameAngle = dn != null ? dn.starTimeHours * 15f : 0f;
				switch (rotationAngle)
				{
					case RotationAngle.x:
						xAngle = gameAngle;
						break;
					case RotationAngle.y:
						yAngle = gameAngle;
						break;
					default:
						zAngle = gameAngle;
						break;
				}
				target.transform.rotation = Quaternion.Euler(xAngle, yAngle, zAngle);
	}
}
