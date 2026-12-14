using UnityEngine;
using UnityEngine.SceneManagement;

// Порт: минимальная реализация PreBoot (Android): после инициализации платформы
// асинхронно грузит nextScene (в сцене значение "DelusionBoot").
public class DelusionPreBoot : MonoBehaviour
{
	private enum State
	{
		Start = 0,
		Initialized = 1,
		Complete = 2
	}

	[SerializeField]
	private string nextScene;

	private AsyncOperation sceneLoadOp;

	private State state;

	private const float FixedTimestep30Hz = 1f / 30f;

	private const float FixedTimestep60Hz = 1f / 60f;

	private bool platformInitialized;

	private void Awake()
	{
		state = State.Start;
		SetFixedTimeStepForPlatform();
		SetResolutionForConsoleHardware();
	}

	private void Start()
	{
		Platform_OnInitialized();
	}

	private void Update()
	{
		switch (state)
		{
			case State.Start:
				if (AuxilliaryInitializationsComplete())
				{
					Debug.Log($"[PreBoot] loading next scene '{nextScene}'");
					sceneLoadOp = SceneManager.LoadSceneAsync(nextScene, LoadSceneMode.Single);
					state = State.Initialized;
				}
				break;
			case State.Initialized:
				if (sceneLoadOp != null && sceneLoadOp.isDone)
				{
					state = State.Complete;
				}
				break;
		}
	}

	private bool AuxilliaryInitializationsComplete()
	{
		return platformInitialized;
	}

	private void Platform_OnInitialized()
	{
		platformInitialized = true;
		Debug.Log("[PreBoot] platform initialized (Android port: no Steam/console init)");
	}

	private void SetResolutionForConsoleHardware()
	{
		Debug.Log("[PreBoot] resolution: leaving project/player settings on Android");
	}

	private void SetFixedTimeStepForPlatform()
	{
		// Оригинал на консолях переключал fixed timestep; на Android оставляем
		// проектное значение (в ProjectSettings оригинала Fixed Timestep = 1/60).
		Debug.Log($"[PreBoot] fixed timestep kept at {Time.fixedDeltaTime} (30Hz={FixedTimestep30Hz}, 60Hz={FixedTimestep60Hz})");
	}
}
