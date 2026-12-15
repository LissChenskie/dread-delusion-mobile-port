using UnityEngine;

public class HeldObjectPivots : MonoBehaviour
{
	public enum Pivot
	{
		LeftHand = 0,
		RightHand = 1,
		Belt = 2
	}

	public Transform leftHand;

	public Vector3 leftHandOffset;

	public Vector3 leftHandRotation;

	public Transform rightHand;

	public Vector3 rightHandOffset;

	public Vector3 rightHandRotation;

	public Transform belt;

	public Vector3 beltOffset;

	public Vector3 beltRotation;

	// Порт (batch51): крепление объектов к пивотам рук/пояса с оффсетами сцены.
	public void Attach(Transform toAttach, Pivot pivot, bool setScale = false)
	{
		if (toAttach == null)
		{
			return;
		}
		switch (pivot)
		{
			case Pivot.LeftHand:
				AttachToTransform(toAttach, leftHand, setScale);
				toAttach.localPosition = leftHandOffset;
				toAttach.localEulerAngles = leftHandRotation;
				break;
			case Pivot.RightHand:
				AttachToTransform(toAttach, rightHand, setScale);
				toAttach.localPosition = rightHandOffset;
				toAttach.localEulerAngles = rightHandRotation;
				break;
			case Pivot.Belt:
				AttachToTransform(toAttach, belt, setScale);
				toAttach.localPosition = Vector3.zero;
				toAttach.localEulerAngles = beltRotation;
				break;
		}
	}

	private void AttachToTransform(Transform toAttach, Transform parent, bool setScale = false)
	{
		if (toAttach == null || parent == null)
		{
			return;
		}
		toAttach.SetParent(parent, false);
		if (!setScale)
		{
			toAttach.localScale = Vector3.one;
		}
	}
}
