using UnityEngine;

public class GetPlayerMapPos : MonoBehaviour
{
	public Vector3 playerPosWorld;

	public Vector3 playerPosLocal;

	public GameObject player;

	public GameObject North_MapBounds;

	public GameObject South_MapBounds;

	public GameObject West_MapBounds;

	public GameObject East_MapBounds;

	private float north_zDistance;

	private float south_zDistance;

	private float west_xDistance;

	private float east_xDistance;

	public float southPercentage;

	public float westPercentage;

	private bool hasBeenInitialized;

	// Порт (batch71): позиция игрока на карте в процентах между границами N/S/W/E.
	public void PosAsPercentage(Vector3 playerPos)
	{
		playerPosWorld = playerPos;
		if (North_MapBounds != null && South_MapBounds != null)
		{
			float total = Mathf.Abs(North_MapBounds.transform.position.z - South_MapBounds.transform.position.z);
			float fromSouth = playerPos.z - South_MapBounds.transform.position.z;
			southPercentage = total > 0.01f ? Mathf.Clamp01(fromSouth / total) : 0.5f;
		}
		if (West_MapBounds != null && East_MapBounds != null)
		{
			float total = Mathf.Abs(East_MapBounds.transform.position.x - West_MapBounds.transform.position.x);
			float fromWest = playerPos.x - West_MapBounds.transform.position.x;
			westPercentage = total > 0.01f ? Mathf.Clamp01(fromWest / total) : 0.5f;
		}
		playerPosLocal = new Vector3(southPercentage, 0f, westPercentage);
	}

	private void Start()
	{
		GetPlayer();
		InitDistances();
		hasBeenInitialized = true;
	}

	private void OnEnable()
	{
		if (!hasBeenInitialized)
		{
			GetPlayer();
			InitDistances();
			hasBeenInitialized = true;
		}
	}

	private void OnDisable()
	{
	}

	private void InitDistances()
	{
		if (North_MapBounds != null && South_MapBounds != null)
		{
			north_zDistance = Mathf.Abs(North_MapBounds.transform.position.z - South_MapBounds.transform.position.z);
			south_zDistance = north_zDistance;
		}
		if (West_MapBounds != null && East_MapBounds != null)
		{
			west_xDistance = Mathf.Abs(East_MapBounds.transform.position.x - West_MapBounds.transform.position.x);
			east_xDistance = west_xDistance;
		}
	}

	private void GetPlayer()
	{
		if (player == null && PlayerMove.instance != null)
		{
			player = PlayerMove.instance.gameObject;
		}
		if (player == null)
		{
			player = FindObjectOfType<PlayerMove>()?.gameObject;
		}
	}

	private void CalculatePosition()
	{
		if (player == null)
		{
			GetPlayer();
		}
		if (player != null)
		{
			PosAsPercentage(player.transform.position);
		}
	}

	private void Update()
	{
		if (!hasBeenInitialized)
		{
			return;
		}
		CalculatePosition();
	}
}
