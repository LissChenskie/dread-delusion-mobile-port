using UnityEngine;
public class CutterTransportScript : UsableBase
{
	public bool requiresRaisedBL;

	public bool cinematicEnabled;

	public CharWorldState cutterRepaired;

	public CharWorldState cradleJourney;

	public VelaFortressLift velaLift;

	public string highConfessorFact;

	public string finalMissionFact;

	public bool isCradleDocked;

	private bool isUsing;

	public bool finalLevelCheat;

	private bool CheckBlindingLight()
	{
		var regions = DelusionRegions.Instance;
				return regions != null && regions.currentSubRegion == DreadSubRegions.Pwyll_BlindingLight;
	}

	private bool CheckCutterReady(string factToCheck)
	{
		if (string.IsNullOrEmpty(factToCheck))
				{
					return true;
				}
				var save = DelusionSave.Instance;
				bool value = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact(factToCheck, out value);
				}
				return value;
	}

	public override void OnStart()
	{
		QuestObjectRef = GetComponent<QuestObject>();
	}

	public override void PlayerUse()
	{
		if (isUsing)
				{
					return;
				}
				if (requiresRaisedBL && !CheckBlindingLight())
				{
					var note = DelusionNote.Instance;
					if (note != null) note.StartSimpleNote(null, "CUTTER_NOT_READY", false);
					UnityEngine.Debug.LogWarning("[CutterTransport] requires raised Blinding Light platform");
					return;
				}
				if (!CheckCutterReady(highConfessorFact))
				{
					var note2 = DelusionNote.Instance;
					if (note2 != null) note2.StartSimpleNote(null, "CUTTER_NOT_READY", false);
					return;
				}
				var dm = DelusionManager.Instance;
				bool cradleReady = dm != null && dm.GetWorldState() == cradleJourney;
				if (cradleReady)
				{
					CradleJourneyBegin();
				}
				else
				{
					UnderlandsJourneyBegin();
				}
	}

	private void UnderlandsJourneyBegin()
	{
		isUsing = true;
				if (velaLift != null)
				{
					velaLift.PlayerUse();
				}
				UnityEngine.Debug.Log("[CutterTransport] underlands journey begin (vela lift)");
				UnderlandsAnimComplete();
	}

	public void UnderlandsAnimComplete()
	{
		isUsing = false;
				if (QuestObjectRef != null) QuestObjectRef.CallUsed();
	}

	private void CradleJourneyBegin()
	{
		isUsing = true;
				var cinematics = DelusionCinematics.Instance;
				if (cinematics != null)
				{
					// раньше передавался несуществующий ID, и ролик не проигрывался
					cinematics.WorldCutscene_CutterCinematic();
				}
				UnityEngine.Debug.Log("[CutterTransport] cradle journey begin (cinematic)");
				CradleAnimationComplete();
	}

	public void CradleAnimationComplete()
	{
		isUsing = false;
				isCradleDocked = true;
				var save = DelusionSave.Instance;
				if (save != null && save.Facts != null && !string.IsNullOrEmpty(finalMissionFact))
				{
					save.Facts.SetFact(finalMissionFact, true);
					save.TriggerFactEvent();
				}
				if (QuestObjectRef != null) QuestObjectRef.CallUsed();
	}

	public void ReturnToBlindingLight()
	{
		if (CheckBlindingLight())
				{
					UnityEngine.Debug.Log("[CutterTransport] already at Blinding Light");
					return;
				}
				Transform dest = velaLift != null ? velaLift.lateStartPos : null;
				if (dest != null)
				{
					var actions = DelusionPlayerActions.Instance;
					if (actions != null)
					{
						actions.PlayerTransitTeleport(dest, true, false);
					}
				}
				ReturnToBLComplete();
	}

	private void ReturnToBLComplete()
	{
		isCradleDocked = false;
				isUsing = false;
	}

	public override void ActivateObject()
	{
		PlayerUse();
	}
}
