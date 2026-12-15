using System;

[Serializable]
public class SaveData
{
	private bool isChangedFromDefault;

	private bool isActive;

	private int saveInt;

	private float saveFloat;

	private bool saveBool;

	// Порт (batch50): простое хранилище значения с флагом изменения от дефолта (0/false).
	public void ToggleActivate(bool newValue)
	{
		isActive = newValue;
		isChangedFromDefault = newValue;
	}

	public bool IsActive()
	{
		return isActive;
	}

	public bool CheckDefaultChanged()
	{
		return isChangedFromDefault;
	}

	public void ChangeValue(int newInt)
	{
		saveInt = newInt;
		isChangedFromDefault = newInt != 0;
	}

	public void ChangeValue(float newFloat)
	{
		saveFloat = newFloat;
		isChangedFromDefault = newFloat != 0f;
	}

	public void ChangeValue(bool newBool)
	{
		saveBool = newBool;
		isChangedFromDefault = newBool;
	}

	public bool ReturnBool()
	{
		return saveBool;
	}

	public int ReturnInt()
	{
		return saveInt;
	}

	public float ReturnFloat()
	{
		return saveFloat;
	}
}
