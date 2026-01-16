using System;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(TerraformLayer))]
	public class TerraformLayerEditor : ErosionLayerEditor
	{
		class Styles
		{
			public static GUIContent fluidMixingText = new GUIContent("Fluid Mixing", "Enables/disables fluid mixing of multi-layered fluid simulations. When enabled two fluids occupying the same cell will start mixing together. In the case of this simulation mixing of water and lava occurs by turning the fluids into rocky terrain.");
			public static GUIContent fluidMixRateText = new GUIContent("Fluid Mix Rate", "Adjusts the rate at which the fluids mix. Higher values mean faster mixing.");
			public static GUIContent fluidMixScaleText = new GUIContent("Fluid Mix Scale", @"Adjusts the amount of terrain to be added when two fluids mix. You can use this value if you want to have more or less terrain added when fluids mix. **Mix Scale** 1 means for every unit of fluid being mixed, the same amount is added to the terrain. 
Any mix scale below 1 causes fewer units of terrain to be added, any mix scale higher than 1 causes more units of terrain to be added.");
			public static GUIContent depositRateText = new GUIContent("Deposit Rate", "Adjusts the rate at which terrain height from mixed fluids is added to the terrain heightmap.");
			public static GUIContent fluidParticlesText = new GUIContent("Particles", @"Defines the behavior and visual control of the particles that spawn when fluids mix. 
This can be used to spawn steam particles when lava and water touch.You can tweak the color, lifetime, and movement in these settings.");
			public static GUIContent emissionRateText = new GUIContent("Emission Rate", "Sets the spawn delay when the next particles spawn when fluids mix in seconds. A lower emission rate means more particles will be spawned.");
		}

		SerializedProperty fluidMixing;
		SerializedProperty fluidMixRate;
		SerializedProperty fluidMixScale;
		SerializedProperty depositRate;
		SerializedProperty fluidParticles;
		SerializedProperty emissionRate;

		public override void OnEnable()
		{
			base.OnEnable();

			fluidMixing = serializedObject.FindProperty("fluidMixing");
			fluidMixRate = serializedObject.FindProperty("fluidMixRate");
			fluidMixScale = serializedObject.FindProperty("fluidMixScale");
			depositRate = serializedObject.FindProperty("depositRate");
			fluidParticles = serializedObject.FindProperty("fluidParticles");
			emissionRate = serializedObject.FindProperty("emissionRate");
		}

		public override void OnInspectorGUI()
		{
			base.OnInspectorGUI();
			serializedObject.Update();

			EditorGUILayout.Space();
			if (EditorExtensions.DrawFoldoutHeaderToggle(fluidMixing, Styles.fluidMixingText))
			{
				EditorGUILayout.PropertyField(fluidMixRate, Styles.fluidMixRateText);
				EditorGUILayout.PropertyField(fluidMixScale, Styles.fluidMixScaleText);
				EditorGUILayout.PropertyField(depositRate, Styles.depositRateText);
				EditorGUILayout.PropertyField(fluidParticles, Styles.fluidParticlesText);
				EditorGUILayout.PropertyField(emissionRate, Styles.emissionRateText);
			}
			serializedObject.ApplyModifiedProperties();
		}
	}
}
#endif