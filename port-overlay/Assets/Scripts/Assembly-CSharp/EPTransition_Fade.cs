using UnityEngine;

public class EPTransition_Fade : EPTransition
{
	public enum easyPopFadeMode
	{
		Fade = 0,
		Cutout = 1
	}

	[Tooltip("'Fade' animates the material's transparency. 'Cutout' animates material's alpha cutoff (the texture must have varied levels of transparency or the 'Cutout' effect will not be visible)")]
	public easyPopFadeMode transparencyType;

	[Tooltip("Renderers of the objects which will fade. These renderers will be assigned a shared material, which will fade in/out when the player enters/exits the Trigger Area. For the effect to appear as intended, all the Renderers must be within the Trigger area.")]
	public Renderer[] renderersToFade;

	[Tooltip("Material to fade. Made to work with Unity's standard shader. If no material is assigned, it will use the material from the first renderer")]
	public Material fadingMaterial;

	[Tooltip("transparency curve. Fading moves along the X axis at a linear rate, with 0 being full transparency and 1 being full opacity")]
	public AnimationCurve fadeCurve;

	public bool textureScrolling;

	public Vector2 scrollRate;

	private Material fMat;

	private Color fColor;

	private bool invisible;

	private void Update()
	{
		if (textureScrolling && fMat != null)
				{
					fMat.mainTextureOffset += new Vector2(scrollRate.x, scrollRate.y) * Time.deltaTime;
				}
	}

	public override void Init()
	{
		Material source = fadingMaterial;
				if (source == null && renderersToFade != null)
				{
					foreach (var rend in renderersToFade)
					{
						if (rend != null && rend.sharedMaterial != null)
						{
							source = rend.sharedMaterial;
							break;
						}
					}
				}
				if (source != null)
				{
					fMat = new Material(source);
					if (fMat.HasProperty("_Color"))
					{
						fColor = fMat.color;
					}
					if (renderersToFade != null)
					{
						foreach (var rend in renderersToFade)
						{
							if (rend != null)
							{
								rend.material = fMat;
							}
						}
					}
				}
				UpdateAlpha(1f);
	}

	public override void StartTransition()
	{
		if (fMat == null)
				{
					Init();
				}
				SetTransp(true);
				invisible = false;
	}

	public override void UpdateValue(float progress)
	{
		float alpha = fadeCurve != null ? fadeCurve.Evaluate(Mathf.Clamp01(progress)) : Mathf.Clamp01(progress);
				UpdateAlpha(alpha);
	}

	public override void CompleteFadeIn()
	{
		invisible = false;
				SetTransp(true);
				UpdateAlpha(1f);
	}

	public override void CompleteFadeOut()
	{
		invisible = true;
				UpdateAlpha(0f);
				SetTransp(false);
	}

	private void SetTransp(bool b)
	{
		if (renderersToFade == null)
				{
					return;
				}
				foreach (var rend in renderersToFade)
				{
					if (rend != null)
					{
						rend.enabled = b;
					}
				}
	}

	private void UpdateAlpha(float a)
	{
		if (fMat == null)
				{
					return;
				}
				a = Mathf.Clamp01(a);
				if (transparencyType == easyPopFadeMode.Cutout)
				{
					if (fMat.HasProperty("_Cutoff"))
					{
						fMat.SetFloat("_Cutoff", 1f - a);
					}
				}
				else
				{
					if (fMat.HasProperty("_Color"))
					{
						Color col = fMat.color;
						col.a = a * (fColor.a > 0f ? fColor.a : 1f);
						fMat.color = col;
					}
					if (fMat.HasProperty("_BaseColor"))
					{
						Color col = fMat.GetColor("_BaseColor");
						col.a = a;
						fMat.SetColor("_BaseColor", col);
					}
				}
	}
}
