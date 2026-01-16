#ifndef FLUIDFRENZY_TERRAFORM_TERRAIN_LIT_URP_INCLUDED
#define FLUIDFRENZY_TERRAFORM_TERRAIN_LIT_URP_INCLUDED

#include "Packages/com.frenzybyte.fluidfrenzy/Runtime/Rendering/Shaders/Terrain/TerraformTerrainSurfaceData.hlsl"

inline float3 SampleTerrainNormal(float2 uv)
{
	float4 heightSample = tex2Dlod(_HeightField, float4(uv, 0, 0));
	float4 spat = SAMPLE_TEXTURE2D(_Splatmap, sampler_Splatmap, uv);
	spat.rgb /= dot(spat.rgb, 1);
	float3 normalLayer0 = UnpackNormalScale(SAMPLE_TEXTURE2D(_Layer0BumpMap, sampler_Layer0BumpMap, uv * _Layer0Albedo_ST.xy), _Layer0BumpScale) * spat.r;
	float3 normalLayer1 = UnpackNormalScale(SAMPLE_TEXTURE2D(_Layer1BumpMap, sampler_Layer0BumpMap, uv * _Layer1Albedo_ST.xy), _Layer1BumpScale) * spat.g;
	float3 bottomNormal = normalLayer0 + normalLayer1;
	float3 topNormal = UnpackNormalScale(SAMPLE_TEXTURE2D(_TopLayerBumpMap, sampler_Layer0BumpMap, uv * _TopLayerAlbedo_ST.xy), _TopLayerBumpScale);

	float3 normal = 0;
	float remainingThickness = 1.0;
	float materialThickness = 1;
	float thickness = min(materialThickness, heightSample.y);
	float thicknessFactor = thickness / materialThickness;

	normal += topNormal * thicknessFactor;
	remainingThickness -= thicknessFactor;
	normal += bottomNormal * remainingThickness;

	return normal;
}

inline void InitializeStandardLitSurfaceData(float2 uv, out SurfaceData outSurfaceData)
{
	TerrainSurfaceData terrainData = GetTerrainSurfaceData(uv);
	outSurfaceData.alpha = 1;
	outSurfaceData.albedo = terrainData.albedo.rgb;
	outSurfaceData.specular = half3(0.0, 0.0, 0.0);;
	outSurfaceData.metallic = terrainData.metallic;
	outSurfaceData.smoothness = terrainData.smoothness;
	outSurfaceData.normalTS = terrainData.normal;
	outSurfaceData.occlusion = terrainData.occlusion;

	outSurfaceData.emission = 0;
	outSurfaceData.clearCoatMask = half(0.0);
	outSurfaceData.clearCoatSmoothness = half(0.0);
}



#endif // FLUIDFRENZY_TERRAFORM_TERRAIN_LIT_URP_INCLUDED