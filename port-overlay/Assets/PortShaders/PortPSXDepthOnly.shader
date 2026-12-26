// Маска глубины (psx/transparent-depthonly): пишет только depth, чтобы призраки не просвечивали сами сквозь себя.
Shader "PortPSX/DepthOnly"
{
	SubShader
	{
		Tags { "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-1" }
		ColorMask 0
		ZWrite On
		Pass
		{
			Tags { "LightMode"="SRPDefaultUnlit" }
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			float4 vert(float4 positionOS : POSITION) : SV_POSITION { return TransformObjectToHClip(positionOS.xyz); }
			half4 frag() : SV_Target { return 0; }
			ENDHLSL
		}
	}
}
