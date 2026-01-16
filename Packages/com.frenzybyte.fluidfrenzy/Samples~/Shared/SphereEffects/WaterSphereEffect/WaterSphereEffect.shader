// Upgrade NOTE: replaced '_Object2World' with 'unity_ObjectToWorld'

Shader "FluidFrenzy/Samples/WaterSphere"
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
		_FoamNormals("Foam Normals", 2D) = "bump" {}

		_WaveLength("Wave Length", Float) = 0.5
		_Amplitude("Wave Amplitude", Float) = 0.1
		_Frequency("Wave Frequency", Float) = 4

    }
    SubShader
	{
		Tags { "RenderType" = "Opaque" }
		LOD 100

		CGINCLUDE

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
				float2 uv : TEXCOORD0;
				UNITY_FOG_COORDS(1)
				float3 normalVS : TEXCOORD2;
				float3 normalWS : TEXCOORD3;
				float3 tangent : TEXCOORD4;
				float3 binormal : TEXCOORD5;
				float3 worldPos : TEXCOORD6;
				float4 color : TEXCOORD7;
				float4 vertex : SV_POSITION;
			};


			sampler2D _WaveNormals;
			float4 _WaveNormals_ST;
			float _WaveNormalStrength;

			sampler2D _FoamTex;
			sampler2D _FoamNormals;

			float4 _AbsorptionColor;

			float4 _ScatterColor;
			float _ScatterIntensity;
			float _ScatterLightIntensity;
			float _ScatterViewIntensity;
			float _ScatterAmbient;

			float _WaveLength;
			float _Amplitude;
			float _Frequency;

			v2f vert(appdata v, float scale)
			{
				v2f o;

				o.worldPos = mul(unity_ObjectToWorld, v.vertex);
				float3 offset = 0;//
				offset.x = (cos((_Time.y * _Frequency + o.worldPos.x * _WaveLength)) * 0.5 + 0.5) * (_Amplitude + scale);
				offset.y = (sin((_Time.y * _Frequency + o.worldPos.y * _WaveLength)) * 0.5 + 0.5) * (_Amplitude + scale);
				offset.z = (sin((_Time.y * _Frequency + o.worldPos.z * _WaveLength)) * 0.5 + 0.5) * (_Amplitude + scale);

				v.vertex.xyz += offset * v.normal.xyz;

				o.worldPos = mul(unity_ObjectToWorld, v.vertex);

				//v.normal = normalize(v.vertex.xyz);
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _WaveNormals);
				o.normalVS = normalize(mul((float3x3)UNITY_MATRIX_MV, v.normal));
				o.normalWS = normalize(mul((float3x3)unity_ObjectToWorld, v.normal));

				o.tangent = UnityObjectToWorldDir(v.tangent.xyz);
				half sign = half(v.tangent.w) * half(unity_WorldTransformParams.w);
				o.binormal = cross(o.normalWS, o.tangent) * sign;
				o.color = v.color;

				UNITY_TRANSFER_FOG(o,o.vertex);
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

			inline FragmentCommonData RoughnessSetup(v2f i, float2 uvOffset)
			{
				float4 diffuse = tex2D(_FoamTex, i.uv + float2(_Time.y * 0.5f, 0) + uvOffset);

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

				float3 normalMap = UnpackNormalWithScale(tex2D(_FoamNormals, i.uv + float2(_Time.y * 0.5f, 0) + uvOffset), 0.25f);
				float3 geomTangent = normalize(i.tangent.xyz);
				float3 geomBitangent = cross(geomTangent, i.normalWS);
				normalMap.xyz = normalMap.x * geomTangent + normalMap.y * geomBitangent + normalMap.z * i.normalWS;
				normalMap.xyz = normalize(normalMap.xyz);

				o.normalWorld = normalMap.xyz;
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

			float4 frag_foam_urp(v2f i, float intensity, float2 uvOffset, float4 color)
			{
				// sample the texture
				FragmentCommonData s = FragmentSetup(i, uvOffset);

				UnityLight mainLight = MainLight();
				UNITY_LIGHT_ATTENUATION(atten, i, s.posWorld);

				float3 ambient = ShadeSH9(half4(i.normalWS, 1.0));
				half occlusion = 1;
				UnityGI gi = FragmentGI(s, occlusion, float4(ambient, 1), atten, mainLight);

				float4 col = UNITY_BRDF_PBS(s.diffColor, s.specColor, s.oneMinusReflectivity, s.smoothness, s.normalWorld, -s.eyeVec, gi.light, gi.indirect);

				i.normalVS = normalize(i.normalVS);
				float depth = pow(i.normalVS.z, 3);
				col.a *= intensity * depth * i.color.a;

				color.rgba = lerp(col, color, col.a);

				return color;
			}

			float4 frag(v2f i) : SV_Target
			{
				// sample the texture
				float3 normalMap = UnpackNormal(tex2D(_WaveNormals, i.uv + float2(_Time.y,0)));
				normalMap.xy *= _WaveNormalStrength;
				float3 normal = PerPixelWorldNormal(normalMap, i.tangent, i.binormal, i.normalWS);

				i.normalVS = normalize(i.normalVS);
				i.normalVS.xy += normalMap.xy * 0.125;
				i.normalVS = normalize(i.normalVS);
				float3 eyeVec = normalize(i.worldPos.xyz - _WorldSpaceCameraPos.xyz);

				float4 col = _AbsorptionColor;
				float3 refrVec = refract(eyeVec, normal, 0.95);
				float3 reflVec = normalize(reflect(eyeVec, normal));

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
				float specularPower = pow(max(0.0f, dot(reflVec, _WorldSpaceLightPos0.xyz)), 25) * NdL * 5;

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
				col.rgb += cubeRefl * fresnelTerm + specularPower;

				col = frag_foam_urp(i, 0.5f, float2(0.0f,0.0f), col);

				col.a = saturate(pow(i.normalVS.z, 2) * 2 * i.color.a);
				// apply fog
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}


		ENDCG

        Pass
        {
			Tags { "LightMode" = "UniversalForward" }

			Blend SrcAlpha OneMinusSrcAlpha, One Zero
			ZWrite Off

            CGPROGRAM
            #pragma vertex vert_water
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

			v2f vert_water(appdata v)
			{
				return vert(v, 0);
			}

 
            ENDCG
        }

		Pass{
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
		CGINCLUDE
			float4 frag_foam(v2f i, float intensity, float2 uvOffset)
			{
				// sample the texture


				FragmentCommonData s = FragmentSetup(i, uvOffset);

				UnityLight mainLight = MainLight();
				UNITY_LIGHT_ATTENUATION(atten, i, s.posWorld);

				float3 ambient = ShadeSH9(half4(i.normalWS, 1.0));
				half occlusion = 1;
				UnityGI gi = FragmentGI(s, occlusion, float4(ambient, 1), atten, mainLight);

				float4 col = UNITY_BRDF_PBS(s.diffColor, s.specColor, s.oneMinusReflectivity, s.smoothness, s.normalWorld, -s.eyeVec, gi.light, gi.indirect);


				i.normalVS = normalize(i.normalVS);
				float depth = pow(i.normalVS.z, 3);
				col.a *= intensity * depth * i.color.a;

				// apply fog
				UNITY_APPLY_FOG(i.fogCoord, col);
				return col;
			}

		ENDCG

		Pass
		{
			Tags { "LightMode" = "ForwardBase" }

			Blend SrcAlpha OneMinusSrcAlpha, One Zero
			ZWrite Off

			CGPROGRAM
			#pragma vertex vert_water
			#pragma fragment frag
			// make fog work
			#pragma multi_compile_fog

			v2f vert_water(appdata v)
			{
				return vert(v, 0);
			}

			ENDCG
		}

		Pass
		{
			Tags { "LightMode" = "ForwardBase" }
			Blend SrcAlpha OneMinusSrcAlpha, One Zero
			ZWrite Off
			CGPROGRAM
			#pragma vertex vert_foam
			#pragma fragment frag_foam
			#pragma multi_compile _ LIGHTPROBE_SH
			// make fog work
			#pragma multi_compile_fog

			v2f vert_foam(appdata v)
			{
				return vert(v, 0.05);
			}

			float4 frag_foam(v2f i) : SV_Target
			{
				return frag_foam(i, 1, float2(0,0));
			}

			ENDCG
		}

		Pass
		{
			Tags { "LightMode" = "ForwardBase" }
			Blend SrcAlpha OneMinusSrcAlpha, One Zero
			ZWrite Off
			CGPROGRAM
			#pragma vertex vert_foam
			#pragma fragment frag_foam
			#pragma multi_compile _ LIGHTPROBE_SH

			// make fog work
			#pragma multi_compile_fog

			v2f vert_foam(appdata v)
			{
				return vert(v, 0.1);
			}

			float4 frag_foam(v2f i) : SV_Target
			{
				return frag_foam(i, 0.5f, float2(0.5,0));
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
