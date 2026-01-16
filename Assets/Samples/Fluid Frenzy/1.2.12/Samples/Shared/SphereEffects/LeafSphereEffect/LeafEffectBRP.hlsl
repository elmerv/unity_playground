#ifndef FRENZYFLUID_LEAFEFFECT_BRP_INCLUDED
#define FRENZYFLUID_LEAFEFFECT_BRP_INCLUDED

struct Attributes
{
	float4 positionOS : POSITION;
	float2 texcoord : TEXCOORD0;
	float3 normalOS : NORMAL;
};

struct Varyings
{
	float4 positionCS : SV_POSITION;
	float2 uv : TEXCOORD0;
	float4 normalWS_layer : TEXCOORD1;
	float3 positionWS : TEXCOORD2;
	UNITY_FOG_COORDS(8)
};

inline FragmentCommonData RoughnessSetup(Varyings i, out float occlusion)
{
	float4 diffuse = tex2D(_MainTex, i.uv.xy);
	float4 mask = tex2D(_MaskMap, i.uv.xy);

	float smoothness = mask.a;
	half metallic = mask.r;
	occlusion = mask.g;
	half oneMinusReflectivity;
	half3 specColor;
	half3 diffColor = DiffuseAndSpecularFromMetallic(diffuse, metallic, /*out*/ specColor, /*out*/ oneMinusReflectivity);

	FragmentCommonData o = (FragmentCommonData)0;
	o.diffColor = diffColor;
	o.specColor = specColor;
	o.oneMinusReflectivity = oneMinusReflectivity;
	o.smoothness = smoothness;
	o.alpha = 1;

	return o;
}


inline FragmentCommonData FragmentSetup(Varyings i, out float occlusion)
{
	FragmentCommonData o = RoughnessSetup(i, occlusion);
	o.eyeVec = normalize(i.positionWS.xyz - _WorldSpaceCameraPos.xyz);
	o.posWorld = i.positionWS.xyz;
	o.normalWorld = i.normalWS_layer.xyz;

	return o;
}

float4 frag(Varyings i) : SV_Target
{
#ifdef FUR_SHELL
	ClipShell(i.uv, i.normalWS_layer.w);
#endif

	float occlusion = 1;
	FragmentCommonData s = FragmentSetup(i, occlusion);

	UnityLight mainLight = MainLight();
	UNITY_LIGHT_ATTENUATION(atten, i, s.posWorld);

	occlusion *= lerp(1.0 - _Occlusion, 1.0, i.normalWS_layer.w);
	UnityGI gi = FragmentGI(s, occlusion, float4(0,0,0,0), atten, mainLight);

	float4 col = UNITY_BRDF_PBS(s.diffColor, s.specColor, s.oneMinusReflectivity, s.smoothness, s.normalWorld, -s.eyeVec, gi.light, gi.indirect);

	UNITY_APPLY_FOG(i.fogCoord, col);
	return col;
}

#endif // FRENZYFLUID_LEAFEFFECT_BRP_INCLUDED