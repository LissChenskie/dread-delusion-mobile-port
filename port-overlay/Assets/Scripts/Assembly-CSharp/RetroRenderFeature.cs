using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RetroRenderFeature : ScriptableRendererFeature
{
	[Serializable]
	public class Settings
	{
		[Tooltip("Whether the pixelation effect uses a fixed vertical resolution or a pixel size multiplier value.")]
		public bool UsesFixedResolution;

		[Tooltip("The value used to scale the width and height of each pixel")]
		[Min(1f)]
		public int PixelScale;

		[Min(1f)]
		[Tooltip("The vertical resolution of the image output by the pixelation effect.")]
		public int FixedVerticalResolution;

		[Range(0f, 1f)]
		[Tooltip("Determines the range of the color palette applied to the image.")]
		public float ColorDepth;

		[Tooltip("The pattern used to implement ordered dithering.")]
		public Texture2D DitherPattern;

		[Tooltip("The scale multiplier for the dither pattern (the dither pattern size is also automatically scaled according to the pixelation effect scaling).")]
		public int DitherPatternScale;

		[Tooltip("The threshold used to control the range of colors that are affected by dithering.")]
		[Range(0f, 1f)]
		public float DitherThreshold;

		[Tooltip("The intensity of the dithering effect.")]
		[Range(0f, 1f)]
		public float DitherIntensity;
	}

	private class RenderPass : ScriptableRenderPass
	{
		private Settings settings;

		private RTHandle cameraColorTarget;

		private readonly Material material;

		public RenderPass(Material material)
		{
		}

		public void Setup(RTHandle cameraColorTarget, Settings settings)
		{
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
		}
	}

	public static bool enabled;

	[HideInInspector]
	public Shader shader;

	private Material material;

	public Settings settings;

	private RenderPass renderPass;

	public override void Create()
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
	}

	// SetupRenderPasses override removed in port overlay: dummy URP dll signature
	// mismatches (CS0570 in CI run 49009084983). Method body was empty anyway.
}
