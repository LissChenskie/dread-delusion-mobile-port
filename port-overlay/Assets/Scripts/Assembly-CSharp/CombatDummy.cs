using UnityEngine;
using UnityEngine.UI;

public class CombatDummy : MonoBehaviour
{
	public Animator anim;

	public Text damageText;

	public Text dpsText;

	private float startTime;

	private int totalDamage;

	private float cancelTimer;

	public InfoPrinter infoPrinter;

	private void OnEnable()
	{
		ResetDPS();
	}

	public void ApplyDamage(int damage)
	{
		totalDamage += damage;
				CalculateDPS(damage);
				UnityEngine.Debug.Log($"[CombatDummy] '{name}': hit {damage} total={totalDamage}");
	}

	private void Update()
	{
		cancelTimer += Time.unscaledDeltaTime;
				if (anim != null && anim.runtimeAnimatorController != null)
				{
					bool hit = anim.GetBool("DummyHit");
				}
				float elapsed = Mathf.Max(0.1f, Time.time - startTime);
				if (dpsText != null && totalDamage > 0)
				{
					dpsText.text = $"DPS: {(totalDamage / elapsed):F1}";
				}
	}

	private void ResetDPS()
	{
		totalDamage = 0;
				startTime = Time.time;
				cancelTimer = 0f;
				if (damageText != null) damageText.text = "0";
				if (dpsText != null) dpsText.text = "DPS: 0";
	}

	private void CalculateDPS(float damage)
	{
		if (damageText != null)
				{
					damageText.text = ((int)damage).ToString();
				}
				float elapsed = Mathf.Max(0.1f, Time.time - startTime);
				if (dpsText != null)
				{
					dpsText.text = $"DPS: {(totalDamage / elapsed):F1}";
				}
	}
}
