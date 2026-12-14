using UnityEngine;

// Порт: рабочая реализация MonoSingleton (в дампе Awake/Instance были пусты).
// Instance: ищет существующий объект; Awake ставит instance + DontDestroyOnLoad.
public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
	public static T instance;

	private static bool IsBeingDestroyed;

	public static T Instance
	{
		get
		{
			if (IsBeingDestroyed)
			{
				return null;
			}
			if (instance == null)
			{
				instance = FindObjectOfType<T>();
			}
			return instance;
		}
	}

	public virtual void Init()
	{
	}

	protected void Awake()
	{
		// AUDIT-011: IsBeingDestroyed обязан сбрасываться, иначе Instance == null навсегда.
		IsBeingDestroyed = false;
		if (instance == null)
		{
			instance = (T)this;
			DontDestroyOnLoad(gameObject);
			try
			{
				Init();
			}
			catch (System.Exception ex)
			{
				Debug.LogWarning($"[MonoSingleton] Init failed for {typeof(T).Name}: {ex.Message}");
			}
		}
		else if (instance != (T)this)
		{
			Destroy(gameObject);
		}
	}

	public virtual void OnDestroy()
	{
		if (instance == (T)this)
		{
			instance = null;
			IsBeingDestroyed = true;
		}
	}
}
