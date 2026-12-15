using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
	public enum ConstantAudio
	{
		NoConstantAudio = 0,
		PlaysWhenMoving = 1,
		PlaysAllTheTime = 2
	}

	public enum AudioAttackType
	{
		Metal = 0,
		Flesh = 1
	}

	[Header("Audio")]
	internal AudioSource enemyAudio;

	public AudioSource constantEnemyAudio;

	public ConstantAudio constantAudio;

	public AudioAttackType meleeWeaponMaterial;

	public AudioAttackType armourMaterial;

	[Header("Melee Attack Clips")]
	public AudioClip[] audioAttack_Blade;

	public AudioClip[] audioStrongAttack_Blade;

	public AudioClip[] audioAttack_Flesh;

	public AudioClip[] audioStrongAttack_Flesh;

	[Header("Armour")]
	public AudioClip[] audioDamage_Metal;

	public AudioClip[] audioDamage_Flesh;

	[Header("General")]
	public AudioClip[] audioAlert;

	public AudioClip[] audioDie;

	public AudioClip[] audioTaunt;

	public AudioClip[] audioDrink;

	public AudioClip[] audioSummon;

	[Header("Ranged")]
	public AudioClip[] audioBowStart;

	public AudioClip[] audioBowFire;

	public AudioClip[] audioSpellStart;

	public AudioClip[] audioSpellFire;

	// Порт (batch72): звуки врага — константный луп по режиму + ваншот-клипы по событиям боя.
	private void Awake()
	{
		if (enemyAudio == null)
		{
			enemyAudio = GetComponent<AudioSource>();
		}
		if (enemyAudio == null)
		{
			enemyAudio = gameObject.AddComponent<AudioSource>();
		}
		enemyAudio.playOnAwake = false;
		if (constantEnemyAudio != null)
		{
			constantEnemyAudio.playOnAwake = false;
		}
	}

	private void Start()
	{
		ToggleConstantAudio(constantAudio == ConstantAudio.PlaysAllTheTime, false);
	}

	private void OnEnable()
	{
		if (constantAudio == ConstantAudio.PlaysAllTheTime)
		{
			ToggleConstantAudio(true, false);
		}
	}

	public void ToggleConstantAudio(bool isActive, bool triggeredByMovement)
	{
		bool effective = false;
		switch (constantAudio)
		{
			case ConstantAudio.PlaysWhenMoving:
				effective = isActive && triggeredByMovement;
				break;
			case ConstantAudio.PlaysAllTheTime:
				effective = isActive;
				break;
			default:
				effective = false;
				break;
		}
		ToggleConstantAudioLogic(effective);
	}

	internal void ToggleConstantAudioLogic(bool isActive)
	{
		if (constantEnemyAudio == null)
		{
			return;
		}
		if (isActive)
		{
			if (!constantEnemyAudio.isPlaying)
			{
				constantEnemyAudio.Play();
			}
		}
		else if (constantEnemyAudio.isPlaying)
		{
			constantEnemyAudio.Stop();
		}
	}

	private bool CheckAudioExists(AudioClip[] clips)
	{
		if (clips == null || clips.Length == 0)
		{
			return false;
		}
		foreach (var clip in clips)
		{
			if (clip != null)
			{
				return true;
			}
		}
		return false;
	}

	public void EnemyAudioAlert()
	{
		PlayEnemyAudio(audioAlert);
	}

	public void EnemyAudioAttack()
	{
		SelectAlternateAudio(audioAttack_Blade, audioAttack_Flesh);
	}

	public void EnemyAudioStrongAttack()
	{
		SelectAlternateAudio(audioStrongAttack_Blade, audioStrongAttack_Flesh);
	}

	public void EnemyAudioDamage()
	{
		PlayEnemyAudio(armourMaterial == AudioAttackType.Metal ? audioDamage_Metal : audioDamage_Flesh);
	}

	private void SelectAlternateAudio(AudioClip[] metalAudioClips, AudioClip[] fleshAudioClips)
	{
		// Атака выбирается по материалу оружия, урон — по материалу брони (оба поля одного enum-типа).
		var material = meleeWeaponMaterial;
		PlayEnemyAudio(material == AudioAttackType.Metal ? metalAudioClips : fleshAudioClips);
	}

	public void EnemyAudioDie()
	{
		PlayEnemyAudio(audioDie);
		ToggleConstantAudioLogic(false);
	}

	public void EnemyAudioBow(bool isStart)
	{
		PlayEnemyAudio(isStart ? audioBowStart : audioBowFire);
	}

	public void EnemyAudioSpell(bool isStart)
	{
		PlayEnemyAudio(isStart ? audioSpellStart : audioSpellFire);
	}

	public void EnemyAudioDrink()
	{
		PlayEnemyAudio(audioDrink);
	}

	public void EnemyAudioSummon()
	{
		PlayEnemyAudio(audioSummon);
	}

	public void EnemyAudioTaunt()
	{
		PlayEnemyAudio(audioTaunt);
	}

	private void PlayEnemyAudio(AudioClip[] clips)
	{
		if (!CheckAudioExists(clips) || enemyAudio == null)
		{
			return;
		}
		AudioClip clip = clips[Random.Range(0, clips.Length)];
		if (clip == null)
		{
			return;
		}
		enemyAudio.clip = clip;
		enemyAudio.pitch = Random.Range(0.95f, 1.05f);
		enemyAudio.Play();
	}
}
