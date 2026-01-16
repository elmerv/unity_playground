#ifndef FLUIDFRENZY_ROCKSPHERE_EFFECT_COMMON_INCLUDED
#define FLUIDFRENZY_ROCKSPHERE_EFFECT_COMMON_INCLUDED

sampler2D _DisplacementMap;
float _DisplacementScale;
float _TesselationUniform;

struct TesFact
{
	float edge[3] : SV_TessFactor;
	float inside : SV_InsideTessFactor;
};

Attributes TessVertexProgram(Attributes input)
{
	Attributes output;
	UNITY_SETUP_INSTANCE_ID(input);
	UNITY_TRANSFER_INSTANCE_ID(input, output);

	output = input;

	return output;
}

TesFact PatchConstFunc(InputPatch<Attributes, 3> patch)
{
	TesFact f;
	float tessFactor = _TesselationUniform;
	f.edge[0] = tessFactor;
	f.edge[1] = tessFactor;
	f.edge[2] = tessFactor;
	f.inside = tessFactor;
	return f;
}

[UNITY_domain("tri")]
[UNITY_outputcontrolpoints(3)]
[UNITY_outputtopology("triangle_cw")]
[UNITY_partitioning("fractional_odd")]
[UNITY_patchconstantfunc("PatchConstFunc")]
Attributes HullProgram(InputPatch<Attributes, 3> patch,
	uint id : SV_OutputControlPointID)
{
	return patch[id];
}

float PingPong(float value, float length)
{
	float t = fmod(value, length * 2.0);
	return length - abs(t - length);
}

void ApplyDisplacement(inout float4 vertex, inout float4 tangent, in float2 uv, in float3 normal)
{
	float4 offset = tex2Dlod(_DisplacementMap, float4(TRANSFORM_TEX(uv, _MainTex), 0, 3));
	float4 offset2 = tex2Dlod(_DisplacementMap, float4(TRANSFORM_TEX(uv, _MainTex), 0, 3));
	offset = offset * 2 - 1;
	offset += offset2 * 0.1f;
	float x = PingPong(_Time.y + vertex.x * vertex.y * vertex.z, 1);
	offset = lerp(offset, -offset, x) + (sin(_Time.y + vertex.x * vertex.y * vertex.z) * 0.5 + 0.5) * 0.25f;
	vertex.xyz += normal * offset.x * _DisplacementScale;
#ifdef _TANGENT_TO_WORLD
	tangent.w *= lerp(1, -1, x);
#endif
}

#endif // FLUIDFRENZY_ROCKSPHERE_EFFECT_COMMON_INCLUDED