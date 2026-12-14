Shader "PortPSX/VertexLit"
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
		Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Opaque" }
		Pass
		{
			Name "PSXForward"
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

			// Туман URP выставляет unity_FogColor/unity_FogDensity глобально (Fog.SetupFog).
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

				// PSX vertex snapping: квантование в клип-пространстве.
				if (_VertexWobble > 0.001)
				{
					float snapRes = 140.0 * _VertexWobble;
					pos.xy = floor(pos.xy * snapRes) / snapRes;
				}
				output.pos = pos;
				output.uv = input.uv * _MainTex_ST.xy + _MainTex_ST.zw;

				// Вершинное освещение: главный свет + SH-амбиент (как psx vertexlit оригинала).
				float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
				Light mainLight = GetMainLight();
				float ndl = saturate(dot(normalWS, mainLight.direction));
				float3 lightCol = mainLight.color * ndl + SampleSH(normalWS);
				output.color = lightCol;

				// Туман по глубине вида (экспоненциальный, как в URP).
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
				half3 col = tex.rgb * _Color.rgb * input.color;

			#ifdef _ALPHATEST_ON
				clip(tex.a * _Color.a - _Cutoff);
			#endif

				col = lerp(col, unity_FogColor.rgb, saturate(input.fogFactor));
				return half4(col, tex.a * _Color.a);
			}
			ENDHLSL
		}
	}
}
