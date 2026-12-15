using System.Collections.Generic;
using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
	public PlayerMove playerMove;

	public AudioSource leftfoot;

	public AudioSource rightfoot;

	public FootstepTextures[] footTexs;

	public FootstepTextures defaultFootsteps;

	public float footstepDelay;

	public float minimumFootstepDelay;

	public float minimumFootDelaySprinting;

	private float modifiedFootDelay;

	public float footstepTimer;

	private bool leftFootPlayed;

	private RaycastHit groundHit;

	private Dictionary<Texture2D, FootstepTextures> lookup;

	private void Start()
	{
		if (playerMove == null)
				{
					playerMove = FindObjectOfType<PlayerMove>();
				}
				GenerateLookup();
				CalculateFootstepDelay();
	}

	private void GenerateLookup()
	{
		lookup = new Dictionary<Texture2D, FootstepTextures>();
				if (footTexs != null)
				{
					foreach (var entry in footTexs)
					{
						if (entry == null || entry.textures == null)
						{
							continue;
						}
						foreach (var tex in entry.textures)
						{
							if (tex != null && !lookup.ContainsKey(tex))
							{
								lookup[tex] = entry;
							}
						}
					}
				}
	}

	private void Update()
	{
		if (playerMove == null)
				{
					return;
				}
				footstepTimer += Time.deltaTime;
				CalculateFootstepDelay();
				if (footstepTimer >= modifiedFootDelay && CheckPlayerMoving())
				{
					footstepTimer = 0f;
					CalculateFootsteps();
				}
	}

	private bool CheckPlayerMoving()
	{
		return playerMove != null && playerMove.isMoving && playerMove.gameObject.activeInHierarchy;
	}

	private void CalculateFootstepDelay()
	{
		float baseDelay = footstepDelay > 0f ? footstepDelay : 0.38f;
				if (playerMove != null && playerMove.isSprinting && minimumFootDelaySprinting > 0f)
				{
					modifiedFootDelay = minimumFootDelaySprinting;
				}
				else
				{
					modifiedFootDelay = Mathf.Max(minimumFootstepDelay, baseDelay);
				}
				if (modifiedFootDelay <= 0f)
				{
					modifiedFootDelay = 0.38f;
				}
	}

	private void CalculateFootsteps()
	{
		AudioClip clip = returnFootstepClip();
				if (clip == null)
				{
					return;
				}
				leftFootPlayed = !leftFootPlayed;
				var source = leftFootPlayed ? leftfoot : rightfoot;
				if (source == null)
				{
					source = leftFootPlayed ? rightfoot : leftfoot;
				}
				if (source != null)
				{
					source.PlayOneShot(clip);
				}
	}

	private AudioClip returnFootstepClip()
	{
		if (playerMove == null)
				{
					return ReturnRandomStep(defaultFootsteps);
				}
				Vector3 origin = playerMove.transform.position + Vector3.up * 0.6f;
				if (!Physics.Raycast(origin, Vector3.down, out groundHit, 2.5f, ~0, QueryTriggerInteraction.Ignore))
				{
					return ReturnRandomStep(defaultFootsteps);
				}
				var rend = groundHit.collider.GetComponent<Renderer>();
				var entry = rend != null ? TextureMatch(rend.material != null && rend.material.mainTexture != null ? (Texture2D)rend.material.mainTexture : null) : null;
				return ReturnRandomStep(entry != null ? entry : defaultFootsteps);
	}

	public int returnImpact(MeshRenderer hitMesh)
	{
		if (hitMesh == null || hitMesh.material == null || hitMesh.material.mainTexture == null)
				{
					return defaultFootsteps != null ? defaultFootsteps.impact : 0;
				}
				var entry = TextureMatch(hitMesh.material.mainTexture as Texture2D);
				return entry != null ? entry.impact : (defaultFootsteps != null ? defaultFootsteps.impact : 0);
	}

	private FootstepTextures TextureMatch(Texture2D texFind)
	{
		if (texFind == null)
				{
					return null;
				}
				if (lookup != null && lookup.TryGetValue(texFind, out var entry))
				{
					return entry;
				}
				if (footTexs != null)
				{
					foreach (var candidate in footTexs)
					{
						if (candidate == null || candidate.textures == null)
						{
							continue;
						}
						foreach (var tex in candidate.textures)
						{
							if (tex == texFind)
							{
								return candidate;
							}
						}
					}
				}
				return null;
	}

	private AudioClip ReturnRandomStep(FootstepTextures footTex)
	{
		if (footTex == null || footTex.footsteps == null || footTex.footsteps.Length == 0)
				{
					return null;
				}
				var clips = new System.Collections.Generic.List<AudioClip>();
				foreach (var clip in footTex.footsteps)
				{
					if (clip != null) clips.Add(clip);
				}
				if (clips.Count == 0)
				{
					return null;
				}
				return clips[Random.Range(0, clips.Count)];
	}
}
