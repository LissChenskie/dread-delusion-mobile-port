using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class DelusionDiceRoll : MonoSingleton<DelusionDiceRoll>
{
	[CompilerGenerated]
	private sealed class _003CEndRollScreen_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DelusionDiceRoll _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEndRollScreen_003Ed__26(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	public Events.DiceRollComplete OnDiceRollComplete;

	[Header("GUI assignments")]
	public Image skillIcon;

	public Image diceSprite_Required;

	public GameObject result_object;

	private Image diceSprite_Result;

	public Animator slidingDoor;

	public Slider rollTimerSlider;

	private Color diceWhite;

	private Color diceGreen;

	private Color diceRed;

	[Header("Dice Roll Data")]
	public bool diceRollActive;

	public float rollCharge;

	public float chargeOverTime;

	public float endDelay;

	private DiceResult currentResult;

	private SkillRollType currentRollType;

	[Header("Easy Requirements")]
	private int[] EasyTable;

	[Header("Medium Requirements")]
	private int[] MediumTable;

	[Header("Hard Requirements")]
	private int[] HardTable;

	[Header("Brutal Requirements")]
	private int[] BrutalTable;

	public override void Init()
	{
		if (diceWhite == default(Color)) diceWhite = Color.white;
				if (diceGreen == default(Color)) diceGreen = Color.green;
				if (diceRed == default(Color)) diceRed = Color.red;
				if (diceSprite_Result == null && diceSprite_Required != null)
				{
					diceSprite_Result = diceSprite_Required;
				}
				if (result_object != null) result_object.SetActive(false);
				UnityEngine.Debug.Log("[DelusionDiceRoll] init");
	}

	private void Update()
	{
		if (!diceRollActive)
				{
					return;
				}
				float chargeSpeed = chargeOverTime > 0f ? chargeOverTime : 1f;
				rollCharge += Time.unscaledDeltaTime * chargeSpeed;
				if (rollTimerSlider != null)
				{
					rollTimerSlider.value = Mathf.Clamp01(rollCharge);
				}
				if (rollCharge >= 1f)
				{
					diceRollActive = false;
					RollComplete();
				}
	}

	public DiceNumber SimpleDiceRoll()
	{
		return (DiceNumber)UnityEngine.Random.Range(0, 6);
	}

	public bool StartLockpickRoll(SkillDifficulty diff)
	{
		var ds = DelusionStats.Instance;
				int skill = ds != null && ds.characterStats != null && ds.characterStats.lockpick != null ? ds.characterStats.lockpick.GetValue() : 0;
				currentRollType = SkillRollType.lockpick;
				currentResult = GenerateDiceRoll(skill, diff, false);
				StartRolling();
				return currentResult != null && currentResult.isSuccess;
	}

	private void StartRolling()
	{
		diceRollActive = true;
				rollCharge = 0f;
				if (rollTimerSlider != null) rollTimerSlider.value = 0f;
				if (result_object != null) result_object.SetActive(true);
				if (slidingDoor != null && slidingDoor.runtimeAnimatorController != null)
				{
					foreach (var prm in slidingDoor.parameters)
					{
						if (prm.name == "Open" && prm.type == AnimatorControllerParameterType.Trigger)
						{
							slidingDoor.SetTrigger("Open");
							break;
						}
					}
				}
	}

	private void RollComplete()
	{
		bool success = currentResult != null && currentResult.isSuccess;
				bool nearMiss = currentResult != null && currentResult.isNearMiss;
				if (diceSprite_Result != null)
				{
					diceSprite_Result.color = success ? diceGreen : diceRed;
				}
				if (diceSprite_Required != null)
				{
					diceSprite_Required.color = success ? diceGreen : diceRed;
				}
				if (!success)
				{
					RollFailed(nearMiss);
				}
				UnityEngine.Debug.Log($"[DelusionDiceRoll] result required={(currentResult != null ? currentResult.requiredNumber.ToString() : "?")} rolled={(currentResult != null ? currentResult.resultNumber.ToString() : "?")} success={success} nearMiss={nearMiss}");
				if (OnDiceRollComplete != null)
				{
					OnDiceRollComplete.Invoke(success);
				}
				Invoke(nameof(HideResult), endDelay > 0f ? endDelay : 1f);
	}

	[IteratorStateMachine(typeof(_003CEndRollScreen_003Ed__26))]
	private IEnumerator EndRollScreen()
	{
		return null;
	}

	private void RollFailed(bool isNearMiss)
	{
		UnityEngine.Debug.LogWarning($"[DelusionDiceRoll] roll failed nearMiss={isNearMiss}");
				var note = DelusionNote.Instance;
				if (note != null)
				{
					note.StartSimpleNote(null, isNearMiss ? "DICE_NEAR_MISS" : "DICE_FAIL", false);
				}
	}

	public DiceResult GenerateDiceRoll(int skillNum, SkillDifficulty diff, bool usesEasyBuff)
	{
		DiceNumber required = CalculateRequiredRoll(skillNum, diff);
				int rolled = (int)SimpleDiceRoll();
				if (usesEasyBuff && rolled < (int)DiceNumber.six)
				{
					rolled++;
				}
				var resultNum = (DiceNumber)Mathf.Clamp(rolled, 0, 5);
				bool success = rolled >= (int)required;
				bool nearMiss = !success && rolled == (int)required - 1;
				var result = new DiceResult(required, resultNum, success, nearMiss);
				result.requiredNumber = required;
				result.resultNumber = resultNum;
				result.isSuccess = success;
				result.isNearMiss = nearMiss;
				return result;
	}

	private DiceNumber CalculateRequiredRoll(int skillNum, SkillDifficulty diff)
	{
		switch (diff)
				{
					case SkillDifficulty.brutal:
						return CalcRollBase(skillNum, Gate(BrutalTable, 0, 8), Gate(BrutalTable, 1, 10), Gate(BrutalTable, 2, 12), Gate(BrutalTable, 3, 14));
					case SkillDifficulty.hard:
						return CalcRollBase(skillNum, Gate(HardTable, 0, 6), Gate(HardTable, 1, 8), Gate(HardTable, 2, 10), Gate(HardTable, 3, 12));
					case SkillDifficulty.medium:
						return CalcRollBase(skillNum, Gate(MediumTable, 0, 4), Gate(MediumTable, 1, 6), Gate(MediumTable, 2, 8), Gate(MediumTable, 3, 10));
					default:
						if (EasyTable != null && EasyTable.Length > 0)
						{
							return CalcRollBase(skillNum, Gate(EasyTable, 0, 2), Gate(EasyTable, 1, 4), Gate(EasyTable, 2, 6), Gate(EasyTable, 3, 8));
						}
						return VeryEasyCalc(skillNum);
				}
	}

	private DiceNumber CalcRollBase(int skillNum, int gate5, int gate4, int gate3, int gate2)
	{
		if (skillNum >= gate5) return DiceNumber.five;
				if (skillNum >= gate4) return DiceNumber.four;
				if (skillNum >= gate3) return DiceNumber.three;
				if (skillNum >= gate2) return DiceNumber.two;
				return DiceNumber.six;
	}

	private DiceNumber VeryEasyCalc(int skillNum)
	{
		int req = 3 - skillNum / 3;
				return (DiceNumber)Mathf.Clamp(req, 0, 5);
	}

	private DiceNumber ReduceDiceNumber(DiceNumber diceNum)
	{
		int value = (int)diceNum - 1;
				return (DiceNumber)Mathf.Clamp(value, 0, 5);
	}

	public bool CharmLuckySuccess()
	{
		var ds = DelusionStats.Instance;
				int charm = ds != null ? ds.GetCharmSkill() : 0;
				var result = GenerateDiceRoll(charm, SkillDifficulty.medium, true);
				return result != null && result.isSuccess;
	}
	private int Gate(int[] table, int index, int fallback)
	{
		if (table != null && index >= 0 && index < table.Length && table[index] > 0)
		{
			return table[index];
		}
		return fallback;
	}

	private void HideResult()
	{
		if (result_object != null)
		{
			result_object.SetActive(false);
		}
	}
}
