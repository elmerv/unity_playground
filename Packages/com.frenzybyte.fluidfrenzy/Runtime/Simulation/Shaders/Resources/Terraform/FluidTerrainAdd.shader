Shader "Hidden/FluidFrenzy/AddTerrain"
{
    Properties
    {
		_MainTex("Texture", 2D) = "black" {}
		_FluidHeightField("Texture", 2D) = "white" {}
    }
    SubShader
    {
		HLSLINCLUDE

		#include "Packages/com.frenzybyte.fluidfrenzy/Runtime/Simulation/Shaders/Resources/FluidSimulationCommon.hlsl"

		struct v2f
		{
			float2 uv : TEXCOORD0;
			float4 vertex : SV_POSITION;
		};

		sampler2D _MainTex;
		float _IncreaseStrength;
		float _IncreaseExponent;
		float4 _LayerMask;

		float4 _SplatmapMask;


		v2f vert(uint vid : SV_VertexID)
		{
			v2f o;
			o.vertex = GetQuadVertexPosition(vid);
			o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw - _BlitScaleBiasRt.xy * 0.5f;
		#if UNITY_UV_STARTS_AT_TOP
			o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
		#else
			o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
		#endif
			o.uv.xy = GetQuadTexCoord(vid) * 2 - 1;
			return o;
		}



		ENDHLSL
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {	
			Name "AddTerrainCircle"
			Blend One One
			ColorMask RGBA
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
			#pragma multi_compile ___ OPEN_BORDER

			float4 frag(v2f i) : SV_Target
			{
				float4 screenPos = i.vertex;
				float dist = length(i.uv.xy);
				float scale = pow(max(0, 1 - dist), _IncreaseExponent);
				scale = scale * _IncreaseStrength;

			//#if !OPEN_BORDER
			//	screenPos -= 0.5f;
			//	if (screenPos.x <= 1 || screenPos.x >= _FluidHeightField_TexelSize.z - 1 || screenPos.y <= 1 || screenPos.y >= _FluidHeightField_TexelSize.w - 1)
			//		scale = 0;
			//#endif
				return scale * _LayerMask;
			}

			ENDHLSL
        }

		Pass
		{
			Name "AddTerrainTexture"
			BlendOp Max
			ColorMask RG
			HLSLPROGRAM
			#pragma vertex vertTex
			#pragma fragment fragTex

			v2f vertTex(uint vid : SV_VertexID)
			{
				v2f o;
				o.vertex = GetQuadVertexPosition(vid);
				o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw - _BlitScaleBiasRt.xy * 0.5f; //Focus around the center of the volume
			#if UNITY_UV_STARTS_AT_TOP
				o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
			#else
				o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
				o.uv.y = 1-o.uv.y;
			#endif
				return o;
			}

			float4 fragTex(v2f i) : SV_Target
			{
				float mask = tex2D(_MainTex, i.uv.xy).r* _IncreaseStrength * _LayerMask.r;
				return mask.xxxx;
			}

			ENDHLSL
		}


		Pass
		{
			Name "MaxTerrainTexture"
			BlendOp Max
			ColorMask R
			HLSLPROGRAM
			#pragma vertex vertTex
			#pragma fragment fragTex

			v2f vertTex(uint vid : SV_VertexID)
			{
				v2f o;
				o.vertex = GetQuadVertexPosition(vid);
				o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw - _BlitScaleBiasRt.xy * 0.5f; //Focus around the center of the volume
			#if UNITY_UV_STARTS_AT_TOP
				o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
			#else
				o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
				o.uv.y = 1-o.uv.y;
			#endif
				return o;
			}

			float4 fragTex(v2f i) : SV_Target
			{
				return tex2D(_MainTex, i.uv.xy).rrrr * _IncreaseStrength * _IncreaseExponent;
			}

			ENDHLSL
		}

		Pass
		{
			Name "MaxTerrainTextureNoBlend"
			ColorMask RGBA
			HLSLPROGRAM
			#pragma vertex vertTex
			#pragma fragment fragTex

			v2f vertTex(uint vid : SV_VertexID)
			{
				v2f o;
				o.vertex = GetQuadVertexPosition(vid);
				o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw - _BlitScaleBiasRt.xy * 0.5f; //Focus around the center of the volume
			#if UNITY_UV_STARTS_AT_TOP
				o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
			#else
				o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
				o.uv.y = 1-o.uv.y;
			#endif
				return o;
			}

			float4 fragTex(v2f i) : SV_Target
			{
				float4 screenPos = i.vertex;
				float4 value = tex2D(_MainTex, i.uv.xy).rrrr * _IncreaseStrength * _IncreaseExponent;
				return max(tex2D(_TerrainHeightField, screenPos.xy * _TerrainHeightField_TexelSize.xy).rgba, float4(value.r, 0,0,0));
			}

			ENDHLSL
		}

		Pass
		{
			Name "AddSplatmapCircle"
			Blend One One
			ColorMask RGBA
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment fragSplatmap
			#pragma multi_compile ___ OPEN_BORDER


			float4 fragSplatmap(v2f i) : SV_Target
			{
				float4 screenPos = i.vertex;
				float dist = length(i.uv.xy);
				float scale = pow(max(0, 1 - dist), _IncreaseExponent);
				scale = scale * _IncreaseStrength;

			//#if !OPEN_BORDER
			//	screenPos -= 0.5f;
			//	if (screenPos.x <= 1 || screenPos.x >= _FluidHeightField_TexelSize.z - 1 || screenPos.y <= 1 || screenPos.y >= _FluidHeightField_TexelSize.w - 1)
			//		scale = 0;
			//#endif
				return scale * _SplatmapMask;
			}


			ENDHLSL
		}

		Pass
		{
			Name "SubSplatmapCircle"
			Blend One One
			BlendOp RevSub
			ColorMask RGBA
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment fragSplatmapSub
			#pragma multi_compile ___ OPEN_BORDER

			float4 fragSplatmapSub(v2f i) : SV_Target
			{
				float4 screenPos = i.vertex;
				float dist = length(i.uv.xy);
				float scale = pow(max(0, 1 - dist), _IncreaseExponent);
				scale = scale * _IncreaseStrength;

			//#if !OPEN_BORDER
			//	screenPos -= 0.5f;
			//	if (screenPos.x <= 1 || screenPos.x >= _FluidHeightField_TexelSize.z - 1 || screenPos.y <= 1 || screenPos.y >= _FluidHeightField_TexelSize.w - 1)
			//		scale = 0;
			//#endif
				return scale * (1 - _SplatmapMask);
			}

			ENDHLSL
		}		
		
		Pass
		{
			Name "AddTerrainDynamic"
			ColorMask RGBA
			HLSLPROGRAM
			#pragma vertex vertTex
			#pragma fragment fragAddDynamic

			v2f vertTex(uint vid : SV_VertexID)
			{
				v2f o;
				o.vertex = GetQuadVertexPosition(vid);
				o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw;
			#if UNITY_UV_STARTS_AT_TOP
				o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
			#else
				o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
				o.uv.xy = GetQuadTexCoord(vid);
				o.uv.y = 1-o.uv.y;
			#endif
				return o;
			}

			float4 fragAddDynamic(v2f i) : SV_Target
			{
				return tex2D(_TerrainHeightField, i.uv.xy).rgba + tex2D(_MainTex, i.uv.xy).rgba;
			}

			ENDHLSL
		}
    }
}
