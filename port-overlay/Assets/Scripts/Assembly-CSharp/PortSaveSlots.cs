using UnityEngine;

// Порт: привязка ключей сохранения (PlayerPrefs) к выбранному слоту DelusionSave.saveSlot.
// Раньше все три слота писали в одни и те же ключи PortSave*: слоты были одним сохранением,
// «стереть слот 2» стирало всё, а новая игра в пустом слоте подхватывала чужой прогресс.
public static class PortSaveSlots
{
	public static SaveSlot Current
	{
		get
		{
			DelusionSave save = DelusionSave.Instance;
			return save != null ? save.saveSlot : SaveSlot.Save1;
		}
	}

	public static int Number(SaveSlot slot)
	{
		if (slot == SaveSlot.Save2)
		{
			return 2;
		}
		if (slot == SaveSlot.Save3)
		{
			return 3;
		}
		return 1;
	}

	public static string Key(string baseKey)
	{
		return PortSaveKeys.Compose(baseKey, Number(Current));
	}

	public static string Key(string baseKey, SaveSlot slot)
	{
		return PortSaveKeys.Compose(baseKey, Number(slot));
	}
}
