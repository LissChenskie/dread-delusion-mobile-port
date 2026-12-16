using UnityEngine;

public class CombatantRangedPool : MonoBehaviour
{
	public EnemyController myController;

	public Arrow arrow;

	public MagicMissile missile;

	public Transform defaultPosition;

	public GameObject target;

	[Header("Aim adjustment")]
	public float closeRange;

	public float aimUpMultiplier;

	public float maximumAngle;

	public float maximumAngleHorizontal;

	// Порт (batch52): пул стрел/ракет врага с баллистической наводкой по параболе.
	private void Start()
	{
		if (myController == null)
		{
			myController = GetComponentInParent<EnemyController>();
		}
	}

	public void SetAllArrowsActive(bool isActive)
	{
		if (arrow != null)
		{
			arrow.gameObject.SetActive(isActive);
		}
		if (missile != null)
		{
			missile.gameObject.SetActive(isActive);
		}
	}

	public float ParabolicTangent(float v0, float distance, float heightDelta, out bool hit)
	{
		// Угол возвышения (рад) для попадания по параболе: tanθ = (v² ± √(v⁴-g(gd²+2hv²)))/(gd²), низкая дуга.
		float g = 9.81f;
		if (v0 <= 0.01f || distance <= 0.01f)
		{
			hit = false;
			return 0f;
		}
		float v2 = v0 * v0;
		float disc = v2 * v2 - g * (g * distance * distance + 2f * heightDelta * v2);
		if (disc < 0f)
		{
			hit = false;
			return Mathf.PI * 0.25f;
		}
		hit = true;
		float tan = (v2 - Mathf.Sqrt(disc)) / (g * distance);
		return Mathf.Atan(tan);
	}

	private Vector3 AimPosition(GameObject newTarget)
	{
		if (newTarget != null)
		{
			return newTarget.transform.position + Vector3.up * 1.2f;
		}
		return defaultPosition != null ? defaultPosition.position : transform.position + transform.forward * 10f;
	}

	public void ShootArrow(GameObject newTarget, ItemRarity rarity, int damage)
	{
		if (arrow == null)
		{
			UnityEngine.Debug.LogWarning("[CombatantRangedPool] ShootArrow: arrow not assigned");
			return;
		}
		Transform arrowT = arrow.transform;
		Vector3 from = arrowT.position;
		Vector3 to = AimPosition(newTarget);
		Vector3 flatDir = to - from;
		float heightDelta = to.y - from.y;
		flatDir.y = 0f;
		float dist = flatDir.magnitude;
		float thrust = arrow.GetThrust(rarity);
		float elevation = ParabolicTangent(thrust, dist, heightDelta, out bool hit);
		float elevationDeg = elevation * Mathf.Rad2Deg;
		if (!hit)
		{
			elevationDeg = 45f;
		}
		if (dist < closeRange && aimUpMultiplier != 0f)
		{
			elevationDeg += aimUpMultiplier * 10f;
		}
		if (maximumAngle > 0f && elevationDeg > maximumAngle)
		{
			elevationDeg = maximumAngle;
		}
		if (dist > 0.01f)
		{
			Vector3 baseDir = flatDir.normalized;
			Vector3 velDir = Quaternion.AngleAxis(elevationDeg, Vector3.Cross(baseDir, Vector3.up).normalized) * baseDir;
			if (velDir.sqrMagnitude > 0.0001f)
			{
				arrowT.rotation = Quaternion.LookRotation(velDir);
			}
		}
		DrawShot(rarity, hit);
		arrow.LooseArrow(rarity, damage, WeaponColliderBase.WeaponOwner.Enemy);
	}

	public void ShootMissile(GameObject newTarget, int missileDamage, int explosionDamage, int m_burnTimer, int m_poisonTimer)
	{
		if (missile == null)
		{
			UnityEngine.Debug.LogWarning("[CombatantRangedPool] ShootMissile: missile not assigned");
			return;
		}
		Vector3 to = AimPosition(newTarget);
		Vector3 dir = to - missile.transform.position;
		if (dir.sqrMagnitude > 0.0001f)
		{
			missile.transform.rotation = Quaternion.LookRotation(dir.normalized);
		}
		missile.ShootMissile(missileDamage, explosionDamage, m_burnTimer, m_poisonTimer, 0, newTarget);
	}

	private void DrawShot(ItemRarity rarity, bool hit)
	{
	float thrust = arrow.GetThrust(rarity);
	Vector3 prevPoint = arrow.transform.position;
	for (int i = 0; i < 20; i++)
	{
		float t = i * 0.1f;
		Vector3 point = arrow.transform.position + arrow.transform.forward * thrust * t + Physics.gravity * 0.5f * t * t;
		Color color = hit ? new Color(t * 0.5f, 1f - t * 0.5f, 0f) : Color.blue;
		UnityEngine.Debug.DrawLine(prevPoint, point, color, 0.5f);
		prevPoint = point;
	}
	}
}
