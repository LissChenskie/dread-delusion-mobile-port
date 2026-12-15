using UnityEngine;

public class PostProcessSingleton : MonoBehaviour
{
	private static PostProcessSingleton postProcessInstance;

	private void Awake()
	{
		postProcessInstance = this;
				DontDestroyOnLoad(gameObject);
	}
}
