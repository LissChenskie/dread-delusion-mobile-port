using UnityEngine;
using UnityEngine.SceneManagement;

// Восстановлено по ISIL: Start сразу запускает LoadSceneAsync(nextScene) с allowSceneActivation=false,
// инициализация платформы переводит state в Initialized, Update переводит в Complete и разрешает активацию сцены.
// На Android платформа (Steam/консоли) отсутствует, поэтому Platform_OnInitialized вызывается сразу из Start.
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
		if (!string.IsNullOrEmpty(nextScene))
		{
			Debug.Log($"[PreBoot] loading next scene '{nextScene}' (activation deferred)");
			sceneLoadOp = SceneManager.LoadSceneAsync(nextScene);
			if (sceneLoadOp != null)
			{
				sceneLoadOp.allowSceneActivation = false;
			}
		}
		Platform_OnInitialized();
	}

	private void Update()
	{
		if (state == State.Initialized)
		{
			state = State.Complete;
			if (sceneLoadOp != null)
			{
				sceneLoadOp.allowSceneActivation = true;
			}
		}
	}

	private bool AuxilliaryInitializationsComplete()
	{
		return platformInitialized;
	}

	private void Platform_OnInitialized()
	{
		platformInitialized = true;
		if (state == State.Start)
		{
			state = State.Initialized;
		}
		Debug.Log("[PreBoot] platform initialized (Android port: no Steam/console init)");
	}

	private void SetResolutionForConsoleHardware()
	{
		Debug.Log("[PreBoot] resolution: leaving project/player settings on Android");
	}

	private void SetFixedTimeStepForPlatform()
	{
	Time.fixedDeltaTime = 0.016666667f;
	}
}
