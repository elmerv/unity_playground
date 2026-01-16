Shader "FluidFrenzy/Samples/Interceptor"
{
    Properties
    {
		_Color("Color", Color) = (1,1,1,1)
		_Color2("Color", Color) = (1,1,1,1)
		_MainTex("AlbedoAO", 2D) = "black" {}

		_MetallicSmoothnessTex("Metallic(R) Smoothness(G) Livery1(B) Livery2(A)", 2D) = "white"{}

		_BumpScale("Scale", Float) = 1.0
		[Normal] _BumpMap("Normal Map", 2D) = "bump" {}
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
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local _NORMALMAP

			// -------------------------------------
			// Universal Pipeline keywords
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
			#pragma multi_compile_fragment _ _SHADOWS_SOFT
			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
			#pragma multi_compile_fragment _ _DBUFFER_MRT1 _DBUFFER_MRT2 _DBUFFER_MRT3
			#pragma multi_compile_fragment _ _LIGHT_LAYERS
			#pragma multi_compile_fragment _ _LIGHT_COOKIES
			#pragma multi_compile _ _CLUSTERED_RENDERING
			#pragma multi_compile _ _FORWARD_PLUS

			// -------------------------------------
			// Unity defined keywords
			#pragma multi_compile_fog

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#pragma vertex LitPassVertex
			#pragma fragment LitPassFragment


			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

			// GLES2 has limited amount of interpolators
			#if defined(_PARALLAXMAP) && !defined(SHADER_API_GLES)
			#define REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR
			#endif

			#if (defined(_NORMALMAP) || (defined(_PARALLAXMAP) && !defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR))) || defined(_DETAIL)
			#define REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR
			#endif

			float4 _Color;
			float4 _Color2;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _MetallicSmoothnessTex;
			sampler2D _AOTex;
			sampler2D _BumpMap;
			float _BumpScale;

			inline void InitializeStandardLitSurfaceDataInterceptor(float2 uv, out SurfaceData outSurfaceData)
			{
				float4 albedo = tex2D(_MainTex, uv);
				float4 metallicSmoothness = tex2D(_MetallicSmoothnessTex, uv);
				float ao = albedo.a;

				float3 normal = UnpackNormalScale(tex2D(_BumpMap, uv), _BumpScale);

				float3 color = lerp(albedo.rgb, _Color.rgb, metallicSmoothness.b);
				color = lerp(color, _Color2.rgb, metallicSmoothness.a);

				outSurfaceData.alpha = 1;
				outSurfaceData.albedo = color.rgb;
				outSurfaceData.specular = half3(0.0, 0.0, 0.0);;
				outSurfaceData.metallic = metallicSmoothness.r;
				outSurfaceData.smoothness = metallicSmoothness.g;
				outSurfaceData.normalTS = normal;
				outSurfaceData.occlusion = ao;

				outSurfaceData.emission = half3(0.0, 0.0, 0.0);;
				outSurfaceData.clearCoatMask = half(0.0);
				outSurfaceData.clearCoatSmoothness = half(0.0);
			}

			// keep this file in sync with LitGBufferPass.hlsl

			struct Attributes
			{
				float4 positionOS   : POSITION;
				float3 normalOS     : NORMAL;
				float4 tangentOS    : TANGENT;
				float2 texcoord     : TEXCOORD0;
				float2 staticLightmapUV   : TEXCOORD1;
				float2 dynamicLightmapUV  : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv                       : TEXCOORD0;

			#if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
				float3 positionWS               : TEXCOORD1;
			#endif

				float3 normalWS                 : TEXCOORD2;
			#if defined(REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR)
				half4 tangentWS                : TEXCOORD3;    // xyz: tangent, w: sign
			#endif

			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				half4 fogFactorAndVertexLight   : TEXCOORD5; // x: fogFactor, yzw: vertex light
			#else
				half  fogFactor                 : TEXCOORD5;
			#endif

			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				float4 shadowCoord              : TEXCOORD6;
			#endif

			#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
				half3 viewDirTS                : TEXCOORD7;
			#endif

				DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 8);
			#ifdef DYNAMICLIGHTMAP_ON
				float2  dynamicLightmapUV : TEXCOORD9; // Dynamic lightmap UVs
			#endif

				float4 positionCS               : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			void InitializeInputData(Varyings input, half3 normalTS, out InputData inputData)
			{
				inputData = (InputData)0;

			#if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
				inputData.positionWS = input.positionWS;
			#endif

				half3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
			#if defined(_NORMALMAP) || defined(_DETAIL)
				float sgn = input.tangentWS.w;      // should be either +1 or -1
				float3 bitangent = sgn * cross(input.normalWS.xyz, input.tangentWS.xyz);
				half3x3 tangentToWorld = half3x3(input.tangentWS.xyz, bitangent.xyz, input.normalWS.xyz);

				#if defined(_NORMALMAP)
				inputData.tangentToWorld = tangentToWorld;
				#endif
				inputData.normalWS = TransformTangentToWorld(normalTS, tangentToWorld);
			#else
				inputData.normalWS = input.normalWS;
			#endif

				inputData.normalWS = NormalizeNormalPerPixel(inputData.normalWS);
				inputData.viewDirectionWS = viewDirWS;

			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				inputData.shadowCoord = input.shadowCoord;
			#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
				inputData.shadowCoord = TransformWorldToShadowCoord(inputData.positionWS);
			#else
				inputData.shadowCoord = float4(0, 0, 0, 0);
			#endif
		#if UNITY_VERSION >= 202100
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactorAndVertexLight.x);
				inputData.vertexLighting = input.fogFactorAndVertexLight.yzw;
			#else
				inputData.fogCoord = InitializeInputDataFog(float4(input.positionWS, 1.0), input.fogFactor);
			#endif
		#else
				inputData.fogCoord = input.fogFactor;
		#endif

			#if defined(DYNAMICLIGHTMAP_ON)
				inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.dynamicLightmapUV, input.vertexSH, inputData.normalWS);
			#else
				inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, inputData.normalWS);
			#endif

				inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
				inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);

				#if defined(DEBUG_DISPLAY)
				#if defined(DYNAMICLIGHTMAP_ON)
				inputData.dynamicLightmapUV = input.dynamicLightmapUV;
				#endif
				#if defined(LIGHTMAP_ON)
				inputData.staticLightmapUV = input.staticLightmapUV;
				#else
				inputData.vertexSH = input.vertexSH;
				#endif
				#endif
			}

			///////////////////////////////////////////////////////////////////////////////
			//                  Vertex and Fragment functions                            //
			///////////////////////////////////////////////////////////////////////////////

			// Used in Standard (Physically Based) shader
			Varyings LitPassVertex(Attributes input)
			{
				Varyings output = (Varyings)0;

				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);

				// normalWS and tangentWS already normalize.
				// this is required to avoid skewing the direction during interpolation
				// also required for per-vertex lighting and SH evaluation
				VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);

				half3 vertexLight = VertexLighting(vertexInput.positionWS, normalInput.normalWS);

				half fogFactor = 0;
				#if !defined(_FOG_FRAGMENT)
					fogFactor = ComputeFogFactor(vertexInput.positionCS.z);
				#endif

				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);

				// already normalized from normal transform to WS.
				output.normalWS = normalInput.normalWS;
			#if defined(REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR) || defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
				real sign = input.tangentOS.w * GetOddNegativeScale();
				half4 tangentWS = half4(normalInput.tangentWS.xyz, sign);
			#endif
			#if defined(REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR)
				output.tangentWS = tangentWS;
			#endif

			#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
				half3 viewDirWS = GetWorldSpaceNormalizeViewDir(vertexInput.positionWS);
				half3 viewDirTS = GetViewDirectionTangentSpace(tangentWS, output.normalWS, viewDirWS);
				output.viewDirTS = viewDirTS;
			#endif

				OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
			#ifdef DYNAMICLIGHTMAP_ON
				output.dynamicLightmapUV = input.dynamicLightmapUV.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
			#endif
				OUTPUT_SH(output.normalWS.xyz, output.vertexSH);
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				output.fogFactorAndVertexLight = half4(fogFactor, vertexLight);
			#else
				output.fogFactor = fogFactor;
			#endif

			#if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
				output.positionWS = vertexInput.positionWS;
			#endif

			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				output.shadowCoord = GetShadowCoord(vertexInput);
			#endif

				output.positionCS = vertexInput.positionCS;

				return output;
			}


			// Used in Standard (Physically Based) shader
			half4 LitPassFragment(Varyings input) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

			#if defined(_PARALLAXMAP)
			#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
				half3 viewDirTS = input.viewDirTS;
			#else
				half3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
				half3 viewDirTS = GetViewDirectionTangentSpace(input.tangentWS, input.normalWS, viewDirWS);
			#endif
				ApplyPerPixelDisplacement(viewDirTS, input.uv);
			#endif

				SurfaceData surfaceData;
				InitializeStandardLitSurfaceDataInterceptor(input.uv, surfaceData);

				InputData inputData;
				InitializeInputData(input, surfaceData.normalTS, inputData);

			#ifdef _DBUFFER
				ApplyDecalToSurfaceData(input.positionCS, surfaceData, inputData);
			#endif

				half4 color = UniversalFragmentPBR(inputData, surfaceData);

				color.rgb = MixFog(color.rgb, inputData.fogCoord);
				color.a = 1;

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

			#pragma vertex ShadowPassVertex
			#pragma fragment ShadowPassFragment

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"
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
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local _NORMALMAP

			#pragma shader_feature_local_fragment _SPECULARHIGHLIGHTS_OFF
			#pragma shader_feature_local_fragment _ENVIRONMENTREFLECTIONS_OFF
			#pragma shader_feature_local_fragment _SPECULAR_SETUP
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

#if UNITY_VERSION > 60000000
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
#endif


			// -------------------------------------
			// Unity defined keywords
			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#pragma vertex LitGBufferPassVertex
			#pragma fragment LitGBufferPassFragment



			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityGBuffer.hlsl"

			float4 _Color;
			float4 _Color2;
			sampler2D _MainTex;
			float4 _MainTex_ST;
			sampler2D _MetallicSmoothnessTex;
			sampler2D _AOTex;
			sampler2D _BumpMap;
			float _BumpScale;

			inline void InitializeStandardLitSurfaceDataInterceptor(float2 uv, out SurfaceData outSurfaceData)
			{
				float4 albedo = tex2D(_MainTex, uv);
				float4 metallicSmoothness = tex2D(_MetallicSmoothnessTex, uv);
				float ao = albedo.a;

				float3 normal = UnpackNormalScale(tex2D(_BumpMap, uv), _BumpScale);

				float3 color = lerp(albedo.rgb, _Color.rgb, metallicSmoothness.b);
				color = lerp(color, _Color2.rgb, metallicSmoothness.a);

				outSurfaceData.alpha = 1;
				outSurfaceData.albedo = color.rgb;
				outSurfaceData.specular = half3(0.0, 0.0, 0.0);;
				outSurfaceData.metallic = metallicSmoothness.r;
				outSurfaceData.smoothness = metallicSmoothness.g;
				outSurfaceData.normalTS = normal;
				outSurfaceData.occlusion = ao;

				outSurfaceData.emission = half3(0.0, 0.0, 0.0);;
				outSurfaceData.clearCoatMask = half(0.0);
				outSurfaceData.clearCoatSmoothness = half(0.0);
			}


			// TODO: Currently we support viewDirTS caclulated in vertex shader and in fragments shader.
			// As both solutions have their advantages and disadvantages (etc. shader target 2.0 has only 8 interpolators).
			// We need to find out if we can stick to one solution, which we needs testing.
			// So keeping this until I get manaul QA pass.
			#if defined(_PARALLAXMAP) && (SHADER_TARGET >= 30)
			#define REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR
			#endif

			#if (defined(_NORMALMAP) || (defined(_PARALLAXMAP) && !defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR))) || defined(_DETAIL)
			#define REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR
			#endif

			// keep this file in sync with LitForwardPass.hlsl

			struct Attributes
			{
				float4 positionOS   : POSITION;
				float3 normalOS     : NORMAL;
				float4 tangentOS    : TANGENT;
				float2 texcoord     : TEXCOORD0;
				float2 staticLightmapUV   : TEXCOORD1;
				float2 dynamicLightmapUV  : TEXCOORD2;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv                       : TEXCOORD0;

			#if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
				float3 positionWS               : TEXCOORD1;
			#endif

				half3 normalWS                  : TEXCOORD2;
			#if defined(REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR)
				half4 tangentWS                 : TEXCOORD3;    // xyz: tangent, w: sign
			#endif
			#ifdef _ADDITIONAL_LIGHTS_VERTEX
				half3 vertexLighting            : TEXCOORD4;    // xyz: vertex lighting
			#endif

			#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
				float4 shadowCoord              : TEXCOORD5;
			#endif

			#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
				half3 viewDirTS                 : TEXCOORD6;
			#endif

				DECLARE_LIGHTMAP_OR_SH(staticLightmapUV, vertexSH, 7);
			#ifdef DYNAMICLIGHTMAP_ON
				float2  dynamicLightmapUV       : TEXCOORD8; // Dynamic lightmap UVs
			#endif

				float4 positionCS               : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			void InitializeInputData(Varyings input, half3 normalTS, out InputData inputData)
			{
				inputData = (InputData)0;

				#if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
					inputData.positionWS = input.positionWS;
				#endif
#if UNITY_VERSION >= 202100
				inputData.positionCS = input.positionCS;
#endif
				half3 viewDirWS = GetWorldSpaceNormalizeViewDir(input.positionWS);
				#if defined(_NORMALMAP) || defined(_DETAIL)
					float sgn = input.tangentWS.w;      // should be either +1 or -1
					float3 bitangent = sgn * cross(input.normalWS.xyz, input.tangentWS.xyz);
					inputData.normalWS = TransformTangentToWorld(normalTS, half3x3(input.tangentWS.xyz, bitangent.xyz, input.normalWS.xyz));
				#else
					inputData.normalWS = input.normalWS;
				#endif

				inputData.normalWS = NormalizeNormalPerPixel(inputData.normalWS);
				inputData.viewDirectionWS = viewDirWS;

				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					inputData.shadowCoord = input.shadowCoord;
				#elif defined(MAIN_LIGHT_CALCULATE_SHADOWS)
					inputData.shadowCoord = TransformWorldToShadowCoord(inputData.positionWS);
				#else
					inputData.shadowCoord = float4(0, 0, 0, 0);
				#endif

				inputData.fogCoord = 0.0; // we don't apply fog in the guffer pass

				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					inputData.vertexLighting = input.vertexLighting.xyz;
				#else
					inputData.vertexLighting = half3(0, 0, 0);
				#endif

			#if defined(DYNAMICLIGHTMAP_ON)
				inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.dynamicLightmapUV, input.vertexSH, inputData.normalWS);
			#else
				inputData.bakedGI = SAMPLE_GI(input.staticLightmapUV, input.vertexSH, inputData.normalWS);
			#endif

				inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);
				inputData.shadowMask = SAMPLE_SHADOWMASK(input.staticLightmapUV);
			}

			///////////////////////////////////////////////////////////////////////////////
			//                  Vertex and Fragment functions                            //
			///////////////////////////////////////////////////////////////////////////////

			// Used in Standard (Physically Based) shader
			Varyings LitGBufferPassVertex(Attributes input)
			{
				Varyings output = (Varyings)0;

				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				VertexPositionInputs vertexInput = GetVertexPositionInputs(input.positionOS.xyz);

				// normalWS and tangentWS already normalize.
				// this is required to avoid skewing the direction during interpolation
				// also required for per-vertex lighting and SH evaluation
				VertexNormalInputs normalInput = GetVertexNormalInputs(input.normalOS, input.tangentOS);

				output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);

				// already normalized from normal transform to WS.
				output.normalWS = normalInput.normalWS;

				#if defined(REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR) || defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
					real sign = input.tangentOS.w * GetOddNegativeScale();
					half4 tangentWS = half4(normalInput.tangentWS.xyz, sign);
				#endif

				#if defined(REQUIRES_WORLD_SPACE_TANGENT_INTERPOLATOR)
					output.tangentWS = tangentWS;
				#endif

				#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
					half3 viewDirWS = GetWorldSpaceNormalizeViewDir(vertexInput.positionWS);
					half3 viewDirTS = GetViewDirectionTangentSpace(tangentWS, output.normalWS, viewDirWS);
					output.viewDirTS = viewDirTS;
				#endif

				OUTPUT_LIGHTMAP_UV(input.staticLightmapUV, unity_LightmapST, output.staticLightmapUV);
			#ifdef DYNAMICLIGHTMAP_ON
				output.dynamicLightmapUV = input.dynamicLightmapUV.xy * unity_DynamicLightmapST.xy + unity_DynamicLightmapST.zw;
			#endif
				OUTPUT_SH(output.normalWS.xyz, output.vertexSH);

				#ifdef _ADDITIONAL_LIGHTS_VERTEX
					half3 vertexLight = VertexLighting(vertexInput.positionWS, normalInput.normalWS);
					output.vertexLighting = vertexLight;
				#endif

				#if defined(REQUIRES_WORLD_SPACE_POS_INTERPOLATOR)
					output.positionWS = vertexInput.positionWS;
				#endif

				#if defined(REQUIRES_VERTEX_SHADOW_COORD_INTERPOLATOR)
					output.shadowCoord = GetShadowCoord(vertexInput);
				#endif

				output.positionCS = vertexInput.positionCS;

				return output;
			}

			// Used in Standard (Physically Based) shader
			FragmentOutput LitGBufferPassFragment(Varyings input)
			{
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

			#if defined(_PARALLAXMAP)
			#if defined(REQUIRES_TANGENT_SPACE_VIEW_DIR_INTERPOLATOR)
				half3 viewDirTS = input.viewDirTS;
			#else
				half3 viewDirTS = GetViewDirectionTangentSpace(input.tangentWS, input.normalWS, input.viewDirWS);
			#endif
				ApplyPerPixelDisplacement(viewDirTS, input.uv);
			#endif

				SurfaceData surfaceData;
				InitializeStandardLitSurfaceDataInterceptor(input.uv, surfaceData);

				InputData inputData;
				InitializeInputData(input, surfaceData.normalTS, inputData);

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
half3color=GlobalIllumination(brdfData,inputData.bakedGI,surfaceData.occlusion,inputData.normalWS,inputData.viewDirectionWS);
returnBRDFDataToGbuffer(brdfData,inputData,surfaceData.smoothness,surfaceData.emission+color);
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
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma vertex DepthOnlyVertex
			#pragma fragment DepthOnlyFragment

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local_fragment _ALPHATEST_ON
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/DepthOnlyPass.hlsl"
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
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma vertex DepthNormalsVertex
			#pragma fragment DepthNormalsFragment

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local _NORMALMAP
			#pragma shader_feature_local _PARALLAXMAP
			#pragma shader_feature_local _ _DETAIL_MULX2 _DETAIL_SCALED
			#pragma shader_feature_local_fragment _ALPHATEST_ON
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#if UNITY_VERSION >= 202100
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
#else
			#include "Packages/com.unity.render-pipelines.universal/Shaders/DepthNormalsPass.hlsl"
#endif
			ENDHLSL
		}
	}

    SubShader
    {
        LOD 100
		Blend One Zero
		CGPROGRAM
		#pragma surface surf Standard 
		#pragma multi_compile_instancing

		#pragma target 3.0
		#include "UnityPBSLighting.cginc"


		float4 _Color;
		float4 _Color2;
		sampler2D _MainTex;
		sampler2D _MetallicSmoothnessTex;
		sampler2D _AOTex;
		sampler2D _BumpMap;
		float _BumpScale;

		struct Input {
			float2 uv_MainTex;
		};

		void surf(Input IN, inout SurfaceOutputStandard o) {

			float4 albedo = tex2D(_MainTex, IN.uv_MainTex);
			float4 metallicSmoothness = tex2D(_MetallicSmoothnessTex, IN.uv_MainTex);
			float ao = albedo.a;

			float3 normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);

			float3 color = lerp(albedo.rgb, _Color.rgb, metallicSmoothness.b);
			color = lerp(color, _Color2, metallicSmoothness.a);
			o.Albedo = color;
			o.Alpha = 1;
			o.Smoothness = metallicSmoothness.g;
			o.Metallic = metallicSmoothness.r;
			o.Occlusion = ao;
			o.Emission = 0;
			o.Normal = normal;
		}
		ENDCG
    }
	Fallback "VertexLit"
}
