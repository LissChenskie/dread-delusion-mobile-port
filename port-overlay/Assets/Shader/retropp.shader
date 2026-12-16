Shader "retropp"
{
	Properties
	{
		_BlitTexture ("Texture", 2D) = "white" {}
		_PixelScale ("Pixel Scale", Int) = 1
		_FixedVerticalResolution ("Fixed Vertical Resolution", Int) = 240
		_SourceRenderWidth ("Source Render Width", Float) = 0
		_SourceRenderHeight ("Source Render Height", Float) = 0
		_ColorDepth ("Color Depth", Range(0, 1)) = 1
		_DitherPattern ("Dither Pattern", 2D) = "white" {}
		_DitherPatternScale ("Dither Pattern Scale", Int) = 1
		_DitherThreshold ("Dither Threshold", Range(0, 1)) = 0.5
		_DitherIntensity ("Dither Intensity", Range(0, 1)) = 0.5
	}

	SubShader
	{
		Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
		LOD 100
		ZTest Always
		ZWrite Off
		Cull Off

		Pass
		{
			Name "RetroPostProcess"

			HLSLPROGRAM
			#pragma vertex Vert
			#pragma fragment Frag

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			struct Attributes
			{
				uint vertexID : SV_VertexID;
			};

			struct Varyings
			{
				float4 positionCS : SV_POSITION;
				float2 uv : TEXCOORD0;
			};

			TEXTURE2D_X(_BlitTexture);
			SAMPLER(sampler_LinearClamp);
			TEXTURE2D(_DitherPattern);
			SAMPLER(sampler_DitherPattern);

			int _PixelScale;
			int _FixedVerticalResolution;
			float _SourceRenderWidth;
			float _SourceRenderHeight;
			float _ColorDepth;
			int _DitherPatternScale;
			float _DitherThreshold;
			float _DitherIntensity;

			Varyings Vert(Attributes input)
			{
				Varyings output;
				float4 pos = float4(0.0, 0.0, 0.0, 1.0);
				output.uv = float2(0.0, 0.0);
				if (input.vertexID == 0)
				{
					output.uv = float2(0.0, 0.0);
					pos = float4(-1.0, -1.0, 0.0, 1.0);
				}
				else if (input.vertexID == 1)
				{
					output.uv = float2(2.0, 0.0);
					pos = float4(3.0, -1.0, 0.0, 1.0);
				}
				else
				{
					output.uv = float2(0.0, 2.0);
					pos = float4(-1.0, 3.0, 0.0, 1.0);
				}
				output.positionCS = pos;
				return output;
			}

			float4 Frag(Varyings input) : SV_Target
			{
				float2 sourceSize = float2(max(_SourceRenderWidth, 1.0), max(_SourceRenderHeight, 1.0));
				float scale;
				if (_PixelScale < 0)
				{
					scale = sourceSize.y / max(float(_FixedVerticalResolution), 1.0);
				}
				else
				{
					scale = float(max(_PixelScale, 1));
				}
				float2 pixelRes = max(sourceSize / max(scale, 1.0), float2(1.0, 1.0));
				float2 pixelUV = (floor(input.uv * pixelRes) + 0.5) / pixelRes;
				float4 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, pixelUV);

				float levels = max(1.0, _ColorDepth * 32.0);
				col.rgb = floor(col.rgb * levels + 0.5) / levels;

				if (_DitherIntensity > 0.0)
				{
					float2 ditherUV = input.uv * sourceSize / max(float(_DitherPatternScale), 1.0);
					float dither = SAMPLE_TEXTURE2D(_DitherPattern, sampler_DitherPattern, ditherUV).r;
					float lum = dot(col.rgb, float3(0.2126, 0.7152, 0.0722));
					float factor = 1.0;
					if (lum < _DitherThreshold)
					{
						factor = 1.0 - _DitherIntensity * (1.0 - dither) * _DitherThreshold;
					}
					col.rgb *= factor;
				}

				return col;
			}
			ENDHLSL
		}
	}
}
