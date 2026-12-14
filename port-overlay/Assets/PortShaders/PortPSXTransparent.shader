Shader "PortPSX/Transparent"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Color ("TexColor", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
		_AffineStrength ("AffineStrength", Float) = 5
		_VertexWobble ("VertexWobble", Float) = 1
		[Toggle(_ALPHATEST_ON)] _AlphaClip ("Alpha Clip", Float) = 0
	}
	SubShader
	{
		Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
		Blend SrcAlpha OneMinusSrcAlpha
		ZWrite Off
		Pass
		{
			Name "PSXTransparent"
			Tags { "LightMode"="UniversalForward" }
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#pragma shader_feature _ALPHATEST_ON

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			TEXTURE2D(_MainTex);
			SAMPLER(sampler_MainTex);

			CBUFFER_START(UnityPerMaterial)
			float4 _MainTex_ST;
			float4 _Color;
			float _Cutoff;
			float _AffineStrength;
			float _VertexWobble;
			float _AlphaClip;
			CBUFFER_END

			float4 unity_FogColor;
			float unity_FogDensity;

			struct Attributes
			{
				float4 positionOS : POSITION;
				float2 uv : TEXCOORD0;
				float3 normalOS : NORMAL;
			};

			struct Varyings
			{
				float4 pos : SV_POSITION;
				noperspective float2 uv : TEXCOORD0;
				float3 color : COLOR;
				float fogFactor : TEXCOORD1;
			};

			Varyings vert(Attributes input)
			{
				Varyings output;
				VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
				float4 pos = posInputs.positionCS;
				if (_VertexWobble > 0.001)
				{
					float snapRes = 140.0 * _VertexWobble;
					pos.xy = floor(pos.xy * snapRes) / snapRes;
				}
				output.pos = pos;
				output.uv = input.uv * _MainTex_ST.xy + _MainTex_ST.zw;

				float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
				Light mainLight = GetMainLight();
				float ndl = saturate(dot(normalWS, mainLight.direction));
				output.color = mainLight.color * ndl + SampleSH(normalWS);

				float viewDepth = -posInputs.positionVS.z;
				float fogFactor = 0.0;
				if (unity_FogDensity > 0.0001)
				{
					float d2 = unity_FogDensity * viewDepth;
					fogFactor = 1.0 - exp(-d2 * d2);
				}
				output.fogFactor = fogFactor;
				return output;
			}

			half4 frag(Varyings input) : SV_Target
			{
				half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);

			#ifdef _ALPHATEST_ON
				clip(tex.a * _Color.a - _Cutoff);
			#endif

				half3 col = tex.rgb * _Color.rgb * input.color;
				col = lerp(col, unity_FogColor.rgb, saturate(input.fogFactor));
				return half4(col, tex.a * _Color.a);
			}
			ENDHLSL
		}
	}
}
