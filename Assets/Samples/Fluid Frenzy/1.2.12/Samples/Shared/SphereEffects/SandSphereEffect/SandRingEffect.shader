Shader "FluidFrenzy/Samples/SandRingEffect"
{
	Properties
	{
		_Color("Color", Color) = (1,1,1,1)
		_Color2("Color2", Color) = (1,1,1,1)
		_MainTex("Texture", 2D) = "white" {}
	}
	SubShader
	{

		Tags{ "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "DisableBatching" = "True" }

		ZWrite Off
		Blend OneMinusDstColor One
		//ZTest Always
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			// make fog work
			#pragma multi_compile_fog

			#include "UnityCG.cginc"

			struct appdata
			{
				float4 vertex : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct v2f
			{
				float2 uv : TEXCOORD0;
				UNITY_FOG_COORDS(1)
				float4 pos : SV_POSITION;
			};

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _Color;
			float4 _Color2;

			v2f vert(appdata v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv.xy;

				// billboard mesh towards camera
				float3 vpos = mul((float3x3)unity_ObjectToWorld, v.vertex.xyz);
				float4 worldCoord = float4(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, unity_ObjectToWorld._m23, 1);
				float4 viewPos = mul(UNITY_MATRIX_V, worldCoord) + float4(vpos, 0);
				float4 outPos = mul(UNITY_MATRIX_P, viewPos);

				o.pos = outPos;

				UNITY_TRANSFER_FOG(o,o.pos);
				return o;
			}

			fixed4 frag(v2f i) : SV_Target
			{
				float2 center = float2(0.5f, 0.5f);
				float2 offset = i.uv - center;
				float radius = length(offset);

				if (radius > 0.5f)
				{
					discard;
				}
				float z = sqrt(1.0f - radius * radius);
				float3 position = float3(offset, z) * 2.0f;

				float angle1 = (_Time.y) + z * 25;
				float angle2 = (_Time.y * 1.5 + 1) + z * 25;

				float2x2 rotationMatrix1 = float2x2(cos(angle1), -sin(angle1), sin(angle1), cos(angle1));
				float2x2 rotationMatrix2 = float2x2(cos(angle2), -sin(angle2), sin(angle2), cos(angle2));

				float2 scaledUV = i.uv * 2 - 1;
				// sample the texture
				fixed4 col1 = tex2Dlod(_MainTex, float4(mul(rotationMatrix1, scaledUV) * 0.5 + 0.5, 0, 2));
				col1 += tex2Dlod(_MainTex, float4(mul(rotationMatrix2, scaledUV) * 0.5 + 0.5, 0, 2)) ;
				col1 *= 0.5f;

				fixed4 col2 = tex2Dlod(_MainTex, float4(mul(rotationMatrix1, scaledUV)  * 0.5 + 0.5, 0, 2));
				col2 += tex2Dlod(_MainTex, float4(mul(rotationMatrix2, scaledUV)  * 0.5 + 0.5, 0, 2)) ;
				col2 *= 0.5f;

				return float4(lerp(_Color.rgb * col1.a, _Color2.rgb * col2.a, pow(i.uv.y,2)), 1);
			}
		ENDCG
		}
	}
}