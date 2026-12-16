using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
	public enum ActiveWeaponType
	{
		Sword = 0,
		Dagger = 1,
		Greatsword = 2,
		Bow = 3
	}

	public enum ActiveSpellType
	{
		Fireball = 0,
		Lightning = 1,
		Flechette = 2,
		PoisonFlechette = 3,
		Ultima = 4,
		Charm = 5
	}

	[CompilerGenerated]
	private sealed class _003CCastingBoolFalse_003Ed__107 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PlayerAnimations _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCastingBoolFalse_003Ed__107(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new System.NotSupportedException();
		}
	}

	public const int STAGGER_LEVEL_SWORD = 0;

	public const int STAGGER_LEVEL_DAGGER = 0;

	public const int STAGGER_LEVEL_GREATSWORD = 0;

	public const int STAGGER_LEVEL_BOW = 0;

	public const int STAGGER_LEVEL_SWORD_POWER = 150;

	public const int STAGGER_LEVEL_DAGGER_POWER = 120;

	public const int STAGGER_LEVEL_GREATSWORD_POWER = 220;

	public ActiveWeaponType activeWeaponType;

	public ItemRarity activeWeaponRarity;

	public ActiveSpellType activeSpellType;

	[Header("Item Camera")]
	public Camera itemCamera;

	[Header("Camera Shake")]
	public CameraShake camShakeScript;

	[Header("Equipment Gameobjects")]
	public GameObject compass;

	public GameObject scope;

	public GameObject map;

	[Header("Spell GameObjects")]
	public GameObject spellBook;

	private Animator spellAnims;

	public SpriteRenderer spellSprite;

	public MissilePool fireballPool;

	public MissilePool lightningPool;

	public MissilePool flechettePool;

	public MissilePool poisonFlechettePool;

	public MissilePool ultimaPool;

	public MissilePool charmPool;

	public ExplosionPool slowExplosionPool;

	public SpellEffect blockSpellEffect;

	[Header("Potion GameObjects")]
	public GameObject rootPotionObj;

	public GameObject[] potionHealth;

	public GameObject[] potionMana;

	public GameObject[] potionStamina;

	public GameObject[] potionPoison;

	public GameObject[] potionTruth;

	public GameObject[] potionDef;

	public GameObject[] potionElixirPurple;

	public GameObject[] potionElixirOrange;

	public GameObject[] potionElixirTurq;

	public GameObject[] potionElixirRed;

	public GameObject[] potionBottle;

	public GameObject[] potionBeer;

	public GameObject[] teaCwk;

	public GameObject[] teaPwyll;

	public GameObject[] visionBottle;

	public GameObject[] syringeGun;

	[Header("Item GameObjects")]
	public GameObject throwable;

	[Header("Effect GameObjects")]
	public GameObject effectParent;

	public ParticleSystem[] spellCast;

	public ParticleSystem[] spellFire;

	public ParticleSystem[] speedStars;

	public ParticleSystem[] damageBlood;

	public ParticleSystem smokePuffEffect;

	public GameObject spellVignette;

	public GameObject spellWall;

	public GameObject spellSpiral;

	public GameObject spellSpiralGlyphs;

	public GameObject spellWallGlyphs;

	[Header("Sword  GameObjects")]
	public PlayerWpn swordWeapon;

	public GameObject swordCLIP;

	public GameObject swordCwkCLIP;

	public ParticleSystem swordParticles;

	public ParticleSystem cwkDualBladeParticles;

	public ParticleSystem swordParticlesBlue;

	[Header("Bow  GameObjects")]
	public PlayerWpn bowWeapon;

	public GameObject bowCwkCLIP;

	public ParticleSystem bowCwkParticles;

	public ArrowPool arrowPool;

	public ArrowPool bulletPool;

	public ThrowablePool thowablePool;

	[Header("Dagger  GameObjects")]
	public PlayerWpn daggerWeapon;

	public GameObject daggerCLIP;

	public ParticleSystem daggerParticles;

	public ParticleSystem[] daggerCwkParticles;

	[Header("Greatsword  GameObjects")]
	public PlayerWpn gswordWeapon;

	public GameObject gswordCLIP;

	public ParticleSystem gswordParticles;

	public ParticleSystem[] gswordCwkParticles;

	public GameObject[] ImpactParticles;

	private float weaponLayerTimer;

	private Animator currentActiveAnimator;
	// Оригинал: хранимый кватернион для Slerp в WeaponMovement.
	private UnityEngine.Quaternion OLD_ROT;

	private Quaternion OLD_ROT;

	private readonly Dictionary<Material, Material> viewMaterials;

	// Порт (batch65): аниматор игрока — оружие/спеллы/зелья/эффекты. Параметры проверяем
	// по списку animator (без варнингов при отсутствующих параметрах в клипах).
	private readonly System.Collections.Generic.HashSet<string> m_weaponParams = new System.Collections.Generic.HashSet<string>();
	private readonly System.Collections.Generic.HashSet<string> m_spellParams = new System.Collections.Generic.HashSet<string>();

	private static bool HasParam(Animator animator, System.Collections.Generic.HashSet<string> cache, string param)
	{
		if (animator == null || string.IsNullOrEmpty(param))
		{
			return false;
		}
		if (cache.Count == 0)
		{
			foreach (var p in animator.parameters)
			{
				cache.Add(p.name);
			}
		}
		return cache.Contains(param);
	}

	private Animator ResolveWeaponAnimator()
	{
		if (currentActiveAnimator != null)
		{
			return currentActiveAnimator;
		}
		PlayerWpn wpn = null;
		switch (activeWeaponType)
		{
			case ActiveWeaponType.Bow: wpn = bowWeapon; break;
			case ActiveWeaponType.Dagger: wpn = daggerWeapon; break;
			case ActiveWeaponType.Greatsword: wpn = gswordWeapon; break;
			default: wpn = swordWeapon; break;
		}
		if (wpn != null)
		{
			currentActiveAnimator = wpn.GetComponentInChildren<Animator>(true);
		}
		if (currentActiveAnimator == null && itemCamera != null)
		{
			currentActiveAnimator = itemCamera.GetComponentInChildren<Animator>(true);
		}
		return currentActiveAnimator;
	}

	private Animator ResolveSpellAnimator()
	{
		if (spellAnims == null)
		{
			spellAnims = ResolveWeaponAnimator();
		}
		return spellAnims;
	}

	private void Start()
	{
		ResolveWeaponAnimator();
		if (spellAnims == null)
		{
			spellAnims = ResolveWeaponAnimator();
		}
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		WeaponMovement();
		WeaponAttackCharge();
	}

	public bool ScreenShake(float time)
	{
		if (camShakeScript != null)
		{
			camShakeScript.GiveFeedback(Vector3.one * Mathf.Max(0.1f, time), 1, false);
			return true;
		}
		return false;
	}

	public void EnableItemCamera(bool isActive)
	{
		if (itemCamera != null)
		{
			itemCamera.enabled = isActive;
		}
	}

	private void WeaponAttackCharge()
	{
	var actions = DelusionPlayerActions.Instance;
	if (actions == null || !actions.CheckIfPlayerActive()) return;
	var weaponAnimator = ResolveWeaponAnimator();
	if (weaponAnimator == null) return;
	bool charge = false;
	var input = DelusionInput.Instance;
	if (input != null && input.isPressingAttack)
	{
		var weapons = DelusionPlayerWeapons.Instance;
		if (weapons != null && weapons.currentAttack != DelusionPlayerWeapons.AttackType.None) charge = true;
	}
	weaponAnimator.SetBool("attackCharge", charge);
	}

	private void WeaponMovement()
	{
	var actions = DelusionPlayerActions.Instance;
	if (actions == null || !actions.CheckIfPlayerActive()) return;
	var weaponAnimator = ResolveWeaponAnimator();
	if (weaponAnimator == null) return;
	if (actions.playerState == DelusionPlayerActions.PlayerState.CastingSpell || actions.playerState == DelusionPlayerActions.PlayerState.UsingItem)
	{
		weaponAnimator.SetBool("inactive", true);
	}
	else if (weaponAnimator.runtimeAnimatorController != null)
	{
		weaponAnimator.SetBool("inactive", false);
	}
	OLD_ROT = UnityEngine.Quaternion.Slerp(OLD_ROT, itemCamera.transform.rotation, UnityEngine.Time.smoothDeltaTime * 10f);
	weaponAnimator.transform.rotation = OLD_ROT;
	}

	public void TriggerPotionAnimation(GameObject[] potionArray)
	{
		EnablePotionGraphics(potionArray);
		TriggerUseAnimation(null, "Drink");
	}

	public void TriggerUseAnimation(GameObject gameObj, string triggerOverride)
	{
		if (gameObj != null)
		{
			gameObj.SetActive(true);
		}
		SetWeaponTrigger(!string.IsNullOrEmpty(triggerOverride) ? triggerOverride : "UseItem");
	}

	public void StartParticles(ParticleSystem[] particles)
	{
		if (particles == null)
		{
			return;
		}
		foreach (var ps in particles)
		{
			if (ps != null) ps.Play();
		}
	}

	public void StopParticles(ParticleSystem[] particles)
	{
		if (particles == null)
		{
			return;
		}
		foreach (var ps in particles)
		{
			if (ps != null) ps.Stop();
		}
	}

	public void ToggleEffect(GameObject effect, bool isActive)
	{
		if (effect != null)
		{
			effect.SetActive(isActive);
		}
	}

	public void ToggleSpellEffect(SpellEffect spellEffect, bool isActive)
	{
		if (spellEffect == null)
		{
			return;
		}
		if (isActive)
		{
			spellEffect.StartEffect();
		}
		else
		{
			spellEffect.ToggleBool(false);
		}
	}

	public void ToggleSpellBool(SpellEffect spellEffect, bool isActive)
	{
		if (spellEffect != null)
		{
			spellEffect.ToggleBool(isActive);
		}
	}

	public void ChangeSpellSprite(string spriteName)
	{
		if (spellSprite == null)
		{
			return;
		}
		var db = DelusionItemDatabase.Instance;
		spellSprite.sprite = db != null ? db.ReturnSprite(spriteName) : null;
		spellSprite.enabled = spellSprite.sprite != null;
	}

	public void EnablePotionGraphics(GameObject[] potionArray)
	{
		DisableAllPotionGraphics();
		if (potionArray == null)
		{
			return;
		}
		foreach (var go in potionArray)
		{
			if (go != null) go.SetActive(true);
		}
	}

	private void DisableAllPotionGraphics()
	{
		GameObject[][] groups = new[]
		{
			potionHealth, potionMana, potionStamina, potionPoison, potionTruth, potionDef,
			potionElixirPurple, potionElixirOrange, potionElixirTurq, potionElixirRed,
			potionBottle, potionBeer, teaCwk, teaPwyll, visionBottle, syringeGun
		};
		foreach (var group in groups)
		{
			if (group == null) continue;
			foreach (var go in group)
			{
				if (go != null) go.SetActive(false);
			}
		}
		if (rootPotionObj != null) rootPotionObj.SetActive(false);
	}

	public void DisableAllItems()
	{
		if (compass != null) compass.SetActive(false);
		if (scope != null) scope.SetActive(false);
		if (map != null) map.SetActive(false);
		if (throwable != null) throwable.SetActive(false);
		DisableAllPotionGraphics();
	}

	public void DisableAllSpells()
	{
		if (spellBook != null) spellBook.SetActive(false);
		if (spellSprite != null) spellSprite.enabled = false;
		DisableAllSpellEffects();
	}

	public void DisableAllSpellEffects()
	{
		StopParticles(spellCast);
		StopParticles(spellFire);
		if (spellVignette != null) spellVignette.SetActive(false);
		if (spellWall != null) spellWall.SetActive(false);
		if (spellSpiral != null) spellSpiral.SetActive(false);
		if (spellSpiralGlyphs != null) spellSpiralGlyphs.SetActive(false);
		if (spellWallGlyphs != null) spellWallGlyphs.SetActive(false);
		if (blockSpellEffect != null) blockSpellEffect.ToggleBool(false);
	}

	public void DisableAllWeapons()
	{
	swordWeapon.DisableAllWeapons();
	swordWeapon.gameObject.SetActive(false);
	bowWeapon.DisableAllWeapons();
	bowWeapon.gameObject.SetActive(false);
	if (daggerWeapon != null)
	{
		daggerWeapon.DisableAllWeapons();
		daggerWeapon.gameObject.SetActive(false);
	}
	if (gswordWeapon != null)
	{
		gswordWeapon.DisableAllWeapons();
		gswordWeapon.gameObject.SetActive(false);
	}
	}

	public void StartCastAnim()
	{
		var animator = ResolveSpellAnimator();
		if (animator != null && HasParam(animator, m_spellParams, "Casting"))
		{
			animator.SetBool("Casting", true);
		}
	}

	public void CancelCastAnim()
	{
		var animator = ResolveSpellAnimator();
		if (animator != null && HasParam(animator, m_spellParams, "Casting"))
		{
			animator.SetBool("Casting", false);
		}
	}

	public void CastFireAnim()
	{
		var animator = ResolveSpellAnimator();
		if (animator != null && HasParam(animator, m_spellParams, "CastFire"))
		{
			animator.SetTrigger("CastFire");
		}
		StartParticles(spellFire);
	}

	public void FireSpellMissile(ActiveSpellType activeSpell, int missileDamage, int explosionDamage, int m_burnTimer, int m_poisonTimer, int charmPower)
	{
		activeSpellType = activeSpell;
		MissilePool pool = null;
		switch (activeSpell)
		{
			case ActiveSpellType.Lightning: pool = lightningPool; break;
			case ActiveSpellType.Flechette: pool = flechettePool; break;
			case ActiveSpellType.PoisonFlechette: pool = poisonFlechettePool; break;
			case ActiveSpellType.Ultima: pool = ultimaPool; break;
			case ActiveSpellType.Charm: pool = charmPool; break;
			default: pool = fireballPool; break;
		}
		if (pool != null)
		{
			pool.SelectNextMissile(missileDamage, explosionDamage, m_burnTimer, m_poisonTimer, charmPower);
		}
		else
		{
			UnityEngine.Debug.LogWarning($"[PlayerAnimations] FireSpellMissile {activeSpell}: pool not assigned");
		}
	}

	public void FireSlowExplosion(int explosionDamage, float slowAmount)
	{
		if (slowExplosionPool != null)
		{
			slowExplosionPool.SelectNextExplosion(explosionDamage, slowAmount);
		}
	}

	[IteratorStateMachine(typeof(_003CCastingBoolFalse_003Ed__107))]
	private IEnumerator CastingBoolFalse()
	{
	yield return new UnityEngine.WaitForSeconds(0.1f);
	if (spellAnims != null) spellAnims.SetBool("casting", false);
	}

	private void TriggerWeaponDamage(GameObject weaponClip, int damage, int staggerLevel, bool staminaDepleted = false)
	{
	if (weaponClip == null) return;
	var col = weaponClip.GetComponent<WeaponCollider>();
	weaponClip.SetActive(true);
	if (col != null)
	{
		col.damage = damage;
		col.staggerLevel = staminaDepleted ? 0 : staggerLevel;
		col.ClearHitList();
	}
	ImpactEffects(false);
	}

	public void ImpactEffects(bool Jumped)
	{
		if (Jumped)
		{
			if (smokePuffEffect != null) smokePuffEffect.Play();
		}
		StopParticles(damageBlood);
	}

	public void EnableWeaponEffects(int damage, bool isPower, bool staminaDepleted = false)
	{
	switch (activeWeaponType)
	{
		case ActiveWeaponType.Bow:
			arrowPool.SelectNextArrow(activeWeaponRarity, damage);
			return;
		case ActiveWeaponType.Dagger:
			TriggerWeaponDamage(daggerCLIP, damage, isPower ? STAGGER_LEVEL_DAGGER_POWER : STAGGER_LEVEL_DAGGER, staminaDepleted);
			daggerParticles.Play();
			return;
		case ActiveWeaponType.Greatsword:
			TriggerWeaponDamage(gswordCLIP, damage, isPower ? STAGGER_LEVEL_GREATSWORD_POWER : STAGGER_LEVEL_GREATSWORD, staminaDepleted);
			gswordParticles.Play();
			return;
		default:
			TriggerWeaponDamage(swordCLIP, damage, isPower ? STAGGER_LEVEL_SWORD_POWER : STAGGER_LEVEL_SWORD, staminaDepleted);
			var particles = (activeWeaponRarity == ItemRarity.Void || activeWeaponRarity == ItemRarity.Shroomweave) ? swordParticlesBlue : swordParticles;
			particles.Play();
			return;
	}
	}

	public void Throw(int which, Quaternion ROT)
	{
		if (thowablePool != null)
		{
			thowablePool.Throw(which);
		}
		else
		{
			UnityEngine.Debug.LogWarning("[PlayerAnimations] Throw: thowablePool not assigned");
		}
	}

	public void EnableClockworkTransformEffects(int damage, bool isPower)
	{
	switch (activeWeaponType)
	{
		case ActiveWeaponType.Dagger:
			bulletPool.SelectNextArrow(activeWeaponRarity, damage);
			if (daggerCwkParticles != null)
			{
				foreach (var p in daggerCwkParticles) p.Play();
			}
			return;
		case ActiveWeaponType.Greatsword:
			bulletPool.SelectNextArrow(activeWeaponRarity, damage);
			if (gswordCwkParticles != null)
			{
				foreach (var p in gswordCwkParticles) p.Play();
			}
			return;
		case ActiveWeaponType.Bow:
			TriggerClockworkClipDamage(bowCwkCLIP, damage, isPower ? 150 : 50);
			bowCwkParticles.Play();
			return;
		default:
			TriggerClockworkClipDamage(swordCwkCLIP, damage, isPower ? 150 : 50);
			swordParticles.Play();
			cwkDualBladeParticles.Play();
			return;
	}
	}

	private void TriggerClockworkClipDamage(GameObject clip, int damage, int stagger)
	{
	var col = clip.GetComponent<WeaponCollider>();
	clip.SetActive(true);
	if (col == null) return;
	col.damage = damage;
	col.staggerLevel = stagger;
	col.ClearHitList();
	ImpactEffects(false);
	}

	public void DisableAllWeaponClips()
	{
		GameObject[] clips = new[] { swordCLIP, swordCwkCLIP, bowCwkCLIP, daggerCLIP, gswordCLIP };
		foreach (var clip in clips)
		{
			if (clip != null) clip.SetActive(false);
		}
	}

	public Animator ReturnParentAnimator()
	{
		var animator = ResolveWeaponAnimator();
		if (animator != null)
		{
			return animator;
		}
		return GetComponentInParent<Animator>();
	}

	public void SetWeaponBool(string boolName, bool isTrue)
	{
		var animator = ResolveWeaponAnimator();
		if (animator != null && HasParam(animator, m_weaponParams, boolName))
		{
			animator.SetBool(boolName, isTrue);
		}
	}

	public void SetWeaponFloat(string floatName, float f)
	{
		var animator = ResolveWeaponAnimator();
		if (animator != null && HasParam(animator, m_weaponParams, floatName))
		{
			animator.SetFloat(floatName, f);
		}
	}

	public void SetWeaponTrigger(string triggerName)
	{
		var animator = ResolveWeaponAnimator();
		if (animator != null && HasParam(animator, m_weaponParams, triggerName))
		{
			animator.SetTrigger(triggerName);
		}
	}

	public void SetWeaponAnimation(string animName)
	{
		var animator = ResolveWeaponAnimator();
		if (animator == null || string.IsNullOrEmpty(animName))
		{
			return;
		}
		if (animator.HasState(0, Animator.StringToHash(animName)))
		{
			animator.Play(animName);
		}
	}

	public void SetWeaponLayer(int layerNum, float value)
	{
		var animator = ResolveWeaponAnimator();
		if (animator != null && layerNum >= 0 && layerNum < animator.layerCount)
		{
			animator.SetLayerWeight(layerNum, value);
		}
	}

	public string GetWeaponAnimationClipName()
	{
		var animator = ResolveWeaponAnimator();
		if (animator == null)
		{
			return "";
		}
		var info = animator.GetCurrentAnimatorClipInfo(0);
		return info != null && info.Length > 0 && info[0].clip != null ? info[0].clip.name : "";
	}

	public void CalculateActiveWeapon(ItemInstance equippedWeapon)
	{
	if (equippedWeapon == null || equippedWeapon.item == null)
	{
		UnityEngine.Debug.LogError("Calculating weapon but ItemInstance is null");
		return;
	}
	string id = equippedWeapon.item.itemID;
	activeWeaponRarity = equippedWeapon.rarity;
	currentActiveAnimator = null;
	m_weaponParams.Clear();
	if (id.Contains("sword"))
	{
		swordWeapon.EnableWeapon(activeWeaponRarity);
		activeWeaponType = ActiveWeaponType.Sword;
	}
	else if (id.Contains("dagger"))
	{
		daggerWeapon.EnableWeapon(activeWeaponRarity);
		activeWeaponType = ActiveWeaponType.Dagger;
	}
	else if (id.Contains("greatsword"))
	{
		gswordWeapon.EnableWeapon(activeWeaponRarity);
		activeWeaponType = ActiveWeaponType.Greatsword;
	}
	else if (id.Contains("bow"))
	{
		bowWeapon.EnableWeapon(activeWeaponRarity);
		activeWeaponType = ActiveWeaponType.Bow;
	}
	else
	{
		UnityEngine.Debug.LogError("Calculating weapon but " + id + " is wrong itemID for this weapon.");
	}
	}
}
