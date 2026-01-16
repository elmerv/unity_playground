// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "FluidFrenzy/Samples/WaterSphereParticle"
{
    Properties
    {
        //_MainTex ("Texture", 2D) = "white" {}
		_AbsorptionColor("Absorption Color", Color) = (0.3490196,0.6313726,0.5843138,1)
		[Header(Subsurface Scattering)][Space(5)]
		_ScatterColor("Scatter Color", Color) = (0.3490196,0.6313726,0.5843138,1)
		_ScatterIntensity("Scatter Intensity", Range(0,5)) = 1
		_ScatterLightIntensity("Scatter Light Angle Intensity", Range(0,10)) = 10
		_ScatterViewIntensity("Scatter View Angle Intensity", Range(0,1)) = 0.1
		_ScatterAmbient("Scatter Ambient", Range(0,1)) = 0.1

		_WaveNormals("Wave Normals", 2D) = "bump" {}
		_WaveNormalStrength("Wave Strenght", Float) = 1

		_FoamTex("Foam Texture", 2D) = "white" {}

    }
    SubShader
	{
		Tags{ "RenderType" = "Transparent" }

		CGINCLUDE
		#include "UnityCG.cginc"

		#include "UnityStandardUtils.cginc"
		#include "UnityShadowLibrary.cginc"
		#include "UnityStandardCore.cginc"
		#include "UnityStandardInput.cginc"
		#include "UnityStandardParticleInstancing.cginc"
		struct appdata
		{
			float4 vertex : POSITION;
			fixed4 color : COLOR;
			float2 uv : TEXCOORD0;
			float3 normal : NORMAL;
			float4 tangent : TANGENT;
			UNITY_VERTEX_INPUT_INSTANCE_ID
		};
		struct Varyings
		{
			float2 uv : TEXCOORD0;
			UNITY_FOG_COORDS(1)
			float3 normalWS : TEXCOORD3;
			float3 tangent : TEXCOORD4;
			float3 binormal : TEXCOORD5;
			float3 worldPos : TEXCOORD6;
			float4 color : TEXCOORD7;
			float4 vertex : SV_POSITION;
		};

		sampler2D _WaveNormals;
		float4 _WaveNormals_ST;

		sampler2D _FoamTex;
		float4 _AbsorptionColor;

		float _WaveNormalStrength;
		float4 _ScatterColor;
		float _ScatterIntensity;
		float _ScatterLightIntensity;
		float _ScatterViewIntensity;
		float _ScatterAmbient;

		Varyings vert(appdata v)
		{
			Varyings o;
			o.worldPos = mul(unity_ObjectToWorld, v.vertex);
			o.vertex = UnityObjectToClipPos(v.vertex);
			o.uv = v.uv;
			o.normalWS = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));

			o.tangent = UnityObjectToWorldDir(v.tangent.xyz);
			half sign = half(v.tangent.w) * half(unity_WorldTransformParams.w);
			o.binormal = cross(o.normalWS, o.tangent) * sign;
			o.color = v.color;

			return o;
		}


		float3 PerPixelWorldNormal(float3 bump, float3 t, float3 b, float3 n)
		{
			half3 tangent = t;
			half3 binormal = b;
			half3 normal = n;


			half3 normalTangent = bump;
			float3 normalWorld = NormalizePerPixelNormal(tangent * normalTangent.x + binormal * normalTangent.y + normal * normalTangent.z); // @TODO: see if we can squeeze this normalize on SM2.0 as well
			return normalWorld;
		}

		float FresnelTerm(float cosTheta)
		{
			return pow(max(0.04, 1.0 - cosTheta), 5);
		}

		float4 frag(Varyings i) : SV_Target
		{
			// sample the texture
			float4 diffuse = tex2D(_FoamTex, i.uv + float2(_Time.y * 0.5f, 0));
			float3 normalMap = UnpackNormal(tex2D(_WaveNormals, i.uv + float2(_Time.y,0)));
			normalMap.xy *= _WaveNormalStrength;

			float3 normal = PerPixelWorldNormal(normalMap, i.tangent, i.binormal, i.normalWS);

			float3 eyeVec = normalize(i.worldPos.xyz - _WorldSpaceCameraPos.xyz);

			float4 col = _AbsorptionColor * i.color.a;
			float3 refrVec = refract(eyeVec, normal, 0.95);
			float3 reflVec = reflect(eyeVec, normal);

			UnityLight light;
			light.color = _LightColor0;
			light.dir = _WorldSpaceLightPos0.xyz;
			float3 ambient = ShadeSH9(half4(normal, 1.0));

			float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
			float NdL = max(0, dot(normal, light.dir));
			float NdV = dot(normal, viewDir);
			float VdL = -dot(viewDir, light.dir) * 0.5 + 0.5;
			float fresnelTerm = FresnelTerm(max(NdV, 0.0));

			//Subface scattering
			float scatterFactor = scatterFactor = pow(max(0.0, dot(light.dir, -viewDir)), 4.0);
			scatterFactor *= _ScatterLightIntensity * pow(max(0.0, 0.5 - 0.5 * dot(light.dir, normal)), 3.0);
			scatterFactor += _ScatterViewIntensity * max(0, pow(dot(viewDir, normal), 2.0));

			float3 ambientShadow = ambient;
			float3 scatterColor = _ScatterColor;
			float3 sss = (light.color * scatterColor * (scatterFactor + _ScatterAmbient)) * _ScatterIntensity;
			sss *= 1 - col;
			float specularPower = pow(max(0.0f, dot(reflVec, _WorldSpaceLightPos0.xyz)), 25) * 5;

			Unity_GlossyEnvironmentData g;
			g.roughness = 0.5;
			g.reflUVW = refrVec;

			UnityGI gi;

			float3 cubeRefr = Unity_GlossyEnvironment(UNITY_PASS_TEXCUBE(unity_SpecCube0), unity_SpecCube0_HDR, g);
			g.roughness = 0;
			g.reflUVW = reflVec;
			float3 cubeRefl = Unity_GlossyEnvironment(UNITY_PASS_TEXCUBE(unity_SpecCube0), unity_SpecCube0_HDR, g);;
			col.rgb *= cubeRefr;
			col.rgb += sss;
			col.rgb += cubeRefl * fresnelTerm;

			col.rgb = lerp(col.rgb, diffuse.rgb, diffuse.a * 0.15f);

			float fade = saturate((1 - saturate(length(i.uv * 2 - 1))));
			col.a = i.color.a * fade
			// apply fog
			UNITY_APPLY_FOG(i.fogCoord, col);
			return col;
		}
		ENDCG

		LOD 100
		Pass
		{
			Tags { "LightMode" = "UniversalForward" }

			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			ENDCG
		}
	}

	SubShader
	{
		Pass
		{
			Tags { "LightMode" = "ForwardBase" }

			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			ENDCG
		}
    }
}
