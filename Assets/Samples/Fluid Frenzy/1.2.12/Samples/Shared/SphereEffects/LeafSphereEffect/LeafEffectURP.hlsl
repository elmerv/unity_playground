#ifndef FLUIDFRENZY_LEAFEFFECT_URP_INCLUDED
#define FLUIDFRENZY_LEAFEFFECT_URP_INCLUDED

Attributes vert(Attributes v)
{
	return v;
}

[maxvertexcount(64)]
void geom(triangle Attributes input[3], inout TriangleStream<Varyings> stream)
{
	[loop] for (float i = 0; i < _ShellAmount; ++i)
	{
		[unroll] for (float j = 0; j < 3; ++j)
		{
			AppendShellVertex(stream, input[j], i);
		}
		stream.RestartStrip();
	}
}

#if defined(USE_INPUTDATA)
inline void InitializeStandardLitSurfaceDataLeaf(float2 uv, out SurfaceData outSurfaceData)
{
	half4 albedoAlpha = tex2D(_MainTex, uv.xy);
	float4 mask = tex2D(_MaskMap, uv.xy);

	outSurfaceData.alpha = Alpha(albedoAlpha.a, _BaseColor, _Cutoff);

	half4 specGloss = SampleMetallicSpecGloss(uv, albedoAlpha.a);
	outSurfaceData.albedo = albedoAlpha.rgb;

	outSurfaceData.metallic = mask.r;
	outSurfaceData.specular = half3(0.0, 0.0, 0.0);

	outSurfaceData.smoothness = mask.a;
	outSurfaceData.normalTS = float3(0,0,1);
	outSurfaceData.occlusion = mask.g;
	outSurfaceData.emission = half3(0.0, 0.0, 0.0);

	outSurfaceData.clearCoatMask = half(0.0);
	outSurfaceData.clearCoatSmoothness = half(0.0);
}

void InitializeInputData(Varyings input, half3 normalTS, out InputData inputData)
{
	inputData = (InputData)0;

	inputData.positionWS = input.positionWS;

	half3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
	inputData.normalWS = input.normalWS_layer.xyz;

	inputData.normalWS = NormalizeNormalPerPixel(inputData.normalWS);
	inputData.viewDirectionWS = viewDirWS;

#if defined(MAIN_LIGHT_CALCULATE_SHADOWS)
	inputData.shadowCoord = TransformWorldToShadowCoord(inputData.positionWS);
#else
	inputData.shadowCoord = float4(0, 0, 0, 0);
#endif

#if defined(USE_FOG)
#if UNITY_VERSION >= 202100
	inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactor);
#else
	inputData.fogCoord = input.fogFactor;
#endif
#endif

	float3 vertexSH = 0;
	OUTPUT_SH(input.normalWS_layer.xyz, vertexSH);
	inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, vertexSH, inputData.normalWS);

	inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
	inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);
}
#endif // USE_INPUTDATA

#endif // FLUIDFRENZY_LEAFEFFECT_URP_INCLUDED