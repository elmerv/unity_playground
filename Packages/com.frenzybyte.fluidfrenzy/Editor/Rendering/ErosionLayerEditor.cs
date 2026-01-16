using System;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	[CustomEditor(typeof(ErosionLayer))]
	public class ErosionLayerEditor : UnityEditor.Editor
	{
		class Styles
		{
			public static GUIContent slippageText = new GUIContent("Slipage", "Enables/disables erosion caused by slippage of materials. When enabled the top layer of the terrain smooths over time due to erosion.");
			public static GUIContent angleText = new GUIContent("Angle", "Adjusts the angle at which the slippage should happen. Any terrain angle higher than this value will smooth due to slippage.");
			public static GUIContent slopeSmoothnessText = new GUIContent("Slope Smoothness", "Adjusts how smooth the terrain becomes, higher values make the terrain smoother.");
			
			public static GUIContent hydraulicErsoionText = new GUIContent("Hydraulic Erosion", "Enables/Disables hydraulic erosion caused by fluids flowing over the top layer of the terrain. Faster-flowing fluids erode the terrain faster.");
			public static GUIContent maxSedimentText = new GUIContent("Max Sedediment", "Adjusts the amount of sediment every cell in the sediment map can contain before the erosion stops in this area.");
			public static GUIContent sedimentDissolveRateText = new GUIContent("Sediment Dissolve Rate", "Adjusts the rate at which the terrain will erode. Higher values mean faster erosion, as long as there is room in the sediment map.");
			public static GUIContent sedimentDepositRateText = new GUIContent("Sediment Deposit Rate", "Adjusts the rate sediment gets deposited back into the terrain when it settles due to slow velocity or when the maximum amount of sediment in the cell is reached.");
			public static GUIContent sedimentAdvectionSpeedText = new GUIContent("Sediment Advection Speed", @"Adjusts the advection speed of the sediment in the eroded sediment map. Higher values transport the sediment farther through the world before depositing. 
		
Note: higher values transport sediment further, but this may cause sediment to be lost as the erosion simulation is not mass conserving. 
Sediment may reach areas where there is no fluid, or leave the simulation*</remarks>");
			public static GUIContent minTiltAngleText = new GUIContent("Min Tilt Angle", @"Adjusts the rate of hydraulic eroson on slopes. 
Steeper slopes have stronger hydraulic erosion. Changing the **Min Tilt Angle** causes flat surfaces to have erosion at higher rates. <br/>
0 means no erosion on flatter surfaces<br/>
1 is full erosion on flatter surfaces.");
		}

		SerializedProperty slippage;
		SerializedProperty slippageAngle;
		SerializedProperty slopeSmoothness;

		SerializedProperty hydraulicErosion;
		SerializedProperty maxSediment;
		SerializedProperty sedimentDissolveRate;
		SerializedProperty sedimentDepositRate;
		SerializedProperty minTiltAngle;
		SerializedProperty sedimentAdvectionSpeed;

		public virtual void OnEnable()
		{
			slippage = serializedObject.FindProperty("slippage");
			slippageAngle = serializedObject.FindProperty("slippageAngle");
			slopeSmoothness = serializedObject.FindProperty("slopeSmoothness");

			hydraulicErosion = serializedObject.FindProperty("hydraulicErosion");
			maxSediment = serializedObject.FindProperty("maxSediment");
			sedimentDissolveRate = serializedObject.FindProperty("sedimentDissolveRate");
			sedimentDepositRate = serializedObject.FindProperty("sedimentDepositRate");
			minTiltAngle = serializedObject.FindProperty("minTiltAngle");
			sedimentAdvectionSpeed = serializedObject.FindProperty("sedimentAdvectionSpeed");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			if (EditorExtensions.DrawFoldoutHeaderToggle(slippage, Styles.slippageText))
			{
				EditorGUILayout.PropertyField(slippageAngle, Styles.angleText);
				EditorGUILayout.PropertyField(slopeSmoothness, Styles.slopeSmoothnessText);
			}

			EditorGUILayout.Space();
			if (EditorExtensions.DrawFoldoutHeaderToggle(hydraulicErosion, Styles.hydraulicErsoionText))
			{
				EditorGUILayout.PropertyField(maxSediment, Styles.maxSedimentText);
				EditorGUILayout.PropertyField(sedimentDissolveRate, Styles.sedimentDissolveRateText);
				EditorGUILayout.PropertyField(sedimentDepositRate, Styles.sedimentDepositRateText);
				EditorGUILayout.PropertyField(minTiltAngle, Styles.sedimentAdvectionSpeedText);
				EditorGUILayout.PropertyField(sedimentAdvectionSpeed, Styles.minTiltAngleText);
			}
			serializedObject.ApplyModifiedProperties();
		}
	}
}
#endif