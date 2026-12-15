using System.Collections.Generic;
using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
	private static int lineOfSightCheckAll;

	private static int lineOfSightCheckLayers;

	private static int lineOfSightCheckPlayerLayers;

	[Header("Hostility Lists")]
	public List<GameObject> enemyCombatants;

	public List<GameObject> enemyCombatantsDetected;

	public List<GameObject> friendlyCombatants;

	public GameObject playerObj;

	public EnemyController myController;

	public CombatantTrigger combatantTrigger;

	public float percentageHearingRange;

	public float fieldOfViewAngle;

	public float alertRadius;

	public float visionHeight;

	private float meleeReactionRange;

	private float lastDistanceToPlayer;

	public GameObject currentEnemyTarget;

	public GameObject currentFriendlyTarget;

	public GameObject currentLowHealthFriend;

	[HideInInspector]
	public SphereCollider sphereCollider;

	private float sphereDefaultRadius;

	public bool debugMode;

	private static readonly Collider[] hitColliders;

	// Порт (batch76): восприятие врага — триггер-сфера, зрение (FOV+LoS), слух (радиус), списки detected.
	private float m_slowTimer;
	private float m_verySlowTimer;

	private GameObject RootOf(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		var controller = go.GetComponentInParent<EnemyController>();
		return controller != null ? controller.gameObject : go;
	}

	public bool PlayerDetected()
	{
		if (playerObj == null)
		{
			RecalculatePlayer();
		}
		return playerObj != null && enemyCombatantsDetected != null && enemyCombatantsDetected.Contains(playerObj);
	}

	private void Start()
	{
		if (sphereCollider == null)
		{
			sphereCollider = GetComponent<SphereCollider>();
		}
		if (sphereCollider != null)
		{
			sphereDefaultRadius = sphereCollider.radius;
		}
		if (myController == null)
		{
			myController = GetComponentInParent<EnemyController>();
		}
		ResetDetectionLists();
		GetItemsInsideCollider();
		lineOfSightCheckAll = ~0;
		lineOfSightCheckLayers = ~0;
		lineOfSightCheckPlayerLayers = ~0;
	}

	private void OnEnable()
	{
		GetItemsInsideCollider();
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
		m_slowTimer += Time.unscaledDeltaTime;
		if (m_slowTimer >= 0.25f)
		{
			m_slowTimer = 0f;
			SlowUpdate();
		}
		m_verySlowTimer += Time.unscaledDeltaTime;
		if (m_verySlowTimer >= 1f)
		{
			m_verySlowTimer = 0f;
			VerySlowUpdate();
		}
	}

	private void SlowUpdate()
	{
		RecalculatePlayer();
		PruneDead(enemyCombatants);
		PruneDead(enemyCombatantsDetected);
		PruneDead(friendlyCombatants);
		if (playerObj != null)
		{
			CheckPlayer(playerObj);
		}
		if (enemyCombatants != null)
		{
			foreach (var combatant in new List<GameObject>(enemyCombatants))
			{
				var col = combatant != null ? combatant.GetComponentInChildren<Collider>() : null;
				CheckCombatant(combatant, col);
			}
		}
		currentEnemyTarget = NearestDetected(enemyCombatantsDetected);
		currentFriendlyTarget = NearestDetected(friendlyCombatants);
		currentLowHealthFriend = LowestHealthFriendly();
	}

	private void VerySlowUpdate()
	{
		GetItemsInsideCollider();
	}

	private GameObject NearestDetected(List<GameObject> list)
	{
		if (list == null || list.Count == 0)
		{
			return null;
		}
		GameObject best = null;
		float bestDist = float.MaxValue;
		foreach (var go in list)
		{
			if (go == null) continue;
			float d = Vector3.Distance(go.transform.position, transform.position);
			if (d < bestDist)
			{
				bestDist = d;
				best = go;
			}
		}
		return best;
	}

	private GameObject LowestHealthFriendly()
	{
		if (friendlyCombatants == null)
		{
			return null;
		}
		GameObject best = null;
		float bestFrac = 0.5f;
		foreach (var go in friendlyCombatants)
		{
			if (go == null) continue;
			var stats = go.GetComponentInParent<EnemyStats>();
			if (stats == null || stats.maxHealth <= 0) continue;
			float frac = (float)stats.currentHealth / stats.maxHealth;
			if (frac < bestFrac)
			{
				bestFrac = frac;
				best = go;
			}
		}
		return best;
	}

	private void PruneDead(List<GameObject> list)
	{
		if (list == null)
		{
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!CheckCombatantIsAlive(list[i]))
			{
				list.RemoveAt(i);
			}
		}
	}

	public void ResetDetectionLists()
	{
		if (enemyCombatants == null) enemyCombatants = new List<GameObject>();
		if (enemyCombatantsDetected == null) enemyCombatantsDetected = new List<GameObject>();
		if (friendlyCombatants == null) friendlyCombatants = new List<GameObject>();
		enemyCombatants.Clear();
		enemyCombatantsDetected.Clear();
		friendlyCombatants.Clear();
		currentEnemyTarget = null;
		currentFriendlyTarget = null;
		currentLowHealthFriend = null;
	}

	private void DebugLogNote(string note)
	{
		if (debugMode)
		{
			UnityEngine.Debug.Log($"[EnemyDetector] '{name}' {note}");
		}
	}

	private void FixedUpdate()
	{
		UpdateSphereRadius();
	}

	private void UpdateSphereRadius()
	{
		if (sphereCollider == null)
		{
			return;
		}
		float wanted = alertRadius > 0f ? alertRadius : sphereDefaultRadius;
		if (wanted > 0f && Mathf.Abs(sphereCollider.radius - wanted) > 0.01f)
		{
			sphereCollider.radius = wanted;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ProcessCollider(other);
	}

	private bool ProcessCollider(Collider other)
	{
		if (other == null)
		{
			return false;
		}
		var playerGo = TryGetPlayer(other.gameObject);
		if (playerGo != null)
		{
			playerObj = playerGo;
			CheckPlayer(playerObj);
			return true;
		}
		var controller = TryGetControllerObject(other.gameObject);
		if (controller == null)
		{
			return false;
		}
		var root = controller.gameObject;
		if (CheckControllerIsEnemy(controller))
		{
			AddCombatantToList(root, enemyCombatants, true);
		}
		else
		{
			AddCombatantToList(root, friendlyCombatants, true);
		}
		CheckCombatant(root, other);
		return true;
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null)
		{
			return;
		}
		var root = RootOf(other.gameObject);
		if (root == null)
		{
			return;
		}
		RemoveCombatantFromList(root, enemyCombatants);
		RemoveCombatantFromList(root, friendlyCombatants);
		RemoveCombatantFromDetectedEnemies(root);
	}

	private Collider[] m_overlapBuffer;

	public void GetItemsInsideCollider()
	{
		if (sphereCollider == null)
		{
			sphereCollider = GetComponent<SphereCollider>();
		}
		if (sphereCollider == null)
		{
			return;
		}
		// Batch103 (perf): NonAlloc вместо аллоцирующего OverlapSphere на каждый VerySlowUpdate каждого врага.
		if (m_overlapBuffer == null)
		{
			m_overlapBuffer = new Collider[64];
		}
		int hitCount = Physics.OverlapSphereNonAlloc(sphereCollider.transform.position, sphereCollider.radius, m_overlapBuffer, ~0, QueryTriggerInteraction.Collide);
		for (int hi = 0; hi < hitCount; hi++)
		{
			ProcessCollider(m_overlapBuffer[hi]);
		}
	}

	private bool CheckCollidersTags(Collider other)
	{
		if (other == null)
		{
			return false;
		}
		return TryGetControllerObject(other.gameObject) != null || TryGetPlayer(other.gameObject) != null;
	}

	private bool CheckColliderInLists(GameObject combatant)
	{
		return CheckCombatantIsInList(combatant, enemyCombatants) || CheckCombatantIsInList(combatant, friendlyCombatants);
	}

	private bool CheckCombatantIsAlive(GameObject combatant)
	{
		if (combatant == null)
		{
			return false;
		}
		if (CombatantIsPlayer(combatant))
		{
			return true;
		}
		var stats = combatant.GetComponentInParent<EnemyStats>();
		return stats == null || (!stats.enemyIsDying && stats.currentHealth > 0);
	}

	private bool AddCombatantToList(GameObject combatant, List<GameObject> combatants, bool triggerUpdate)
	{
		if (combatant == null || combatants == null || !CheckCombatantIsAlive(combatant))
		{
			return false;
		}
		if (combatants.Contains(combatant))
		{
			return false;
		}
		combatants.Add(combatant);
		DebugLogNote($"added '{combatant.name}' to list (count={combatants.Count})");
		if (triggerUpdate)
		{
			SlowUpdate();
		}
		return true;
	}

	private bool CheckCombatantIsInList(GameObject combatant, List<GameObject> combatants)
	{
		return combatant != null && combatants != null && combatants.Contains(combatant);
	}

	public void RemoveCombatantFromDetectedEnemies(GameObject combatant)
	{
		if (combatant == null)
		{
			return;
		}
		RemoveCombatantFromList(combatant, enemyCombatantsDetected);
		if (currentEnemyTarget == combatant)
		{
			currentEnemyTarget = null;
		}
	}

	private bool RemoveCombatantFromList(GameObject combatant, List<GameObject> combatants)
	{
		if (combatant == null || combatants == null)
		{
			return false;
		}
		return combatants.Remove(combatant);
	}

	private bool CheckIfPlayerIsInLists()
	{
		if (playerObj == null)
		{
			return false;
		}
		return CheckCombatantIsInList(playerObj, enemyCombatantsDetected) || CheckCombatantIsInList(playerObj, friendlyCombatants);
	}

	public bool CombatantIsPlayer(GameObject combatant)
	{
		if (combatant == null)
		{
			return false;
		}
		var pm = PlayerMove.instance;
		if (pm != null && (combatant == pm.gameObject || combatant.transform.IsChildOf(pm.transform) || pm.transform.IsChildOf(combatant.transform)))
		{
			return true;
		}
		return playerObj != null && combatant == playerObj;
	}

	private bool HasLineOfSight(GameObject target)
	{
		if (target == null)
		{
			return false;
		}
		Vector3 eye = transform.position + Vector3.up * (visionHeight > 0f ? visionHeight : 1.4f);
		Vector3 toTarget = (target.transform.position + Vector3.up * 1f) - eye;
		float dist = toTarget.magnitude;
		if (dist < 0.01f)
		{
			return true;
		}
		int mask = lineOfSightCheckAll != 0 ? lineOfSightCheckAll : ~0;
		RaycastHit hit;
		if (Physics.Raycast(eye, toTarget.normalized, out hit, dist, mask, QueryTriggerInteraction.Ignore))
		{
			return hit.collider != null && (hit.collider.gameObject == target || hit.collider.transform.IsChildOf(target.transform) || target.transform.IsChildOf(hit.collider.transform));
		}
		return true;
	}

	private bool CheckCombatant(GameObject combatant, Collider collider)
	{
		if (combatant == null || !CheckCombatantIsAlive(combatant))
		{
			return false;
		}
		if (CombatantIsPlayer(combatant))
		{
			return CheckPlayer(combatant);
		}
		float radius = alertRadius > 0f ? alertRadius : 14f;
		float dist = Vector3.Distance(combatant.transform.position, transform.position);
		bool isEnemy = CheckCombatantIsInList(combatant, enemyCombatants);
		bool isFriendly = CheckCombatantIsInList(combatant, friendlyCombatants);
		if (!isEnemy && !isFriendly)
		{
			return false;
		}
		float hearing = radius * (percentageHearingRange > 0f ? percentageHearingRange : 1f);
		bool heard = dist <= hearing;
		bool seen = dist <= radius && HasLineOfSight(combatant);
		if (heard || seen)
		{
			if (isEnemy)
			{
				if (enemyCombatantsDetected == null) enemyCombatantsDetected = new List<GameObject>();
				if (!enemyCombatantsDetected.Contains(combatant))
				{
					enemyCombatantsDetected.Add(combatant);
					DebugLogNote($"detected enemy '{combatant.name}' dist={dist:F1} seen={seen} heard={heard}");
				}
			}
			return true;
		}
		if (isEnemy)
		{
			RemoveCombatantFromDetectedEnemies(combatant);
		}
		return false;
	}

	public bool CheckControllerIsEnemy(EnemyController otherController)
	{
		if (otherController == null)
		{
			return false;
		}
		if (myController != null && otherController == myController)
		{
			return false;
		}
		if (otherController.hasBeenProvoked)
		{
			return true;
		}
		return otherController.IsHostileToPlayer() == EnemyController.HostileType.Aggressive;
	}

	private EnemyController TryGetControllerObject(GameObject other)
	{
		if (other == null)
		{
			return null;
		}
		return other.GetComponentInParent<EnemyController>();
	}

	private GameObject TryGetPlayer(GameObject other)
	{
		if (other == null)
		{
			return null;
		}
		var pm = PlayerMove.instance;
		if (pm != null && (other == pm.gameObject || other.transform.IsChildOf(pm.transform)))
		{
			return pm.gameObject;
		}
		return null;
	}

	private bool RecalculatePlayer()
	{
		var pm = PlayerMove.instance;
		playerObj = pm != null ? pm.gameObject : null;
		return playerObj != null;
	}

	private bool CheckPlayer(GameObject player)
	{
		if (player == null)
		{
			return false;
		}
		if (!CheckCombatantIsAlive(player))
		{
			return false;
		}
		float radius = alertRadius > 0f ? alertRadius : 14f;
		float dist = Vector3.Distance(player.transform.position, transform.position);
		lastDistanceToPlayer = dist;
		meleeReactionRange = 2f;
		if (dist > radius)
		{
			if (enemyCombatantsDetected != null)
			{
				enemyCombatantsDetected.Remove(player);
			}
			return false;
		}
		float hearing = radius * (percentageHearingRange > 0f ? percentageHearingRange : 1f);
		bool heard = dist <= hearing;
		bool inFov = true;
		float fov = fieldOfViewAngle > 0f ? fieldOfViewAngle : 90f;
		Vector3 toPlayer = player.transform.position - transform.position;
		toPlayer.y = 0f;
		Vector3 fwd = transform.forward;
		fwd.y = 0f;
		if (toPlayer.sqrMagnitude > 0.0001f && fwd.sqrMagnitude > 0.0001f)
		{
			inFov = Vector3.Angle(fwd.normalized, toPlayer.normalized) <= fov * 0.5f;
		}
		bool seen = inFov && HasLineOfSight(player);
		if (heard || seen || dist <= meleeReactionRange)
		{
			if (enemyCombatantsDetected == null) enemyCombatantsDetected = new List<GameObject>();
			if (!enemyCombatantsDetected.Contains(player))
			{
				enemyCombatantsDetected.Add(player);
				DebugLogNote($"player detected dist={dist:F1} seen={seen} heard={heard}");
			}
			return true;
		}
		if (enemyCombatantsDetected != null)
		{
			enemyCombatantsDetected.Remove(player);
		}
		return false;
	}

	public void ForceHostileToPlayer()
	{
		if (playerObj == null)
		{
			RecalculatePlayer();
		}
		if (playerObj != null)
		{
			if (enemyCombatantsDetected == null) enemyCombatantsDetected = new List<GameObject>();
			if (!enemyCombatantsDetected.Contains(playerObj))
			{
				enemyCombatantsDetected.Add(playerObj);
			}
			currentEnemyTarget = playerObj;
		}
		if (myController != null)
		{
			myController.Provoke();
		}
	}

	public void ForceHostileToAggressor(EnemyController enemyControl)
	{
		if (enemyControl != null)
		{
			currentEnemyTarget = enemyControl.gameObject;
			if (enemyCombatantsDetected == null) enemyCombatantsDetected = new List<GameObject>();
			if (!enemyCombatantsDetected.Contains(enemyControl.gameObject))
			{
				enemyCombatantsDetected.Add(enemyControl.gameObject);
			}
		}
		if (myController != null)
		{
			myController.Provoke();
		}
	}

	private bool ItemBuffCheck(string itemToCheck)
	{
		var buffs = DelusionBuffs.Instance;
		return buffs != null && buffs.CheckItemBuffs(itemToCheck);
	}

	private void TryToSeeAllEnemies()
	{
		CheckLOS(enemyCombatants, enemyCombatantsDetected, true);
	}

	private void CheckLOS(List<GameObject> listToCheck, List<GameObject> listToMoveTo, bool addingToSeenList)
	{
		if (listToCheck == null)
		{
			return;
		}
		foreach (var combatant in new List<GameObject>(listToCheck))
		{
			if (combatant == null)
			{
				continue;
			}
			bool seen = LineOfSightCheck(combatant) && FieldOfVisionCheck(combatant, false);
			if (seen && addingToSeenList)
			{
				if (listToMoveTo != null && !listToMoveTo.Contains(combatant))
				{
					listToMoveTo.Add(combatant);
				}
			}
			else if (!seen && !addingToSeenList && listToMoveTo != null)
			{
				listToMoveTo.Remove(combatant);
			}
		}
	}

	private bool PlayerSneakyTricksCheck(GameObject other)
	{
		// Стелс-факты: Fade-спелл (playerFaded) и crouch-снижение радиуса слуха.
		var save = DelusionSave.Instance;
		bool faded = false;
		if (save != null && save.Facts != null)
		{
			save.Facts.GetFact("playerFaded", out faded);
		}
		if (faded && !CombatantIsPlayer(other))
		{
			return true;
		}
		var pm = PlayerMove.instance;
		return pm != null && pm.isCrouched;
	}

	private bool FieldOfVisionCheck(GameObject other, bool isStealthed)
	{
		if (other == null)
		{
			return false;
		}
		float fov = fieldOfViewAngle > 0f ? fieldOfViewAngle : 90f;
		Vector3 toOther = other.transform.position - transform.position;
		toOther.y = 0f;
		Vector3 fwd = transform.forward;
		fwd.y = 0f;
		if (toOther.sqrMagnitude < 0.0001f || fwd.sqrMagnitude < 0.0001f)
		{
			return true;
		}
		float limit = isStealthed ? fov * 0.25f : fov * 0.5f;
		return Vector3.Angle(fwd.normalized, toOther.normalized) <= limit;
	}

	public bool LineOfSightCheck(GameObject other)
	{
		return HasLineOfSight(other);
	}

	public void AlertOtherEnemies()
	{
		// Поднять соседних врагов: провокация всех в радиусе алерта.
		if (enemyCombatants == null)
		{
			return;
		}
		foreach (var combatant in enemyCombatants)
		{
			var controller = combatant != null ? combatant.GetComponentInParent<EnemyController>() : null;
			if (controller != null)
			{
				controller.Provoke();
			}
		}
	}

	private void RecalculateTarget()
	{
		currentEnemyTarget = ReturnNearestEnemy();
		currentFriendlyTarget = ReturnNearestFriend();
		currentLowHealthFriend = CalculateLowestHealth(friendlyCombatants);
	}

	private GameObject CalculateLowestHealth(List<GameObject> combatants)
	{
		if (combatants == null)
		{
			return null;
		}
		GameObject best = null;
		float bestFrac = 0.5f;
		foreach (var go in combatants)
		{
			if (go == null) continue;
			var stats = go.GetComponentInParent<EnemyStats>();
			if (stats == null || stats.maxHealth <= 0) continue;
			float frac = (float)stats.currentHealth / stats.maxHealth;
			if (frac < bestFrac)
			{
				bestFrac = frac;
				best = go;
			}
		}
		return best;
	}

	private GameObject CalculateNearestTarget(List<GameObject> combatants)
	{
		if (combatants == null || combatants.Count == 0)
		{
			return null;
		}
		GameObject best = null;
		float bestDist = float.MaxValue;
		foreach (var go in combatants)
		{
			if (go == null) continue;
			float d = Vector3.Distance(go.transform.position, transform.position);
			if (d < bestDist)
			{
				bestDist = d;
				best = go;
			}
		}
		return best;
	}

	public GameObject ReturnNearestEnemy()
	{
		return CalculateNearestTarget(enemyCombatantsDetected);
	}

	public GameObject ReturnNearestFriend()
	{
		return CalculateNearestTarget(friendlyCombatants);
	}

	public List<GameObject> ReturnAllEnemies()
	{
		return enemyCombatantsDetected != null ? new List<GameObject>(enemyCombatantsDetected) : new List<GameObject>();
	}

	public List<GameObject> ReturnAllFriends()
	{
		return friendlyCombatants != null ? new List<GameObject>(friendlyCombatants) : new List<GameObject>();
	}
}
