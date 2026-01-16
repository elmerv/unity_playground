Shader "Hidden/FluidFrenzy/ProceduralObstacle"
{

    SubShader
    {
		HLSLINCLUDE

		#include "Packages/com.frenzybyte.fluidfrenzy/Runtime/Simulation/Shaders/Resources/FluidSimulationCommon.hlsl"

		struct v2f
		{
			float2 uv : TEXCOORD0;
			float2 worldPos : TEXCOORD1;
			float4 vertex : SV_POSITION;
		};

		#define SHAPE_SPHERE 0
		#define SHAPE_CUBE 1
		#define SHAPE_CYLINDER 2

		float3 _Center;
		float3 _Size;
		float2 _Dimensions;
		float2 _TexelSize;
		float4x4 _Transform;

		v2f vert(uint vid : SV_VertexID)
		{
			v2f o;
			o.vertex = GetQuadVertexPosition(vid);
			o.vertex.xy = o.vertex.xy * _BlitScaleBiasRt.xy  - _BlitScaleBiasRt.xy * 0.5f;
			o.vertex.xy =  float4(o.vertex.x,0,o.vertex.y,1).xz + _BlitScaleBiasRt.zw;
			o.worldPos.xy = (o.vertex.xy * 2 - 1) ;


		#if UNITY_UV_STARTS_AT_TOP
			o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
		#else
			o.vertex.xy = o.vertex.xy * float2(2.0f, 2.0f) + float2(-1.0f, -1.0f); //convert to -1..1
		#endif
			o.uv.xy = GetQuadTexCoord(vid) * 2 - 1;
			return o;
		}

		float sphIntersect(float3 ro, float3 rd, float3 position, float radius)
		{
			float3 oc = ro - position.xyz;
			float b = dot( oc, rd );
			float c = dot( oc, oc ) - radius*radius;
			float h = b*b - c;
			if( h<0.0 ) return 0;
			h = sqrt( h );
			return -b - h;
		}

		float boxIntersection( in float3 ro, in float3 rd, float3 position, float3 size ) 
		{
			ro =  mul(_Transform,float4(ro - position,1)).xyz;
			rd =  mul(_Transform,float4(rd,0)).xyz;

			if(!any(rd.x)) rd.x = 0.00001f;
			if(!any(rd.y)) rd.y = 0.00001f;
			if(!any(rd.z)) rd.z = 0.00001f;
			rd = normalize(rd);
			
			float3 m = 1.0/rd; // can precompute if traversing a set of aligned boxes
			float3 n = m*(ro);   // can precompute if traversing a set of aligned boxes
			float3 k = abs(m)*size;
			float3 t1 = -n - k;
			float3 t2 = -n + k;
			float tN = max( max( t1.x, t1.y ), t1.z );
			float tF = min( min( t2.x, t2.y ), t2.z );
			if( tN>tF || tF<0.0) return -1; // no intersection
			return ( tN );
		}

		float cylIntersect( in float3 ro, in float3 rd, in float3 position, float size, float radius )
		{
			float3 a = position - mul(_Transform,float4(0,0,1,0)).xyz * size;
			float3 b = position + mul(_Transform,float4(0,0,1,0)).xyz * size;
			float3  ba = b  - a;
			float3  oc = (ro ) - a;
			float baba = dot(ba,ba);
			float bard = dot(ba,rd);
			float baoc = dot(ba,oc);
			float k2 = baba            - bard*bard;
			float k1 = baba*dot(oc,rd) - baoc*bard;
			float k0 = baba*dot(oc,oc) - baoc*baoc - radius*radius*baba;
			float h = k1*k1 - k2*k0;
			if( h<0.0 ) return (-1.0);//no intersection
			h = sqrt(h);
			float t = (-k1-h)/k2;
			// body
			float y = baoc + t*bard;
			if( y>0.0 && y<baba ) return t;
			// caps
			t = ( ((y<0.0) ? 0.0 : baba) - baoc)/bard;
			if( abs(k1+k2*t)<h )
			{
				return t;
			}
			return (-1.0);//no intersection
		}


		float4 frag(v2f i, int shape)
		{
			const float offset = 1000;
			float4 screenPos = i.vertex;


			float h = 0;

			int samples = 0;
			for(int y = -2; y <=2; y++)
			{
				for(int x = -2; x <=2; x++)
				{
					float2 posOffset = _TexelSize * float2(x,y);

					float3 rayOrigin = float3((i.worldPos.x + posOffset.x) * _Dimensions.x,offset,(i.worldPos.y + posOffset.y) * _Dimensions.y);
					float t = 0;
					if(shape == SHAPE_SPHERE)
					{
						t = sphIntersect(rayOrigin, float3(0,-1,0), _Center, _Size.x);
					}
					else if(shape == SHAPE_CUBE)
					{
						t = boxIntersection(rayOrigin, float3(0,-1,0), _Center, _Size);
					}
					else if(shape == SHAPE_CYLINDER)
					{
						t = cylIntersect(rayOrigin, float3(0,-1,0), _Center, _Size.y, _Size.x);
					}
					h += max(0,t > 0 ? offset - t : 0);
					samples++;
				}
			}

			h /= samples;
			return h;
		}

		ENDHLSL
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {	
			Name "Circle"
			ColorMask R
			BlendOp Max
			ColorMask RGBA
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

			float4 frag(v2f i) : SV_Target
			{
				return frag(i, SHAPE_SPHERE);
			}

			ENDHLSL
        }
        Pass
        {	
			Name "Box"
			ColorMask R
			BlendOp Max
			ColorMask RGBA
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

			float4 frag(v2f i) : SV_Target
			{
				return frag(i, SHAPE_CUBE);
			}

			ENDHLSL
        }
        Pass
        {	
			Name "Cylinder"
			ColorMask R
			BlendOp Max
			ColorMask RGBA
			HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

			float4 frag(v2f i) : SV_Target
			{
				return frag(i, SHAPE_CYLINDER);
			}

			ENDHLSL
        }
    }
}
