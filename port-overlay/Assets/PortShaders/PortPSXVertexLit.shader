Shader "PortPSX/VertexLit"
{
	Properties
	{
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Color ("TexColor", Vector) = (1,1,1,1)
		_NoFog ("No Fog", Float) = 0
		_Unlit ("Unlit", Float) = 0
		_Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
		_AffineStrength ("AffineStrength", Float) = 5
		_VertexWobble ("VertexWobble", Float) = 1
		[Toggle(_ALPHATEST_ON)] _AlphaClip ("Alpha Clip", Float) = 0
	}
	SubShader
	{
		Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }
		Pass
		{
			Name "PSXForward"
			Tags { "LightMode"="UniversalForward" }
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature _ALPHATEST_ON
			#pragma multi_compile_fog
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX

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
			float _NoFog;
			float _Unlit;
			CBUFFER_END

			struct Attributes
			{
				float4 positionOS : POSITION;
				float2 uv : TEXCOORD0;
				float3 normalOS : NORMAL;
			};

			struct Varyings
			{
				float4 pos : SV_POSITION;
				// Affine UV трюк: uv*w и w интерполируются перспективно, деление в фрагменте
				// даёт экранно-линейную (без перспективной коррекции) координату — PSX affine.
				float2 uvw : TEXCOORD0;
				float w : TEXCOORD1;
				float3 color : COLOR;
				float2 uvP : TEXCOORD2;
				float fog : TEXCOORD3;
			};

			Varyings vert(Attributes input)
			{
				Varyings output;
				VertexPositionInputs posInputs = GetVertexPositionInputs(input.positionOS.xyz);
				float4 pos = posInputs.positionCS;

				// Batch21: vertex snap выключен по требованию владельца (текстуры плыли).
				output.pos = pos;
				float2 uv = input.uv * _MainTex_ST.xy + _MainTex_ST.zw;
				output.uvw = uv * pos.w;
				output.w = pos.w;
				output.uvP = uv;
				output.fog = ComputeFogFactor(pos.z);

				// Вершинное освещение: главный свет + SH-амбиент (как psx vertexlit оригинала).
				float3 normalWS = TransformObjectToWorldNormal(input.normalOS);
				Light mainLight = GetMainLight();
				float ndl = saturate(dot(normalWS, mainLight.direction));
				output.color = mainLight.color * ndl + SampleSH(normalWS);
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				output.color += VertexLighting(posInputs.positionWS, normalWS);
			#endif
				if (_Unlit > 0.5) output.color = 1;
				return output;
			}

			half4 frag(Varyings input) : SV_Target
			{
				// _AffineStrength в оригинале — проценты подмешивания affine (15 у большинства).
				// Batch21: affine выключен по требованию владельца — всегда перспективный UV.
				float2 uv = input.uvP;
				half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);

			#ifdef _ALPHATEST_ON
				clip(tex.a * _Color.a - _Cutoff);
			#endif

				half3 col = tex.rgb * _Color.rgb * input.color;
				if (_NoFog < 0.5) col = MixFog(col, input.fog);
				return half4(col, tex.a * _Color.a);
			}
			ENDHLSL
		}
	}
}
