using UnityEngine;

public class RotationConstController : MonoBehaviour
{
	public RotationConstant[] rotateScripts;

	public bool rotateActive;

	private void Start()
	{
		ToggleRotateScripts(rotateActive);
	}

	private void OnEnable()
	{
		ToggleRotateScripts(rotateActive);
	}

	public void Activate()
	{
		rotateActive = true;
				ToggleRotateScripts(true);
	}

	public void Deactivate()
	{
		rotateActive = false;
				ToggleRotateScripts(false);
	}

	public void ToggleRotateScripts(bool isActive)
	{
		rotateActive = isActive;
				if (rotateScripts == null)
				{
					return;
				}
				foreach (var script in rotateScripts)
				{
					if (script == null)
					{
						continue;
					}
					if (isActive)
					{
						script.RestartRotate();
					}
					else
					{
						script.PauseRotate();
					}
				}
	}
}
