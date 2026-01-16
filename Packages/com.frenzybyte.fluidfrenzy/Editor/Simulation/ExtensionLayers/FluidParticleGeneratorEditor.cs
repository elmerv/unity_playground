using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(FluidParticleGenerator))]
	public class FluidParticleGeneratorEditor : UnityEditor.Editor
	{
		class Styles
		{
			public static GUIContent breakingWaveSplashesText = new GUIContent("Breaking Wave Splashes", "Emit splash particles when the fluid simulation meets the conditions for a breaking wave.");
			public static GUIContent steepnessThresholdText = new GUIContent("Steepness Threshold", "The steepness of the wave's slope required to be to emit a particle.");
			public static GUIContent riseRateThresholdText = new GUIContent("Rise Rate Threshold", "The rising rate the wave requires to emit a particle.");
			public static GUIContent waveLengthThresholdText = new GUIContent("Wave Length Threshold", "The length a wave needs to be to emit a particle.");
			public static GUIContent breakingWaveGridStaggerText = new GUIContent("Breaking Wave Grid Stagger", "Control the amount of frames between the update of each cell.");

			public static GUIContent turbulenceSplashesText = new GUIContent("Turbulence Splashes", "Generate splashes where the fluid is more turbulent (diverging neighbouring velocities).");
			public static GUIContent turbulenceSplashGridStaggerText = new GUIContent("Turbulence Splash Grid Stagger", "Control the amount of frames between the update of each cell.");
			public static GUIContent sprayTurbelenceThresholdText = new GUIContent("Spray Turbulence Threshold", "The amount of turbulence required before a splash particle spawns.");
			public static GUIContent splashParticleSystemText = new GUIContent("Splash Particle System", "The settings for the rendering and behaviour of splash particles.");

			public static GUIContent turbulenceSurfaceText = new GUIContent("Turbulence Surface", "Spawn particles in turbulent fluids, these particles are advect by the fluid simulation's velocity field.");
			public static GUIContent surfaceTurblenceThresholdText = new GUIContent("Surface Turbulence Threshold", "The amount of turbulence required before a surface particle spawns.");
			public static GUIContent surfaceGridStaggerText = new GUIContent("Surface Grid Stagger", "Control the amount of frames between the update of each cell.");
			public static GUIContent surfaceParticlesSystemText = new GUIContent("Surface Particles System", "The settings for the rendering and behaviour of surface particles.");
			public static GUIContent renderOffscreenText = new GUIContent("Render Offscreen", "Render the surface particles to a offscreen buffer to be in the Water shader when this is enabled on the material.");
		}

		private SerializedProperty m_breakingWaveSplashes;
		private SerializedProperty m_steepnessThreshold;
		private SerializedProperty m_riseRateThreshold;
		private SerializedProperty m_waveLengthThreshold;
		private SerializedProperty m_breakingWaveGridStagger;

		private SerializedProperty m_turbulenceSplashes;
		private SerializedProperty m_turbulenceSplashGridStagger;
		private SerializedProperty m_sprayTurbelenceThreshold;
		private SerializedProperty m_splashParticleSystem;

		private SerializedProperty m_turbulenceSurface;
		private SerializedProperty m_surfaceTurblenceThreshold;
		private SerializedProperty m_surfaceGridStagger;
		private SerializedProperty m_surfaceParticlesSystem;
		private SerializedProperty m_renderOffscreen;

		void OnEnable()
		{
			m_breakingWaveSplashes = serializedObject.FindProperty("breakingWaveSplashes");
			m_steepnessThreshold = serializedObject.FindProperty("steepnessThreshold");
			m_riseRateThreshold = serializedObject.FindProperty("riseRateThreshold");
			m_waveLengthThreshold = serializedObject.FindProperty("waveLengthThreshold");
			m_breakingWaveGridStagger = serializedObject.FindProperty("breakingWaveGridStagger");

			m_turbulenceSplashes = serializedObject.FindProperty("turbulenceSplashes");
			m_turbulenceSplashGridStagger = serializedObject.FindProperty("turbulenceSplashGridStagger");
			m_sprayTurbelenceThreshold = serializedObject.FindProperty("sprayTurbelenceThreshold");
			m_splashParticleSystem = serializedObject.FindProperty("splashParticleSystem");

			m_turbulenceSurface = serializedObject.FindProperty("turbulenceSurface");
			m_surfaceTurblenceThreshold = serializedObject.FindProperty("surfaceTurblenceThreshold");
			m_surfaceGridStagger = serializedObject.FindProperty("surfaceGridStagger");
			m_surfaceParticlesSystem = serializedObject.FindProperty("surfaceParticlesSystem");
			m_renderOffscreen = serializedObject.FindProperty("renderOffscreen");
		}


		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			DrawUnsupportedRenderMode();

			bool drawSplashparticleSystem = false;
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_breakingWaveSplashes, Styles.breakingWaveSplashesText))
			{
				drawSplashparticleSystem |= true;
				EditorGUILayout.Slider(m_steepnessThreshold, 0, 1, Styles.steepnessThresholdText);
				EditorGUILayout.Slider(m_riseRateThreshold, 0, 8, Styles.riseRateThresholdText);
				EditorGUILayout.Slider(m_waveLengthThreshold, -4, 0, Styles.waveLengthThresholdText);
				EditorGUILayout.IntPopup(m_breakingWaveGridStagger, EditorExtensions.pot32Name, EditorExtensions.pot32, Styles.breakingWaveGridStaggerText);
			}
			GUILayout.Space(5);

			if (EditorExtensions.DrawFoldoutHeaderToggle(m_turbulenceSplashes, Styles.turbulenceSplashesText))
			{
				drawSplashparticleSystem |= true;
				EditorGUILayout.Slider(m_sprayTurbelenceThreshold, 0, 1, Styles.sprayTurbelenceThresholdText);
				EditorGUILayout.IntPopup(m_turbulenceSplashGridStagger, EditorExtensions.pot32Name, EditorExtensions.pot32, Styles.turbulenceSplashGridStaggerText);
			}

			if (drawSplashparticleSystem)
			{
				EditorGUILayout.PropertyField(m_splashParticleSystem, Styles.splashParticleSystemText);
				GUILayout.Space(5);
			}

			GUILayout.Space(5);

			if (EditorExtensions.DrawFoldoutHeaderToggle(m_turbulenceSurface, Styles.turbulenceSurfaceText))
			{
				EditorGUILayout.Slider(m_surfaceTurblenceThreshold, 0 , 1, Styles.surfaceTurblenceThresholdText);
				EditorGUILayout.IntPopup(m_surfaceGridStagger, EditorExtensions.pot32Name, EditorExtensions.pot32, Styles.surfaceGridStaggerText);
				EditorGUILayout.PropertyField(m_renderOffscreen, Styles.renderOffscreenText);
				EditorGUILayout.PropertyField(m_surfaceParticlesSystem, Styles.surfaceParticlesSystemText);
			}


			serializedObject.ApplyModifiedProperties();

		}

		public static bool IsGPUParticlesSupported()
		{
			return EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL;
		}

		internal static string SupportWarningMessage()
		{
			return $"GPU Particles are not supported due to {EditorUserBuildSettings.activeBuildTarget} not supporting compute shaders. ";
		}


		public static void DrawUnsupportedRenderMode()
		{
			if (!IsGPUParticlesSupported())
			{
				string message = SupportWarningMessage();
				float height = EditorExtensions.HelpBoxHeight(message);
				EditorGUILayout.HelpBox(message, MessageType.Warning);
			}
		}
	}
}
#endif