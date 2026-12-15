using System;
using UnityEngine;

[Serializable]
public class EP_DoorParams
{
	[Tooltip("reference to the transform component of the door")]
	public Transform doorTransform;

	[Tooltip("whether to rotate, slide, or scale the door. Rotating can be used for conventional doors. Sliding can be used for automatic doors. Scaling can be used for curtains")]
	public TransformType openType;

	[Tooltip("how far to open the door. represents the position/rotation/scale that will be added to the door's starting position/rotation/scale. Rotations are in degrees")]
	public Vector3 openAmount;

	[Tooltip("animation curve for this door")]
	public AnimationCurve openCurve;

	private Vector3 closedV3;

	private Vector3 openV3;

	private Quaternion closedQ;

	private Quaternion openQ;

	public void Init()
	{
		if (doorTransform == null)
				{
					return;
				}
				closedV3 = doorTransform.position;
				openV3 = closedV3 + openAmount;
				closedQ = doorTransform.rotation;
				openQ = closedQ * Quaternion.Euler(openAmount);
				if (openCurve == null)
				{
					openCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
				}
	}

	public void UpdateTr(float f)
	{
		if (doorTransform == null)
				{
					return;
				}
				float t = openCurve != null ? openCurve.Evaluate(Mathf.Clamp01(f)) : Mathf.Clamp01(f);
				switch (openType)
				{
					case TransformType.Position:
						doorTransform.position = Vector3.Lerp(closedV3, openV3, t);
						break;
					case TransformType.Rotation:
						doorTransform.rotation = Quaternion.Slerp(closedQ, openQ, t);
						break;
					case TransformType.Scale:
						doorTransform.localScale = Vector3.Lerp(closedV3, openV3, t);
						break;
				}
	}
}
