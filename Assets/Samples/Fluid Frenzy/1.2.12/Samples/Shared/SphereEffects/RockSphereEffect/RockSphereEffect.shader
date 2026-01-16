Shader "FluidFrenzy/Samples/RockSphereEffect" {
	Properties{

		[MainTexture] _BaseMap("Albedo (URP)", 2D) = "white" {}
		[MainColor] _BaseColor("Color (URP)", Color) = (1,1,1,1)

		_TesselationUniform("Tesselation Factor", Float) = 1
		_Color("Color", Color) = (1,1,1,1)
		_MainTex("Albedo", 2D) = "white" {}

		_Cutoff("Alpha Cutoff", Range(0.0, 1.0)) = 0.5

		_Glossiness("Smoothness", Range(0.0, 1.0)) = 0.5
		_GlossMapScale("Smoothness Scale", Range(0.0, 1.0)) = 1.0

		_Smoothness("Smoothness (URP)", Range(0.0, 1.0)) = 0.5
		_SmoothnessTextureChannel("Smoothness texture channel", Float) = 0

		[Enum(Metallic Alpha,0,Albedo Alpha,1)] _SmoothnessTextureChannel("Smoothness texture channel", Float) = 0

		[Gamma] _Metallic("Metallic", Range(0.0, 1.0)) = 0.0
		_MetallicGlossMap("Metallic", 2D) = "white" {}

		[ToggleOff] _SpecularHighlights("Specular Highlights", Float) = 1.0
		[ToggleOff] _GlossyReflections("Glossy Reflections", Float) = 1.0

		_BumpScale("Scale", Float) = 1.0
		[Normal] _BumpMap("Normal Map", 2D) = "bump" {}

		_Parallax("Height Scale", Range(0.005, 0.08)) = 0.02
		_ParallaxMap("Height Map", 2D) = "black" {}

		_OcclusionStrength("Strength", Range(0.0, 1.0)) = 1.0
		_OcclusionMap("Occlusion", 2D) = "white" {}

		_EmissionColor("Color", Color) = (0,0,0)
		_EmissionMap("Emission", 2D) = "white" {}

		_DetailMask("Detail Mask", 2D) = "white" {}

		_DetailAlbedoMap("Detail Albedo x2", 2D) = "grey" {}
		_DetailNormalMapScale("Scale", Float) = 1.0
		[Normal] _DetailNormalMap("Normal Map", 2D) = "bump" {}

		[Enum(UV0,0,UV1,1)] _UVSec("UV Set for secondary textures", Float) = 0

		// Blending state
		[HideInInspector] _Mode("__mode", Float) = 0.0
		[HideInInspector] _SrcBlend("__src", Float) = 1.0
		[HideInInspector] _DstBlend("__dst", Float) = 0.0
		[HideInInspector] _ZWrite("__zw", Float) = 1.0

		_DisplacementScale("Displacement Scale", Range(0.005, 1)) = 0.02
		_DisplacementMap("Displacement Map", 2D) = "black" {}

		[ToggleUI] _ReceiveShadows("Receive Shadows", Float) = 1.0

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

			Blend[_SrcBlend][_DstBlend]
			ZWrite[_ZWrite]
			Cull[_Cull]

			HLSLPROGRAM
			#pragma require tessellation
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local _NORMALMAP
			#pragma shader_feature_local _PARALLAXMAP
			#pragma shader_feature_local _RECEIVE_SHADOWS_OFF
			#pragma shader_feature_local _ _DETAIL_MULX2 _DETAIL_SCALED
			#pragma shader_feature_local_fragment _SURFACE_TYPE_TRANSPARENT
			#pragma shader_feature_local_fragment _ALPHATEST_ON
			#pragma shader_feature_local_fragment _ALPHAPREMULTIPLY_ON
			#pragma shader_feature_local_fragment _EMISSION
			#pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
			#pragma shader_feature_local_fragment _OCCLUSIONMAP
			#pragma shader_feature_local_fragment _SPECULARHIGHLIGHTS_OFF
			#pragma shader_feature_local_fragment _ENVIRONMENTREFLECTIONS_OFF
			#pragma shader_feature_local_fragment _SPECULAR_SETUP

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

			#pragma multi_compile_fog

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#pragma vertex TessVertexProgram
			#pragma hull HullProgram
			#pragma domain DomainProgram
			#pragma fragment LitPassFragment

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

			#define _MainTex_ST _BaseMap_ST
			#undef SAMPLE_DEPTH_TEXTURE
            #undef SAMPLE_DEPTH_TEXTURE_LOD
            #undef GLOBAL_CBUFFER_START
			#include "HLSLSupport.cginc"
			#include "RockSphereEffectCommon.hlsl"

			//Not the actual vertex program, is function called by the domain program to do all the stuff the vertex normally does 
			Varyings DomainVert(Attributes v)
			{
				ApplyDisplacement(v.positionOS, v.tangentOS, v.texcoord, v.normalOS);
				return LitPassVertex(v);
			}

			[UNITY_domain("tri")]
			Varyings DomainProgram(
				TesFact factors,
				OutputPatch<Attributes, 3> patch,
				float3 barycentrCoords : SV_DomainLocation,
				uint pid : SV_PrimitiveID
			) {
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[0]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[1]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[2]);

				Attributes data;

			#define DOMAIN_INTERPOLATE(fieldName) data.fieldName = \
				patch[0].fieldName * barycentrCoords.x + \
				patch[1].fieldName * barycentrCoords.y + \
				patch[2].fieldName * barycentrCoords.z;

				DOMAIN_INTERPOLATE(positionOS);
				DOMAIN_INTERPOLATE(texcoord);

				DOMAIN_INTERPOLATE(normalOS);
				DOMAIN_INTERPOLATE(tangentOS);
				UNITY_TRANSFER_VERTEX_OUTPUT_STEREO(patch[0], data)

				return DomainVert(data);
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
			Cull[_Cull]

			HLSLPROGRAM
			#pragma require tessellation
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

			#pragma vertex TessVertexProgram
			#pragma hull HullProgram
			#pragma domain DomainProgram
			#pragma fragment ShadowPassFragment

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/ShadowCasterPass.hlsl"

			#define _MainTex_ST _BaseMap_ST

			#undef SAMPLE_DEPTH_TEXTURE
            #undef SAMPLE_DEPTH_TEXTURE_LOD
            #undef GLOBAL_CBUFFER_START
			#include "HLSLSupport.cginc"
			#include "RockSphereEffectCommon.hlsl"

			//Not the actual vertex program, is function called by the domain program to do all the stuff the vertex normally does 
			Varyings DomainVert(Attributes v)
			{
				float4 tangentOS = 0;
				ApplyDisplacement(v.positionOS, tangentOS, v.texcoord, v.normalOS);
				return ShadowPassVertex(v);
			}

			[UNITY_domain("tri")]
			Varyings DomainProgram(
				TesFact factors,
				OutputPatch<Attributes, 3> patch,
				float3 barycentrCoords : SV_DomainLocation,
				uint pid : SV_PrimitiveID
			) {
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[0]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[1]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[2]);

				Attributes data;

			#define DOMAIN_INTERPOLATE(fieldName) data.fieldName = \
				patch[0].fieldName * barycentrCoords.x + \
				patch[1].fieldName * barycentrCoords.y + \
				patch[2].fieldName * barycentrCoords.z;

				DOMAIN_INTERPOLATE(positionOS);
				DOMAIN_INTERPOLATE(texcoord);

				DOMAIN_INTERPOLATE(normalOS);
				UNITY_TRANSFER_VERTEX_OUTPUT_STEREO(patch[0], data)

				return DomainVert(data);
			}

			ENDHLSL
		}

		Pass
		{
			// Lightmode matches the ShaderPassName set in UniversalRenderPipeline.cs. SRPDefaultUnlit and passes with
			// no LightMode tag are also rendered by Universal Render Pipeline
			Name "GBuffer"
			Tags{"LightMode" = "UniversalGBuffer"}

			ZWrite[_ZWrite]
			ZTest LEqual
			Cull[_Cull]

			HLSLPROGRAM
			#pragma require tessellation
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			// -------------------------------------
			// Material Keywords
			#pragma shader_feature_local _NORMALMAP
			#pragma shader_feature_local_fragment _ALPHATEST_ON
			//#pragma shader_feature_local_fragment _ALPHAPREMULTIPLY_ON
			#pragma shader_feature_local_fragment _EMISSION
			#pragma shader_feature_local_fragment _METALLICSPECGLOSSMAP
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
			#pragma shader_feature_local_fragment _OCCLUSIONMAP
			#pragma shader_feature_local _PARALLAXMAP
			#pragma shader_feature_local _ _DETAIL_MULX2 _DETAIL_SCALED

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

			// -------------------------------------
			// Unity defined keywords
			#pragma multi_compile _ LIGHTMAP_SHADOW_MIXING
			#pragma multi_compile _ SHADOWS_SHADOWMASK
			#pragma multi_compile _ DIRLIGHTMAP_COMBINED
			#pragma multi_compile _ LIGHTMAP_ON
			#pragma multi_compile _ DYNAMICLIGHTMAP_ON
			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT

			//--------------------------------------
			// GPU Instancing
			#pragma multi_compile_instancing
			#pragma instancing_options renderinglayer
			#pragma multi_compile _ DOTS_INSTANCING_ON

			#pragma vertex TessVertexProgram
			#pragma hull HullProgram
			#pragma domain DomainProgram
			#pragma fragment LitGBufferPassFragment

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitGBufferPass.hlsl"

			#define _MainTex_ST _BaseMap_ST
			#undef SAMPLE_DEPTH_TEXTURE
            #undef SAMPLE_DEPTH_TEXTURE_LOD
            #undef GLOBAL_CBUFFER_START
			#include "HLSLSupport.cginc"
			#include "RockSphereEffectCommon.hlsl"

			//Not the actual vertex program, is function called by the domain program to do all the stuff the vertex normally does 
			Varyings DomainVert(Attributes v)
			{
				ApplyDisplacement(v.positionOS, v.tangentOS, v.texcoord, v.normalOS);
				return LitGBufferPassVertex(v);
			}

			[UNITY_domain("tri")]
			Varyings DomainProgram(
				TesFact factors,
				OutputPatch<Attributes, 3> patch,
				float3 barycentrCoords : SV_DomainLocation,
				uint pid : SV_PrimitiveID
			) {
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[0]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[1]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[2]);

				Attributes data;

			#define DOMAIN_INTERPOLATE(fieldName) data.fieldName = \
				patch[0].fieldName * barycentrCoords.x + \
				patch[1].fieldName * barycentrCoords.y + \
				patch[2].fieldName * barycentrCoords.z;

				DOMAIN_INTERPOLATE(positionOS);
				DOMAIN_INTERPOLATE(texcoord);
				DOMAIN_INTERPOLATE(tangentOS);

				DOMAIN_INTERPOLATE(normalOS);
				UNITY_TRANSFER_VERTEX_OUTPUT_STEREO(patch[0], data)

				return DomainVert(data);
			}

			ENDHLSL
		}

		Pass
		{
			Name "DepthOnly"
			Tags{"LightMode" = "DepthOnly"}

			ZWrite On
			ColorMask 0
			Cull[_Cull]

			HLSLPROGRAM
			#pragma require tessellation			
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma vertex TessVertexProgram
			#pragma hull HullProgram
			#pragma domain DomainProgram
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
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			struct Attributes
			{
				float4 position     : POSITION;
				float2 texcoord     : TEXCOORD0;
				float3 normalOS     : NORMAL;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct Varyings
			{
				float2 uv           : TEXCOORD0;
				float3 normalWS     : TEXCOORD1;
				float4 positionCS   : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			Varyings DepthOnlyVertex(Attributes input)
			{
				Varyings output = (Varyings)0;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

				output.uv = TRANSFORM_TEX(input.texcoord, _BaseMap);
				output.positionCS = TransformObjectToHClip(input.position.xyz);
				return output;
			}

			half4 DepthOnlyFragment(Varyings input) : SV_TARGET
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

				Alpha(SampleAlbedoAlpha(input.uv, TEXTURE2D_ARGS(_BaseMap, sampler_BaseMap)).a, _BaseColor, _Cutoff);
				return 0;
			}

			#define _MainTex_ST _BaseMap_ST
            #undef SAMPLE_DEPTH_TEXTURE
            #undef SAMPLE_DEPTH_TEXTURE_LOD
            #undef GLOBAL_CBUFFER_START
			#include "HLSLSupport.cginc"
			#include "RockSphereEffectCommon.hlsl"

			//Not the actual vertex program, is function called by the domain program to do all the stuff the vertex normally does 
			Varyings DomainVert(Attributes v)
			{
				float4 tangentOS = 0;
				ApplyDisplacement(v.position, tangentOS, v.texcoord, v.normalOS);
				return DepthOnlyVertex(v);
			}

			[UNITY_domain("tri")]
			Varyings DomainProgram(
				TesFact factors,
				OutputPatch<Attributes, 3> patch,
				float3 barycentrCoords : SV_DomainLocation,
				uint pid : SV_PrimitiveID
			) {
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[0]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[1]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[2]);

				Attributes data;

			#define DOMAIN_INTERPOLATE(fieldName) data.fieldName = \
				patch[0].fieldName * barycentrCoords.x + \
				patch[1].fieldName * barycentrCoords.y + \
				patch[2].fieldName * barycentrCoords.z;

				DOMAIN_INTERPOLATE(position);
				DOMAIN_INTERPOLATE(texcoord);
				DOMAIN_INTERPOLATE(normalOS);

				UNITY_TRANSFER_VERTEX_OUTPUT_STEREO(patch[0], data)

				return DomainVert(data);
			}

			ENDHLSL
		}

		// This pass is used when drawing to a _CameraNormalsTexture texture
		Pass
		{
			Name "DepthNormals"
			Tags{"LightMode" = "DepthNormals"}

			ZWrite On
			Cull[_Cull]

			HLSLPROGRAM
			#pragma require tessellation
			#pragma exclude_renderers gles gles3 glcore
			#pragma target 4.5

			#pragma vertex TessVertexProgram
			#pragma hull HullProgram
			#pragma domain LitDomainProgram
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

			#define _MainTex_ST _BaseMap_ST

			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
#if UNITY_VERSION >= 202100
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"
#else
			#include "Packages/com.unity.render-pipelines.universal/Shaders/DepthNormalsPass.hlsl"
#endif

            #undef SAMPLE_DEPTH_TEXTURE
            #undef SAMPLE_DEPTH_TEXTURE_LOD
            #undef GLOBAL_CBUFFER_START
			#include "HLSLSupport.cginc"
			#include "RockSphereEffectCommon.hlsl"

			//Not the actual vertex program, is function called by the domain program to do all the stuff the vertex normally does 
			Varyings DomainVert(Attributes v)
			{
#ifdef _TANGENT_TO_WORLD
				ApplyDisplacement(v.positionOS, v.tangentOS, v.texcoord, v.normalOS);
#else
				float4 tangentOS = float4(0, 0, 0, 0);
				ApplyDisplacement(v.positionOS, tangentOS, v.texcoord, v.normal);
#endif
				return DepthNormalsVertex(v);
			}

			[UNITY_domain("tri")]
			Varyings LitDomainProgram(
				TesFact factors,
				OutputPatch<Attributes, 3> patch,
				float3 barycentrCoords : SV_DomainLocation,
				uint pid : SV_PrimitiveID
			) {
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[0]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[1]);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(patch[2]);

				Attributes data;

			#define DOMAIN_INTERPOLATE(fieldName) data.fieldName = \
				patch[0].fieldName * barycentrCoords.x + \
				patch[1].fieldName * barycentrCoords.y + \
				patch[2].fieldName * barycentrCoords.z;

				DOMAIN_INTERPOLATE(positionOS);
				DOMAIN_INTERPOLATE(texcoord);

				DOMAIN_INTERPOLATE(normal);
				DOMAIN_INTERPOLATE(tangentOS);
				UNITY_TRANSFER_VERTEX_OUTPUT_STEREO(patch[0], data)

				return DomainVert(data);
			}
			ENDHLSL
		}

	}

	SubShader
	{
		Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }
		LOD 100

		Pass 
		{
			Name "FORWARD"
			Tags { "LightMode" = "ForwardBase" }

			Blend[_SrcBlend][_DstBlend]
			ZWrite[_ZWrite]

			CGPROGRAM

			#define UNITY_SETUP_BRDF_INPUT MetallicSetup
			#define Attributes VertexInput

			#include "UnityCG.cginc"
			#include "UnityStandardUtils.cginc"
			#include "UnityShadowLibrary.cginc"
			#include "UnityStandardCore.cginc"
			#include "UnityStandardInput.cginc"
			#include "UnityStandardCoreForward.cginc"

			#include "RockSphereEffectCommon.hlsl"

			#pragma require tessellation
			#pragma vertex TessVertexProgram
			#pragma hull HullProgram
			#pragma domain DomainProgram
			#pragma fragment fragForwardBase
			#pragma target 5.0

			#pragma shader_feature_local _NORMALMAP
			#pragma shader_feature_local _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
			#pragma shader_feature_fragment _EMISSION
			#pragma shader_feature_local _METALLICGLOSSMAP
			#pragma shader_feature_local_fragment _DETAIL_MULX2
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
			#pragma shader_feature_local_fragment _SPECULARHIGHLIGHTS_OFF
			#pragma shader_feature_local_fragment _GLOSSYREFLECTIONS_OFF
			#pragma shader_feature_local _PARALLAXMAP

			#pragma multi_compile_fwdbase
			#pragma multi_compile_fog
			#pragma multi_compile_instancing

			//Not the actual vertex program, is function called by the domain program to do all the stuff the vertex normally does 
			VertexOutputForwardBase DomainVert(Attributes v)
			{
#ifdef _TANGENT_TO_WORLD
				ApplyDisplacement(v.vertex, v.tangent, v.uv0, normalize(v.normal));
#else
				float4 tangent = float4(0, 0, 0, 0);
				ApplyDisplacement(v.vertex, tangent, v.uv0, v.normal);
#endif
				return vertForwardBase(v);
			}


			[UNITY_domain("tri")]
			VertexOutputForwardBase DomainProgram(
				TesFact factors,
				OutputPatch<Attributes, 3> patch,
				float3 barycentrCoords : SV_DomainLocation,
				uint pid : SV_PrimitiveID
			) {
				Attributes data;

			#define DOMAIN_INTERPOLATE(fieldName) data.fieldName = \
				patch[0].fieldName * barycentrCoords.x + \
				patch[1].fieldName * barycentrCoords.y + \
				patch[2].fieldName * barycentrCoords.z;

				DOMAIN_INTERPOLATE(vertex);
				DOMAIN_INTERPOLATE(uv0);
				DOMAIN_INTERPOLATE(uv1);
#if defined(DYNAMICLIGHTMAP_ON) || defined(UNITY_PASS_META)
				DOMAIN_INTERPOLATE(uv2);
#endif
				DOMAIN_INTERPOLATE(normal);
#ifdef _TANGENT_TO_WORLD
				DOMAIN_INTERPOLATE(tangent);
#endif
				return DomainVert(data);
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

			#pragma shader_feature_local _ _ALPHATEST_ON _ALPHABLEND_ON _ALPHAPREMULTIPLY_ON
			#pragma shader_feature_local _METALLICGLOSSMAP
			#pragma shader_feature_local_fragment _SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A
			#pragma skip_variants SHADOWS_SOFT
			#pragma multi_compile_shadowcaster

			#pragma vertex vertShadowCaster
			#pragma fragment fragShadowCaster

			#include "UnityStandardShadow.cginc"

			ENDCG
		}
	}

	Fallback "Standard"
}