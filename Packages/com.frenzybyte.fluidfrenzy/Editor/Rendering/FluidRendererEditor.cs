using System;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(FluidRenderer))]
	public class FluidRendererEditor : UnityEditor.Editor
	{
		class Styles
		{
			public static GUIContent simulationText = new GUIContent("Simulation", "The simulation that will be rendered by this Fluid Renderer. The Fluid Renderer will be the size of the assigned simulation's dimensions.");
			public static GUIContent fluidMaterialText = new GUIContent("Material", "The material to use to shade this Fluid Renderer.");
			public static GUIContent flowMappingText = new GUIContent("Flow Mapping", "The Fluid Flow Mapping component use as the input for the Fluid Renderer's flow mapping.");
		}

		SerializedProperty m_surfaceProperties;
		SerializedProperty m_simulationProperty;
		SerializedProperty m_fluidMaterialProperty;
		SerializedProperty m_flowMappingProperty;

		public virtual void OnEnable()
		{
			m_surfaceProperties = serializedObject.FindProperty("surfaceProperties");
			m_simulationProperty = serializedObject.FindProperty("simulation");
			m_fluidMaterialProperty = serializedObject.FindProperty("fluidMaterial");
			m_flowMappingProperty = serializedObject.FindProperty("flowMapping");
		}

		public override void OnInspectorGUI()
		{
			EditorGUI.BeginChangeCheck();
			EditorGUILayout.PropertyField(m_surfaceProperties);
			bool changedRenderMode = EditorGUI.EndChangeCheck();

			EditorGUILayout.Space();
			EditorGUILayout.LabelField("Simulation Settings", EditorStyles.boldLabel);
			EditorGUILayout.PropertyField(m_simulationProperty, Styles.simulationText);
			EditorGUILayout.Space();

			ISurfaceRenderer.RenderMode renderMode = (ISurfaceRenderer.RenderMode)(m_surfaceProperties.FindPropertyRelative("renderMode").enumValueIndex);

			EditorGUILayout.LabelField("Rendering Settings", EditorStyles.boldLabel);
			EditorGUILayout.PropertyField(m_fluidMaterialProperty, Styles.fluidMaterialText);
			if (renderMode != ISurfaceRenderer.RenderMode.HDRPWaterSurface)
			{
				EditorGUILayout.PropertyField(m_flowMappingProperty, Styles.flowMappingText);
			}
			serializedObject.ApplyModifiedProperties();

			if (changedRenderMode)
			{
				(target as FluidRenderer).OnRenderModeChanged();
			}			
		}
	}
}
#endif