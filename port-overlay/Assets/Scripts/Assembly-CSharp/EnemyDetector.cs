using System.Collections.Generic;
using UnityEngine;

public class EnemyDetector : MonoBehaviour
{
	private static int lineOfSightCheckAll = -1;

	private static int lineOfSightCheckLayers = -1;

	private static int lineOfSightCheckPlayerLayers = -1;

	[Header("Hostility Lists")]
	public List<GameObject> enemyCombatants = new List<GameObject>();

	public List<GameObject> enemyCombatantsDetected = new List<GameObject>();

	public List<GameObject> friendlyCombatants = new List<GameObject>();

	public GameObject playerObj;

	public EnemyController myController;

	public CombatantTrigger combatantTrigger;

	public float percentageHearingRange = 0.6f;

	public float fieldOfViewAngle = 110f;

	public float alertRadius = 15f;

	public float visionHeight = 2f;

	private float meleeReactionRange = 2f;

	private float lastDistanceToPlayer = float.PositiveInfinity;

	public GameObject currentEnemyTarget;

	public GameObject currentFriendlyTarget;

	public GameObject currentLowHealthFriend;

	[HideInInspector]
	public SphereCollider sphereCollider;

	private float sphereDefaultRadius;

	public bool debugMode;

	private static readonly Collider[] hitColliders = new Collider[512];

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
		sphereCollider = GetComponent<SphereCollider>();
		if (sphereCollider != null) sphereDefaultRadius = sphereCollider.radius;
		// Порт: myController в оригинале назначается инспектором; списки инициализирует конструктор.
		if (myController == null) myController = GetComponentInParent<EnemyController>();
		if (enemyCombatants == null) enemyCombatants = new List<GameObject>();
		if (enemyCombatantsDetected == null) enemyCombatantsDetected = new List<GameObject>();
		if (friendlyCombatants == null) friendlyCombatants = new List<GameObject>();
		if (lineOfSightCheckLayers == -1)
	{
			lineOfSightCheckLayers = LayerMask.GetMask("Default", "DamageDetection", "RaycastLayer", "Terrain");
			lineOfSightCheckPlayerLayers = LayerMask.GetMask("Default", "PlayerVisibility", "RaycastLayer", "Terrain");
			lineOfSightCheckAll = lineOfSightCheckPlayerLayers | lineOfSightCheckLayers;
		}
	}

	private void OnEnable()
	{
		InvokeRepeating("SlowUpdate", UnityEngine.Random.Range(0.05f, 0.2f), 0.2f);
		InvokeRepeating("VerySlowUpdate", UnityEngine.Random.Range(0.05f, 4f), 4f);
	}

	private void OnDisable()
	{
		CancelInvoke();
	}


	private void SlowUpdate()
	{
		CheckLOS(enemyCombatants, enemyCombatantsDetected, true);
		CheckLOS(enemyCombatantsDetected, enemyCombatants, false);
	}

	private void VerySlowUpdate()
	{
		GetItemsInsideCollider();
		RecalculateTarget();
		if (myController != null && sphereCollider != null)
	{
			sphereCollider.radius = myController.combatMode == EnemyController.CombatModes.InCombat ? sphereDefaultRadius * 1.2f : sphereDefaultRadius;
		}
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
		if (enemyCombatants != null) enemyCombatants.Clear();
		if (enemyCombatantsDetected != null) enemyCombatantsDetected.Clear();
		if (friendlyCombatants != null) friendlyCombatants.Clear();
		playerObj = null;
	}

	private void DebugLogNote(string note)
	{
		if (transform.parent != null && transform.parent.parent != null)
	{
			Debug.Log(transform.parent.parent.name + note);
		}
	}

	private void FixedUpdate()
	{
		if (playerObj != null && myController != null)
	{
			float dist = myController.CalculateDistance(playerObj);
			if (lastDistanceToPlayer > meleeReactionRange && dist < meleeReactionRange)
	{
				Debug.Log("go");
				var gi = myController.GetGraphInstance();
				if (gi != null) gi.Resume();
			}
			lastDistanceToPlayer = dist;
		}
	}

	private void UpdateSphereRadius()
	{
		if (myController != null && sphereCollider != null)
	{
			sphereCollider.radius = myController.combatMode == EnemyController.CombatModes.InCombat ? sphereDefaultRadius * 1.2f : sphereDefaultRadius;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		ProcessCollider(other);
	}

	private bool ProcessCollider(Collider other)
	{
		if (other.CompareTag("Combatant"))
	{
			CheckCombatant(other.gameObject, other);
			return false;
		}
		if (other.CompareTag("Player"))
	{
			return CheckPlayer(other.gameObject);
		}
		if (sphereCollider != null) Physics.IgnoreCollision(sphereCollider, other);
		return false;
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.CompareTag("Combatant") && !other.CompareTag("Player")) return;
		var go = other.gameObject;
		if (enemyCombatants.Contains(go)) { enemyCombatants.Remove(go); enemyCombatants.TrimExcess(); }
		if (enemyCombatantsDetected.Contains(go)) { enemyCombatantsDetected.Remove(go); enemyCombatantsDetected.TrimExcess(); }
		if (friendlyCombatants.Contains(go)) { friendlyCombatants.Remove(go); friendlyCombatants.TrimExcess(); }
		RecalculateTarget();
	}

	private Collider[] m_overlapBuffer;

	public void GetItemsInsideCollider()
	{
		if (sphereCollider == null) sphereCollider = GetComponent<SphereCollider>();
		if (sphereCollider == null) return;
		int count = Physics.OverlapSphereNonAlloc(transform.position, sphereCollider.radius, hitColliders, lineOfSightCheckAll, QueryTriggerInteraction.UseGlobal);
		for (int i = 0; i < count; i++)
	{
			var col = hitColliders[i];
			if (col == null) continue;
			if (col.CompareTag("Combatant") || col.CompareTag("Player"))
	{
				if (!CheckColliderInLists(col.gameObject)) ProcessCollider(col);
			}
		}
	}

	private bool CheckCollidersTags(Collider other)
	{
		return other.CompareTag("Combatant") || other.CompareTag("Player");
	}

	private bool CheckColliderInLists(GameObject combatant)
	{
		bool result = CheckCombatantIsInList(combatant, enemyCombatantsDetected);
		if (CheckCombatantIsInList(combatant, enemyCombatants))
	{
			if (result && enemyCombatants.Contains(combatant)) { enemyCombatants.Remove(combatant); enemyCombatants.TrimExcess(); }
			result = true;
		}
		if (CheckCombatantIsInList(combatant, friendlyCombatants))
	{
			if (result && friendlyCombatants.Contains(combatant)) { friendlyCombatants.Remove(combatant); friendlyCombatants.TrimExcess(); }
			result = true;
		}
		return result;
	}

	private bool CheckCombatantIsAlive(GameObject combatant)
	{
		if (combatant == null || !combatant.activeInHierarchy) return false;
		var trig = combatant.GetComponentInParent<CombatantTrigger>();
		if (trig == null || trig.enemycontroller == null) return true;
		var stats = trig.enemycontroller.myStats;
		if (stats == null) return true;
		return !stats.enemyIsDying;
	}

	private bool AddCombatantToList(GameObject combatant, List<GameObject> combatants, bool triggerUpdate)
	{
		if (CheckCombatantIsInList(combatant, combatants)) return false;
		combatants.Add(combatant);
		// Оригинал: RecalculateTarget вызывается безусловно (triggerUpdate не проверяется).
		RecalculateTarget();
		return true;
	}

	private bool CheckCombatantIsInList(GameObject combatant, List<GameObject> combatants)
	{
		if (!combatants.Contains(combatant)) return false;
		if (!combatant.activeInHierarchy)
	{
			combatants.Remove(combatant);
			combatants.TrimExcess();
			return false;
		}
		return true;
	}

	public void RemoveCombatantFromDetectedEnemies(GameObject combatant)
	{
		if (combatant == null || combatant.activeInHierarchy) return;
		if (enemyCombatantsDetected.Contains(combatant))
	{
			enemyCombatantsDetected.Remove(combatant);
			enemyCombatantsDetected.TrimExcess();
		}
	}

	private bool RemoveCombatantFromList(GameObject combatant, List<GameObject> combatants)
	{
		if (!combatants.Contains(combatant)) return false;
		combatants.Remove(combatant);
		combatants.TrimExcess();
		return true;
	}

	private bool CheckIfPlayerIsInLists()
	{
		if (playerObj == null) return false;
		bool inAny = CheckCombatantIsInList(playerObj, enemyCombatants) || CheckCombatantIsInList(playerObj, enemyCombatantsDetected) || CheckCombatantIsInList(playerObj, friendlyCombatants);
		if (myController != null && myController.combatMode == EnemyController.CombatModes.InCombat)
	{
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.EnemyAlerted();
		}
		return inAny;
	}

	public bool CombatantIsPlayer(GameObject combatant)
	{
		return combatant.CompareTag("Player") || combatant.CompareTag("PlayerDamage");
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
		var trig = combatant.GetComponentInParent<CombatantTrigger>();
		EnemyController otherController = trig != null ? trig.enemycontroller : null;
		if (otherController != null && otherController == myController)
	{
			if (collider != null && sphereCollider != null) Physics.IgnoreCollision(sphereCollider, collider);
			return false;
		}
		var targetList = CheckControllerIsEnemy(otherController) ? enemyCombatants : friendlyCombatants;
		if (targetList == null) return false;
		if (CheckCombatantIsInList(combatant, targetList)) return false;
		targetList.Add(combatant);
		RecalculateTarget();
		return true;
	}

	public bool CheckControllerIsEnemy(EnemyController otherController)
	{
		if (otherController == myController) return false;
		if (otherController == null || myController == null) return false;
		bool result = otherController.hostileType != EnemyController.HostileType.CannotFight;
		if (myController.myFaction == (Factions)0 && !myController.IsCharmed())
	{
			if (otherController.myFaction == (Factions)0 && otherController.myCombatantType == myController.myCombatantType && !otherController.IsCharmed()) return false;
		}
		else
	{
			if (myController.myFaction == (Factions)1)
	{
				if (otherController.myFaction == (Factions)1) return false;
				if (otherController.IsHostileToPlayer() != EnemyController.HostileType.Aggressive) return false;
			}
			else if (otherController.myFaction == myController.myFaction && !myController.IsCharmed() && !otherController.IsCharmed())
	{
				return false;
			}
		}
		if (myController.friendlyFactions != null && System.Array.IndexOf(myController.friendlyFactions, otherController.myFaction) >= 0 && !myController.IsCharmed() && !otherController.IsCharmed()) return false;
		return result;
	}

	private EnemyController TryGetControllerObject(GameObject other)
	{
		if (other == null) return null;
		var trig = other.GetComponentInParent<CombatantTrigger>();
		if (trig == null) return null;
		return trig.enemycontroller;
	}

	private GameObject TryGetPlayer(GameObject other)
	{
		if (other == null) return null;
		var trig = other.GetComponentInParent<CombatantTrigger>();
		if (trig == null || !trig.isPlayer) return null;
		var dm = DelusionManager.Instance;
		return dm != null ? dm.GetPlayer(false) : null;
	}

	private bool RecalculatePlayer()
	{
		if (playerObj == null) return false;
		bool inAny = CheckCombatantIsInList(playerObj, enemyCombatants) || CheckCombatantIsInList(playerObj, enemyCombatantsDetected) || CheckCombatantIsInList(playerObj, friendlyCombatants);
		if (myController != null && myController.combatMode == EnemyController.CombatModes.InCombat)
	{
			var actions = DelusionPlayerActions.Instance;
			if (actions != null) actions.EnemyAlerted();
		}
		if (!inAny) return false;
		return CheckPlayer(playerObj);
	}

	private bool CheckPlayer(GameObject player)
	{
		playerObj = player;
		bool result = false;
		bool hostile = myController != null && (myController.IsHostileToPlayer() == EnemyController.HostileType.Aggressive || myController.hasBeenProvoked);
		if (hostile)
	{
			if (friendlyCombatants.Contains(player))
	{
				friendlyCombatants.Remove(player);
				friendlyCombatants.TrimExcess();
				result = true;
			}
			if (AddCombatantToList(player, enemyCombatants, true)) result = true;
			return result;
		}
		if (CheckCombatantIsInList(player, enemyCombatantsDetected)) return false;
		result = RemoveCombatantFromList(player, enemyCombatants);
		if (AddCombatantToList(player, friendlyCombatants, true)) result = true;
		return result;
	}

	public void ForceHostileToPlayer()
	{
		Debug.Log("(1) Trying to make player hostile...");
		if (playerObj == null)
	{
			Debug.Log("(2) but could not find playerObj...");
			return;
		}
		Debug.Log("(2) found player obj...");
		if (!CheckCombatantIsInList(playerObj, enemyCombatantsDetected))
	{
			enemyCombatantsDetected.Add(playerObj);
			RecalculateTarget();
		}
		if (friendlyCombatants.Contains(playerObj)) { friendlyCombatants.Remove(playerObj); friendlyCombatants.TrimExcess(); }
		if (enemyCombatants.Contains(playerObj)) { enemyCombatants.Remove(playerObj); enemyCombatants.TrimExcess(); }
	}

	public void ForceHostileToAggressor(EnemyController enemyControl)
	{
		if (enemyControl == null) return;
		GameObject aggressorObj = null;
		if (enemyControl.myDetector != null && enemyControl.myDetector.combatantTrigger != null)
	{
			aggressorObj = enemyControl.myDetector.combatantTrigger.gameObject;
		}
		if (aggressorObj == null)
	{
			Debug.Log(enemyControl.name + "is missing the combatantTrigger assignment.");
			return;
		}
		if (!CheckCombatantIsInList(aggressorObj, enemyCombatantsDetected))
	{
			enemyCombatantsDetected.Add(aggressorObj);
			RecalculateTarget();
		}
		if (friendlyCombatants.Contains(aggressorObj)) { friendlyCombatants.Remove(aggressorObj); friendlyCombatants.TrimExcess(); }
		if (enemyCombatants.Contains(aggressorObj)) { enemyCombatants.Remove(aggressorObj); enemyCombatants.TrimExcess(); }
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
		// Оригинал (ISIL): перенос в listToMoveTo во всех случаях, кроме addingToSeenList && seen.
		if (listToCheck == null) return;
		var indicesToRemove = new List<int>();
		bool changed = false;
		for (int i = listToCheck.Count - 1; i >= 0; i--)
	{
			var combatant = listToCheck[i];
			if (combatant == null)
	{
				indicesToRemove.Add(i);
				continue;
			}
			bool seen;
			if (CombatantIsPlayer(combatant))
	{
				seen = PlayerSneakyTricksCheck(combatant);
			}
			else if (CheckCombatantIsAlive(combatant))
	{
				seen = FieldOfVisionCheck(combatant, myController != null && myController.isRunning);
			}
			else
	{
				seen = false;
			}
			if (addingToSeenList && seen) continue;
			if (!listToMoveTo.Contains(combatant)) listToMoveTo.Add(combatant);
			indicesToRemove.Add(i);
			changed = true;
		}
		for (int j = 0; j < indicesToRemove.Count; j++)
	{
			listToCheck.RemoveAt(indicesToRemove[j]);
		}
		if (changed)
	{
			listToCheck.TrimExcess();
			RecalculateTarget();
		}
	}

	private bool PlayerSneakyTricksCheck(GameObject other)
	{
		var buffs = DelusionBuffs.Instance;
		if (buffs != null && buffs.CheckItemBuffs("stealthCloak"))
	{
			float dist = Vector3.Distance(other.transform.position, transform.position);
			if (sphereCollider != null && dist > sphereCollider.radius * 0.6f) return false;
		}
		var dm = DelusionManager.Instance;
		if (dm != null && dm.godMode) return false;
		if (buffs != null && buffs.CheckIfBuffPresent("Fade Spell")) return false;
		var actions = DelusionPlayerActions.Instance;
		bool stealthed = actions != null && actions.isCrouched;
		return FieldOfVisionCheck(other, stealthed);
	}

	private bool FieldOfVisionCheck(GameObject other, bool isStealthed)
	{
		if (other == null) return false;
		Vector3 toOther = other.transform.position - transform.position;
		toOther.y = 0f;
		float angle = Vector3.Angle(transform.forward, toOther);
		if (fieldOfViewAngle * 0.5f > angle) return LineOfSightCheck(other);
		if (sphereCollider == null) return false;
		float dist = Vector3.Distance(other.transform.position, transform.position);
		float hearing = sphereCollider.radius * percentageHearingRange;
		if (dist < hearing && !isStealthed) return LineOfSightCheck(other);
		return false;
	}

	public bool LineOfSightCheck(GameObject other)
	{
		Vector3 eyePos = transform.position + Vector3.up * visionHeight;
		int mask = (other.CompareTag("Player") || other.CompareTag("PlayerDamage")) ? lineOfSightCheckPlayerLayers : lineOfSightCheckLayers;
		Vector3 dir = other.transform.position - eyePos;
		Debug.DrawRay(eyePos, dir, new Color(1f, 235f / 255f, 4f / 255f, 1f), 0.1f);
		RaycastHit hit;
		if (Physics.Raycast(eyePos, dir, out hit, 1000f, mask, QueryTriggerInteraction.Collide))
	{
			if (hit.collider.gameObject == other) return true;
			return hit.collider.transform.IsChildOf(other.transform);
		}
		return false;
	}

	public void AlertOtherEnemies()
	{
		if (friendlyCombatants == null) return;
		foreach (var go in friendlyCombatants)
	{
			if (go == null) continue;
			var trig = go.GetComponentInParent<CombatantTrigger>();
			if (trig == null || trig.enemycontroller == null) continue;
			var ctrl = trig.enemycontroller;
			if (ctrl.defaultHostileType == EnemyController.HostileType.CannotFight) continue;
			ctrl.hostileType = EnemyController.HostileType.Aggressive;
		}
	}

	private void RecalculateTarget()
	{
		if (playerObj != null)
	{
			bool inAny = CheckCombatantIsInList(playerObj, enemyCombatants) || CheckCombatantIsInList(playerObj, enemyCombatantsDetected) || CheckCombatantIsInList(playerObj, friendlyCombatants);
			if (inAny)
	{
				if (myController != null && myController.combatMode == EnemyController.CombatModes.InCombat)
	{
					var actions = DelusionPlayerActions.Instance;
					if (actions != null) actions.EnemyAlerted();
				}
				CheckPlayer(playerObj);
			}
		}
		var nearestEnemy = CalculateNearestTarget(enemyCombatantsDetected);
		var nearestFriend = CalculateNearestTarget(friendlyCombatants);
		var lowHealthFriend = CalculateLowestHealth(friendlyCombatants);
		if (currentEnemyTarget != nearestEnemy) currentEnemyTarget = nearestEnemy;
		if (currentFriendlyTarget != nearestFriend) currentFriendlyTarget = nearestFriend;
		if (currentLowHealthFriend != lowHealthFriend) currentLowHealthFriend = lowHealthFriend;
	}

	private GameObject CalculateLowestHealth(List<GameObject> combatants)
	{
		if (combatants == null || combatants.Count < 1) return null;
		combatants.TrimExcess();
		if (GetComponent<EnemyController>() == null) return null;
		GameObject best = null;
		float bestFrac = 1f;
		for (int i = 0; i < combatants.Count; i++)
	{
			var go = combatants[i];
			if (go == null) continue;
			var ctrl = go.GetComponentInParent<EnemyController>();
			if (ctrl == null || ctrl.myStats == null) continue;
			var stats = ctrl.myStats;
			if (stats.maxHealth <= 0) continue;
			float frac = (float)stats.currentHealth / stats.maxHealth;
			if (frac < 0.8f && frac < bestFrac) { bestFrac = frac; best = go; }
		}
		return best;
	}

	private GameObject CalculateNearestTarget(List<GameObject> combatants)
	{
		if (combatants == null || combatants.Count < 1) return null;
		combatants.TrimExcess();
		GameObject best = null;
		float bestDist = 9999f;
		for (int i = combatants.Count - 1; i >= 0; i--)
	{
			var go = combatants[i];
			if (go == null) continue;
			if (!CheckCombatantIsAlive(go)) { combatants.Remove(go); continue; }
			float dist = Vector3.Distance(go.transform.position, transform.position);
			if (dist < bestDist) { bestDist = dist; best = go; }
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
		return enemyCombatants;
	}

	public List<GameObject> ReturnAllFriends()
	{
		return friendlyCombatants;
	}
}
