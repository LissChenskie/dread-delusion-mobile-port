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

		private readonly ProfilingSampler m_ProfilingSampler;

		public RenderPass(Material material)
		{
			this.material = material;
			m_ProfilingSampler = new ProfilingSampler("Resolution, Color, Dither");
		}

		public void Setup(RTHandle cameraColorTarget, Settings settings)
		{
			this.settings = settings;
			this.cameraColorTarget = cameraColorTarget;
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			ConfigureTarget(cameraColorTarget);
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			if (renderingData.cameraData.camera == null) return;
			if (renderingData.cameraData.camera.cameraType != CameraType.Game) return;
			if (material == null) return;
			if (!renderingData.cameraData.postProcessEnabled) return;

			var cmd = CommandBufferPool.Get("Retro PostProcessing Effects");
			material.SetInt("_FixedVerticalResolution", settings.FixedVerticalResolution);
			material.SetInt("_PixelScale", settings.UsesFixedResolution ? -1 : settings.PixelScale);
			material.SetFloat("_SourceRenderWidth", cameraColorTarget.rt.width);
			material.SetFloat("_SourceRenderHeight", cameraColorTarget.rt.height);
			material.SetFloat("_ColorDepth", settings.ColorDepth);
			if (settings.DitherPattern != null) material.SetTexture("_DitherPattern", settings.DitherPattern);
			material.SetInt("_DitherPatternScale", settings.DitherPatternScale);
			material.SetFloat("_DitherThreshold", settings.DitherThreshold);
			material.SetFloat("_DitherIntensity", settings.DitherIntensity);

			var renderer = renderingData.cameraData.renderer;
			CoreUtils.SetRenderTarget(cmd, cameraColorTarget);
			Blitter.BlitTexture(cmd, renderer.cameraColorTargetHandle, cameraColorTarget, material, 0);
			CoreUtils.SetRenderTarget(cmd, renderer.cameraColorTargetHandle);
			Blitter.BlitTexture(cmd, cameraColorTarget, renderer.cameraColorTargetHandle, material, 0);

			context.ExecuteCommandBuffer(cmd);
			cmd.Clear();
			CommandBufferPool.Release(cmd);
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
		material = new Material(shader);
		material.name = "Retro PostProcess Resolution, Color, Dither";
		renderPass = new RenderPass(material);
		renderPass.renderPassEvent = (RenderPassEvent)600;
	}

	protected override void Dispose(bool disposing)
	{
		CoreUtils.Destroy(material);
		base.Dispose(disposing);
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		if (!enabled) return;
		if (renderingData.cameraData.cameraType != CameraType.Game) return;
		renderer.EnqueuePass(renderPass);
	}

	public override void SetupRenderPasses(ScriptableRenderer renderer, in RenderingData renderingData)
	{
		if (renderingData.cameraData.cameraType != CameraType.Game) return;
		// Оригинал: renderPass.input = ScriptableRenderPassInput.Color (поле @200 = 4); в URP 2022.3 свойство input read-only — ConfigureTarget в OnCameraSetup задаёт цветневую цель пасса.
		renderPass.Setup(renderer.cameraColorTargetHandle, settings);
	}
}
