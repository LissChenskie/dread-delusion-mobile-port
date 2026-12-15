using System;
using UnityEngine;

[Serializable]
public class ZoneShape
{
	public ZoneShapeType type;

	public Vector3 center;

	public Vector3 size;

	public Vector3 rotation;

	public Vector3 sphere1Center;

	public Vector3 sphere2Center;

	public float radius;

	// Порт (batch82): проверка точки в боксе/сфере/капсуле зоны (локальные координаты зоны).
	public float Extent
	{
		get
		{
			switch (type)
			{
				case ZoneShapeType.Sphere:
				case ZoneShapeType.Capsule:
					return radius;
				default:
					return Max(size) * 0.5f;
			}
		}
	}

	public void TestPrint()
	{
		UnityEngine.Debug.Log($"[ZoneShape] type={type} center={center} size={size} radius={radius} extent={Extent:F1}");
	}

	public bool Check(Vector3 pos, LayerMask layer)
	{
		switch (type)
		{
			case ZoneShapeType.Sphere:
				return Vector3.Distance(pos, center) <= radius;
			case ZoneShapeType.Capsule:
				{
					Vector3 a = sphere1Center;
					Vector3 b = sphere2Center;
					Vector3 ab = b - a;
					float len = ab.magnitude;
					if (len < 0.0001f)
					{
						return Vector3.Distance(pos, a) <= radius;
					}
					float t = Mathf.Clamp01(Vector3.Dot(pos - a, ab) / (len * len));
					Vector3 closest = a + ab * t;
					return Vector3.Distance(pos, closest) <= radius;
				}
			default:
				{
					Quaternion undo = Quaternion.Inverse(Quaternion.Euler(rotation));
					Vector3 local = undo * (pos - center);
					return Mathf.Abs(local.x) <= Mathf.Abs(size.x) * 0.5f
						&& Mathf.Abs(local.y) <= Mathf.Abs(size.y) * 0.5f
						&& Mathf.Abs(local.z) <= Mathf.Abs(size.z) * 0.5f;
				}
		}
	}

	private static float Max(Vector3 v)
	{
		return Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
	}
}
