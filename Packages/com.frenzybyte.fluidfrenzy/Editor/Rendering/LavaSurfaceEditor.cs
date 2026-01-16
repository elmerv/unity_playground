using System;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR

	[CustomEditor(typeof(LavaSurface))]
	public class LavaSurfaceEditor : FluidRendererEditor
	{
		class Styles
		{
			public static GUIContent generateHeatLUTText = new GUIContent("Generate Heat LUT", "When enabled the Heat Gradient configured will override the Heat LUT applied to the Fluid Material with a procedurally generated texture.");
			public static GUIContent heatLUTText = new GUIContent("Heat Gradient", "The gradient that will be used to generate a LUT for sampling the heat of the lava. Cold Lava(Left), Hot Lava(Right)");

		}

		SerializedProperty m_generateHeatLutProperty;
		SerializedProperty m_heatProperty;

		public override void OnEnable()
		{
			base.OnEnable();
			m_generateHeatLutProperty = serializedObject.FindProperty("generateHeatLut");
			m_heatProperty = serializedObject.FindProperty("heat");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.PropertyField(m_generateHeatLutProperty, Styles.generateHeatLUTText);
			if(m_generateHeatLutProperty.boolValue)
				EditorGUILayout.PropertyField(m_heatProperty, Styles.heatLUTText);
			serializedObject.ApplyModifiedProperties();
	
		}
	}
}
#endif