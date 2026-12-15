using UnityEngine;

public class Arrow : MonoBehaviour
{
	public ArrowCollider arrowCollider;

	public Rigidbody thisRigidBody;

	public float forceThrust;

	public float thrustPerStr;

	public float thrustPerAgi;

	private float finalForce;

	[Header("ArrowGraphics")]
	public GameObject rustyArrow;

	public GameObject steelArrow;

	public GameObject fineArrow;

	public GameObject shroomArrow;

	public GameObject clockworkArrow;

	public GameObject voidArrow;

	public GameObject emberianArrow;

	public bool hideOnlyIfHit;

	public GameObject trailParent;

	public TrailRenderer trailPrefab;

	public ParticleSystem hitParticlesGuy;

	public ParticleSystem hitParticlesWall;

	public AudioSource arrowSFX;

	public AudioClip sfxHitGuy;

	public AudioClip sfxHitWall;

	// Порт (batch52): стрела с Rigidbody, визуал по редкости, липнет при попадании.
	private void Awake()
	{
		if (thisRigidBody == null)
		{
			thisRigidBody = GetComponent<Rigidbody>();
		}
		if (arrowCollider == null)
		{
			arrowCollider = GetComponentInChildren<ArrowCollider>(true);
		}
		CaluclateArrowType(ItemRarity.Poor);
	}

	public void EnablePhysics(bool isEnabled)
	{
		if (thisRigidBody != null)
		{
			thisRigidBody.isKinematic = !isEnabled;
			if (!isEnabled)
			{
				thisRigidBody.velocity = Vector3.zero;
				thisRigidBody.angularVelocity = Vector3.zero;
			}
		}
		var cols = GetComponentsInChildren<Collider>(true);
		foreach (var c in cols)
		{
			if (c != null)
			{
				c.enabled = isEnabled;
			}
		}
		gameObject.SetActive(true);
	}

	private void DestroyAllTrails()
	{
		if (trailParent == null)
		{
			return;
		}
		for (int i = trailParent.transform.childCount - 1; i >= 0; i--)
		{
			Destroy(trailParent.transform.GetChild(i).gameObject);
		}
	}

	public float GetThrust(ItemRarity rarity)
	{
		float thrust = forceThrust;
		var ds = DelusionStats.Instance;
		if (ds != null && ds.characterStats != null)
		{
			int might = ds.characterStats.might != null ? ds.characterStats.might.GetValue(true) : 0;
			int agi = ds.characterStats.agility != null ? ds.characterStats.agility.GetValue() : 0;
			thrust += thrustPerStr * might + thrustPerAgi * agi;
		}
		return thrust > 0f ? thrust : 25f;
	}

	public void LooseArrow(ItemRarity rarity, int damage, WeaponColliderBase.WeaponOwner weaponOwner)
	{
		CaluclateArrowType(rarity);
		if (arrowCollider != null)
		{
			arrowCollider.damage = damage;
			arrowCollider.weaponOwner = weaponOwner;
			arrowCollider.ClearHitList();
		}
		DestroyAllTrails();
		EnablePhysics(true);
		if (thisRigidBody != null)
		{
			thisRigidBody.velocity = transform.forward * GetThrust(rarity);
		}
		if (arrowSFX != null)
		{
			arrowSFX.Play();
		}
	}

	public void ArrowHit(GameObject objectHit, bool hitDamageable)
	{
		Vector3 point = objectHit != null ? objectHit.transform.position : transform.position;
		if (hitDamageable)
		{
			if (hitParticlesGuy != null)
			{
				hitParticlesGuy.transform.position = point;
				hitParticlesGuy.Play();
			}
			if (arrowSFX != null && sfxHitGuy != null)
			{
				arrowSFX.PlayOneShot(sfxHitGuy);
			}
		}
		else
		{
			if (hitParticlesWall != null)
			{
				hitParticlesWall.transform.position = point;
				hitParticlesWall.Play();
			}
			if (arrowSFX != null && sfxHitWall != null)
			{
				arrowSFX.PlayOneShot(sfxHitWall);
			}
		}
		EnablePhysics(false);
	}

	private void DisableAllArrowMeshes()
	{
		GameObject[] meshes = new[] { rustyArrow, steelArrow, fineArrow, shroomArrow, clockworkArrow, voidArrow, emberianArrow };
		foreach (var m in meshes)
		{
			if (m != null)
			{
				m.SetActive(false);
			}
		}
	}

	private void CaluclateArrowType(ItemRarity rarity)
	{
		DisableAllArrowMeshes();
		GameObject chosen = null;
		switch (rarity)
		{
			case ItemRarity.Poor: chosen = rustyArrow; break;
			case ItemRarity.Common: chosen = steelArrow; break;
			case ItemRarity.Fine: chosen = fineArrow; break;
			case ItemRarity.Shroomweave: chosen = shroomArrow; break;
			case ItemRarity.Clockwork: chosen = clockworkArrow; break;
			case ItemRarity.Void: chosen = voidArrow; break;
			case ItemRarity.Emberian: chosen = emberianArrow; break;
		}
		if (chosen == null)
		{
			chosen = rustyArrow != null ? rustyArrow : steelArrow;
		}
		if (chosen != null)
		{
			chosen.SetActive(true);
		}
	}
}
