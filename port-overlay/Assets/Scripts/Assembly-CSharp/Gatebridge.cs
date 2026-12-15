using UnityEngine;

public class Gatebridge : MonoBehaviour, ISaveable
{
	public Animator bridgeAnim;

	public AudioSource bridgeAudio;

	public GameObject blockingCLIP;

	[HideInInspector]
	public SaveData saveData;

	[Tooltip("if true, this gatebridge will unlock by fact. if false, it will unlock the original way, using a transaction")]
	public bool useFact;

	public string factKey;

	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += OnFactRefresh;
				}
				CalculateBridge();
	}

	private void OnDisable()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange -= OnFactRefresh;
				}
	}

	public void Callback_FactIsTrue()
	{
		UnlockBridge();
	}

	public void UnlockBridge()
	{
		if (saveData == null)
				{
					saveData = new SaveData();
				}
				saveData.ToggleActivate(true);
				if (blockingCLIP != null)
				{
					blockingCLIP.SetActive(false);
				}
				if (bridgeAnim != null && bridgeAnim.runtimeAnimatorController != null)
				{
					foreach (var prm in bridgeAnim.parameters)
					{
						if (prm.name == "Open" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							bridgeAnim.SetTrigger("Open");
							break;
						}
					}
				}
				if (bridgeAudio != null)
				{
					bridgeAudio.Play();
				}
				UnityEngine.Debug.Log($"[Gatebridge] '{name}' unlocked");
	}

	public void CalculateBridge()
	{
		bool unlocked = saveData != null && saveData.IsActive();
				if (!unlocked && useFact && !string.IsNullOrEmpty(factKey))
				{
					var save = DelusionSave.Instance;
					bool factTrue = false;
					if (save != null && save.Facts != null)
					{
						save.Facts.GetFact(factKey, out factTrue);
					}
					unlocked = factTrue;
				}
				if (unlocked)
				{
					if (blockingCLIP != null) blockingCLIP.SetActive(false);
					if (bridgeAnim != null && bridgeAnim.runtimeAnimatorController != null)
					{
						foreach (var prm in bridgeAnim.parameters)
						{
							if (prm.name == "Open" && prm.type == AnimatorControllerParameterType.Trigger)
							{
								bridgeAnim.SetTrigger("Open");
								break;
							}
						}
					}
				}
				else if (blockingCLIP != null)
				{
					blockingCLIP.SetActive(true);
				}
	}

	object ISaveable.CaptureState()
	{
	if (!useFact && saveData != null && saveData.CheckDefaultChanged()) return saveData;
	return null;
	}

	void ISaveable.RestoreState(object state)
	{
	if (useFact) return;
	if (state is SaveData restored) saveData = restored;
	if (saveData != null && saveData.IsActive())
	{
		bridgeAnim.Play("instant");
		blockingCLIP.SetActive(false);
	}
	}
	private void OnFactRefresh()
	{
		if (useFact && !string.IsNullOrEmpty(factKey))
		{
			var save = DelusionSave.Instance;
			bool factTrue = false;
			if (save != null && save.Facts != null)
			{
				save.Facts.GetFact(factKey, out factTrue);
			}
			if (factTrue)
			{
				Callback_FactIsTrue();
			}
		}
	}
}
