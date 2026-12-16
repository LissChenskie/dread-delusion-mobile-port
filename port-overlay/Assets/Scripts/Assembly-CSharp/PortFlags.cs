using UnityEngine;

// Порт: флаги режимов запуска.
// FaithfulBoot = true — поток загрузки как в оригинале (по ISIL DelusionSceneControl): Boot-сцена с UI и менеджерами
// остаётся загруженной, заглавное меню (сцена DelusionMenu) показывается как в оригинале, смена сцен — выгрузка
// активной + аддитивная загрузка новой. false — прежний «классический» режим порта (сразу в Main, UI Boot отключён).
public static class PortFlags
{
	private const string FaithfulKey = "PortFaithfulBoot";

	private static int faithfulCached = -1;

	public static bool FaithfulBoot
	{
		get
		{
			if (faithfulCached < 0)
			{
				faithfulCached = PlayerPrefs.GetInt(FaithfulKey, 1) == 1 ? 1 : 0;
			}
			return faithfulCached == 1;
		}
		set
		{
			faithfulCached = value ? 1 : 0;
			PlayerPrefs.SetInt(FaithfulKey, faithfulCached);
			PlayerPrefs.Save();
		}
	}
}
