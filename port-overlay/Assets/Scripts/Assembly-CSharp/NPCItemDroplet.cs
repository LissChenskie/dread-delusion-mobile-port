using UnityEngine;

public class NPCItemDroplet : MonoBehaviour
{
	private GameObject itemToDrop;

	[HideInInspector]
	public Rigidbody rb;

	[HideInInspector]
	public Transform tr;

	[HideInInspector]
	public GameObject go;

	private float lifeTime;

	private bool on;

	private const float maxTime = 6f;

	private void Awake()
	{
		go = gameObject;
				tr = transform;
				if (rb == null)
				{
					rb = GetComponent<Rigidbody>();
				}
	}

	private void OnEnable()
	{
		if (rb == null)
				{
					rb = GetComponent<Rigidbody>();
				}
				lifeTime = 0f;
	}

	private void OnDisable()
	{
		on = false;
				if (itemToDrop != null)
				{
					Destroy(itemToDrop);
					itemToDrop = null;
				}
	}

	public void Init(GameObject toDrop, Vector3 vel)
	{
		itemToDrop = toDrop != null ? Instantiate(toDrop, tr.position, Quaternion.identity) : null;
				if (rb == null)
				{
					rb = GetComponent<Rigidbody>();
				}
				if (rb != null)
				{
					rb.velocity = vel;
					rb.angularVelocity = new Vector3(Random.Range(-5f, 5f), Random.Range(-5f, 5f), Random.Range(-5f, 5f));
				}
				on = true;
				lifeTime = 0f;
				gameObject.SetActive(true);
	}

	private void Update()
	{
		if (!on)
				{
					return;
				}
				lifeTime += Time.deltaTime;
				if (lifeTime >= maxTime)
				{
					PopDroplet(tr.position);
				}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!on || collision == null)
				{
					return;
				}
				if (PlayerMove.instance != null && (collision.gameObject == PlayerMove.instance.gameObject || collision.gameObject.GetComponentInParent<PlayerMove>() != null))
				{
					PopDroplet(collision.contacts.Length > 0 ? collision.contacts[0].point : tr.position);
				}
	}

	private void PopDroplet(Vector3 point)
	{
		if (itemToDrop != null)
				{
					Destroy(itemToDrop);
					itemToDrop = null;
				}
				on = false;
				gameObject.SetActive(false);
	}
}
