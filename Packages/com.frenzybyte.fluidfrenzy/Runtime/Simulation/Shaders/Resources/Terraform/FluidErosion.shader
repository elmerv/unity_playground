Shader "Hidden/FluidFrenzy/Erosion"
{
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

		HLSLINCLUDE
		#include  "Packages/com.frenzybyte.fluidfrenzy/Runtime/Simulation/Shaders/Resources/FluidSimulationCommon.hlsl"

		struct v2f
		{
			float4 uv : TEXCOORD0;
			float4 vertex : SV_POSITION;
		};

		v2f vert(uint vid : SV_VertexID)
		{
			v2f o;
			o.vertex = GetQuadVertexPosition(vid) * float4(_BlitScaleBiasRt.x, _BlitScaleBiasRt.y, 1, 1) + float4(_BlitScaleBiasRt.z, _BlitScaleBiasRt.w, 0, 0);
			o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
			o.uv.xy = GetQuadTexCoord(vid) * _BlitScaleBias.xy + _BlitScaleBias.zw;
			o.uv.zw = GetQuadTexCoord(vid);
			return o;
		}

		ENDHLSL

		Pass
		{
			Name "MaxSlippage"
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float _MaxHeightDif;
			float _SlopeSmoothness;

			float4 frag(v2f i) : SV_Target
			{
				float terrainHeight = dot(tex2D(_TerrainHeightField, i.uv).xy, (1.0f).xx);
				float4 terrainDataLeft, terrainDataRight, terrainDataTop, terrainDataBottom;
				GetNeighbourData(_TerrainHeightField, _TerrainHeightField_TexelSize, i.uv, terrainDataLeft, terrainDataRight, terrainDataTop, terrainDataBottom);

				float terrainLeft = dot(terrainDataLeft.xy, (1.0f).xx);
				float terrainRight = dot(terrainDataRight.xy, (1.0f).xx);
				float terrainTop = dot(terrainDataTop.xy, (1.0f).xx);
				float terrainBottom = dot(terrainDataBottom.xy, (1.0f).xx);

				float4 totalHeight;
				totalHeight.x = terrainLeft.x;
				totalHeight.y = terrainRight.x;
				totalHeight.z = terrainTop.x;
				totalHeight.w = terrainBottom.x;

				float averageHeight = dot(totalHeight,(1.0f).xxxx) * 0.25f;
				float avgDif = (averageHeight)  - terrainHeight;

				avgDif = _SlopeSmoothness * max(abs(avgDif), 0);
				return max(_MaxHeightDif - avgDif, 0);;
			}
			ENDHLSL
		}

		Pass
		{
			Name "ErosionOutflow"
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			sampler2D _MaxHeightField;

			float _ErosionOutflowRate;

			float4 frag(v2f i) : SV_Target
			{
				float4 terrainSample = tex2D(_TerrainHeightField, i.uv);
				float terrainHeight = dot(terrainSample.xy, (1.0f).xx);
				float4 terrainDataLeft, terrainDataRight, terrainDataTop, terrainDataBottom;
				GetNeighbourData(_TerrainHeightField, _TerrainHeightField_TexelSize, i.uv, terrainDataLeft, terrainDataRight, terrainDataTop, terrainDataBottom);

				float terrainLeft = dot(terrainDataLeft.xy, (1.0f).xx);
				float terrainRight = dot(terrainDataRight.xy, (1.0f).xx);
				float terrainTop = dot(terrainDataTop.xy, (1.0f).xx);
				float terrainBottom = dot(terrainDataBottom.xy, (1.0f).xx);

				float maxHeight = tex2D(_MaxHeightField, i.uv).x;
				float4 maxHeightLeft, maxHeightRight, maxHeightTop, maxHeightBottom;
				GetNeighbourData(_MaxHeightField, _TerrainHeightField_TexelSize, i.uv, maxHeightLeft, maxHeightRight, maxHeightTop, maxHeightBottom);

				float4 newFlow;
				newFlow.x = terrainHeight - terrainLeft - (maxHeightLeft.r + maxHeight) * 0.5;
				newFlow.y = terrainHeight - terrainRight - (maxHeightRight.r + maxHeight) * 0.5;
				newFlow.z = terrainHeight - terrainTop - (maxHeightTop.r + maxHeight) * 0.5;
				newFlow.w = terrainHeight - terrainBottom - (maxHeightBottom.r + maxHeight) * 0.5;

				newFlow = max(float4(0,0,0,0), newFlow) * _ErosionOutflowRate;

				float outFactor = ((newFlow.x + newFlow.y + newFlow.z + newFlow.w) * _FluidSimDeltaTime)  ;
				outFactor = min(terrainSample.y / outFactor, 1);
				outFactor = max(0, outFactor);
				newFlow *= outFactor;
				
				return newFlow;
			}
			ENDHLSL
		}


		Pass
		{
			Name "ErosionApply"
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4 frag(v2f i) : SV_Target
			{
				float4 terrainHeight = tex2D(_TerrainHeightField, i.uv);

				float4 flowC = tex2D(_OutflowField, i.uv);
				float4 flowL, flowR, flowT, flowB;
				GetNeighbourData(_OutflowField, _OutflowField_TexelSize, i.uv, flowL, flowR, flowT, flowB);

				float v = _FluidSimDeltaTime * ((flowL.y + flowR.x + flowT.w + flowB.z) - (flowC.x + flowC.y + flowC.z + flowC.w));
				return float4(terrainHeight.x, terrainHeight.y + v,0,0);
			}
			ENDHLSL
		}


		Pass
		{
			Name "Sediment"
			HLSLPROGRAM
			#pragma vertex vert_velocity
			#pragma fragment frag


			struct v2f_advection
			{
				float4 uv01 : TEXCOORD0;
				float4 vertex : SV_POSITION;
			};

			float4 _VelocityBlitScaleBias;


			v2f_advection vert_velocity(uint vid : SV_VertexID)
			{
				v2f_advection o;
				o.vertex = GetQuadVertexPosition(vid);
				o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
				float2 uv = GetQuadTexCoord(vid);
				o.uv01.xy = uv;
				o.uv01.zw = uv * _VelocityBlitScaleBias.xy + _VelocityBlitScaleBias.zw;
				return o;
			}

			struct fragout
			{
				float4 terrain : SV_Target0;
				float4 sediment : SV_Target1;
			};

			sampler2D _SedimentField;
			float _SedimentMax;
			float _DissolveRate;
			float _DepositRate;
			float _MinTiltAngle;
			float _TexelWorldSize;

			float GetTiltAngle(float2 uv)
			{
				float texelwss = _TexelWorldSize.x;
				float2 du = float2(_TerrainHeightField_TexelSize.x, 0);
				float2 dv = float2(0, _TerrainHeightField_TexelSize.y);

				float state_l = dot(tex2Dlod(_TerrainHeightField, float4(uv.xy + du, 0, 0)).xy, (1.0f).xx);
				float state_r = dot(tex2Dlod(_TerrainHeightField, float4(uv.xy - du, 0, 0)).xy, (1.0f).xx);
				float state_t = dot(tex2Dlod(_TerrainHeightField, float4(uv.xy + dv, 0, 0)).xy, (1.0f).xx);
				float state_b = dot(tex2Dlod(_TerrainHeightField, float4(uv.xy - dv, 0, 0)).xy, (1.0f).xx);

				float dhdu = ((state_r)-(state_l));
				float dhdv = ((state_b)-(state_t));
				float3 normal = normalize(float3(dhdu, texelwss.x, dhdv));
				return abs(sin(acos(dot(normal, float3(0, 1, 0)))));
			}

			fragout frag(v2f_advection i)
			{
				float tiltAngle = GetTiltAngle(i.uv01.xy);
				tiltAngle = (tiltAngle < _MinTiltAngle) ? _MinTiltAngle : tiltAngle;

				float4 terrain = max(0,tex2D(_TerrainHeightField, i.uv01.xy));
				float4 fluid = tex2D(_FluidHeightField, i.uv01.xy);
				float sediment = tex2D(_SedimentField, i.uv01.xy).x;

				float velocity = length(tex2D(_VelocityField, i.uv01.zw).xy) / max(fluid.x, 1) * (1-any(fluid.y));

				float maxSediment = _SedimentMax * tiltAngle * velocity ;

				float terrainDif = 0.0f;
				float totalSedimentDif = 0.0;

				if (sediment > maxSediment)
				{
					float sedimentDiff = _DepositRate * (sediment - maxSediment);
					totalSedimentDif -= sedimentDiff;
					terrainDif = sedimentDiff;
				}
				else
				{
					float sedimentDiff = _DissolveRate * (maxSediment - sediment);
					sedimentDiff = min(terrain.y, sedimentDiff);
					totalSedimentDif = sedimentDiff;
					terrainDif = -sedimentDiff;
				}

				fragout o;

				o.terrain = float4(terrain.x, terrain.y + terrainDif,0,0);
				o.sediment = float4(sediment + totalSedimentDif, 0,0,0);


				return o;
			}
			ENDHLSL
		}


		Pass
		{
			Name "AdvectSediment"
			HLSLPROGRAM
			#pragma vertex vert_velocity
			#pragma fragment frag

			#include "Packages/com.frenzybyte.fluidfrenzy/Runtime/Simulation/Shaders/Resources/FluidSimulationCommon.hlsl"

			struct v2f_advection
			{
				float4 uv01 : TEXCOORD0;
				float4 vertex : SV_POSITION;
			};

			sampler2D _SedimentField;
			float4 _VelocityBlitScaleBias;


			v2f_advection vert_velocity(uint vid : SV_VertexID)
			{
				v2f_advection o;
				o.vertex = GetQuadVertexPosition(vid);
				o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
				float2 uv = GetQuadTexCoord(vid);
				o.uv01.xy = uv;
				o.uv01.zw = uv * _VelocityBlitScaleBias.xy + _VelocityBlitScaleBias.zw;
				return o;
			}

			CBUFFER_START(Advect)
			float _AdvectScale;
			CBUFFER_END

			float4 frag(v2f_advection i) : SV_Target
			{
				float4 fluid = tex2D(_FluidHeightField, i.uv01.xy);
				float4 vel = tex2D(_VelocityField, i.uv01.zw) / max(fluid.x, 1);;
				float2 pos = i.uv01.xy - (vel.xy * _AdvectScale * _VelocityDeltaTime );
				return tex2D(_SedimentField, pos);
			}
			ENDHLSL
		}

		Pass
		{
			Name "CopyTerrain"
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment fragTerrain

			float4 fragTerrain(v2f i) : SV_Target
			{
				float4 terrain = tex2D(_TerrainHeightField, i.uv.xy);
				return terrain;
			}
			ENDHLSL
		}

		Pass
		{
			Name "CombineTerrain"
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment fragTerrain

			sampler2D _Obstacles;

			float4 fragTerrain(v2f i) : SV_Target
			{
				float terrain = dot(tex2D(_TerrainHeightField, i.uv.xy).xy, (1.0f).xx);
				float obstacles = tex2D(_Obstacles, i.uv.xy).x;
				terrain = max(terrain, obstacles);
				return terrain.xxxx;
			}
			ENDHLSL
		}
    }
}
