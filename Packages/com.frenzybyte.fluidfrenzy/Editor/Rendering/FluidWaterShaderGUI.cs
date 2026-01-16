using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if FLUIDFRENZY_EDITOR_HDRP_SUPPORT
	using PlatformSpecificShaderGUI = UnityEditor.Rendering.HighDefinition.LightingShaderGraphGUI;
#else
	using PlatformSpecificShaderGUI = UnityEditor.ShaderGUI;
#endif

	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_rendering_components/#water-shader")]
	public class FluidWaterShaderGUI : PlatformSpecificShaderGUI
	{
		private static class Styles
		{
			public static GUIContent shadowMapText = EditorGUIUtility.TrTextContent("Shadows", "Enable/Disable Receive Shadows.");
			public static GUIContent reflectivityMinText = EditorGUIUtility.TrTextContent("Reflectivity Offset", "Offset the reflectiveness of the water surface. Use this if the water should be reflective even when at sharp angles.");
			public static GUIContent planarReflectionText = EditorGUIUtility.TrTextContent("Planar Reflection", "Enable/Disable Receive Planar Reflection.");
			public static GUIContent screenspaceRefractionText = EditorGUIUtility.TrTextContent("Refraction Mode", "Set the type of refraction rendering.");

			public static GUIContent specularIntensityText = EditorGUIUtility.TrTextContent("Specular Intensity", "Specular Intensity of the main Directional Light.");
			public static GUIContent absorptionColorText = EditorGUIUtility.TrTextContent("Color", "is the color(RGB) of the water at the maximum depth and is the base transparency(A) of the water.");
			public static GUIContent absorptionGradientScaleText = EditorGUIUtility.TrTextContent("Depth Transparency", "Scales the speed at which the water changes color based on depth.");
			public static GUIContent refractionDistortionText = EditorGUIUtility.TrTextContent("Distortion", "The amount of screenspace refraction distortion.");

			public static GUIContent scatterColorText = EditorGUIUtility.TrTextContent("Color", "The scattering color of the water.");
			public static GUIContent scatterIntensityText = EditorGUIUtility.TrTextContent("Intensity", "The base intensity of the subsurface scattering");
			public static GUIContent scatterAmbient = EditorGUIUtility.TrTextContent("Ambient", "The base contribution that can be used to always have some subsurface scattering no matter the contribution of the previous parameters.");
			public static GUIContent scatterLightAngleIntensityText = EditorGUIUtility.TrTextContent("Light Contribution", "The contribution of subsurface scattering when the water is facing away from the light.");
			public static GUIContent scatterViewAngleIntensityText = EditorGUIUtility.TrTextContent("View Contribution", "The contribution of subsurface scattering when the water is facing toward the observer.");
			public static GUIContent scatterFoamContribution = EditorGUIUtility.TrTextContent("Foam Contribution", "The contribution of subsurface scattering when there is foam in the water.");


			public static GUIContent normalMapText = EditorGUIUtility.TrTextContent("Normal Map", "Normal Map.");
			public static GUIContent displacementWavesText = EditorGUIUtility.TrTextContent("Vertex Displacement", "Apply Procedural Vertex Displacement for finer detail waves.");
			public static GUIContent displacementWaveAmplitudeText = EditorGUIUtility.TrTextContent("Wave Amplitude", "The height of the displacement waves.");
			public static GUIContent displacementWaveSpeedText = EditorGUIUtility.TrTextContent("Wave Speed", "The movement speed of the displacement waves.");
			public static GUIContent displacementWaveLengthText = EditorGUIUtility.TrTextContent("Wave Length", "The size/distance between the displacement waves.");
			public static GUIContent displacementSteepnessText = EditorGUIUtility.TrTextContent("Wave Steepness", "The sharpness/smoothness of the displacement waves.");
			public static GUIContent displacementPhaseText = EditorGUIUtility.TrTextContent("Phase Speed", "Speed at which the waves move up and down.");
			public static GUIContent displacementWavesScaleText = EditorGUIUtility.TrTextContent("Tiling", "The amount of displacement waves.");

			public static GUIContent foamColorText = EditorGUIUtility.TrTextContent("Foam Color", "Color (RGB) and Transparency Mask (A) of the foam.");
			public static GUIContent foamMapText = EditorGUIUtility.TrTextContent("Foam Map", "Color (RGB) and Transparency Mask(A) of the foam.");
			public static GUIContent foamNormalMapText = EditorGUIUtility.TrTextContent("Foam Normal Map", "Foam Normal Map.");
			public static GUIContent foamVisibilityText = EditorGUIUtility.TrTextContent("Foam Visibility Range", "Sets the minimum and maximum values when the foam becomes visible and reaches its maximum strength.");
			public static GUIContent foamScreenSpaceParticlesText = EditorGUIUtility.TrTextContent("Screenspace Particles", "Use the screenspace particles from the FluidParticles surface particles component to be used as a mask to add foam. For this effect to work the customRendering tickbox needs to be enabled on the FluidParticles component under the Surface Particles section.");
			public static GUIContent foamModeText = EditorGUIUtility.TrTextContent("Foam Mode", "Select the blending mode of the foam.");

			public static GUIContent layerText = EditorGUIUtility.TrTextContent("Layer", "Layer to sample from the Fluid Simulation Height field");
			public static GUIContent fadeHeightText = EditorGUIUtility.TrTextContent("Fade Height", "The height where the water will be fully faded out. Use this to soften edges.");
			public static GUIContent linearClipOffsetText = EditorGUIUtility.TrTextContent("Linear Clip Offset", "Linear Offset applied to the clipspace Z to prevent clipping with close terrain surfaces.");
			public static GUIContent exponentialClipOffsetText = EditorGUIUtility.TrTextContent("Exponential Clip Offset", "Exponential/Depth Offset applied to the clipspace Z to prevent clipping with close terrain surfaces.");


			public static GUIContent lightingText = new GUIContent("Lighting");
			public static GUIContent scatteringText = new GUIContent("Subsurface Scattering");
			public static GUIContent wavesText = new GUIContent("Waves");
			public static GUIContent foamText = new GUIContent("Foam");
			public static GUIContent renderingText = new GUIContent("Rendering");
			public static GUIContent reflectionText = new GUIContent("Reflection");
			public static GUIContent absorptionText = new GUIContent("Absorption");
		}

		enum RefractionMode
		{
			Alpha,
			ScreenspaceTint,
			ScreenspaceAbsorb,
			Opaque
		}

		MaterialProperty specularIntensity = null;
		MaterialProperty shadowMap = null;
		MaterialProperty planarReflection = null;
		MaterialProperty reflectionDistortion = null;
		MaterialProperty reflectivityMin = null;
		MaterialProperty screenspaceRefraction = null;
		MaterialProperty absorptionScale = null;
		MaterialProperty refractionDistortion = null;
		MaterialProperty waterColor = null;

		MaterialProperty scatterColor = null;
		MaterialProperty scatterIntensity = null;
		MaterialProperty scatterLightIntensity = null;
		MaterialProperty scatterViewIntensity = null;
		MaterialProperty scatterFoamIntensity = null;
		MaterialProperty scatterAmbient = null;

		MaterialProperty displacementWaves = null;
		MaterialProperty displacementWaveAmplitude = null;
		MaterialProperty displacementPhase = null;
		MaterialProperty displacementWaveSpeed = null;
		MaterialProperty displacementWaveLength = null;
		MaterialProperty displacementSteepness = null;
		MaterialProperty displacementScale = null;

		MaterialProperty waveNormals = null;
		MaterialProperty waveNormalStrength = null;

		MaterialProperty foamColor = null;
		MaterialProperty foamVisibility = null;
		MaterialProperty foamTexture = null;
		MaterialProperty foamNormalMap = null;
		MaterialProperty foamNormalStrength = null;
		MaterialProperty foamScreenSpaceParticles = null;
		MaterialProperty foamMode = null;

		MaterialProperty fadeHeight = null;
		MaterialProperty linearClipOffset = null;
		MaterialProperty exponentialClipOffset = null;
		MaterialProperty layer = null;


#if FLUIDFRENZY_EXTERNALCOMPATIBILITY_CURVEDWORLD
		// Curved World
		MaterialProperty curvedWorldBendSettingsProperty;
#endif

		MaterialEditor m_MaterialEditor;

		private static bool foldoutLighting = true;
		private static bool foldoutReflection = true;
		private static bool foldoutAbsorption = true;
		private static bool foldoutSSS = true;
		private static bool foldoutWaves = true;
		private static bool foldoutFoam = true;
		private static bool foldoutRendering = true;

		public virtual void FindProperties(MaterialProperty[] props)
		{
			specularIntensity = FindProperty("_SpecularIntensity", props);
			shadowMap = FindProperty("_ShadowMap", props);
			planarReflection = FindProperty("_PlanarReflections", props);
			screenspaceRefraction = FindProperty("_ScreenSpaceRefraction", props);
			absorptionScale = FindProperty("_AbsorptionDepthScale", props);
			reflectivityMin = FindProperty("_ReflectivityMin", props);
			reflectionDistortion = FindProperty("_ReflectionDistortion", props);
			refractionDistortion = FindProperty("_RefractionDistortion", props);
			waterColor = FindProperty("_WaterColor", props);

			scatterColor = FindProperty("_ScatterColor", props);
			scatterIntensity = FindProperty("_ScatterIntensity", props);
			scatterLightIntensity = FindProperty("_ScatterLightIntensity", props);
			scatterViewIntensity = FindProperty("_ScatterViewIntensity", props);
			scatterFoamIntensity = FindProperty("_ScatterFoamIntensity", props);
			scatterAmbient = FindProperty("_ScatterAmbient", props);

			displacementWaves = FindProperty("_DisplacementWaves", props);
			displacementWaveAmplitude = FindProperty("_DisplacementWaveAmplitude", props);
			displacementPhase = FindProperty("_DisplacementPhase", props);
			displacementWaveSpeed = FindProperty("_DisplacementWaveSpeed", props);
			displacementWaveLength = FindProperty("_DisplacementWaveLength", props);
			displacementSteepness = FindProperty("_DisplacementSteepness", props);
			displacementScale = FindProperty("_DisplacementScale", props);

			waveNormals = FindProperty("_WaveNormals", props);
			waveNormalStrength = FindProperty("_WaveNormalStrength", props);

			foamColor = FindProperty("_FoamColor", props);
			foamVisibility = FindProperty("_FoamVisibility", props);
			foamTexture = FindProperty("_FoamTexture", props);
			foamNormalMap = FindProperty("_FoamNormalMap", props);
			foamNormalStrength = FindProperty("_FoamNormalStrength", props);
			foamScreenSpaceParticles = FindProperty("_FoamScreenSpace", props);
			foamMode = FindProperty("_FoamMode", props);

			fadeHeight = FindProperty("_FadeHeight", props);
			linearClipOffset = FindProperty("_LinearClipOffset", props);
			exponentialClipOffset = FindProperty("_ExponentialClipOffset", props);
			layer = FindProperty("_Layer", props);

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
			//base.OnGUI(materialEditor, props);
			FindProperties(props); // MaterialProperties can be animated so we do not cache them but fetch them every event to ensure animated values are updated correctly
			m_MaterialEditor = materialEditor;
			Material material = materialEditor.target as Material;

			ShaderPropertiesGUI(material);
#if FLUIDFRENZY_EDITOR_HDRP_SUPPORT
			base.OnMaterialGUI(materialEditor, props);
#endif

			SetMaterialKeywords(material);
			SetMaterialRenderMode(material);
		}

		public virtual void ShaderPropertiesGUI(Material material)
		{
			// Use default labelWidth

			DrawCurvedWorldProperties();

			EditorGUIUtility.labelWidth = 0f;
			DrawLightingProperties();
			DrawReflectionProperties();
			DrawWaterColorProperties();
			DrawScatterProperties();
			DrawWaveProperties();
			DrawFoamProperties();
			DrawRenderingProperties();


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
			//GUILayout.Label(Styles.lightingText, EditorStyles.boldLabel);
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutLighting, Styles.lightingText))
			{
				m_MaterialEditor.ShaderProperty(specularIntensity, Styles.specularIntensityText);
				m_MaterialEditor.ShaderProperty(shadowMap, Styles.shadowMapText);
				EditorGUILayout.Space();
			}
		}

		private void DrawWaterColorProperties()
		{
			//GUILayout.Label(Styles.absorptionText, EditorStyles.boldLabel);
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutAbsorption, Styles.absorptionText))
			{
				m_MaterialEditor.ShaderProperty(waterColor, Styles.absorptionColorText);
				m_MaterialEditor.ShaderProperty(absorptionScale, Styles.absorptionGradientScaleText);
				//m_MaterialEditor.ShaderProperty(screenspaceRefraction, Styles.screenspaceRefractionText);
#if UNITY_2021_1_OR_NEWER
				RefractionMode refractionMode = (RefractionMode)screenspaceRefraction.intValue;
#else
				RefractionMode refractionMode = (RefractionMode)screenspaceRefraction.floatValue;
#endif
				RefractionMode newRefractionMode = (RefractionMode)EditorGUILayout.EnumPopup(Styles.screenspaceRefractionText, refractionMode);
				if(newRefractionMode != refractionMode)
				{
#if UNITY_2021_1_OR_NEWER
					screenspaceRefraction.intValue = (int)newRefractionMode;
#else
					screenspaceRefraction.floatValue = (float)newRefractionMode;
#endif
					refractionMode = newRefractionMode;
					m_MaterialEditor.PropertiesChanged();
				}

				if (refractionMode == RefractionMode.ScreenspaceTint || refractionMode == RefractionMode.ScreenspaceAbsorb)
				{
					EditorGUI.indentLevel = 1;
					m_MaterialEditor.ShaderProperty(refractionDistortion, Styles.refractionDistortionText);
					EditorGUI.indentLevel = 0;
				}
				EditorGUILayout.Space();
			}
		}

		private void DrawReflectionProperties()
		{
			//GUILayout.Label(Styles.reflectionText, EditorStyles.boldLabel);
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutReflection, Styles.renderingText))
			{
				m_MaterialEditor.ShaderProperty(reflectivityMin, Styles.reflectivityMinText);
				m_MaterialEditor.ShaderProperty(planarReflection, Styles.planarReflectionText);
#if UNITY_2021_1_OR_NEWER
				if (planarReflection.intValue == 1)
#else
				if (planarReflection.floatValue == 1)
#endif
					m_MaterialEditor.ShaderProperty(reflectionDistortion, Styles.refractionDistortionText, 1);
				EditorGUILayout.Space();
			}
		}

		public void DrawScatterProperties()
		{
			//GUILayout.Label(Styles.scatteringText, EditorStyles.boldLabel);
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutSSS, Styles.scatteringText))
			{
				m_MaterialEditor.ColorProperty(scatterColor, Styles.scatterColorText.text);
				m_MaterialEditor.ShaderProperty(scatterIntensity, Styles.scatterIntensityText);
				m_MaterialEditor.ShaderProperty(scatterLightIntensity, Styles.scatterLightAngleIntensityText);
				m_MaterialEditor.ShaderProperty(scatterViewIntensity, Styles.scatterViewAngleIntensityText);
				m_MaterialEditor.ShaderProperty(scatterFoamIntensity, Styles.scatterFoamContribution);
				m_MaterialEditor.ShaderProperty(scatterAmbient, Styles.scatterAmbient);
				EditorGUILayout.Space();
			}
		}

		public void DrawWaveProperties()
		{
			//GUILayout.Label(Styles.wavesText, EditorStyles.boldLabel);
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutWaves, Styles.wavesText))
			{
				m_MaterialEditor.TexturePropertySingleLine(Styles.normalMapText, waveNormals, waveNormals.textureValue != null ? waveNormalStrength : null);
				if (waveNormals.textureValue != null)
					m_MaterialEditor.TextureScaleOffsetProperty(waveNormals);

				m_MaterialEditor.ShaderProperty(displacementWaves, Styles.displacementWavesText);
#if UNITY_2021_1_OR_NEWER
				if (displacementWaves.intValue == 1)
#else
				if (displacementWaves.floatValue == 1)
#endif
				{
					EditorGUI.indentLevel = 1;
					m_MaterialEditor.ShaderProperty(displacementScale, Styles.displacementWavesScaleText);
					m_MaterialEditor.ShaderProperty(displacementWaveAmplitude, Styles.displacementWaveAmplitudeText);
					m_MaterialEditor.ShaderProperty(displacementWaveSpeed, Styles.displacementWaveSpeedText);
					m_MaterialEditor.ShaderProperty(displacementWaveLength, Styles.displacementWaveLengthText);
					m_MaterialEditor.ShaderProperty(displacementSteepness, Styles.displacementSteepnessText);
					m_MaterialEditor.ShaderProperty(displacementPhase, Styles.displacementPhaseText);
					EditorGUI.indentLevel = 0;
				}
				EditorGUILayout.Space();
			}
		}

		public void DrawFoamProperties()
		{
			//GUILayout.Label(Styles.foamText, EditorStyles.boldLabel); 
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutFoam, Styles.foamText))
			{
				m_MaterialEditor.ShaderProperty(foamScreenSpaceParticles, Styles.foamScreenSpaceParticlesText);
				m_MaterialEditor.ShaderProperty(foamMode, Styles.foamModeText);
				m_MaterialEditor.TexturePropertyWithHDRColor(Styles.foamMapText, foamTexture, foamColor, true);
				if (foamTexture.textureValue != null)
				{
					m_MaterialEditor.TexturePropertySingleLine(Styles.foamNormalMapText, foamNormalMap, foamNormalMap.textureValue != null ? foamNormalStrength : null);
					m_MaterialEditor.TextureScaleOffsetProperty(foamTexture);
					EditorExtensions.MinMaxShaderProperty(m_MaterialEditor, foamVisibility, 0, 1, Styles.foamVisibilityText);
				}
				EditorGUILayout.Space();
			}
		}

		public void DrawRenderingProperties()
		{
			//GUILayout.Label(Styles.renderingText, EditorStyles.boldLabel);
			if (EditorExtensions.DrawFoldoutHeader(ref foldoutRendering, Styles.renderingText))
			{
				m_MaterialEditor.ShaderProperty(fadeHeight, Styles.fadeHeightText);
				m_MaterialEditor.ShaderProperty(linearClipOffset, Styles.linearClipOffsetText);
				m_MaterialEditor.ShaderProperty(exponentialClipOffset, Styles.exponentialClipOffsetText);
				m_MaterialEditor.ShaderProperty(layer, Styles.layerText);
				m_MaterialEditor.RenderQueueField();
				m_MaterialEditor.EnableInstancingField();
				//m_MaterialEditor.DoubleSidedGIField();
				EditorGUILayout.Space();
			}
		}

		public void SetMaterialKeywords(Material material)
		{
			SetKeyword(material, "_NORMALMAP", waveNormals.textureValue);
			SetKeyword(material, "_FOAMMAP", foamTexture.textureValue != null && foamNormalMap.textureValue == null);
			SetKeyword(material, "_FOAM_NORMALMAP", foamTexture.textureValue != null && foamNormalMap.textureValue != null);

#if UNITY_2021_1_OR_NEWER
			SetKeyword(material, "_DISPLACEMENTMAP", displacementWaves.intValue == 1);

			SetKeyword(material, "_SCREENSPACE_REFRACTION_OPAQUE", screenspaceRefraction.intValue == (int)RefractionMode.Opaque);
			SetKeyword(material, "_SCREENSPACE_REFRACTION_ON", screenspaceRefraction.intValue == (int)RefractionMode.ScreenspaceTint);
			SetKeyword(material, "_SCREENSPACE_REFRACTION_ABSORB", screenspaceRefraction.intValue == (int)RefractionMode.ScreenspaceAbsorb);
			SetKeyword(material, "_SCREENSPACE_REFRACTION_ALPHA", screenspaceRefraction.intValue == (int)RefractionMode.Alpha);
#else

			SetKeyword(material, "_SCREENSPACE_REFRACTION_OPAQUE", screenspaceRefraction.floatValue == (float)(RefractionMode.Opaque));
			SetKeyword(material, "_SCREENSPACE_REFRACTION_ON", screenspaceRefraction.floatValue == (float)RefractionMode.Screenspace);
			SetKeyword(material, "_SCREENSPACE_REFRACTION_ABSORB", screenspaceRefraction.floatValue == (float)RefractionMode.ScreenspaceAbsorb);
			SetKeyword(material, "_SCREENSPACE_REFRACTION_ALPHA", screenspaceRefraction.floatValue == (float)RefractionMode.Alpha);

			SetKeyword(material, "_DISPLACEMENTWAVES_ON", displacementWaves.floatValue == 1);
			SetKeyword(material, "_PLANAR_REFLECTION_ON", planarReflection.floatValue == 1);
			SetKeyword(material, "_SHADOWMAP_OFF", shadowMap.floatValue == 0);
			SetKeyword(material, "_SHADOWMAP_HARD", shadowMap.floatValue == 1);
			SetKeyword(material, "_SHADOWMAP_SOFT", shadowMap.floatValue == 2);
			SetKeyword(material, "_DISPLACEMENTMAP", displacementWaves.floatValue == 1);
#endif
		}

		public void SetMaterialRenderMode(Material material)
		{
#if UNITY_2021_1_OR_NEWER
			if (screenspaceRefraction.intValue == (int)RefractionMode.ScreenspaceTint || screenspaceRefraction.intValue == (int)RefractionMode.ScreenspaceAbsorb)
			{
				material.SetShaderPassEnabled("Always", true);
				material.SetInteger("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
				material.SetInteger("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
			}
			else if (screenspaceRefraction.intValue == (int)RefractionMode.Alpha)
			{
				material.SetShaderPassEnabled("Always", false);
				material.SetInteger("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
				material.SetInteger("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
			}
			else if(screenspaceRefraction.intValue == (int)RefractionMode.Opaque)
			{
				material.SetShaderPassEnabled("Always", false);
				material.SetInteger("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
				material.SetInteger("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
			}
#else
			if (screenspaceRefraction.floatValue == (float)RefractionMode.Screenspace || screenspaceRefraction.intValue == (int)RefractionMode.ScreenspaceAbsorb)
			{
				material.SetShaderPassEnabled("Always", true);
				material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
				material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
			}
			else if (screenspaceRefraction.floatValue == (float)RefractionMode.Alpha)
			{
				material.SetShaderPassEnabled("Always", false);
				material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
				material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
			}
			else if(screenspaceRefraction.floatValue == (float)RefractionMode.Opaque)
			{
				material.SetShaderPassEnabled("Always", false);
				material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
				material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
			}
#endif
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