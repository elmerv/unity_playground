#ifndef FLUIDFRENZY_WATER_LIGHTING_BRP_INCLUDED
#define FLUIDFRENZY_WATER_LIGHTING_BRP_INCLUDED

#include "Packages/com.frenzybyte.fluidfrenzy/Runtime/Rendering/Shaders/Water/WaterLighting.hlsl"
#include "Packages/com.frenzybyte.fluidfrenzy/Runtime/Rendering/Shaders/Water/WaterRenderingCommon.hlsl"


#define FLT_MIN  1.175494351e-38 // Minimum normalized positive floating-point number

half DirectBRDFSpecular(float smoothness, half3 normalWS, half3 lightDirectionWS, half3 viewDirectionWS)
{
#define HALF_MIN_SQRT 0.0078125  // 2^-7 == sqrt(HALF_MIN), useful for ensuring HALF_MIN after x^2
#define HALF_MIN 6.103515625e-5  // 2^-14, the same value for 10, 11 and 16-bit: https://www.khronos.org/opengl/wiki/Small_Float_Formats

	float perceptualRoughness = 1.0 - smoothness;
	float roughness = max(PerceptualRoughnessToRoughness(perceptualRoughness), HALF_MIN_SQRT);
	float roughness2 = max(roughness * roughness, HALF_MIN);
	float normalizationTerm = roughness * half(4.0) + half(2.0);
	float roughness2MinusOne = roughness2 - half(1.0);

	float3 lightDirectionWSFloat3 = float3(lightDirectionWS);
	float3 halfDir = Unity_SafeNormalize(lightDirectionWSFloat3 + float3(viewDirectionWS));

	float NoH = saturate(dot(float3(normalWS), halfDir));
	half LoH = half(saturate(dot(lightDirectionWSFloat3, halfDir)));
	float d = NoH * NoH * roughness2MinusOne + 1.00001f;

	half LoH2 = LoH * LoH;
	half specularTerm = roughness2 / ((d * d) * max(0.1h, LoH2) * normalizationTerm);
	return specularTerm;
}

void WaterSubSurfaceScatteringPBR(inout half4 color, UnityLight light, in WaterSurfaceData waterSurfaceData, in WaterInputData waterInput, half3 absorptionColor)
{
	half3 ambient = waterInput.bakedGI;
	half3 scatterColor = lerp(_ScatterColor, _ScatterColor + _FoamColor.rgb * 0.125f, waterInput.foamMask);

	half3 sss = 0;
	WaterSubSurfaceScatteringLightPBR(sss, scatterColor, light.dir, light.color, waterSurfaceData, waterInput);

	sss += ambient * scatterColor * _ScatterAmbient;
	sss *= _ScatterIntensity;
	sss *= 1 - absorptionColor;
	color.rgb += sss;
}

void WaterReflectionPBR(inout half4 color, in WaterSurfaceData waterSurfaceData, in WaterInputData waterInput)
{
	half3 reflVec = reflect(-waterInput.viewDirectionWS, waterInput.waveNormalWS);
	half NdV = dot(waterInput.waveNormalWS, waterInput.viewDirectionWS);
	half fresnelTerm = FresnelTerm(max(NdV, 0.0));

	//Reflection
	Unity_GlossyEnvironmentData g;
	g.roughness = 0.05f;
	g.reflUVW = reflVec;

	half3 indirectSpecular = Unity_GlossyEnvironment(UNITY_PASS_TEXCUBE(unity_SpecCube0), unity_SpecCube0_HDR, g);

#if defined(_PLANAR_REFLECTION_ON)
	float2 planarUV = waterInput.normalizedScreenSpaceUV + waterInput.waveNormalWS.xz * _ReflectionDistortion;
#if UNITY_UV_STARTS_AT_TOP
    planarUV.y = 1.0f - planarUV.y;
#endif
	if (_ProjectionParams.x < 0)
		planarUV.y = 1-planarUV.y;
#if defined(UNITY_STEREO_INSTANCING_ENABLED)
	planarUV.x *= 0.5f;
	planarUV.x += 0.5 * (float)unity_StereoEyeIndex;
#endif

	half3 planarRefl = SAMPLE_TEXTURE2D(_PlanarReflections, linear_clamp_sampler, planarUV);
	half3 waterReflection = lerp(indirectSpecular, planarRefl, pow(waterInput.normalWS.y, 5));
#else
	half3 waterReflection = indirectSpecular;
#endif

	color.rgb = lerp(color.rgb, waterReflection, saturate(fresnelTerm + _ReflectivityMin));
}


void WaterFoamPBR(inout half4 color, in UnityLight light, in WaterSurfaceData waterSurfaceData, in WaterInputData waterInput)
{
#if defined(_FOAMMAP) || defined(_FOAM_NORMALMAP) || defined(_SCREENSPACE_FOAMMASK_ON)
	half3 ambient = ShadeSH9(half4(waterInput.waveNormalWS, 1.0));

	Unity_GlossyEnvironmentData g;
	g.roughness = 1;
	g.reflUVW = reflect(-waterInput.viewDirectionWS, waterInput.foamNormalWS);;

	UnityGI gi = (UnityGI)(0);
	gi.indirect.diffuse = ShadeSHPerPixel(waterInput.normalWS, ambient, waterInput.positionWS.xyz);
	gi.indirect.specular = Unity_GlossyEnvironment(UNITY_PASS_TEXCUBE(unity_SpecCube0), unity_SpecCube0_HDR, g);


	half oneMinusReflectivity = 0;
	half3 foamSpec = 0;
	half3 foamColor = _FoamColor.rgb;

	float3 sampledColor = 0;

	float4 screenFoam = waterInput.screenspaceParticles;
#if defined(_FOAMMAP) || defined(_FOAM_NORMALMAP)
	sampledColor = waterSurfaceData.foamAlbedo.rgb;
#endif // _FOAMMAP

#if defined(_SCREENSPACE_FOAMMASK_ON)
	sampledColor += screenFoam.rgb;
#endif // _SCREENSPACE_FOAMMASK_ON

#if defined(_FOAMMODE_ALBEDO)
	foamColor *= sampledColor;
#endif // _FOAM_MODE_MASK
	
	half3 foamAlbedo = DiffuseAndSpecularFromMetallic(foamColor, 0.165, foamSpec, oneMinusReflectivity);
	light.color = _LightColor0 * waterInput.shadow;
	foamColor = BRDF1_Unity_PBS(foamAlbedo, foamSpec, oneMinusReflectivity, 0.75f, waterInput.foamNormalWS, waterInput.viewDirectionWS, light, gi.indirect);

	half foamAmount = WaterFoamAmount(waterInput.foamMask, waterSurfaceData.foamAlbedo, _FoamColor.a, screenFoam);
	color.rgb = lerp(color.rgb, foamColor, foamAmount);
#endif
}

void WaterSpecularPBR(inout half4 color, UnityLight light, in WaterSurfaceData waterSurfaceData, in WaterInputData waterInput)
{
    float NdotL = dot(waterInput.waveNormalWS, light.dir);
    float clampedNdotL = saturate(NdotL);
	color.rgb += unity_ColorSpaceDielectricSpec.rgb * NdotL * DirectBRDFSpecular(0.95f, waterInput.waveNormalWS, light.dir, waterInput.viewDirectionWS) * light.color * waterInput.shadow * _SpecularIntensity;
}

half4 WaterLightingPBR(in WaterSurfaceData waterSurfaceData, in WaterInputData waterInput)
{
	half4 color = float4(0, 0, 0, 1);

	UnityLight light;
	light.color = _LightColor0;
	light.dir = _WorldSpaceLightPos0.xyz;

	// Apply absorption and refraction.
	half4 absorptionColor;
	WaterAbsorption(waterInput, absorptionColor);
	WaterRefraction(color, absorptionColor, waterSurfaceData, waterInput);
	half4 refractedColor = color;

	// Apply fresnel based reflection
	WaterReflectionPBR(color, waterSurfaceData, waterInput);

	// Apply sub surface scattering.
	WaterSubSurfaceScatteringPBR(color, light, waterSurfaceData, waterInput, absorptionColor);

	// Apply specular BRDF Lighting.
	WaterSpecularPBR(color, light, waterSurfaceData, waterInput);

	// Apply foam
	WaterFoamPBR(color, light, waterSurfaceData, waterInput);

	#if defined(FLUIDFRENZY_EXTERNALCOMPATIBILITY_ENVIRO3) && defined(ENVIRO_VOLUMELIGHT)
		float2 normalizedScreenSpaceUV = waterInput.normalizedScreenSpaceUV;
		normalizedScreenSpaceUV.y = _ScreenParams.y - (normalizedScreenSpaceUV.y * -1 + 1 * _ScreenParams.y);
		color.rgb = ApplyFogAndVolumetricLights(color.rgb, normalizedScreenSpaceUV, waterInput.positionWS.xyz, 0.0);
		color.rgb = ApplyClouds(color.rgb, normalizedScreenSpaceUV, waterInput.positionWS.xyz);
	#else
		UNITY_APPLY_FOG(waterInput.fogCoord, color);
	#endif

	// Apply softening around edges where the water is shallow in fluid space.
	color.rgb = lerp(refractedColor.rgb, color.rgb, waterInput.fade);

	return color;
}


#endif // FLUIDFRENZY_WATER_LIGHTING_BRP_INCLUDED