// Порт: чистая (без UnityEngine) логика ключей PlayerPrefs по слотам сохранения.
// Слот 1 использует прежние ключи без суффикса — уже существующие сохранения остаются слотом 1.
// Слоты 2 и 3 получают суффиксы "_S2" / "_S3". Вынесено отдельно, чтобы покрыть тестами в CI (StoryCoreTests).
public static class PortSaveKeys
{
	public const int MinSlot = 1;

	public const int MaxSlot = 3;

	// slotNumber: 1..3. Любое другое значение трактуется как слот 1 (безопасный дефолт, а не чужой слот).
	public static string Suffix(int slotNumber)
	{
		switch (slotNumber)
		{
			case 2:
				return "_S2";
			case 3:
				return "_S3";
			default:
				return "";
		}
	}

	public static string Compose(string baseKey, int slotNumber)
	{
		return baseKey + Suffix(slotNumber);
	}
}
