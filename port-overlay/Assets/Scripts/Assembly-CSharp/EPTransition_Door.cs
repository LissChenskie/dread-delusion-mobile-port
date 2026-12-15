using UnityEngine;
public class EPTransition_Door : EPTransition
{
	public EP_DoorParams[] doors;

	public override void UpdateValue(float progress)
	{
		currentProgress = Mathf.Clamp01(progress);
				SetDoorProgress(currentProgress);
	}

	public override void Init()
	{
		base.Init();
				CaptureInitials();
	}

	public override void CompleteFadeIn()
	{
		currentProgress = 1f;
				SetDoorProgress(1f);
	}

	public override void CompleteFadeOut()
	{
		currentProgress = 0f;
				SetDoorProgress(0f);
	}

	private void SetDoorProgress(float f)
	{
		if (doors == null)
				{
					return;
				}
				for (int i = 0; i < doors.Length; i++)
				{
					var door = doors[i];
					if (door == null || door.doorTransform == null)
					{
						continue;
					}
					float t = door.openCurve != null ? door.openCurve.Evaluate(Mathf.Clamp01(f)) : Mathf.Clamp01(f);
					if (m_initPos == null || i >= m_initPos.Count)
					{
						continue;
					}
					switch (door.openType)
					{
						case TransformType.Position:
							door.doorTransform.position = m_initPos[i] + door.openAmount * t;
							break;
						case TransformType.Rotation:
							door.doorTransform.rotation = m_initRot[i] * Quaternion.Euler(door.openAmount * t);
							break;
						case TransformType.Scale:
							door.doorTransform.localScale = m_initScale[i] + door.openAmount * t;
							break;
					}
				}
	}
	private System.Collections.Generic.List<Vector3> m_initPos = new System.Collections.Generic.List<Vector3>();
	private System.Collections.Generic.List<Quaternion> m_initRot = new System.Collections.Generic.List<Quaternion>();
	private System.Collections.Generic.List<Vector3> m_initScale = new System.Collections.Generic.List<Vector3>();

	private void CaptureInitials()
	{
		m_initPos.Clear();
		m_initRot.Clear();
		m_initScale.Clear();
		if (doors == null)
		{
			return;
		}
		foreach (var door in doors)
		{
			if (door != null && door.doorTransform != null)
			{
				m_initPos.Add(door.doorTransform.position);
				m_initRot.Add(door.doorTransform.rotation);
				m_initScale.Add(door.doorTransform.localScale);
			}
			else
			{
				m_initPos.Add(Vector3.zero);
				m_initRot.Add(Quaternion.identity);
				m_initScale.Add(Vector3.one);
			}
		}
	}
}
