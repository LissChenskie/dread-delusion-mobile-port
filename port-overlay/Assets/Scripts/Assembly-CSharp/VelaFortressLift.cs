using UnityEngine;

public class VelaFortressLift : UsableBase
{
	public enum FortressPosition
	{
		Top = 0,
		Bot = 1,
		Moving = 2
	}

	[Header("Assignments")]
	public DelusionLift velaFortress;

	public DelusionLift childLift;

	public Animator fortressAnimation;

	public DelusionLever lever;

	public Transform lateStartPos;

	public GameObject[] skyOnlyObjs;

	public FortressPosition fortressPosition;

	[Header("Active On World State")]
	public CharWorldState worldState;

	public bool isEnabled;

	[Header("Cinematic")]
	public bool cinematicEnabled;

	// Порт (batch83): крепость Велы — парные лифты (главный+детский) по world state и кинематографу.
	private bool m_subscribedRegions;
	private bool m_movingDown;

	private bool HasBeenActivated()
	{
		var save = DelusionSave.Instance;
		if (save == null || save.Facts == null)
		{
			return false;
		}
		bool activated;
		return save.Facts.GetFact("velaFortressActivated", out activated) && activated;
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
		CheckWorldState();
		CheckPosition();
	}

	private void OnEnable()
	{
	velaFortress.liftAnimationComplete += FortressEndMovement;
	DelusionStats.Instance.OnCharWorldStateChanged += CheckWorldState;
	}

	private void OnDisable()
	{
	velaFortress.liftAnimationComplete -= FortressEndMovement;
	if (DelusionStats.Instance != null)
	{
		DelusionStats.Instance.OnCharWorldStateChanged -= CheckWorldState;
	}
	}

	private void OnDestroy()
	{
		var regions = DelusionRegions.Instance;
		if (regions != null && m_subscribedRegions)
		{
			regions.OnMasterRegionChange -= CheckWorldState;
			m_subscribedRegions = false;
		}
	}

	private void CheckWorldState()
	{
		if (cinematicEnabled)
		{
			Activate();
			return;
		}
		bool shouldEnable = false;
		var dm = DelusionManager.Instance;
		if (dm != null && dm.GetWorldState() == worldState)
		{
			shouldEnable = true;
		}
		var ds = DelusionStats.Instance;
		if (!shouldEnable && ds != null && ds.GetWorldState() == worldState)
		{
			shouldEnable = true;
		}
		if (shouldEnable != isEnabled)
		{
			if (shouldEnable) Activate();
			else Deactivate();
		}
	}

	private void Activate()
	{
		isEnabled = true;
		if (velaFortress != null) velaFortress.ToggleLiftActive(true, false);
		if (childLift != null) childLift.ToggleLiftActive(true, false);
		if (lever != null) lever.gameObject.SetActive(true);
		var save = DelusionSave.Instance;
		if (save != null && save.Facts != null)
		{
			save.Facts.SetFact("velaFortressActivated", true);
			save.TriggerFactEvent();
		}
		CheckPosition();
	}

	private void Deactivate()
	{
		isEnabled = false;
		if (velaFortress != null) velaFortress.ToggleLiftActive(false, false);
		if (childLift != null) childLift.ToggleLiftActive(false, false);
		if (lever != null) lever.gameObject.SetActive(false);
	}

	private void InstantGroundPosition()
	{
		fortressPosition = FortressPosition.Bot;
		if (velaFortress != null)
		{
			velaFortress.startingLiftPosition = DelusionLift.LiftPosition.Bot;
			velaFortress.ToggleLiftActive(true, true);
		}
		if (childLift != null)
		{
			childLift.startingLiftPosition = DelusionLift.LiftPosition.Bot;
			childLift.ToggleLiftActive(true, true);
		}
		SetSkyOnly(false);
	}

	private void InstantSkyPosition()
	{
		fortressPosition = FortressPosition.Top;
		if (velaFortress != null)
		{
			velaFortress.startingLiftPosition = DelusionLift.LiftPosition.Top;
			velaFortress.ToggleLiftActive(true, true);
		}
		if (childLift != null)
		{
			childLift.startingLiftPosition = DelusionLift.LiftPosition.Top;
			childLift.ToggleLiftActive(true, true);
		}
		SetSkyOnly(true);
	}

	private void SetSkyOnly(bool sky)
	{
		if (skyOnlyObjs == null)
		{
			return;
		}
		foreach (var go in skyOnlyObjs)
		{
			if (go != null) go.SetActive(sky);
		}
	}

	public override void PlayerUse()
	{
		if (!isEnabled)
		{
			UnityEngine.Debug.LogWarning("[VelaFortressLift] PlayerUse: fortress lift not enabled in this world state");
			return;
		}
		if (lever != null)
		{
			lever.PullLever();
		}
		if (fortressPosition == FortressPosition.Top)
		{
			FortressMovingDown();
		}
		else
		{
			FortressRaisingUp();
		}
	}

	public void CinematicAnimComplete()
	{
		cinematicEnabled = true;
		Activate();
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}

	public void CheckPosition()
	{
		if (velaFortress != null)
		{
			fortressPosition = velaFortress.liftPosition == DelusionLift.LiftPosition.Top ? FortressPosition.Top
				: velaFortress.liftPosition == DelusionLift.LiftPosition.Bot ? FortressPosition.Bot
				: FortressPosition.Moving;
		}
		SetSkyOnly(fortressPosition == FortressPosition.Top);
	}

	private void FortressMovingDown()
	{
		m_movingDown = true;
		fortressPosition = FortressPosition.Moving;
		if (fortressAnimation != null && fortressAnimation.runtimeAnimatorController != null)
		{
			foreach (var p in fortressAnimation.parameters)
			{
				if (p.name == "Lower" && p.type == AnimatorControllerParameterType.Trigger)
				{
					fortressAnimation.SetTrigger("Lower");
					break;
				}
			}
		}
		if (velaFortress != null) velaFortress.TryRecallBot();
		if (childLift != null) childLift.TryRecallBot();
		UnityEngine.Debug.Log("[VelaFortressLift] moving down");
	}

	private void FortressRaisingUp()
	{
		m_movingDown = false;
		fortressPosition = FortressPosition.Moving;
		if (fortressAnimation != null && fortressAnimation.runtimeAnimatorController != null)
		{
			foreach (var p in fortressAnimation.parameters)
			{
				if (p.name == "Raise" && p.type == AnimatorControllerParameterType.Trigger)
				{
					fortressAnimation.SetTrigger("Raise");
					break;
				}
			}
		}
		if (velaFortress != null) velaFortress.TryRecallTop();
		if (childLift != null) childLift.TryRecallTop();
		UnityEngine.Debug.Log("[VelaFortressLift] raising up");
	}

	private void FortressEndMovement()
	{
		fortressPosition = m_movingDown ? FortressPosition.Bot : FortressPosition.Top;
		SetSkyOnly(fortressPosition == FortressPosition.Top);
		var latePos = lateStartPos;
		if (latePos != null && PlayerMove.instance != null)
		{
			PortPositionStore.Teleport(PlayerMove.instance, latePos.position);
		}
		UnityEngine.Debug.Log($"[VelaFortressLift] movement ended at {fortressPosition}");
	}
}
