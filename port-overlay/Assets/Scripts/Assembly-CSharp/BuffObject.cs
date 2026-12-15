using UnityEngine;

public class BuffObject : UsableBase
{
	[Header("Buff Stats")]
	public SkillType skillType;

	public int skillBuffAmt;

	public float skullBuffTimer;

	private bool isAnimating;

	[Header("Super Buff (doubles buff values)")]
	public bool boostBuff;

	public string boostOnFactTrue;

	[Header("Game Assets")]
	public Animator buffObjAnim;

	public GameObject[] onDuringAnim;

	public GameObject[] offDuringAnim;

	public AudioSource audioSource;

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		StartAnim();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	private void StartAnim()
	{
		if (isAnimating)
				{
					return;
				}
				isAnimating = true;
				CalculateBuff();
				ToggleArraysRoot(true);
				if (buffObjAnim != null && buffObjAnim.runtimeAnimatorController != null)
				{
					foreach (var prm in buffObjAnim.parameters)
					{
						if (prm.name == "Activate" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							buffObjAnim.SetTrigger("Activate");
							break;
						}
					}
				}
				if (audioSource != null)
				{
					audioSource.Play();
				}
	}

	private void CalculateBuff()
	{
		float amtMult = 1f;
				float timeMult = 1f;
				if (boostBuff && !string.IsNullOrEmpty(boostOnFactTrue))
				{
					var save = DelusionSave.Instance;
					bool factTrue = false;
					if (save != null && save.Facts != null)
					{
						save.Facts.GetFact(boostOnFactTrue, out factTrue);
					}
					if (factTrue)
					{
						amtMult = 2f;
					}
				}
				ApplyBuff(amtMult, timeMult);
	}

	private void ApplyBuff(float amtMultiplier, float timeMultiplier)
	{
		int amt = Mathf.RoundToInt(skillBuffAmt * amtMultiplier);
				float timer = skullBuffTimer * timeMultiplier;
				var db = new BuffsDatabase();
				db.AddGenericSkillBuff(skillType, amt, timer, true);
				UnityEngine.Debug.Log($"[BuffObject] '{name}': buff {skillType}+{amt} for {timer}s");
	}

	public void AnimationComplete()
	{
		EndAnim();
	}

	private void EndAnim()
	{
		ToggleArraysRoot(false);
				isAnimating = false;
	}

	private void ToggleArraysRoot(bool animPlaying)
	{
		ToggleGameObjects(onDuringAnim, animPlaying);
				ToggleGameObjects(offDuringAnim, !animPlaying);
	}

	private void ToggleGameObjects(GameObject[] array, bool isOn)
	{
		if (array == null)
				{
					return;
				}
				foreach (var go in array)
				{
					if (go != null)
					{
						go.SetActive(isOn);
					}
				}
	}
}
