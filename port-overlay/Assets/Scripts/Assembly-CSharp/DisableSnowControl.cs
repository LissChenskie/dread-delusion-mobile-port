using UnityEngine;

public class DisableSnowControl : MonoBehaviour
{
	public DisableSnow[] snowChildren;

	private bool initialized;

	// Порт (batch82): дальние снеговые пропы по уровню снега зоны.
	private void Start()
	{
		initialized = true;
		EnsureCorrectChildren();
	}

	public void EnsureCorrectChildren()
	{
		if (snowChildren == null || snowChildren.Length == 0)
		{
			GetDistantChildren();
		}
	}

	private void OnDestroy()
	{
	}

	public void ToggleSnow(bool isActive)
	{
		EnsureCorrectChildren();
		if (isActive)
		{
			ActivateSnow();
		}
		else
		{
			DisableSnow();
		}
	}

	private void DisableSnow()
	{
		if (snowChildren == null)
		{
			return;
		}
		foreach (var child in snowChildren)
		{
			if (child != null) child.DisableSnowGfx();
		}
	}

	private void ActivateSnow()
	{
		if (snowChildren == null)
		{
			return;
		}
		foreach (var child in snowChildren)
		{
			if (child != null) child.ActivateSnowGfx();
		}
	}

	private void GetDistantChildren()
	{
		snowChildren = GetComponentsInChildren<DisableSnow>(true);
	}
}
