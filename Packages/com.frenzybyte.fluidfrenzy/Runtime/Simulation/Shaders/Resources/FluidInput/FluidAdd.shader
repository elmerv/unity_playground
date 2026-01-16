Shader "Hidden/FluidFrenzy/AddFluid"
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

		float DistanceCircle(float2 uv)
		{
			return length(uv.xy);
		}

		float DistanceBox(float2 uv)
		{
			return max(abs(uv.x), abs(uv.y));
		}

		float4 CalculateStrength(float dist, float2 screenPos)
		{
		#if !OPEN_BORDER
			screenPos -= 0.5f;
			if (screenPos.x <= 1 || screenPos.x >= _FluidHeightField_TexelSize.z - 1 || screenPos.y <= 1 || screenPos.y >= _FluidHeightField_TexelSize.w - 1)
				return 0;
		#endif
			return pow(max(0, 1 - dist), _IncreaseExponent) * _IncreaseStrength * _LayerMask;
		}

		void DiscardBoundary(float2 screenPos)
		{
		#if !OPEN_BORDER
			screenPos -= 0.5f;
			if (screenPos.x <= 1 || screenPos.x >= _FluidHeightField_TexelSize.z - 1 || screenPos.y <= 1 || screenPos.y >= _FluidHeightField_TexelSize.w - 1)
				discard;
		#endif
		}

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

		float4 fragCircleAdd(v2f i) : SV_Target
		{
			float4 screenPos = i.vertex;
			float dist = DistanceCircle(i.uv.xy);
			float4 scale = CalculateStrength(dist, screenPos.xy);

			return scale;
		}	
		
		float4 fragSquareAdd(v2f i) : SV_Target
		{
			float4 screenPos = i.vertex;
			float dist = DistanceBox(i.uv.xy);
			float4 scale = CalculateStrength(dist, screenPos.xy);

			return scale;
		}	
		
		float4 fragCircleSetHeight(v2f i) : SV_Target
		{
			float4 screenPos = i.vertex;
			DiscardBoundary(screenPos.xy);

			float dist = DistanceCircle(i.uv.xy);
			clip(1 - dist);

			float4 terrainHeight = SampleTerrainHeight(screenPos.xy * _FluidHeightField_TexelSize.xy);
			return max((_IncreaseStrength * _LayerMask) - terrainHeight.xxxx, 0);
		}

		float4 fragSquareSetHeight(v2f i) : SV_Target
		{
			float4 screenPos = i.vertex;
			DiscardBoundary(screenPos.xy);

			float dist = DistanceBox(i.uv.xy);
			clip(1 - dist);

			float4 terrainHeight = SampleTerrainHeight(screenPos.xy * _FluidHeightField_TexelSize.xy);
			return max((_IncreaseStrength * _LayerMask) - terrainHeight.xxxx, 0);
		}

		float4 fragCircleSetDepth(v2f i) : SV_Target
		{
			float4 screenPos = i.vertex;
			DiscardBoundary(screenPos.xy);

			float dist = DistanceCircle(i.uv.xy);
			clip(1 - dist);

			return max((_IncreaseStrength * _LayerMask), 0);
		}

		float4 fragSquareSetDepth(v2f i) : SV_Target
		{
			float4 screenPos = i.vertex;
			DiscardBoundary(screenPos.xy);

			float dist = DistanceBox(i.uv.xy);
			clip(1 - dist);

			return max((_IncreaseStrength * _LayerMask), 0);
		}


		v2f vertTex(uint vid : SV_VertexID)
		{
			v2f o;
			o.vertex = GetQuadVertexPosition(vid);
			o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw - _BlitScaleBiasRt.xy * 0.5f; //Focus around the center of the volume
		#if UNITY_UV_STARTS_AT_TOP
			o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
		#else
			o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
		#endif
			o.uv.xy = GetQuadTexCoord(vid);
			return o;
		}

		v2f vertTexNoFlip(uint vid : SV_VertexID)
		{
			v2f o;
			o.vertex = GetQuadVertexPosition(vid);
			o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy + _BlitScaleBiasRt.zw - _BlitScaleBiasRt.xy * 0.5f; //Focus around the center of the volume
			o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
			o.uv.xy = GetQuadTexCoord(vid);
			return o;
		}

		float4 fragTex(v2f i) : SV_Target
		{
			return tex2D(_MainTex, i.uv.xy).rrrr * _IncreaseStrength * _LayerMask;
		}

		float4 fragTexStatic(v2f i) : SV_Target
		{
			return tex2D(_FluidHeightField, i.uv.xy).rgba + tex2D(_MainTex, i.uv.xy).rgba * _FluidSimDeltaTime;
		}

		float4 fragTexDynamic(v2f i) : SV_Target
		{
			return tex2D(_FluidHeightField, i.uv.xy).rgba + tex2D(_MainTex, i.uv.xy).rgba;
		}

		ENDHLSL
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {	
			Name "AddFluidCircle"
			Blend One One
			ColorMask RG
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleAdd
			#pragma multi_compile ___ OPEN_BORDER
			ENDHLSL
        }        
		
		Pass
        {	
			Name "AddFluidSquare"
			Blend One One
			ColorMask RG
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareAdd
			#pragma multi_compile ___ OPEN_BORDER
			ENDHLSL
        }

		Pass
		{
			Name "AddFluidTexture"
			Blend One One
			ColorMask RG
			HLSLPROGRAM
			#pragma vertex vertTex
			#pragma fragment fragTex
			ENDHLSL
		}

		Pass
		{
			Name "AddFluidTextureStatic"
			//Blend One One
			ColorMask RG
			HLSLPROGRAM
			#pragma vertex vertTex
			#pragma fragment fragTexStatic
			ENDHLSL
		}

		Pass
		{
			Name "AddFluidTextureDynamic"
			ColorMask RG
			HLSLPROGRAM
			#pragma vertex vertTexNoFlip
			#pragma fragment fragTexDynamic
			ENDHLSL
		}


		Pass
        {	
			Name "SetFluidHeightCircle_Layer0"
			Blend One Zero
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidHeightCircle_Layer1"
			Blend One Zero
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidHeightSquare_Layer0"
			Blend One Zero
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidHeightSquare_Layer1"
			Blend One Zero
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidDepthCircle_Layer0"
			Blend One Zero
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidDepthCircle_Layer1"
			Blend One Zero
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidDepthSquare_Layer0"
			Blend One Zero
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "SetFluidDepthSquare_Layer1"
			Blend One Zero
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		// Min

		Pass
        {	
			Name "MinFluidHeightCircle_Layer0"
			BlendOp Min
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MinFluidHeightCircle_Layer1"
			BlendOp Min
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "MinFluidHeightSquare_Layer0"
			BlendOp Min
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MinFluidHeightSquare_Layer1"
			BlendOp Min
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "MinFluidDepthCircle_Layer0"
			BlendOp Min
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MinFluidDepthCircle_Layer1"
			BlendOp Min
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "MinFluidDepthSquare_Layer0"
			BlendOp Min
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MinFluidDepthSquare_Layer1"
			BlendOp Min
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		// max

		Pass
        {	
			Name "MaxFluidHeightCircle_Layer0"
			BlendOp Max
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MaxFluidHeightCircle_Layer1"
			BlendOp Max
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "MaxFluidHeightSquare_Layer0"
			BlendOp Max
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MaxFluidHeightSquare_Layer1"
			BlendOp Max
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetHeight
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "MaxFluidDepthCircle_Layer0"
			BlendOp Max
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MaxFluidDepthCircle_Layer1"
			BlendOp Max
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragCircleSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }

		Pass
        {	
			Name "MaxFluidDepthSquare_Layer0"
			BlendOp Max
			ColorMask R
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
		Pass
        {	
			Name "MaxFluidDepthSquare_Layer1"
			BlendOp Max
			ColorMask G
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment fragSquareSetDepth
			#pragma multi_compile ___ OPEN_BORDER
			#pragma multi_compile ___ _FLUID_UNITY_TERRAIN
			ENDHLSL
        }
    }
}
