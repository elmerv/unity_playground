using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
namespace FluidFrenzy.Editor
{
	using ObstacleMode = FluidSimulationObstacle.ObstacleMode;
	using ObstacleShape = FluidSimulationObstacle.ObstacleShape;

	[CustomEditor(typeof(FluidSimulationObstacle)), CanEditMultipleObjects]
	public class FluidSimulationObstacleEditor : UnityEditor.Editor
	{
		protected class Styles
		{
			public static GUIContent modeText = new GUIContent("Mode", "Select the rendering method of the obstacles.");
			public static GUIContent shapeText = new GUIContent("Shape", "Select the procedural shape of the obstacles.");
			public static GUIContent radiusText = new GUIContent("Radius", "Radius of the shape.");
			public static GUIContent sizeText = new GUIContent("Size", "Size of the shape.");
			public static GUIContent lengthText = new GUIContent("Length", "Length of the shape.");

		}

		SerializedProperty m_modeProperty;
		SerializedProperty m_shapeProperty;
		SerializedProperty m_sizeProperty;
		SerializedProperty m_sizeXProperty;
		SerializedProperty m_sizeYProperty;
		SerializedProperty m_sizeZProperty;

		void OnEnable()
		{
			m_modeProperty = serializedObject.FindProperty("mode");
			m_shapeProperty = serializedObject.FindProperty("shape");
			m_sizeProperty = serializedObject.FindProperty("size");

			m_sizeXProperty = m_sizeProperty.FindPropertyRelative("x");
			m_sizeYProperty = m_sizeProperty.FindPropertyRelative("y");
			m_sizeZProperty = m_sizeProperty.FindPropertyRelative("z");

		}

		public override void OnInspectorGUI()
		{
			EditorGUI.BeginChangeCheck();

			EditorGUILayout.PropertyField(m_modeProperty, Styles.modeText);
#if UNITY_2021_1_OR_NEWER
			ObstacleMode mode = (ObstacleMode)m_modeProperty.enumValueFlag;
#else
			ObstacleMode mode = (ObstacleMode)m_modeProperty.intValue;
#endif
			if (mode != ObstacleMode.Renderer)
			{
				EditorGUILayout.PropertyField(m_shapeProperty, Styles.shapeText);

#if UNITY_2021_1_OR_NEWER
				ObstacleShape shape = (ObstacleShape)m_shapeProperty.enumValueFlag;
#else
				ObstacleShape shape = (ObstacleShape)m_shapeProperty.intValue;
#endif
				switch(shape)
				{
					case ObstacleShape.Sphere:
						EditorGUILayout.PropertyField(m_sizeXProperty, Styles.radiusText);
						break;				
					case ObstacleShape.Box:
						EditorGUILayout.PropertyField(m_sizeProperty, Styles.sizeText);
						break;					
					case ObstacleShape.Cylinder:
						EditorGUILayout.PropertyField(m_sizeXProperty, Styles.radiusText);
						EditorGUILayout.PropertyField(m_sizeYProperty, Styles.lengthText);
						break;
				}

			}

			if (EditorGUI.EndChangeCheck())
			{
				(target as FluidSimulationObstacle).OnChanged();
				serializedObject.ApplyModifiedProperties();
			}
		}
	}
}
#endif