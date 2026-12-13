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
		if (instance == null)
		{
			instance = (T)this;
			DontDestroyOnLoad(gameObject);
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
