using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
namespace FluidFrenzy.Editor
{
	[CustomEditor(typeof(FluidFlowMappingSettings))]
	public class FluidFlowMappingLayerSettingsEditor : UnityEditor.Editor
	{
		protected class Styles
		{
			public static GUIContent flowMappingSettingsText = new GUIContent("Flow Mapping Settings", "Fluid Flow Mapping is an extension layer that enables and controls flow mapping functionality in the simulation and rendering side of Fluid Frenzy. The layer generates the *flow map* procedurally using the flow of the fluid simulation. The rendering data is automatically passed to the material assigned to the [Fluid Renderer](#fluid-rendering-components). There are several settings to control the visuals of the flow mapping in the layer which can be set in the Fluid Flow Mapping Settings asset assigned to this layer.");
			public static GUIContent flowMappingModeText = new GUIContent("Mode", @"Choose the method for flow mapping.
Options:
*Off* - no flow mapping applied.
*Static* - flow mapping is performed directly in the shader by offsetting UV coordinates based on the velocity field.
*Dynamic* - flow mapping utilizes a separate buffer to calculate UV offsets. The UVs are advected in a manner similar to the velocity field and foam mask. In this mode, the offset is used to determine the velocity at the advected UV position, allowing for more intricate swirling effects. However, this can result in increased distortion over time.");
			public static GUIContent flowSpeedText = new GUIContent("Flow Speed", "Adjusts the speed of the flow mapping, higher values mean faster flow, but also more distortion of the UV.");
			public static GUIContent flowPhaseSpeedText = new GUIContent("Phase Speed", @"Adjusts the rate at which UVs reset to their original position (0). Increasing this value reduces the distortion caused by fast-flowing fluids. To hide texture popping on reset the texture gets sampled multiple times and weighted depending on the cycle/phase of the flow mapping.");
		}

		SerializedProperty m_flowMappingModeProperty;
		SerializedProperty m_flowSpeedProperty;
		SerializedProperty m_flowPhaseSpeedProperty;

		void OnEnable()
		{

			m_flowMappingModeProperty = serializedObject.FindProperty("flowMappingMode");
			m_flowSpeedProperty = serializedObject.FindProperty("flowSpeed");
			m_flowPhaseSpeedProperty = serializedObject.FindProperty("flowPhaseSpeed");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();
			EditorExtensions.DrawHeader(Styles.flowMappingSettingsText);
			EditorGUILayout.PropertyField(m_flowMappingModeProperty, Styles.flowMappingModeText);
			EditorGUILayout.Slider(m_flowSpeedProperty, 0, 15, Styles.flowSpeedText);
			EditorGUILayout.Slider(m_flowPhaseSpeedProperty, 0, 2, Styles.flowPhaseSpeedText);

			serializedObject.ApplyModifiedProperties();
		}
	}
}
#endif