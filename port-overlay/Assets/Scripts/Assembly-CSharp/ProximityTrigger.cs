using UnityEngine;

[RequireComponent(typeof(QuestObject), typeof(Collider), typeof(Rigidbody))]
public class ProximityTrigger : MonoBehaviour
{
	private BoxCollider boxColliderRef;

	private SphereCollider SphereColliderRef;

	private Rigidbody RigidBodyRef;

	private QuestObject QuestObjectRef;

	public float TriggerRadiusOverride;

	public GameObject activateObject;

	public DeathRespawnPoint deathRespawnPoint;

	[Tooltip("this fact is set true. Is never set to false.")]
	public string factToSetWhenUsed;

	private bool factIsSet;

	private void Start()
	{
		QuestObjectRef = GetComponent<QuestObject>();
				boxColliderRef = GetComponent<BoxCollider>();
				SphereColliderRef = GetComponent<SphereCollider>();
				RigidBodyRef = GetComponent<Rigidbody>();
				if (SphereColliderRef != null && TriggerRadiusOverride > 0f)
				{
					SphereColliderRef.radius = TriggerRadiusOverride;
				}
				if (RigidBodyRef == null)
				{
					RigidBodyRef = gameObject.AddComponent<Rigidbody>();
					RigidBodyRef.isKinematic = true;
					RigidBodyRef.useGravity = false;
				}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (IsPlayer(other))
				{
					ActivateProximity();
				}
	}

	private void OnTriggerStay(Collider other)
	{
		if (IsPlayer(other))
				{
					ActivateProximity();
				}
	}

	private void OnTriggerExit(Collider other)
	{
		
	}
	private bool IsPlayer(Collider other)
	{
		if (other == null)
		{
			return false;
		}
		if (PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null))
		{
			return true;
		}
		return other.CompareTag("Player");
	}

	private void ActivateProximity()
	{
		if (activateObject != null && !activateObject.activeInHierarchy)
		{
			activateObject.SetActive(true);
		}
		if (deathRespawnPoint != null)
		{
			deathRespawnPoint.ActivatePoint(true);
		}
		if (!factIsSet && !string.IsNullOrEmpty(factToSetWhenUsed))
		{
			factIsSet = true;
			var save = DelusionSave.Instance;
			if (save != null && save.Facts != null)
			{
				save.Facts.SetFact(factToSetWhenUsed, true);
				save.TriggerFactEvent();
			}
		}
	}
}
