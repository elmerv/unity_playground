using UnityEditor;
using UnityEngine;
using static FluidFrenzy.Editor.EditorExtensions;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(FlowFluidSimulationSettings))]
	public class FlowFluidSimulationSettingsEditor : FluidSimulationSettingsEditor
	{
		SerializedProperty m_accelerationMaxProperty;
		SerializedProperty m_velocityMaxProperty;

		SerializedProperty m_overshootingReductionProperty;
		SerializedProperty m_overshootingEdgeProperty;
		SerializedProperty m_overshootingScaleProperty;

		SerializedProperty m_secondLayerAccelerationMax;
		SerializedProperty m_secondLayerVelocityMax;

		protected override void OnEnable()
		{
			base.OnEnable();

			m_accelerationMaxProperty = serializedObject.FindProperty("accelerationMax");
			m_velocityMaxProperty = serializedObject.FindProperty("velocityMax");

			m_overshootingReductionProperty = serializedObject.FindProperty("overshootingReduction");
			m_overshootingEdgeProperty = serializedObject.FindProperty("overshootingEdge");
			m_overshootingScaleProperty = serializedObject.FindProperty("overshootingScale");

			m_secondLayerAccelerationMax = serializedObject.FindProperty("secondLayerAccelerationMax");
			m_secondLayerVelocityMax = serializedObject.FindProperty("secondLayerVelocityMax");
		}


		public override void OnInspectorGUI()
		{
			FlowFluidSimulationSettings settings = target as FlowFluidSimulationSettings;
			EditorGUI.BeginChangeCheck();
			serializedObject.UpdateIfRequiredOrScript();
			DrawUpdateMode(settings);

			GUILayout.Space(5);
			DrawWaveSimulation(settings);

			GUILayout.Space(5);
			DrawOvershootingReduction(settings);

			GUILayout.Space(5);
			DrawRendering(settings);

			GUILayout.Space(5);
			DrawReadback(settings);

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

		protected virtual void DrawWaveSimulation(FlowFluidSimulationSettings settings)
		{
			if (DrawFoldoutHeader(m_numberOfCellsProperty, Styles.waveSimulationSettings))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.PropertyField(m_numberOfCellsProperty, Styles.numberOfCells);
					m_numberOfCellsProperty.vector2IntValue = Vector2Int.Max(FluidSimulation.kMinBufferSize, m_numberOfCellsProperty.vector2IntValue);
					m_numberOfCellsProperty.vector2IntValue = Vector2Int.Min(FluidSimulation.kMaxBufferSize, m_numberOfCellsProperty.vector2IntValue);
					EditorGUILayout.Slider(m_cellSizeProperty, 0.1f, 5, Styles.cellSize);
					EditorGUILayout.Slider(m_waveDampingProperty, 0, 5, Styles.waveDamping);
					EditorGUILayout.Slider(m_accelerationProperty, 0, 30, Styles.acceleration);
					EditorGUILayout.Slider(m_accelerationMaxProperty, 0, 10, Styles.accelerationMax);
					EditorGUILayout.Slider(m_velocityMaxProperty, 0, 10, Styles.velocityMax);
					EditorGUILayout.PropertyField(m_openBordersProperty, Styles.openBorders);
				}
			}
		}

		protected virtual void DrawOvershootingReduction(FlowFluidSimulationSettings settings)
		{
			if (DrawFoldoutHeaderToggle(m_overshootingReductionProperty, Styles.overshootingReduction))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.Slider(m_overshootingEdgeProperty, 1.0f, 5, Styles.overshootingEdge);
					EditorGUILayout.Slider(m_overshootingScaleProperty, 0.1f, 0.5f, Styles.overshootingScale);
				}
			}
		}

		protected void DrawSecondLayer(FlowFluidSimulationSettings settings)
		{
			if (DrawFoldoutHeaderToggle(m_secondLayerProperty, Styles.secondLayer))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.Slider(m_secondLayerCellSizeProperty, 0.01f, 1, Styles.secondLayerCellSize);
					EditorGUILayout.Slider(m_secondLayerWaveDampingProperty, 0, 5, Styles.secondLayerWaveDamping);
					EditorGUILayout.Slider(m_secondLayerAccelerationProperty, 0, 30, Styles.secondLayerAcceleration);
					EditorGUILayout.Slider(m_secondLayerAccelerationMax, 0, 10, Styles.secondLayerAccelerationMax);
					EditorGUILayout.Slider(m_secondLayerVelocityMax, 0, 10, Styles.secondLayerVelocityMax);

					EditorGUILayout.Slider(m_secondLayerLinearEvaporationProperty, 0, 1, Styles.linearEvaporation);
					EditorGUILayout.Slider(m_secondLayerProportionalEvaporationProperty, 0, 1, Styles.proportionalEvaporation);
				}
			}
		}
	}
#endif
}