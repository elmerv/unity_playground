using UnityEditor;
using UnityEngine;

#if FLUIDFRENZY_EDITOR_HDRP_SUPPORT
using PlatformSpecificShaderGUI = UnityEditor.Rendering.HighDefinition.UnlitShaderGraphGUI;
#else
using PlatformSpecificShaderGUI = UnityEditor.ShaderGUI;
#endif

namespace FluidFrenzy.Editor
{
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_rendering_components/#lava-shader")]
	public class FluidLavaShaderGUI : PlatformSpecificShaderGUI
	{
		private static class Styles
		{
			public static GUIContent lightIntensityText = EditorGUIUtility.TrTextContent("Light Intensity", "Scales the intensity of the light");
			public static GUIContent shadowMapText = EditorGUIUtility.TrTextContent("Shadows", "Enable/Disable Receive Shadows");

			public static GUIContent heatLutText = EditorGUIUtility.TrTextContent("Heat LUT", "Gradient Lookup Texture used to determine heat based on velocity");
			public static GUIContent heatLutScaleText = EditorGUIUtility.TrTextContent("Heat Scale", "Lookup Texture scale factor, scalesdown the velocity used to lookup");
			public static GUIContent albedoText = EditorGUIUtility.TrTextContent("Albedo", "Albedo (RGB) and Roughness(A)");
			public static GUIContent glossmapScaleText = EditorGUIUtility.TrTextContent("Smoothnes Scale", "Smoothness scale factor");
			public static GUIContent normalMapText = EditorGUIUtility.TrTextContent("Normal Map", "Normal Map");
			public static GUIContent emissionMapText = EditorGUIUtility.TrTextContent("Emission Map", "Emission Map used to scale down the velocty in the lookup texture");
			public static GUIContent emissionText = EditorGUIUtility.TrTextContent("Emission", "Emissive scalefrom the Heat LUT texture");
			public static GUIContent noiseText = EditorGUIUtility.TrTextContent("Noise", "Noise Texture used to hide texture tiling");
			
			public static GUIContent layerText = EditorGUIUtility.TrTextContent("Layer", "Layer to sample from the Fluid Simulation Height field");
			public static GUIContent linearClipOffsetText = EditorGUIUtility.TrTextContent("Linear Clip Offset", "Linear Offset applied to the clipspace Z to prevent clipping with close terrain surfaces.");
			public static GUIContent exponentialClipOffsetText = EditorGUIUtility.TrTextContent("Exponential Clip Offset", "Exponential/Depth Offset applied to the clipspace Z to prevent clipping with close terrain surfaces.");
			public static GUIContent fadeHeightText = EditorGUIUtility.TrTextContent("Fade Height", "The height where the lava will be fully faded out. Use this to soften edges.");


			public static GUIContent lightingText =		new GUIContent("Lighting");
			public static GUIContent lavaColorText =	new GUIContent("Lava Color");
			public static GUIContent materialPropText = new GUIContent("Material Properties");
			public static GUIContent renderingText =	new GUIContent("Rendering");
		}

		MaterialProperty heatLut = null;
		MaterialProperty heatlutScale = null;
		MaterialProperty albedoMap = null;
		MaterialProperty diffuseColor = null;
		MaterialProperty glossmapScale = null;
		MaterialProperty normalScale = null;
		MaterialProperty normalMap = null;
		MaterialProperty emissionMap = null;
		MaterialProperty emission = null;
		MaterialProperty noise = null;

		MaterialProperty lightIntensity = null;
		MaterialProperty shadowMap = null;
		MaterialProperty fadeHeight = null;
		MaterialProperty linearClipOffset = null;
		MaterialProperty exponentialClipOffset = null;
		MaterialProperty layer = null;

#if FLUIDFRENZY_EXTERNALCOMPATIBILITY_CURVEDWORLD
		// Curved Worlds
		MaterialProperty curvedWorldBendSettingsProperty = null;
#endif

		MaterialEditor m_MaterialEditor;

		private static bool foldoutLighting = true;
		private static bool foldoutLavaColor = true;
		private static bool foldoutMaterialProps = true;
		private static bool foldoutRendering = true;

		public void FindProperties(MaterialProperty[] props)
		{
			heatLut = FindProperty("_HeatLUT", props);
			heatlutScale = FindProperty("_LUTScale", props);
			albedoMap = FindProperty("_MainTex", props);
			diffuseColor = FindProperty("_Color", props);
			glossmapScale = FindProperty("_GlossMapScale", props);
			normalScale = FindProperty("_BumpScale", props);
			normalMap = FindProperty("_BumpMap", props);
			emissionMap = FindProperty("_EmissionMap", props);
			emission = FindProperty("_Emission", props);
			noise = FindProperty("_Noise", props, false);

			lightIntensity = FindProperty("_LightIntensity", props, false);
			shadowMap = FindProperty("_ShadowMap", props, false);
			layer = FindProperty("_Layer", props);
			linearClipOffset = FindProperty("_LinearClipOffset", props, false);
			exponentialClipOffset = FindProperty("_ExponentialClipOffset", props, false);
			fadeHeight = FindProperty("_FadeHeight", props);
#if FLUIDFRENZY_EXTERNALCOMPATIBILITY_CURVEDWORLD
			curvedWorldBendSettingsProperty = FindProperty("_CurvedWorldBendSettings", props, false);
#endif
		}

#if FLUIDFRENZY_EDITOR_HDRP_SUPPORT
		protected override void OnMaterialGUI(MaterialEditor materialEditor, MaterialProperty[] props)
#else
		public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] props)
#endif
		{
			FindProperties(props);
			m_MaterialEditor = materialEditor;
			Material material = materialEditor.target as Material;

			ShaderPropertiesGUI(material);
#if FLUIDFRENZY_EDITOR_HDRP_SUPPORT
			base.OnMaterialGUI(materialEditor, props);
#endif
		}

		public void ShaderPropertiesGUI(Material material)
		{
			// Use default labelWidth
			EditorGUIUtility.labelWidth = 0f;

			DrawCurvedWorldProperties();

			DrawLightingProperties();
			DrawLavaColorProperties();
			DrawMaterialProperties();
			DrawRenderingProperties();

			material.SetTextureScale(normalMap.name, material.GetTextureScale(albedoMap.name));
			material.SetTextureOffset(normalMap.name, material.GetTextureOffset(albedoMap.name));

			material.SetTextureScale(emissionMap.name, material.GetTextureScale(albedoMap.name));
			material.SetTextureOffset(emissionMap.name, material.GetTextureOffset(albedoMap.name));
			SetMaterialKeywords(material);
		}

		public void DrawCurvedWorldProperties()
		{

#if FLUIDFRENZY_EXTERNALCOMPATIBILITY_CURVEDWORLD
			if (curvedWorldBendSettingsProperty != null)
			{
				EditorExtensions.DrawHeader(new GUIContent("Curved World"));
				m_MaterialEditor.ShaderProperty(curvedWorldBendSettingsProperty, "Curved World");
			}
#endif
		}


		public void DrawLightingProperties()
		{
			if (lightIntensity != null)
			{
				if (EditorExtensions.DrawFoldoutHeader(ref foldoutLighting, Styles.lightingText))
				{

					m_MaterialEditor.ShaderProperty(lightIntensity, Styles.lightIntensityText);
					m_MaterialEditor.ShaderProperty(shadowMap, Styles.shadowMapText);
				}
				EditorGUILayout.Space();
				EditorGUILayout.EndFoldoutHeaderGroup();
			}
		}

		public void DrawLavaColorProperties()
		{
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutLavaColor, Styles.lavaColorText))
			{
				m_MaterialEditor.TexturePropertySingleLine(Styles.heatLutText, heatLut);
				m_MaterialEditor.ShaderProperty(heatlutScale, Styles.heatLutScaleText);
				EditorGUILayout.Space();
			}
			EditorGUILayout.EndFoldoutHeaderGroup();
		}

		public void DrawMaterialProperties()
		{
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutMaterialProps, Styles.materialPropText))
			{
				m_MaterialEditor.TexturePropertySingleLine(Styles.albedoText, albedoMap, diffuseColor);
				m_MaterialEditor.ShaderProperty(glossmapScale, Styles.glossmapScaleText);
				m_MaterialEditor.TexturePropertySingleLine(Styles.normalMapText, normalMap, normalMap.textureValue != null ? normalScale : null);
				m_MaterialEditor.TexturePropertySingleLine(Styles.emissionText, emissionMap, emissionMap.textureValue != null ? emission : null);
				m_MaterialEditor.TextureScaleOffsetProperty(albedoMap);
				if(noise != null)
					m_MaterialEditor.TexturePropertySingleLine(Styles.noiseText, noise);
				EditorGUILayout.Space();
			}
			EditorGUILayout.EndFoldoutHeaderGroup();
		}

		public void DrawRenderingProperties()
		{
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutRendering, Styles.renderingText))
			{
				m_MaterialEditor.ShaderProperty(fadeHeight, Styles.fadeHeightText);
				if (linearClipOffset != null)
				{
					m_MaterialEditor.ShaderProperty(linearClipOffset, Styles.linearClipOffsetText);
				}
				if (exponentialClipOffset != null)
				{
					m_MaterialEditor.ShaderProperty(exponentialClipOffset, Styles.exponentialClipOffsetText);
				}
				m_MaterialEditor.ShaderProperty(layer, Styles.layerText);
				m_MaterialEditor.RenderQueueField();
				m_MaterialEditor.EnableInstancingField();
				//m_MaterialEditor.DoubleSidedGIField();
				EditorGUILayout.Space();
			}
			EditorGUILayout.EndFoldoutHeaderGroup();
		}

		public void SetMaterialKeywords(Material material)
		{
			SetKeyword(material, "_NORMALMAP", normalMap.textureValue);
		}

		static void SetKeyword(Material m, string keyword, bool state)
		{
			if (state)
				m.EnableKeyword(keyword);
			else
				m.DisableKeyword(keyword);
		}
	}
}