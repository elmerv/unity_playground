// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "FluidFrenzy/Samples/LavaSphere"
{
	Properties
	{
		_BumpMap("Normals", 2D) = "bump" {}
		_BumpScale("Normal Scale", Float) = 1
		_ParallaxMap("Height map", 2D) = "black" {}
		_Parallax("Height", Float) = 1

		_EmissiveMask("Emissive Mask", 2D) = "white" {}

		_LavaDetail("Lava Detail", 2D) = "white" {}

		_LUT("LUT", 2D) = "white" {}
		_LUTScale("LUT Scale", Float) = 1
		_Emissive("Emissive", Float) = 1
		_Solidness("Solidness", Float) = 0.5

		_ScrollSpeed("Scroll Speed", Vector) = (0, 1, 0,0)

		_WaveLength("Wave Length", Float) = 0.5
		_Amplitude("Wave Amplitude", Float) = 0.1
		_Frequency("Wave Frequency", Float) = 4

	}
	SubShader
	{
		Tags { "RenderType" = "Opaque" }
		LOD 100

		CGINCLUDE

		#define _NORMALMAP 1
		#define _PARALLAXMAP 1
		#include "UnityCG.cginc"

		#include "UnityStandardUtils.cginc"
		#include "UnityShadowLibrary.cginc"
		#include "UnityStandardCore.cginc"
		#include "UnityStandardInput.cginc"

		struct appdata
		{
			float4 vertex : POSITION;
			float2 uv : TEXCOORD0;
			float3 normal : NORMAL;
			float4 tangent : TANGENT;
			float4 color : COLOR;
		};

		struct v2f
		{
			float4 uv : TEXCOORD0;
			UNITY_FOG_COORDS(1)
			float3 normalVS : TEXCOORD2;
			float4 tangentToWorldAndPackedData[3] : TEXCOORD3;    // [3x3:tangentToWorld | 1x3:viewDirForParallax or worldPos]
			float3 worldPos : TEXCOORD6;
			float4 color : TEXCOORD7;
			float4 vertex : SV_POSITION;
		};

		sampler2D _LavaDetail;
		sampler2D _EmissiveMask;
		float4 _EmissiveMask_ST;
		sampler2D _LUT;

		float _LUTScale;
		float _Emissive;
		float _Solidness;
		float _WaveLength;
		float _Amplitude;
		float _Frequency;

		float4 _ScrollSpeed;

		v2f vert(appdata v, float scale)
		{
			v2f o;

			o.worldPos = mul(unity_ObjectToWorld, v.vertex);
			float3 offset = 0;//
			offset.x = (cos((_Time.y * _Frequency + o.worldPos.x * _WaveLength)) * 0.5 + 0.5) * (_Amplitude + scale);
			offset.y = (sin((_Time.y * _Frequency + o.worldPos.y * _WaveLength)) * 0.5 + 0.5) * (_Amplitude + scale);
			offset.z = (sin((_Time.y * _Frequency + o.worldPos.z * _WaveLength)) * 0.5 + 0.5) * (_Amplitude + scale);

			offset.x += (cos((_Time.y * _Frequency * 0.5 + o.worldPos.x * _WaveLength * 4)) * 0.5 + 0.5) * (_Amplitude * 0.25 + scale);
			offset.y += (sin((_Time.y * _Frequency * 0.5 + o.worldPos.y * _WaveLength * 4)) * 0.5 + 0.5) * (_Amplitude * 0.25 + scale);
			offset.z += (sin((_Time.y * _Frequency * 0.5 + o.worldPos.z * _WaveLength * 4)) * 0.5 + 0.5) * (_Amplitude * 0.25 + scale);

			v.vertex.xyz += offset * v.normal.xyz;

			o.worldPos = mul(unity_ObjectToWorld, v.vertex);

			//v.normal = normalize(v.vertex.xyz);
			o.vertex = UnityObjectToClipPos(v.vertex);
			o.uv.xy = TRANSFORM_TEX(v.uv, _EmissiveMask);
			o.uv.zw = TRANSFORM_TEX(v.uv, _EmissiveMask);
			o.normalVS = normalize(mul((float3x3)UNITY_MATRIX_MV, v.normal));
			float3 normalWorld = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));

			float4 tangentWorld = float4(UnityObjectToWorldDir(v.tangent.xyz), v.tangent.w);

			float3x3 tangentToWorld = CreateTangentToWorldPerVertex(normalWorld, tangentWorld.xyz, tangentWorld.w);
			o.tangentToWorldAndPackedData[0].xyz = tangentToWorld[0];
			o.tangentToWorldAndPackedData[1].xyz = tangentToWorld[1];
			o.tangentToWorldAndPackedData[2].xyz = tangentToWorld[2];

			TANGENT_SPACE_ROTATION;
			half3 viewDirForParallax = mul(rotation, ObjSpaceViewDir(v.vertex));
			o.tangentToWorldAndPackedData[0].w = viewDirForParallax.x;
			o.tangentToWorldAndPackedData[1].w = viewDirForParallax.y;
			o.tangentToWorldAndPackedData[2].w = viewDirForParallax.z;

			o.color = v.color;

			UNITY_TRANSFER_FOG(o,o.vertex);
			return o;
		}

		float4 TexOffset(float4 uv)
		{
			return uv + float4(_Time.y * 0.25f, _Time.y * 0.25f, _Time.y * 0.2f + 0.25, _Time.y * 0.2f + 0.25) * _ScrollSpeed.xyxy;
		}

		inline FragmentCommonData RoughnessSetup(v2f i, float2 uvOffset)
		{
			float4 diffuse = 0.025;
			float smoothness = 0;
			half metallic = 0;
			half oneMinusReflectivity;
			half3 specColor;
			half3 diffColor = DiffuseAndSpecularFromMetallic(diffuse, metallic, /*out*/ specColor, /*out*/ oneMinusReflectivity);

			FragmentCommonData o = (FragmentCommonData)0;
			o.diffColor = diffColor;
			o.specColor = specColor;
			o.oneMinusReflectivity = oneMinusReflectivity;
			o.smoothness = smoothness;

			o.normalWorld = PerPixelWorldNormal((i.uv), i.tangentToWorldAndPackedData);

			o.alpha = 1;

			return o;
		}


		inline FragmentCommonData FragmentSetup(v2f i, float2 uvOffset)
		{
			FragmentCommonData o = RoughnessSetup(i, uvOffset);
			o.eyeVec = normalize(i.worldPos.xyz - _WorldSpaceCameraPos.xyz);
			o.posWorld = i.worldPos.xyz;

			return o;
		}

		float4 frag(v2f i) : SV_Target
		{
			i.uv = Parallax(TexOffset(i.uv), IN_VIEWDIR4PARALLAX(i));


		float fade = saturate(pow(i.normalVS.z, 2) * 3);

			float4 col = float4(0, 0, 0, 1);
			float4 emissionMask = tex2D(_EmissiveMask, (i.uv)).rrrr;
			emissionMask *= tex2D(_EmissiveMask, (i.uv.zw)).rrrr;
			float4 emissionTest = tex2D(_LavaDetail, i.uv.xy).rrrr;
			emissionTest += tex2D(_LavaDetail, i.uv.zw).rrrr;
			float3 emission = tex2D(_LUT,  pow((emissionTest.x + emissionMask.x) * _Solidness, 6) * 8 * _LUTScale);
			FragmentCommonData s = FragmentSetup(i, emission);

			UnityLight mainLight = MainLight();
			UNITY_LIGHT_ATTENUATION(atten, i, s.posWorld);

			half occlusion = 1;
			UnityGI gi = FragmentGI(s, occlusion, float4(0,0,0,0), atten, mainLight);

			col = UNITY_BRDF_PBS(s.diffColor, s.specColor, s.oneMinusReflectivity, s.smoothness, s.normalWorld, -s.eyeVec, gi.light, gi.indirect);
			col.rgb += (max(0, emission - 0.1) * 1.2) * _Emissive;


			col.a = fade;
			// apply fog
			UNITY_APPLY_FOG(i.fogCoord, col);
			return col;
		}


		ENDCG

		Pass
		{
			Tags { "LightMode" = "UniversalForward" }

			ZWrite Off

			CGPROGRAM
			#pragma target 3.0
			#pragma vertex vert_lava
			#pragma fragment frag
			// make fog work
			#pragma multi_compile_fog


			v2f vert_lava(appdata v)
			{
				return vert(v, 0);
			}


			ENDCG
		}

		Pass
		{
			Name "ShadowCaster"
			Tags { "LightMode" = "ShadowCaster" }

			ZWrite On ZTest LEqual

			CGPROGRAM
			#pragma target 2.0

			#pragma skip_variants SHADOWS_SOFT
			#pragma multi_compile_shadowcaster

			#pragma vertex vert_shadow
			#pragma fragment fragShadow

			v2f vert_shadow(appdata v)
			{
				return vert(v, 0);
			}

			float4 fragShadow(VertexOutputForwardBase In) : SV_Target
			{
				return 0;
			}

			ENDCG
		}
	}
	SubShader
	{
		Tags { "RenderType" = "Opaque" }
		Pass
		{
			Tags { "LightMode" = "ForwardBase" }

			ZWrite Off

			CGPROGRAM
			#pragma target 3.0
			#pragma vertex vert_lava
			#pragma fragment frag
			// make fog work
			#pragma multi_compile_fog


			v2f vert_lava(appdata v)
			{
				return vert(v, 0);
			}


			ENDCG
		}

		Pass
		{
			Name "ShadowCaster"
			Tags { "LightMode" = "ShadowCaster" }

			ZWrite On ZTest LEqual

			CGPROGRAM
			#pragma target 2.0

			#pragma skip_variants SHADOWS_SOFT
			#pragma multi_compile_shadowcaster

			#pragma vertex vert_shadow
			#pragma fragment fragShadow

			v2f vert_shadow(appdata v)
			{
				return vert(v, 0);
			}

			float4 fragShadow(VertexOutputForwardBase In) : SV_Target
			{
				return 0;
			}

			ENDCG
		}
	}
}
