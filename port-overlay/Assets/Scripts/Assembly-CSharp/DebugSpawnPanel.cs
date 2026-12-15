using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Порт (batch84): панель отладочного спавна по точкам (кнопки PointZero..ThirtyThree).
public class DebugSpawnPanel : MonoBehaviour
{
	public Text[] spawnButtonText;

	private List<DeathRespawnPoint> spawnPointList;

	private void OnEnable()
	{
		PopulateText();
	}

	public void PopulateText()
	{
		var actions = DelusionPlayerActions.Instance;
		spawnPointList = actions != null ? actions.GetDebugSpawnPoints() : new System.Collections.Generic.List<DeathRespawnPoint>();
		if (spawnButtonText != null && spawnPointList != null)
		{
			for (int i = 0; i < spawnButtonText.Length; i++)
			{
				if (spawnButtonText[i] != null)
				{
					spawnButtonText[i].text = i < spawnPointList.Count && spawnPointList[i] != null ? spawnPointList[i].spawnPointName : "";
				}
			}
		}
	}

	public void RespawnAtPoint(int pointNum)
	{
		if (spawnPointList == null) { PopulateText(); }
		if (spawnPointList == null || pointNum < 0 || pointNum >= spawnPointList.Count) return;
		var point = spawnPointList[pointNum];
		var target = point != null ? (point.spawnPointTransform != null ? point.spawnPointTransform : point.transform) : null;
		if (target != null)
		{
			PortPositionStore.Teleport(PlayerMove.instance, target.position);
			UnityEngine.Debug.Log($"[DebugSpawnPanel] respawned at '{point.spawnPointName}'");
		}
		DisableGUI();
	}

	public void DisableGUI()
	{
		gameObject.SetActive(false);
		var gui = DelusionGUI.instance;
		if (gui != null)
		{
			gui.ToggleCharPanelCanvas(DelusionGUI.GamePanelState.inactive);
			gui.UpdateMainGameState();
		}
	}

	public void PointZero()
	{
		RespawnAtPoint(0);
	}

	public void PointOne()
	{
		RespawnAtPoint(1);
	}

	public void PointTwo()
	{
		RespawnAtPoint(2);
	}

	public void PointThree()
	{
		RespawnAtPoint(3);
	}

	public void PointFour()
	{
		RespawnAtPoint(4);
	}

	public void PointFive()
	{
		RespawnAtPoint(5);
	}

	public void PointSix()
	{
		RespawnAtPoint(6);
	}

	public void PointSeven()
	{
		RespawnAtPoint(7);
	}

	public void PointEight()
	{
		RespawnAtPoint(8);
	}

	public void PointNine()
	{
		RespawnAtPoint(9);
	}

	public void PointTen()
	{
		RespawnAtPoint(10);
	}

	public void PointEleven()
	{
		RespawnAtPoint(11);
	}

	public void PointTwelve()
	{
		RespawnAtPoint(12);
	}

	public void PointThirteen()
	{
		RespawnAtPoint(13);
	}

	public void PointFourteen()
	{
		RespawnAtPoint(14);
	}

	public void PointFifteen()
	{
		RespawnAtPoint(15);
	}

	public void PointSixteen()
	{
		RespawnAtPoint(16);
	}

	public void PointSeventeen()
	{
		RespawnAtPoint(17);
	}

	public void PointEighteen()
	{
		RespawnAtPoint(18);
	}

	public void PointNineteen()
	{
		RespawnAtPoint(19);
	}

	public void PointTwenty()
	{
		RespawnAtPoint(20);
	}

	public void PointTwentyOne()
	{
		RespawnAtPoint(21);
	}

	public void PointTwentyTwo()
	{
		RespawnAtPoint(22);
	}

	public void PointTwentyThree()
	{
		RespawnAtPoint(23);
	}

	public void PointTwentyFour()
	{
		RespawnAtPoint(24);
	}

	public void PointTwentyFive()
	{
		RespawnAtPoint(25);
	}

	public void PointTwentySix()
	{
		RespawnAtPoint(26);
	}

	public void PointTwentySeven()
	{
		RespawnAtPoint(27);
	}

	public void PointTwentyEight()
	{
		RespawnAtPoint(28);
	}

	public void PointTwentyNine()
	{
		RespawnAtPoint(29);
	}

	public void PointThirty()
	{
		RespawnAtPoint(30);
	}

	public void PointThirtyOne()
	{
		RespawnAtPoint(31);
	}

	public void PointThirtyTwo()
	{
		RespawnAtPoint(32);
	}

	public void PointThirtyThree()
	{
		RespawnAtPoint(33);
	}
}
