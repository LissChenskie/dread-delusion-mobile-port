using UnityEngine;

public class NoiseBox : MonoBehaviour
{
	public GameObject[] beforeUse;

	public GameObject[] afterUse;

	public string factToSave;

	public string turnOnFact;

	public Animator anim;

	private float f;

	private bool isDone;

	private bool isStarted;

	private void Start()
	{
		var save = DelusionSave.Instance;
				if (save != null)
				{
					save.OnFactChange += OnFactRefresh;
				}
				bool done = false;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(factToSave))
				{
					save.Facts.GetFact(factToSave, out done);
				}
				isDone = done;
				SetActivation(done);
				if (!string.IsNullOrEmpty(turnOnFact))
				{
					Callback_FactIsTrue();
				}
	}

	public void Update()
	{
		f += Time.unscaledDeltaTime;
				if (anim != null && !isStarted && !isDone)
				{
					anim.SetFloat("Speed", 1f);
				}
	}

	public void Done()
	{
		if (isDone)
				{
					return;
				}
				isDone = true;
				isStarted = true;
				if (!string.IsNullOrEmpty(factToSave))
				{
					var save = DelusionSave.Instance;
					if (save != null && save.Facts != null)
					{
						save.Facts.SetFact(factToSave, true);
						save.TriggerFactEvent();
					}
				}
				SetActivation(true);
				if (anim != null && anim.runtimeAnimatorController != null)
				{
					foreach (var prm in anim.parameters)
					{
						if (prm.name == "Done" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							anim.SetTrigger("Done");
							break;
						}
					}
				}
				UnityEngine.Debug.Log($"[NoiseBox] '{name}': done");
	}

	private void SetActivation(bool b)
	{
		SetArray(beforeUse, !b);
				SetArray(afterUse, b);
	}

	public void Callback_FactIsTrue()
	{
		if (string.IsNullOrEmpty(turnOnFact) || isDone)
				{
					return;
				}
				var save = DelusionSave.Instance;
				bool factTrue = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(turnOnFact, out factTrue);
				}
				if (factTrue)
				{
					SetActivation(true);
				}
	}
	private void OnFactRefresh()
	{
		Callback_FactIsTrue();
	}

	private void SetArray(GameObject[] array, bool isActive)
	{
		if (array == null)
		{
			return;
		}
		foreach (var go in array)
		{
			if (go != null) go.SetActive(isActive);
		}
	}
}
