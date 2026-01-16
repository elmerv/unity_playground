using UnityEngine;
using UnityEditor;

namespace FluidFrenzy.Samples
{
#if UNITY_EDITOR
	/// <summary>
	/// Custom Editor for the FluidRigidBody component.
	/// Provides a clean, organized, and well-documented interface in the Inspector.
	/// </summary>
	[CustomEditor(typeof(PlayerBoat))]
	public class PlayerBoatEditor : Editor.FluidRigidBodyEditor
	{
		private static class Styles
		{
			public static readonly GUIContent linearAccelerationLabel = new GUIContent(
				"Linear Acceleration",
				"The linear acceleration of the boat."
			);

			public static readonly GUIContent angularAccelerationLabel = new GUIContent(
				"Angular Acceleration",
				"The angular acceleration of the boat."
			);

		}

		private SerializedProperty m_linearAcceleration;
		private SerializedProperty m_angularAcceleration;

		protected override void OnEnable()
		{
			base.OnEnable();
			// Find and cache all the serialized properties.
			m_linearAcceleration = serializedObject.FindProperty("linearAcceleration");
			m_angularAcceleration = serializedObject.FindProperty("angularAcceleration");

		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();

			EditorGUILayout.PropertyField(m_linearAcceleration, Styles.linearAccelerationLabel);
			EditorGUILayout.PropertyField(m_angularAcceleration, Styles.angularAccelerationLabel);

			serializedObject.ApplyModifiedProperties();
		}
	}
#endif
}