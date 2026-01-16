using System;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR

	[CustomEditor(typeof(WaterSurface))]
	public class WaterSurfaceEditor : FluidRendererEditor
	{
		class Styles
		{
			public static GUIContent foamLayerText = new GUIContent("Foam Layer", "A Foam Layer component whose foam mask to apply for foam rendering effects on the water material.");
		}

		SerializedProperty m_foamMappingProperty;

		public override void OnEnable()
		{
			base.OnEnable();
			m_foamMappingProperty = serializedObject.FindProperty("foamLayer");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			EditorGUILayout.PropertyField(m_foamMappingProperty, Styles.foamLayerText);
			serializedObject.ApplyModifiedProperties();
	
		}
	}
}
#endif