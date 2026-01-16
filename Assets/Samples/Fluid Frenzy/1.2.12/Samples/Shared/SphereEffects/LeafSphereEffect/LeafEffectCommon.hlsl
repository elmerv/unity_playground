#ifndef FRENZYFLUID_LEAFEFFECT_COMMON_INCLUDED
#define FRENZYFLUID_LEAFEFFECT_COMMON_INCLUDED

int _ShellAmount;
float _ShellStep;
float _AlphaCutout;
float _Occlusion;
float _NoiseScale;
float4 _BaseMove;
float4 _WindFreq;
float4 _WindMove;
float3 _AmbientColor;
float3 _WorldSpaceChange;

sampler2D _Noise;
sampler2D _MaskMap;

void ClipShell(float2 uv, float layer)
{
	float4 grassMask = tex2D(_Noise, uv * _NoiseScale);
	float alpha = grassMask.r * (1.0 - layer);
	clip(alpha - _AlphaCutout * any(layer));
}

half3 ObjectScale() {
	return half3(
		length(UNITY_MATRIX_M._m00_m10_m20),
		length(UNITY_MATRIX_M._m01_m11_m21),
		length(UNITY_MATRIX_M._m02_m12_m22)
		);
}

void ApplyShell(inout float3 positionWS, in float3 normalWS, in int index)
{
	float moveFactor = pow(abs((float)index / _ShellAmount), _BaseMove.w);
	float3 windAngle = _Time.w * _WindFreq.xyz;
	float3 windMove = moveFactor * _WindMove.xyz * sin(windAngle + positionWS.xyz * _WindMove.w);
	float3 move = moveFactor * (_BaseMove.xyz - _WorldSpaceChange.xyz * 20);

	float step = _ShellStep / _ShellAmount;
	float halfShells = -_ShellAmount * 0.5f + index;
	float3 shellDir = normalize(normalWS + move + windMove);
	positionWS = positionWS + shellDir * (step * halfShells) * ObjectScale();
}

#endif // FRENZYFLUID_LEAFEFFECT_COMMON_INCLUDED