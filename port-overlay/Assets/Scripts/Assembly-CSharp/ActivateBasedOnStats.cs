using UnityEngine;

public class ActivateBasedOnStats : MonoBehaviour
{
	private float m_runtimeTimer;
	[Header("if above 0, will use ANY to determine if 'active'.")]
	public int lockpicksNeeded;

	public int healthNeeded;

	public int manaNeeded;

	public int staminaNeeded;

	public int coinNeeded;

	[Header("Will check every second(s) if not 0")]
	public int CheckDuringRuntime;

	public GameObject[] objectsToTurnOn;

	public GameObject[] objectsToTurnOff;

	private void Start()
	{
		CheckActive();
	}

	private void OnEnable()
	{
		CheckActive();
	}

	private void OnDisable()
	{
		Deactivate();
	}

	private void CheckActive()
	{
		if (CheckActiveLogic())
				{
					Activate();
				}
				else
				{
					Deactivate();
				}
	}

	private bool CheckActiveLogic()
	{
		var ds = DelusionStats.Instance;
				if (ds == null || ds.characterStats == null)
				{
					return false;
				}
				var cs = ds.characterStats;
				if (lockpicksNeeded > 0 && (cs.lockpick == null || cs.lockpick.GetValue() < lockpicksNeeded))
				{
					return false;
				}
				if (healthNeeded > 0 && cs.currentHealth < healthNeeded)
				{
					return false;
				}
				if (manaNeeded > 0 && cs.currentMana < manaNeeded)
				{
					return false;
				}
				if (staminaNeeded > 0 && cs.currentStamina < staminaNeeded)
				{
					return false;
				}
				if (coinNeeded > 0 && cs.coin < coinNeeded)
				{
					return false;
				}
				return true;
	}

	private void Activate()
	{
		SetArray(objectsToTurnOn, true);
				SetArray(objectsToTurnOff, false);
	}

	private void Deactivate()
	{
		SetArray(objectsToTurnOn, false);
				SetArray(objectsToTurnOff, true);
	}
	private void Update()
	{
		if (CheckDuringRuntime <= 0)
		{
			return;
		}
		m_runtimeTimer += Time.unscaledDeltaTime;
		if (m_runtimeTimer >= CheckDuringRuntime)
		{
			m_runtimeTimer = 0f;
			CheckActive();
		}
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
