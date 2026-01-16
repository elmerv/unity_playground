#ifndef _FLUID_TERRAFORM_COMMON_HLSL_
#define _FLUID_TERRAFORM_COMMON_HLSL_

#include  "Packages/com.frenzybyte.fluidfrenzy/Runtime/Simulation/Shaders/Resources/FluidSimulationCommon.hlsl"
#ifdef SUPPORT_GPUPARTICLES
#include  "Packages/com.frenzybyte.fluidfrenzy/Runtime/Simulation/Shaders/Resources/FluidParticlesEmitter.hlsl"
#endif

#if !_FLUID_UNITY_TERRAIN
#define TERRAFORM_TERRAIN
#endif

struct v2f
{
	float2 uv : TEXCOORD0;
	float4 vertex : SV_POSITION;
};

v2f vert(uint vid : SV_VertexID)
{
	v2f o;
	o.vertex = GetQuadVertexPosition(vid) * float4(_BlitScaleBiasRt.x, _BlitScaleBiasRt.y, 1, 1) + float4(_BlitScaleBiasRt.z, _BlitScaleBiasRt.w, 0, 0);
	o.vertex.xy = o.vertex.xy * float2(2.0f, -2.0f) + float2(-1.0f, 1.0f); //convert to -1..1
	o.uv = GetQuadTexCoord(vid) * _BlitScaleBias.xy + _BlitScaleBias.zw;
	return o;
}

struct fragout_mix
{
	float4 fluid : SV_Target0;
	float4 modify : SV_Target1;
#ifdef TERRAFORM_TERRAIN
	float4 splatmap : SV_Target2;
#endif
};

float _MixRate;
float _MixScale;
float _ParticleEmissionRate;

sampler2D _LayerModify;
sampler2D _Splatmap;

fragout_mix fragMix(v2f i)
{
	fragout_mix o;

	float4 fluid = tex2D(_FluidHeightField, i.uv.xy);

	float maxMixAmount = min(fluid.x, fluid.y);
	float mixAmount = min(maxMixAmount, _MixRate) * _MixScale;

	fluid.x -= (mixAmount);
	fluid.y -= (mixAmount);

	fluid = max(0, fluid);
	float4 modify = tex2D(_LayerModify, i.uv.xy);

#ifdef TERRAFORM_TERRAIN
	float4 terrain = tex2D(_TerrainHeightField, i.uv.xy);
#else
	float4 terrain = float4(SampleTerrainHeight(i.uv.xy) , 0,0,0);//tex2D(_TerrainHeightField, i.uv.xy) * 100;
#endif

#ifdef SUPPORT_GPUPARTICLES
	if (mixAmount > 0.01f && modify.w == 0)
	{
		float3 position = SimulationUVToLocalPosition(i.uv);
		position.y = dot(terrain.xy, (1.0f).xx) + max(fluid.x, fluid.y);
		FLUID_EMITPARTICLE(position);

		int r = (int)(i.uv.x * 1000 + i.uv.y * 1000);
		float rnd = rand(r);
		modify.w = lerp(_ParticleEmissionRate * 0.5f, _ParticleEmissionRate * 1.5f, rnd);
	}
#endif

#ifdef TERRAFORM_TERRAIN
	modify.y = terrain.y * smoothstep(0.001f, 0.002f, fluid.y / 50.0f);
	modify.x += mixAmount;
	float4 splatmap = tex2D(_Splatmap, i.uv.xy);

	splatmap.x += fluid.y;
	splatmap.yzw -= fluid.y;
	splatmap = saturate(splatmap);
	o.splatmap = splatmap;
#endif

	o.modify = modify;
	o.fluid = fluid;
	return o;
}

struct fragout_applylayer
{
	float4 modify : SV_Target0;
#ifdef TERRAFORM_TERRAIN
	float4 terrain : SV_Target1;
#endif
};


float _MixDepositRate;

fragout_applylayer fragApplyLayer(v2f i)
{
	fragout_applylayer o;

	float4 modify = tex2D(_LayerModify, i.uv.xy);
	float amount = modify.x * _MixDepositRate;
#ifdef TERRAFORM_TERRAIN
	float4 terrain = tex2D(_TerrainHeightField, i.uv.xy);

	terrain.x += amount;
	terrain.x += modify.y;
	terrain.y -= modify.y;
	terrain = max(0, terrain);

	modify.x -= amount;
	modify.y = 0;
	if(modify.x < 0.00001f) modify.x = 0;
#endif

	modify.w -= _FluidSimDeltaTime;

	modify = max(modify,0);
	o.modify = modify;

#ifdef TERRAFORM_TERRAIN
	o.terrain = terrain;
#endif

	return o;
}

#endif //_FLUID_TERRAFORM_COMMON_HLSL_