using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
namespace FluidFrenzy.Editor
{
	[CustomEditor(typeof(FluidModifierWaves)), CanEditMultipleObjects]
	public class FluidModifierWavesEditor : UnityEditor.Editor
	{
		class Styles
		{
			public static GUIContent strengthText = new GUIContent("Strength", "The amount of force to be applied in regions where waves are being generated.");
			public static GUIContent wavesText = new GUIContent("Waves", "Set the amount and behaviour of the waves to be applied to the FluidSimulation");
			public static GUIContent noiseWavesText = new GUIContent("Noise Waves", "Generate waves based on a noise texture to break up repeating patterns.");

			public static GUIContent waveCountText = new GUIContent("Wave Count", "The number of waves to generate. Each wave will be a value between the following ranges below.");
			public static GUIContent waveLengthText = new GUIContent("Wavelength", "The range of possibly sizes for the waves.");
			public static GUIContent directionText = new GUIContent("Direction", "The directions the waves should be traveling in degrees.");
			public static GUIContent amplitudeText = new GUIContent("Amplitude", "The amplitude/height of the waves.");
			public static GUIContent speedText = new GUIContent("Speed", "The speed that each wave travels at.");
			public static GUIContent noiseAmplitudeText = new GUIContent("Noise Amplitude", "The height of small noise waves.");
		}


		protected SerializedProperty m_strengthProperty;
		protected SerializedProperty m_waveCountProperty;
		protected SerializedProperty m_waveLengthProperty;
		protected SerializedProperty m_directionProperty;
		protected SerializedProperty m_amplitudeProperty;
		protected SerializedProperty m_speedProperty;

		protected SerializedProperty m_noiseAmplitudeProperty;

		private void OnEnable()
		{
			m_strengthProperty = serializedObject.FindProperty("strength");
			m_waveCountProperty = serializedObject.FindProperty("octaveCount");
			m_waveLengthProperty = serializedObject.FindProperty("waveLengthRange");
			m_directionProperty = serializedObject.FindProperty("directionRange");
			m_amplitudeProperty = serializedObject.FindProperty("amplitudeRange");
			m_speedProperty = serializedObject.FindProperty("speedRange");

			m_noiseAmplitudeProperty = serializedObject.FindProperty("noiseAmplitude");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			EditorGUI.BeginChangeCheck();

			EditorGUILayout.Slider(m_strengthProperty, 0, 5000, Styles.strengthText);

			if (EditorExtensions.DrawFoldoutHeader(m_waveCountProperty, Styles.wavesText))
			{ 
				EditorGUILayout.IntSlider(m_waveCountProperty, 1, 4, Styles.waveCountText);
				EditorExtensions.MinMaxSlider(m_waveLengthProperty, 0, 20, Styles.waveLengthText);
				EditorExtensions.MinMaxSlider(m_directionProperty, 0, 360, Styles.directionText);
				EditorExtensions.MinMaxSlider(m_amplitudeProperty, 0, 1, Styles.amplitudeText);
				EditorExtensions.MinMaxSlider(m_speedProperty, 0, 1, Styles.speedText);
			}

			EditorGUILayout.Space(2);
			EditorExtensions.DrawHeader(Styles.noiseWavesText);
			EditorGUILayout.Slider(m_noiseAmplitudeProperty, 0, 10, Styles.noiseAmplitudeText);

			if (EditorGUI.EndChangeCheck())
			{
				serializedObject.ApplyModifiedProperties();
			}
		}
	}
}
#endif