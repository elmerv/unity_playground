Shader "FluidFrenzy/Samples/LeafEffect"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _MaskMap ("Mask map", 2D) = "white" {}
		_Noise("Noise", 2D) = "white" {}
		[IntRange] _ShellAmount("Shell Amount", Range(1, 16)) = 16
		_ShellStep("Shell Step", Range(0.0, 1)) = 0.001
		_AlphaCutout("Alpha Cutout", Range(0.0, 1.0)) = 0.2
		_NoiseScale("Fur Scale", Range(0.0, 10.0)) = 1.0
		_Occlusion("Occlusion", Range(0.0, 1.0)) = 0.5
		_BaseMove("Base Move", Vector) = (0.0, -0.0, 0.0, 3.0)
		_WindFreq("Wind Freq", Vector) = (0.5, 0.7, 0.9, 1.0)
		_WindMove("Wind Move", Vector) = (0.2, 0.3, 0.2, 1.0)
	}

	SubShader
	{
		PackageRequirements
		{
			"com.unity.render-pipelines.universal"
		}
		// Universal Pipeline tag is required. If Universal render pipeline is not set in the graphics settings
		// this Subshader will fail. One can add a subshader below or fallback to Standard built-in to make this
		// material work with both Universal Render Pipeline and Builtin Unity Pipeline
		Tags{"RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "UniversalMaterialType" = "Lit" "IgnoreProjector" = "True" "ShaderModel" = "4.5"}
		LOD 300

		// ------------------------------------------------------------------
		//  Forward pass. Shades all light in a single pass. GI + emission + Fog
		Pass
		{
			// Lightmode matches the ShaderPassName set in UniversalRenderPipeline.cs. SRPDefaultUnlit and passes with
			// no LightMode tag are also rendered by Universal Render Pipeline
			Name "ForwardLit"
			Tags{"LightMode" = "UniversalForward"}

			Blend One Zero
			ZWrite On
			Cull Back

			HLSLPROGRAM
			#pragma require geometry
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 5.0

		// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local _RECEIVE_SHADOWS_OFF

			// -------------------------------------
			// Universal Pipeline keywords
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
			#pragma multi_compile_fragment _ _SHADOWS_SOFT
			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
			#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
			#pragma multi_compile_fragment _ _LIGHT_LAYERS
			#pragma multi_compile_fragment _ _LIGHT_COOKIES
			#pragma multi_compile _ _CLUSTERED_RENDERING

			// -------------------------------------
			// Unity defined keywords
			#pragma multi_compile_fog

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#pragma vertex vert
			#pragma geometry geom 
			#pragma fragment LitPassFragment

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			// keep this file in sync with LitGBufferPass.hlsl
			struct Attributes
			{
				float4 positionOS   : POSITION;
				float3 normalOS     : NORMAL;
				float4 tangentOS    : TANGENT;
				float2 texcoord     : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv                       : TEXCOORD0;
				float3 positionWS               : TEXCOORD1;
				float4 normalWS_layer             : TEXCOORD2;
				half  fogFactor                 : TEXCOORD5;

				float4 positionCS               : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			VertexPositionInputs GetVertexPositionInputsFromWS(float3 positionWS)
			{
				VertexPositionInputs input;
				input.positionWS = positionWS;
				input.positionVS = TransformWorldToView(input.positionWS);
				input.positionCS = TransformWorldToHClip(input.positionWS);

				float4 ndc = input.positionCS * 0.5f;
				input.positionNDC.xy = float2(ndc.x, ndc.y * _ProjectionParams.x) + ndc.w;
				input.positionNDC.zw = input.positionCS.zw;

				return input;
			}

			#include "LeafEffectCommon.hlsl"

			void AppendShellVertex(inout TriangleStream<Varyings> stream, Attributes input, int index)
			{
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, input.positionOS).xyz;
				float3 normalOS = normalize(input.normalOS);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				ApplyShell(positionWS, normalWS, index);

				VertexPositionInputs vertexInput = GetVertexPositionInputsFromWS(positionWS);

				output.positionCS = vertexInput.positionCS;
				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), (float)(index) / _ShellAmount);
				output.positionWS = vertexInput.positionWS;

				half fogFactor = 0;
#if !defined(_FOG_FRAGMENT)
				fogFactor = ComputeFogFactor(vertexInput.positionCS.z);
#endif

				OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
#ifdef _ADDITIONAL_LIGHTS_VERTEX
				output.fogFactorAndVertexLight = half4(fogFactor, vertexLight);
#else
				output.fogFactor = fogFactor;
#endif

				stream.Append(output);
			}

			#define USE_FOG
			#define USE_INPUTDATA
			#include "LeafEffectURP.hlsl"

			///////////////////////////////////////////////////////////////////////////////
			//                  Vertex and Fragment functions                            //
			///////////////////////////////////////////////////////////////////////////////


			// Used in Standard (Physically Based) shader
			half4 LitPassFragment(Varyings input) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

				ClipShell(input.uv, input.normalWS_layer.w);

				SurfaceData surfaceData;
				InitializeStandardLitSurfaceDataLeaf(input.uv, surfaceData);
				surfaceData.occlusion *= lerp(1.0 - _Occlusion, 1.0, input.normalWS_layer.w);

				InputData inputData;
				InitializeInputData(input, surfaceData.normalTS, inputData);
#if UNITY_VERSION > 60000000
				SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _MainTex));
#elif UNITY_VERSION >= 202100
				SETUP_DEBUG_TEXTURE_DATA(inputData, input.uv, _MainTex);
#endif

			#ifdef _DBUFFER
				ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
			#endif

				half4 color = UniversalFragmentPBR(inputData, surfaceData);

				color.rgb = MixFog(color.rgb, inputData.fogCoord);
				color.a = OutputAlpha(color.a, _Surface);

				return color;
			}

			ENDHLSL
		}

		Pass
		{
			Name "ShadowCaster"
			Tags{"LightMode" = "ShadowCaster"}

			ZWrite On
			ZTest LEqual
			ColorMask 0
			Cull Back

			HLSLPROGRAM
			#pragma require geometry
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local_fragment _ALPHATEST_ON
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma multi_compile _ DOTS_INSTANCING_ON

			// -------------------------------------
			// Universal Pipeline keywords

			// This is used during shadow map generation to differentiate between directional and punctual light shadows, as they use different formulas to apply Normal Bias
			#pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

			#pragma vertex vert
			#pragma geometry geom
			#pragma fragment ShadowPassFragment

			sampler2D _MainTex;
			float4 _MainTex_ST;

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
			#include "LeafEffectCommon.hlsl"

			// Shadow Casting Light geometric parameters. These variables are used when applying the shadow Normal Bias and are set by UnityEngine.Rendering.Universal.ShadowUtils.SetupShadowCasterConstantBuffer in com.unity.render-pipelines.universal/Runtime/ShadowUtils.cs
			// For Directional lights, _LightDirection is used when applying shadow Normal Bias.
			// For Spot lights and Point lights, _LightPosition is used to compute the actual light direction because it is different at each shadow caster geometry vertex.
			float3 _LightDirection;
			float3 _LightPosition;

			struct Attributes
			{
				float4 positionOS   : POSITION;
				float3 normalOS     : NORMAL;
				float2 texcoord     : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv           : TEXCOORD0;
				float4 normalWS_layer : TEXCOORD1;
				float4 positionCS   : SV_POSITION;
			};

			float4 GetShadowPositionHClip(float3 positionWS, float3 normalWS)
			{
			#if _CASTING_PUNCTUAL_LIGHT_SHADOW
				float3 lightDirectionWS = normalize(_LightPosition - positionWS);
			#else
				float3 lightDirectionWS = _LightDirection;
			#endif

				float4 positionCS = TransformWorldToHClip(ApplyShadowBias(positionWS, normalWS, lightDirectionWS));

			#if UNITY_REVERSED_Z
				positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
			#else
				positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
			#endif

				return positionCS;
			}

			void AppendShellVertex(inout TriangleStream<Varyings> stream, Attributes input, int index)
			{
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, input.positionOS).xyz;
				float3 normalOS = normalize(input.normalOS);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				ApplyShell(positionWS, normalWS, index);

				output.positionCS = GetShadowPositionHClip(positionWS, normalWS);
				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), (float)(index) / _ShellAmount);

				stream.Append(output);
			}

			#include "LeafEffectURP.hlsl"

			half4 ShadowPassFragment(Varyings input) : SV_TARGET
			{
				ClipShell(input.uv, input.normalWS_layer.w);
				return 0;
			}

			ENDHLSL
		}

		Pass
		{
			// Lightmode matches the ShaderPassName set in UniversalRenderPipeline.cs. SRPDefaultUnlit and passes with
			// no LightMode tag are also rendered by Universal Render Pipeline
			Name "GBuffer"
			Tags{"LightMode" = "UniversalGBuffer"}

			ZWrite On
			ZTest LEqual
			Cull Back

			HLSLPROGRAM
			#pragma require geometry
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma shader_feature_local _RECEIVE_SHADOWS_OFF

			// -------------------------------------
			// Universal Pipeline keywords
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			//#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
			//#pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
			#pragma multi_compile_fragment _ _SHADOWS_SOFT
			#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
			#pragma multi_compile_fragment _ _LIGHT_LAYERS
			#pragma multi_compile_fragment _ _RENDER_PASS_ENABLED

			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#pragma vertex vert
			#pragma geometry geom
			#pragma fragment LitGBufferPassFragment

			sampler2D _MainTex;
			float4 _MainTex_ST;

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityGBuffer.hlsl"
			#include "LeafEffectCommon.hlsl"
			// keep this file in sync with LitForwardPass.hlsl

			struct Attributes
			{
				float4 positionOS   : POSITION;
				float3 normalOS     : NORMAL;
				float2 texcoord     : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv                       : TEXCOORD0;
				float3 positionWS               : TEXCOORD1;
				half4 normalWS_layer            : TEXCOORD2;
				float4 positionCS               : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			VertexPositionInputs GetVertexPositionInputsFromWS(float3 positionWS)
			{
				VertexPositionInputs input;
				input.positionWS = positionWS;
				input.positionVS = TransformWorldToView(input.positionWS);
				input.positionCS = TransformWorldToHClip(input.positionWS);

				float4 ndc = input.positionCS * 0.5f;
				input.positionNDC.xy = float2(ndc.x, ndc.y * _ProjectionParams.x) + ndc.w;
				input.positionNDC.zw = input.positionCS.zw;

				return input;
			}

			void AppendShellVertex(inout TriangleStream<Varyings> stream, Attributes input, int index)
			{
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, input.positionOS).xyz;
				float3 normalOS = normalize(input.normalOS);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				ApplyShell(positionWS, normalWS, index);

				VertexPositionInputs vertexInput = GetVertexPositionInputsFromWS(positionWS);

				output.positionCS = vertexInput.positionCS;
				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), (float)(index) / _ShellAmount);
				output.positionWS = vertexInput.positionWS;

				stream.Append(output);
			}

			#define USE_INPUTDATA
			#include "LeafEffectURP.hlsl"

			///////////////////////////////////////////////////////////////////////////////
			//                  Vertex and Fragment functions                            //
			///////////////////////////////////////////////////////////////////////////////

			// Used in Standard (Physically Based) shader
			FragmentOutput LitGBufferPassFragment(Varyings input)
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

				ClipShell(input.uv, input.normalWS_layer.w);

				SurfaceData surfaceData;
				InitializeStandardLitSurfaceDataLeaf(input.uv, surfaceData);

				InputData inputData;
				InitializeInputData(input, surfaceData.normalTS, inputData);

#if UNITY_VERSION > 60000000
				SETUP_DEBUG_TEXTURE_DATA(inputData, UNDO_TRANSFORM_TEX(input.uv, _MainTex));
#elif UNITY_VERSION >= 202100
				SETUP_DEBUG_TEXTURE_DATA(inputData, input.uv, _MainTex);
#endif

			#ifdef _DBUFFER
				ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
			#endif

				// Stripped down version of UniversalFragmentPBR().

				// in LitForwardPass GlobalIllumination (and temporarily LightingPhysicallyBased) are called inside UniversalFragmentPBR
				// in Deferred rendering we store the sum of these values (and of emission as well) in the GBuffer
				BRDFData brdfData;
				InitializeBRDFData(surfaceData.albedo, surfaceData.metallic, surfaceData.specular, surfaceData.smoothness, surfaceData.alpha, brdfData);

				Light mainLight = GetMainLight(inputData.shadowCoord, inputData.positionWS, inputData.shadowMask);
				MixRealtimeAndBakedGI(mainLight, inputData.normalWS, inputData.bakedGI, inputData.shadowMask);

#if UNITY_VERSION >= 202100
				half3 color = GlobalIllumination(brdfData, inputData.bakedGI, surfaceData.occlusion, inputData.positionWS, inputData.normalWS, inputData.viewDirectionWS);
				return BRDFDataToGbuffer(brdfData, inputData, surfaceData.smoothness, surfaceData.emission + color, surfaceData.occlusion);
#else
				half3 color = GlobalIllumination(brdfData, inputData.bakedGI, surfaceData.occlusion, inputData.normalWS, inputData.viewDirectionWS);
				return BRDFDataToGbuffer(brdfData, inputData, surfaceData.smoothness, surfaceData.emission + color);
#endif
				
			}


			ENDHLSL
		}

		Pass
		{
			Name "DepthOnly"
			Tags{"LightMode" = "DepthOnly"}

			ZWrite On
			ColorMask 0
			Cull Back

			HLSLPROGRAM
			#pragma require geometry
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma vertex vert
			#pragma geometry geom
			#pragma fragment DepthOnlyFragment

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local_fragment _ALPHATEST_ON
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma multi_compile _ DOTS_INSTANCING_ON

			float4 _MainTex_ST;

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "LeafEffectCommon.hlsl"

			struct Attributes
			{
				float4 position     : POSITION;
				float3 normalOS     : NORMAL;
				float2 texcoord     : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv           : TEXCOORD0;
				float4 normalWS_layer : TEXCOORD1;
				float4 positionCS   : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			void AppendShellVertex(inout TriangleStream<Varyings> stream, Attributes input, int index)
			{
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, input.position).xyz;
				float3 normalOS = normalize(input.normalOS);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				ApplyShell(positionWS, normalWS, index);

				output.positionCS = TransformWorldToHClip(positionWS);
				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), (float)(index) / _ShellAmount);

				stream.Append(output);
			}

			#include "LeafEffectURP.hlsl"

			half4 DepthOnlyFragment(Varyings input) : SV_TARGET
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
				ClipShell(input.uv, input.normalWS_layer.w);
				return 0;
			}

			ENDHLSL
		}

		// This pass is used when drawing to a _CameraNormalsTexture texture
		Pass
		{
			Name "DepthNormals"
			Tags{"LightMode" = "DepthNormals"}

			ZWrite On
			Cull Back

			HLSLPROGRAM
			#pragma require geometry
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma vertex vert
			#pragma geometry geom
			#pragma fragment DepthNormalsFragment

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma multi_compile _ DOTS_INSTANCING_ON

			float4 _MainTex_ST;

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "LeafEffectCommon.hlsl"

			struct Attributes
			{
				float4 positionOS     : POSITION;
				float2 texcoord     : TEXCOORD0;
				float3 normal       : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float4 positionCS   : SV_POSITION;
				float2 uv           : TEXCOORD1;
				half4 normalWS_layer     : TEXCOORD2;

				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			void AppendShellVertex(inout TriangleStream<Varyings> stream, Attributes input, int index)
			{
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, input.positionOS).xyz;
				float3 normalOS = normalize(input.normal);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				ApplyShell(positionWS, normalWS, index);

				output.positionCS = TransformWorldToHClip(positionWS);
				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), (float)(index) / _ShellAmount);

				stream.Append(output);
			}

			#include "LeafEffectURP.hlsl"

			half4 DepthNormalsFragment(Varyings input) : SV_TARGET
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

				ClipShell(input.uv, input.normalWS_layer.w);

				#if defined(_GBUFFER_NORMALS_OCT)
					float3 normalWS = normalize(input.normalWS_layer.xyz);
					float2 octNormalWS = PackNormalOctQuadEncode(normalWS);           // values between [-1, +1], must use fp32 on some platforms
					float2 remappedOctNormalWS = saturate(octNormalWS * 0.5 + 0.5);   // values between [ 0,  1]
					half3 packedNormalWS = PackFloat2To888(remappedOctNormalWS);      // values between [ 0,  1]
					return half4(packedNormalWS, 0.0);
				#else
					float3 normalWS = input.normalWS_layer.xyz;
					return half4(NormalizeNormalPerPixel(normalWS), 0.0);
				#endif
			}

			ENDHLSL
		}
	}


    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
			Tags { "LightMode" = "ForwardBase" }

			ZWrite On
			Cull Back
            CGPROGRAM
			#pragma require geometry
			#pragma vertex vert
			#pragma geometry geom 
            #pragma fragment frag
			#pragma target 5.0
            // make fog work
            #pragma multi_compile_fog
			#pragma multi_compile _ LIGHTPROBE_SH

			#define FUR_SHELL

            #include "UnityCG.cginc"
			#include "UnityStandardUtils.cginc"
			#include "UnityShadowLibrary.cginc"
			#include "UnityStandardCore.cginc"
			#include "UnityStandardInput.cginc"

			#include "LeafEffectCommon.hlsl"
			#include "LeafEffectBRP.hlsl"

			Attributes vert(Attributes v)
			{
				return v;
			}

			void AppendShellVertex(inout TriangleStream<Varyings> stream, Attributes v, int index)
			{
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, v.positionOS).xyz;
				float3 normalOS = normalize(v.normalOS);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				ApplyShell(positionWS, normalWS, index);
				
				float4 positionCS = UnityWorldToClipPos(float4(positionWS,1));

				output.positionCS = positionCS;
				output.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), (float)(index) / _ShellAmount);
				output.positionWS = positionWS;

				UNITY_TRANSFER_FOG(output, output.positionCS);

				stream.Append(output);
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

            ENDCG
        }
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
			Tags { "LightMode" = "ForwardBase" }

			ZWrite On
			Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
			#pragma target 2.0
            // make fog work
            #pragma multi_compile_fog
			#pragma multi_compile _ LIGHTPROBE_SH


            #include "UnityCG.cginc"
			#include "UnityStandardUtils.cginc"
			#include "UnityShadowLibrary.cginc"
			#include "UnityStandardCore.cginc"
			#include "UnityStandardInput.cginc"

			#include "LeafEffectCommon.hlsl"
			#include "LeafEffectBRP.hlsl"

			Varyings vert (Attributes v)
            {
				Varyings output = (Varyings)0;

				float3 positionWS = mul(unity_ObjectToWorld, v.positionOS);
				float3 normalOS = normalize(v.normalOS);
				float3 normalWS = mul((float3x3)unity_ObjectToWorld, normalOS);

				float4 positionCS = UnityWorldToClipPos(float4(positionWS,1));

				output.positionCS = positionCS;
				output.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				output.normalWS_layer = float4(normalize(normalWS), 1);
				output.positionWS = positionWS;

                return output;
            }

            ENDCG
        }
    }
}
