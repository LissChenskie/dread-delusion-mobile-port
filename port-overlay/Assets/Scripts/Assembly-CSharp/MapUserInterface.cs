using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MapUserInterface : MonoBehaviour
{
	private bool landmarksActive;

	[Header("Player Icon")]
	public GameObject playerIcon;

	public RectTransform mapFullTransform;

	public RectTransform playerIconRect;

	public int hasCompass;

	public GameObject noMaps;

	[Header("Parent Objects")]
	public GameObject landmarkParent;

	public GameObject hallow;

	public GameObject endless;

	public GameObject clockwork;

	public GameObject other;

	[Header("Map Regions")]
	public GameObject hallowMid;

	public GameObject hallowWest;

	public GameObject hallowEast;

	public GameObject hallowSouth;

	public GameObject endlessNorth;

	public GameObject endlessMid;

	public GameObject endlessSouth;

	public GameObject clockworkNorth;

	public GameObject clockworkMid;

	public GameObject clockworkSouth;

	public GameObject endgameNE;

	public GameObject endgameNW;

	public GameObject endgameSE;

	public GameObject endgameSW;

	public GameObject pwyllNorth;

	public GameObject pwyllEast;

	public GameObject pwyllWest;

	[Header("Map Landmarks")]
	public Image[] landmarks;

	[Header("Map Region Landmarks")]
	public GameObject hw_farm;

	public GameObject hw_tree;

	public GameObject hw_river;

	public GameObject hw_hallowTown;

	public GameObject en_fleshFarm;

	public GameObject en_mausoleumSouth;

	public GameObject en_sepulchre;

	public GameObject st_velaShip;

	public GameObject cwk_graveyard;

	public GameObject cwk_ferropolis;

	public GameObject cwk_beacon;

	public GameObject pwyll_sacredShroom;

	public GameObject pwyll_rottenOnions;

	public GameObject eg_mech;

	public GameObject eg_ship;

	public GameObject eg_creatureCastle;

	[Header("Controller Support")]
	public GameObject mapCursor;

	public GameObject toggleLandmarksPrompt;

	public Image toggleLandmarksGlyph;

	[SerializeField]
	private InputActionReference toggleLandmarksActionRef;

	[SerializeField]
	private string toggleLandmarksBindingId;

	private List<string> landmarkList;

	private List<string> areaList;

	private bool mapCompleteListInit;

	private bool landmarksAchievementComplete;

	private bool mapAreasAchievementComplete;

	// Порт (batch71): карта мира — регионы по сцене, лендмарки из DelusionStats.mapMarkersList, иконка игрока.
	private bool m_subscribedInput;
	private readonly System.Collections.Generic.List<GameObject> m_landmarkObjects = new System.Collections.Generic.List<GameObject>();

	private void Start()
	{
		CreateMapCompleteLists();
		RefreshData();
	}

	private void OnEnable()
	{
		var input = DelusionInput.Instance;
		if (input != null && !m_subscribedInput)
		{
			input.MapToggleLandmarks += DelusionInput_MapToggleLandmarks;
			m_subscribedInput = true;
		}
		UpdateToggleLandmarksGlyph();
		RefreshData();
	}

	private void OnDisable()
	{
		var input = DelusionInput.Instance;
		if (input != null && m_subscribedInput)
		{
			input.MapToggleLandmarks -= DelusionInput_MapToggleLandmarks;
			m_subscribedInput = false;
		}
	}

	private void ActivateParents()
	{
		string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
		bool isHallow = sceneName.IndexOf("Hallow", StringComparison.OrdinalIgnoreCase) >= 0;
		bool isEndless = sceneName.IndexOf("Endless", StringComparison.OrdinalIgnoreCase) >= 0;
		bool isClockwork = sceneName.IndexOf("Clockwork", StringComparison.OrdinalIgnoreCase) >= 0;
		if (hallow != null) hallow.SetActive(isHallow);
		if (endless != null) endless.SetActive(isEndless);
		if (clockwork != null) clockwork.SetActive(isClockwork);
		if (other != null) other.SetActive(!isHallow && !isEndless && !isClockwork);
	}

	public void DeactivateAll()
	{
		GameObject[] parents = new[] { hallow, endless, clockwork, other };
		foreach (var go in parents)
		{
			if (go != null) go.SetActive(false);
		}
		if (landmarks != null)
		{
			foreach (var img in landmarks)
			{
				if (img != null) img.gameObject.SetActive(false);
			}
		}
		foreach (var go in m_landmarkObjects)
		{
			if (go != null) go.SetActive(false);
		}
		if (playerIcon != null) playerIcon.SetActive(false);
		if (mapCursor != null) mapCursor.SetActive(false);
	}

	public void RefreshData()
	{
		ActivateParents();
		m_landmarkObjects.Clear();
		GameObject[] regionLandmarks = new[]
		{
			hw_farm, hw_tree, hw_river, hw_hallowTown, en_fleshFarm, en_mausoleumSouth, en_sepulchre,
			st_velaShip, cwk_graveyard, cwk_ferropolis, cwk_beacon, pwyll_sacredShroom, pwyll_rottenOnions,
			eg_mech, eg_ship, eg_creatureCastle
		};
		string[] ids = new[]
		{
			"hw_farm", "hw_tree", "hw_river", "hw_hallowTown", "en_fleshFarm", "en_mausoleumSouth", "en_sepulchre",
			"st_velaShip", "cwk_graveyard", "cwk_ferropolis", "cwk_beacon", "pwyll_sacredShroom", "pwyll_rottenOnions",
			"eg_mech", "eg_ship", "eg_creatureCastle"
		};
		var ds = DelusionStats.Instance;
		for (int i = 0; i < regionLandmarks.Length && i < ids.Length; i++)
		{
			var go = regionLandmarks[i];
			if (go == null)
			{
				continue;
			}
			m_landmarkObjects.Add(go);
			bool known = ds != null && ds.CheckMapList(ids[i]);
			go.SetActive(known && landmarksActive);
		}
		if (landmarks != null)
		{
			for (int i = 0; i < landmarks.Length; i++)
			{
				if (landmarks[i] != null)
				{
					landmarks[i].gameObject.SetActive(landmarksActive);
				}
			}
		}
		if (noMaps != null)
		{
			bool hasAny = ds != null && ds.CheckMapCount() > 0;
			noMaps.SetActive(!hasAny && hasCompass <= 0);
		}
		if (playerIcon != null)
		{
			playerIcon.SetActive(ds != null && ds.CheckMapCount() > 0);
		}
		var mapPos = FindObjectOfType<GetPlayerMapPos>();
		if (mapPos != null)
		{
			UpdatePlayerIcon(mapPos.southPercentage, mapPos.westPercentage);
		}
		CheckMapAchievements();
	}

	public void UpdatePlayerIcon(float zSouthPercentage, float xWestPercentage)
	{
		if (playerIconRect == null)
		{
			if (playerIcon != null)
			{
				playerIconRect = playerIcon.GetComponent<RectTransform>();
			}
			if (playerIconRect == null)
			{
				return;
			}
		}
		Vector2 size = mapFullTransform != null ? mapFullTransform.rect.size : new Vector2(800f, 600f);
		playerIconRect.anchoredPosition = new Vector2(
			(xWestPercentage - 0.5f) * size.x,
			(zSouthPercentage - 0.5f) * size.y);
	}

	private void DelusionInput_MapToggleLandmarks()
	{
		ToggleLandmarks();
	}

	public void ToggleLandmarks()
	{
		landmarksActive = !landmarksActive;
		if (landmarks != null)
		{
			foreach (var img in landmarks)
			{
				if (img != null) img.gameObject.SetActive(landmarksActive);
			}
		}
		foreach (var go in m_landmarkObjects)
		{
			if (go != null) go.SetActive(landmarksActive);
		}
		UpdateToggleLandmarksGlyph();
		UnityEngine.Debug.Log($"[MapUserInterface] landmarksActive={landmarksActive}");
	}

	private void CheckMapString(string mapString)
	{
		GameObject target = null;
		switch (mapString)
		{
			case "hw_farm": target = hw_farm; break;
			case "hw_tree": target = hw_tree; break;
			case "hw_river": target = hw_river; break;
			case "hw_hallowTown": target = hw_hallowTown; break;
			case "en_fleshFarm": target = en_fleshFarm; break;
			case "en_mausoleumSouth": target = en_mausoleumSouth; break;
			case "en_sepulchre": target = en_sepulchre; break;
			case "st_velaShip": target = st_velaShip; break;
			case "cwk_graveyard": target = cwk_graveyard; break;
			case "cwk_ferropolis": target = cwk_ferropolis; break;
			case "cwk_beacon": target = cwk_beacon; break;
			case "pwyll_sacredShroom": target = pwyll_sacredShroom; break;
			case "pwyll_rottenOnions": target = pwyll_rottenOnions; break;
			case "eg_mech": target = eg_mech; break;
			case "eg_ship": target = eg_ship; break;
			case "eg_creatureCastle": target = eg_creatureCastle; break;
			default: break;
		}
		if (target != null)
		{
			target.SetActive(landmarksActive);
		}
	}

	public void CreateMapCompleteLists()
	{
		landmarkList = new System.Collections.Generic.List<string>
		{
			"hw_farm", "hw_tree", "hw_river", "hw_hallowTown", "en_fleshFarm", "en_mausoleumSouth", "en_sepulchre",
			"st_velaShip", "cwk_graveyard", "cwk_ferropolis", "cwk_beacon", "pwyll_sacredShroom", "pwyll_rottenOnions",
			"eg_mech", "eg_ship", "eg_creatureCastle"
		};
		areaList = new System.Collections.Generic.List<string>
		{
			"hallowMid", "hallowWest", "hallowEast", "hallowSouth",
			"endlessNorth", "endlessMid", "endlessSouth",
			"clockworkNorth", "clockworkMid", "clockworkSouth",
			"endgameNE", "endgameNW", "endgameSE", "endgameSW",
			"pwyllNorth", "pwyllEast", "pwyllWest"
		};
		mapCompleteListInit = true;
	}

	private void CheckMapAchievements()
	{
	if (!mapCompleteListInit) CreateMapCompleteLists();
	CheckMapLandmarksAchievement();
	if (!mapAreasAchievementComplete) CheckMapAreasAchievement();
	}

	private void CheckMapLandmarksAchievement()
	{
	if (landmarksAchievementComplete) return;
	var markers = DelusionStats.Instance.characterStats.mapMarkersList;
	for (int i = 0; i < landmarkList.Count; i++)
	{
		if (!markers.Contains(landmarkList[i]))
		{
			UnityEngine.Debug.Log("[MAP CHECK] - false: " + landmarkList[i]);
			return;
		}
	}
	UnityEngine.Debug.Log("[MAP COMPLETE] - All landmarks");
	DelusionManager.Instance.TriggerSteamAchievement_AndFact("34_MAP_3", "CompletedLandmarks");
	landmarksAchievementComplete = true;
	}

	private void CheckMapAreasAchievement()
	{
	if (mapAreasAchievementComplete) return;
	var markers = DelusionStats.Instance.characterStats.mapMarkersList;
	for (int i = 0; i < areaList.Count; i++)
	{
		if (!markers.Contains(areaList[i])) return;
	}
	UnityEngine.Debug.Log("[MAP COMPLETE] - All sections");
	DelusionManager.Instance.TriggerSteamAchievement_AndFact("34_MAP_2", "CompletedMap");
	mapAreasAchievementComplete = true;
	}

	private void UpdateToggleLandmarksGlyph()
	{
		if (toggleLandmarksGlyph != null)
		{
			toggleLandmarksGlyph.enabled = landmarksActive;
		}
		if (toggleLandmarksPrompt != null)
		{
			toggleLandmarksPrompt.SetActive(true);
		}
	}
}
