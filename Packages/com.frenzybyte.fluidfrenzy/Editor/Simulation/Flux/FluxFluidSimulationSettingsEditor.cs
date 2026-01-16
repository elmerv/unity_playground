using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(FluxFluidSimulationSettings))]
	public class FluxFluidSimulationSettingsEditor : FluidSimulationSettingsEditor
	{

		SerializedProperty m_velocityTextureSizeProperty;
		SerializedProperty m_paddingScaleProperty;
		SerializedProperty m_velocityMaxProperty;
		SerializedProperty m_velocityScaleProperty;
		SerializedProperty m_advectionScaleProperty;
		SerializedProperty m_additiveVelocityProperty;
		SerializedProperty m_velocityDampingProperty;
		SerializedProperty m_pressureProperty;

		SerializedProperty m_secondLayerVelocityScaleProperty;
		SerializedProperty m_secondLayerAdditiveVelocityProperty;
		SerializedProperty m_secondLayerCustomViscosityProperty;
		SerializedProperty m_secondLayerViscosityProperty;
		SerializedProperty m_secondLayerFlowHeightProperty;


		protected override void OnEnable()
		{
			base.OnEnable();

			m_velocityTextureSizeProperty = serializedObject.FindProperty("velocityTextureSize");
			m_paddingScaleProperty = serializedObject.FindProperty("paddingScale");
			m_velocityMaxProperty = serializedObject.FindProperty("velocityMax");
			m_velocityScaleProperty = serializedObject.FindProperty("velocityScale");
			m_advectionScaleProperty = serializedObject.FindProperty("advectionScale");
			m_additiveVelocityProperty = serializedObject.FindProperty("additiveVelocity");
			m_velocityDampingProperty = serializedObject.FindProperty("velocityDamping");
			m_pressureProperty = serializedObject.FindProperty("pressure");

			m_secondLayerVelocityScaleProperty = serializedObject.FindProperty("secondLayerVelocityScale");
			m_secondLayerAdditiveVelocityProperty = serializedObject.FindProperty("secondLayerAdditiveVelocity");
			m_secondLayerCustomViscosityProperty = serializedObject.FindProperty("secondLayerCustomViscosity");
			m_secondLayerViscosityProperty = serializedObject.FindProperty("secondLayerViscosity");
			m_secondLayerFlowHeightProperty = serializedObject.FindProperty("secondLayerFlowHeight");
		}


		public override void OnInspectorGUI()
		{
			FluxFluidSimulationSettings settings = target as FluxFluidSimulationSettings;
			EditorGUI.BeginChangeCheck();
			serializedObject.UpdateIfRequiredOrScript();

			DrawUpdateMode(settings);

			GUILayout.Space(5);
			DrawWaveSimulation(settings);

			GUILayout.Space(5);
			DrawRendering(settings);

			GUILayout.Space(5);
			DrawReadback(settings);

			GUILayout.Space(5);
			DrawVelocity(settings);

			GUILayout.Space(5);
			DrawEvaporation(settings);

			GUILayout.Space(5);
			DrawSecondLayer(settings);

			if (EditorGUI.EndChangeCheck())
			{
				serializedObject.ApplyModifiedProperties();
				FluidSimulationManager.MarkSettingsChanged(true);
			}
		}

		private void DrawVelocity(FluxFluidSimulationSettings settings)
		{
			if (EditorExtensions.DrawFoldoutHeader(m_velocityTextureSizeProperty, Styles.velocityMapSettings))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.PropertyField(m_velocityTextureSizeProperty, Styles.velocityTextureSize);
					m_velocityTextureSizeProperty.vector2IntValue = Vector2Int.Max(FluidSimulation.kMinBufferSize, m_velocityTextureSizeProperty.vector2IntValue);
					m_velocityTextureSizeProperty.vector2IntValue = Vector2Int.Min(FluidSimulation.kMaxBufferSize, m_velocityTextureSizeProperty.vector2IntValue);
					EditorGUILayout.Slider(m_paddingScaleProperty, 0, 50, Styles.paddingScale);
					m_paddingScaleProperty.floatValue = (Mathf.ClosestPowerOfTwo(Mathf.RoundToInt((m_paddingScaleProperty.floatValue / 100.0f * 32.0f))) / 32.0f) * 100;

					EditorGUILayout.Slider(m_velocityMaxProperty, 0, 10, Styles.velocityMax);
					EditorGUILayout.Slider(m_velocityScaleProperty, 0, 5, Styles.velocityScale);
					EditorGUILayout.Slider(m_advectionScaleProperty, 0, 15.0f, Styles.advectionScale);
					EditorGUILayout.PropertyField(m_additiveVelocityProperty, Styles.additiveVelocity);

					GUI.enabled = m_additiveVelocityProperty.boolValue;
					EditorGUILayout.Slider(m_velocityDampingProperty, 0, 1.0f, Styles.velocityDamping);
					EditorGUILayout.Slider(m_pressureProperty, 0, 1.0f, Styles.pressure);
					GUI.enabled = true;
				}
			}
		}

		protected void DrawSecondLayer(FluxFluidSimulationSettings settings)
		{
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_secondLayerProperty, Styles.secondLayer))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.Slider(m_secondLayerCellSizeProperty, 0.01f, 1, Styles.secondLayerCellSize);
					EditorGUILayout.Slider(m_secondLayerWaveDampingProperty, 0, 5, Styles.secondLayerWaveDamping);
					EditorGUILayout.Slider(m_secondLayerAccelerationProperty, 0, 30, Styles.secondLayerAcceleration);

					EditorGUILayout.Slider(m_secondLayerLinearEvaporationProperty, 0, 1, Styles.linearEvaporation);
					EditorGUILayout.Slider(m_secondLayerProportionalEvaporationProperty, 0, 1, Styles.proportionalEvaporation);

					EditorGUILayout.Slider(m_secondLayerVelocityScaleProperty, 0, 5, Styles.secondLayerVelocityScale);

					EditorGUILayout.PropertyField(m_secondLayerAdditiveVelocityProperty, Styles.secondLayerAdditiveVelocity);
					EditorGUILayout.PropertyField(m_secondLayerCustomViscosityProperty, Styles.secondLayerCustomViscosity);

					GUI.enabled = m_secondLayerCustomViscosityProperty.boolValue;
					EditorGUILayout.Slider(m_secondLayerViscosityProperty, 0, 1, Styles.secondLayerViscosity);
					EditorGUILayout.Slider(m_secondLayerFlowHeightProperty, 0, 1, Styles.secondLayerFlowHeight);
					GUI.enabled = true;
				}
			}
		}
	}
#endif
}