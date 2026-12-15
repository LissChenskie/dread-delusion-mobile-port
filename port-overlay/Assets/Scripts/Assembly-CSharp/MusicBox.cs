using UnityEngine;

public class MusicBox : MonoBehaviour
{
	public string factKey;

	public float unfoldDistance;

	public GameObject cylinder;

	public float cylinderSpin;

	public Animator anim;

	public AudioSource music;

	private float distCheckTimer;

	private const float distCheckRate = 0.8f;

	private bool isUnfolded;

	private bool hasCyl;

	private void Start()
	{
		var save = DelusionSave.Instance;
				bool factTrue = false;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(factKey))
				{
					save.Facts.GetFact(factKey, out factTrue);
				}
				if (factTrue)
				{
					Callback_FactIsTrue();
				}
				else
				{
					SetOpen(false);
				}
	}

	private void OnDisable()
	{
		if (music != null && music.isPlaying)
				{
					music.Pause();
				}
	}

	private void Update()
	{
		distCheckTimer += Time.unscaledDeltaTime;
				if (distCheckTimer >= distCheckRate)
				{
					distCheckTimer = 0f;
					CheckDist();
				}
				if (isUnfolded && cylinder != null && cylinderSpin != 0f)
				{
					cylinder.transform.Rotate(0f, cylinderSpin * Time.unscaledDeltaTime, 0f);
				}
	}

	public void Callback_FactIsTrue()
	{
		hasCyl = true;
				if (cylinder != null)
				{
					cylinder.SetActive(true);
				}
				SetOpen(true);
				PlayClip();
	}

	private void CheckDist()
	{
		var pm = PlayerMove.instance;
				if (pm == null)
				{
					return;
				}
				float dist = Vector3.Distance(pm.transform.position, transform.position);
				float range = unfoldDistance > 0f ? unfoldDistance : 8f;
				bool near = dist <= range;
				if (near && !isUnfolded)
				{
					SetOpen(true);
				}
				else if (!near && isUnfolded && !hasCyl)
				{
					SetOpen(false);
				}
	}

	public void PlayClip()
	{
		if (music != null && !music.isPlaying)
				{
					music.Play();
				}
	}

	private void SetOpen(bool isOpen)
	{
		isUnfolded = isOpen;
				if (anim != null && anim.runtimeAnimatorController != null)
				{
					string triggerName = isOpen ? "Open" : "Close";
					foreach (var prm in anim.parameters)
					{
						if (prm.name == triggerName && prm.type == AnimatorControllerParameterType.Trigger)
						{
							anim.SetTrigger(triggerName);
							break;
						}
					}
				}
				if (!isOpen && music != null && music.isPlaying)
				{
					music.Pause();
				}
				if (isOpen)
				{
					PlayClip();
				}
	}
}
