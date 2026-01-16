using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(FoamLayerSettings))]
	public class FoamLayerSettingsEditor : UnityEditor.Editor
	{
		private static class Styles
		{
			public static GUIContent renderingSettings = new GUIContent("Rendering Settings", "Control the rendering quality of the FoamLayer.");
			public static GUIContent decaySettings = new GUIContent("Decay Settings", "Control the decay rate of the foam in the FoamLayer mask.");

			public static GUIContent textureSizeText = new GUIContent("Texture Size", "The resolution of the foam mask.");
			public static GUIContent exponentialDecayRateText = new GUIContent("Exponential Decay Rate", "Adjusts the rate at which foam decays exponentially in each frame; higher foam levels result in faster decay.");
			public static GUIContent linearDecayRateText = new GUIContent("Linear Decay Rate", "Adjusts the amount of foam to be subtracted from the wave foam mask in each frame.");

			public static GUIContent applyPressureFoamText = new GUIContent("Pressure Foam", " Toggles the use of the pressureTexture field as the input for generating foam.");
			public static GUIContent pressureRangeText = new GUIContent("Range", @"Defines the minimum and maximum pressure values required for foam generation. 
Pressures below the minimum threshold will not contribute to the foam mask, while pressures exceeding the maximum threshold will add foam at the maximum level. 
Intermediate values are interpolated using smoothstep.");
			public static GUIContent pressureIncreaseAmountText = new GUIContent("Amount", "Adjusts the amount of foam added in each frame when the pressure exceeds the minimum threshold for contributing to the foam mask.");

			public static GUIContent applyWaveFoamText = new GUIContent("Wave Foam", "Toggles the use of the FluidSimulation wave height and angle as the input for generating foam.");
			public static GUIContent waveAngleRangeText = new GUIContent("Angle Range", @"Defines the minimum and maximum wave angles required for contribution to the foam mask. 
Angles below the minimum do not add foam, while angles above the maximum contribute the maximum foam value. 
Intermediate values are interpolated using smoothstep.");
			public static GUIContent waveAngleIncreaseAmountText = new GUIContent("Angle Amount", "Adjusts the amount of foam added to the foam mask in each frame when the wave angle exceeds the minimum threshold for contribution.");
			public static GUIContent waveHeightIncreaseAmountText = new GUIContent("Height Amount", "Adjusts the amount of foam added to the foam mask based on the vertical (Y) velocity of the wave.");

			public static GUIContent applyShallowFoamText = new GUIContent("Shallow Foam", "Toggles the option to apply foam based on the velocity/speed in specified shallow locations.");
			public static GUIContent shallowFoamAmountText = new GUIContent("Amount", "Adjusts the amount of foam added to the foam mask in each frame when the velocity is within the velocity range and fluid depth.");
			public static GUIContent shallowVelocityRangeText = new GUIContent("Velocity Range", @"Adjusts the range when there is enough velocity to apply foam and when to apply the maximum amount of foam.
Velocity below the minimum threshold will not contribute to the foam mask, while veocity exceeding the maximum threshold will add foam at the maximum amount. 
Intermediate values are interpolated using smoothstep.");
			public static GUIContent shallowDepthText = new GUIContent("Depth", "Adjusts the depth of the fluid in which foam will be added, any fluid higher than this value will not add any foam.");

			public static GUIContent applyTurbulenceFoamText = new GUIContent("Turbulence Foam", "Toggles the foam based on the velocity difference at a location.");
			public static GUIContent turbulenceFoamAmountText = new GUIContent("Amount", "Adjusts the amount of foam to apply based on the difference/turbulence in the velocity field. ");
			public static GUIContent turbulenceFoamThresholdText = new GUIContent("Threshold", "Adjusts the amount of turbulence required based on the difference/turbulence before applying foam");
		}

		public static readonly int[] simulationCellCounts = { 32, 64, 128, 256, 512, 1024, 2048, 4096 };
		public static GUIContent[] simulationCellCountsName => simulationCellCounts.Select(x => new GUIContent(x.ToString())).ToArray();

		private SerializedProperty m_textureSizeProperty;
		private SerializedProperty m_applyPressureFoamProperty;

		private SerializedProperty m_pressureRangeProperty;

		private SerializedProperty m_pressureIncreaseAmountProperty;
		private SerializedProperty m_exponentialDecayRateProperty;
		private SerializedProperty m_linearDecayRateProperty;

		private SerializedProperty m_applyWaveFoamProperty;
		private SerializedProperty m_waveAngleRangeProperty;
		private SerializedProperty m_waveAngleIncreaseAmountProperty;
		private SerializedProperty m_waveHeightIncreaseAmountProperty;

		private SerializedProperty m_applyShallowFoamProperty;
		private SerializedProperty m_shallowFoamAmountProperty;
		private SerializedProperty m_shallowVelocityRangeProperty;
		private SerializedProperty m_shallowDepthProperty;

		private SerializedProperty m_applyTurbulenceFoamProperty;
		private SerializedProperty m_turbulenceFoamAmountProperty;
		private SerializedProperty m_turbulenceFoamThresholdProperty;

		private void OnEnable()
		{
			m_textureSizeProperty = serializedObject.FindProperty("textureSize");
			m_applyPressureFoamProperty = serializedObject.FindProperty("applyPressureFoam");

			m_pressureRangeProperty = serializedObject.FindProperty("pressureRange");

			m_pressureIncreaseAmountProperty = serializedObject.FindProperty("pressureIncreaseAmount");
			m_exponentialDecayRateProperty = serializedObject.FindProperty("exponentialDecayRate");
			m_linearDecayRateProperty = serializedObject.FindProperty("linearDecayRate");

			m_applyWaveFoamProperty = serializedObject.FindProperty("applyWaveFoam");
			m_waveAngleRangeProperty = serializedObject.FindProperty("waveAngleRange");
			m_waveAngleIncreaseAmountProperty = serializedObject.FindProperty("waveAngleIncreaseAmount");
			m_waveHeightIncreaseAmountProperty = serializedObject.FindProperty("waveHeightIncreaseAmount");

			m_applyShallowFoamProperty = serializedObject.FindProperty("applyShallowFoam");
			m_shallowFoamAmountProperty = serializedObject.FindProperty("shallowFoamAmount");
			m_shallowVelocityRangeProperty = serializedObject.FindProperty("shallowVelocityRange");
			m_shallowDepthProperty = serializedObject.FindProperty("shallowDepth");

			m_applyTurbulenceFoamProperty = serializedObject.FindProperty("applyTurbulenceFoam");
			m_turbulenceFoamAmountProperty = serializedObject.FindProperty("turbulenceFoamAmount");
			m_turbulenceFoamThresholdProperty = serializedObject.FindProperty("turbulenceFoamThreshold");
		}


		public override void OnInspectorGUI()
		{
			serializedObject.UpdateIfRequiredOrScript();

			EditorGUI.BeginChangeCheck();
			if(EditorExtensions.DrawFoldoutHeader(m_textureSizeProperty, Styles.renderingSettings))
			{
				EditorGUILayout.PropertyField(m_textureSizeProperty, Styles.textureSizeText);
				m_textureSizeProperty.vector2IntValue = Vector2Int.Max(FluidSimulation.kMinBufferSize, m_textureSizeProperty.vector2IntValue);
				m_textureSizeProperty.vector2IntValue = Vector2Int.Min(FluidSimulation.kMaxBufferSize, m_textureSizeProperty.vector2IntValue);
			}

			GUILayout.Space(5);
			if (EditorExtensions.DrawFoldoutHeader(m_exponentialDecayRateProperty, Styles.decaySettings))
			{
				EditorGUILayout.Slider(m_exponentialDecayRateProperty, 0, 1, Styles.exponentialDecayRateText);
				EditorGUILayout.Slider(m_linearDecayRateProperty, 0, 10, Styles.linearDecayRateText);
			}

			GUILayout.Space(5);
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_applyPressureFoamProperty, Styles.applyPressureFoamText))
			{
				EditorGUILayout.PropertyField(m_pressureIncreaseAmountProperty, Styles.pressureIncreaseAmountText);
				EditorExtensions.MinMaxSlider(m_pressureRangeProperty, 0, 1, Styles.pressureRangeText);
			}

			GUILayout.Space(5);
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_applyWaveFoamProperty, Styles.applyWaveFoamText))
			{
				EditorGUILayout.PropertyField(m_waveHeightIncreaseAmountProperty, Styles.waveHeightIncreaseAmountText);
				EditorGUILayout.PropertyField(m_waveAngleIncreaseAmountProperty, Styles.waveAngleIncreaseAmountText); 
				EditorExtensions.MinMaxSlider(m_waveAngleRangeProperty, -1, 1, Styles.waveAngleRangeText);
			}

			GUILayout.Space(5);
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_applyShallowFoamProperty, Styles.applyShallowFoamText))
			{
				EditorGUILayout.PropertyField(m_shallowFoamAmountProperty, Styles.shallowFoamAmountText);
				EditorGUILayout.PropertyField(m_shallowDepthProperty, Styles.shallowDepthText);
				EditorExtensions.MinMaxSlider(m_shallowVelocityRangeProperty, 0, 10, Styles.shallowVelocityRangeText);
			}

			GUILayout.Space(5);
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_applyTurbulenceFoamProperty, Styles.applyTurbulenceFoamText))
			{
				EditorGUILayout.PropertyField(m_turbulenceFoamAmountProperty, Styles.turbulenceFoamAmountText);
				EditorGUILayout.PropertyField(m_turbulenceFoamThresholdProperty, Styles.turbulenceFoamThresholdText);
			}

			if (EditorGUI.EndChangeCheck())
			{
				serializedObject.ApplyModifiedProperties();
			}
		}
	}
}
#endif