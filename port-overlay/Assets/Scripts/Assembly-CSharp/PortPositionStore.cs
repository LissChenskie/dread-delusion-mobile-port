using UnityEngine;

// Порт: единое хранилище последней безопасной позиции игрока (PlayerPrefs).
// Раньше позицию писали два независимых места без проверок: можно было сохранить позицию
// в падении/вне мира и потом телепортироваться туда при каждом запуске и после смерти,
// а «стереть данные» не удаляло позицию.
public static class PortPositionStore
{
	private const string KeyX = "PortPlayerPosX";

	private const string KeyY = "PortPlayerPosY";

	private const string KeyZ = "PortPlayerPosZ";

	// Максимальное расстояние от начала координат (м): всё, что дальше, считаем мусором.
	private const float MaxExtent = 10000f;

	public static bool HasSaved
	{
		get
		{
			return PlayerPrefs.HasKey(PortSaveSlots.Key(KeyX)) && PlayerPrefs.HasKey(PortSaveSlots.Key(KeyY)) && PlayerPrefs.HasKey(PortSaveSlots.Key(KeyZ));
		}
	}

	public static void Clear()
	{
		PlayerPrefs.DeleteKey(PortSaveSlots.Key(KeyX));
		PlayerPrefs.DeleteKey(PortSaveSlots.Key(KeyY));
		PlayerPrefs.DeleteKey(PortSaveSlots.Key(KeyZ));
		PlayerPrefs.Save();
	}

	// Порт: удаление позиции конкретного слота (стирание сейва в меню, пока активен другой слот).
	public static void Clear(SaveSlot slot)
	{
		PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortPlayerPosX", slot));
		PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortPlayerPosY", slot));
		PlayerPrefs.DeleteKey(PortSaveSlots.Key("PortPlayerPosZ", slot));
	}

	// Сохраняет позицию только если игрок стоит на земле и координаты конечны.
	public static bool TrySave(PlayerMove pm, bool flush = true)
	{
		if (pm == null || pm.controller == null || !pm.controller.enabled || !pm.controller.isGrounded)
		{
			return false;
		}
		Vector3 p = pm.transform.position;
		if (!IsSane(p))
		{
			return false;
		}
		PlayerPrefs.SetFloat(PortSaveSlots.Key(KeyX), p.x);
		PlayerPrefs.SetFloat(PortSaveSlots.Key(KeyY), p.y);
		PlayerPrefs.SetFloat(PortSaveSlots.Key(KeyZ), p.z);
		if (flush)
		{
			PlayerPrefs.Save();
		}
		return true;
	}

	// Batch80: прямая запись авторской позиции (кристаллы-сейвы, спавн-точки).
	public static bool SaveAt(Vector3 p)
	{
		if (!IsSane(p))
		{
			return false;
		}
		PlayerPrefs.SetFloat(PortSaveSlots.Key(KeyX), p.x);
		PlayerPrefs.SetFloat(PortSaveSlots.Key(KeyY), p.y);
		PlayerPrefs.SetFloat(PortSaveSlots.Key(KeyZ), p.z);
		PlayerPrefs.Save();
		return true;
	}

	// Читает сохранённую позицию; повреждённая запись удаляется.
	public static bool TryLoad(out Vector3 pos)
	{
		pos = default(Vector3);
		// Позиция относится к сохранению: без сохранения (новая игра) восстанавливать нечего.
		if (!HasSaved || !PlayerPrefs.HasKey(PortSaveSlots.Key("PortSaveFacts")))
		{
			return false;
		}
		Vector3 p = new Vector3(PlayerPrefs.GetFloat(PortSaveSlots.Key(KeyX)), PlayerPrefs.GetFloat(PortSaveSlots.Key(KeyY)), PlayerPrefs.GetFloat(PortSaveSlots.Key(KeyZ)));
		if (!IsSane(p))
		{
			Debug.LogWarning($"[PosStore] saved position {p} is invalid, discarding");
			Clear();
			return false;
		}
		pos = p;
		return true;
	}

	public static void Teleport(PlayerMove pm, Vector3 pos)
	{
		if (pm == null || pm.controller == null)
		{
			return;
		}
		pm.controller.enabled = false;
		pm.transform.position = pos;
		pm.controller.enabled = true;
	}

	private static bool IsSane(Vector3 p)
	{
		return IsFinite(p.x) && IsFinite(p.y) && IsFinite(p.z) && p.sqrMagnitude < MaxExtent * MaxExtent;
	}

	private static bool IsFinite(float f)
	{
		return !float.IsNaN(f) && !float.IsInfinity(f);
	}
}
