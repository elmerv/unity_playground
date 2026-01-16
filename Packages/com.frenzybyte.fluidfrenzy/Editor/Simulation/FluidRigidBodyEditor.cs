using UnityEngine;
using UnityEditor;

namespace FluidFrenzy.Editor
{
	/// <summary>
	/// Custom Editor for the FluidRigidBody component.
	/// Provides a clean, organized, and well-documented interface in the Inspector.
	/// </summary>
	[CustomEditor(typeof(FluidRigidBody))]
	public class FluidRigidBodyEditor : UnityEditor.Editor
	{
		private static class Styles
		{
			public static readonly GUIContent showGridIcon = new GUIContent(
				EditorGUIUtility.IconContent("d_Mesh Icon").image,
				"Toggle Gizmo: Voxel Grid (Performance)\n\n" +
				"Shows the 3D grid used to group surface sample points for the fluid-to-solid (buoyancy) physics calculation. This is a crucial performance optimization.\n\n" +
				"The size of the grid cells is controlled by the 'Sampling Group Size' parameter. Use this visualization to tune the balance between performance (larger cells) and accuracy (smaller cells)."
			);

			public static readonly GUIContent showFluidToSolidPointsIcon = new GUIContent(
				EditorGUIUtility.IconContent("LightProbeProxyVolume Gizmo").image,
				"Toggle Gizmo: Surface Sample Points (Fluid -> Solid)\n\n" +
				"Shows the procedurally generated points used for calculating buoyancy, drag, and lift forces. " +
				"This visualizes where the fluid is applying forces TO this rigidbody (Requires Play Mode)."
			);

			public static readonly GUIContent showSolidToFluidPointsIcon = new GUIContent(
				EditorGUIUtility.IconContent("d_AnimatorStateMachine Icon").image,
				"Toggle Gizmo: Subdivided Displacement Mesh (Solid -> Fluid)\n\n" +
				"Shows the subdivided mesh triangles that are passed to the compute shader to displace the fluid. " +
				"This visualizes the geometry that creates splashes and wakes IN the water. (MeshColliders requires Play Mode)"
			);

			public static readonly GUIContent applyDisplacementLabel = new GUIContent(
				"Enable Fluid Displacement",
				"If enabled, this object will displace the fluid, creating splashes and wakes (Solid-to-Fluid interaction)."
			);
			public static readonly GUIContent applyFluidForcesToRigibodyLabel = new GUIContent(
				"Enable Buoyancy & Forces",
				"If enabled, the fluid will apply forces (buoyancy, drag, lift) to this object (Fluid-to-Solid interaction)."
			);

			public static readonly GUIContent subdivisionAreaThresholdLabel = new GUIContent(
				"Subdivision Area Threshold",
				"The minimum area a mesh triangle must have before it's subdivided for the fluid displacement effect. Smaller values increase accuracy and triangle count at a performance cost."
			);

			public static readonly GUIContent heightInfluenceLabel = new GUIContent(
				"Height Influence",
				"Controls how strongly the object's volume displaces the water's height. Higher values create bigger waves."
			);
			public static readonly GUIContent velocityInfluenceLabel = new GUIContent(
				"Velocity Influence",
				"Controls how much of the object's velocity is transferred to the water. Higher values create stronger currents and wakes."
			);
			public static readonly GUIContent velocityScaleLabel = new GUIContent(
				"Velocity Scale",
				"An overall artistic multiplier for the object's displacement and influence on the fluid."
			);

			public static readonly GUIContent centerOfMassLabel = new GUIContent(
				"Center of Mass Offset",
				"The Rigidbody's center of mass in local space. Lower the Y-value significantly to make the object bottom-heavy and prevent it from tipping over."
			);

			public static readonly GUIContent dragCoefficientLabel = new GUIContent(
				"Drag Coefficient",
				"Controls resistance to movement through the fluid. Higher values feel like moving through a thicker substance."
			);
			public static readonly GUIContent liftCoefficientLabel = new GUIContent(
				"Lift Coefficient",
				"Controls the force generated perpendicular to the fluid's flow, like a wing or hydrofoil."
			);
			public static readonly GUIContent effectiveAreaWeightLabel = new GUIContent(
				"Effective Area Weight",
				"Blends between using the full surface area (0) and the area projected against the flow (1) for drag/lift calculations."
			);

			public static readonly GUIContent samplingGroupSizeLabel = new GUIContent(
				"Sampling Group Size",
				"The size of the grid cells used to group surface points for optimization. The fluid is sampled once per group. Smaller values are more accurate but can be slightly slower."
			);

			public static readonly GUIContent sphereSamplesLabel = new GUIContent(
				"Sphere Sample Count",
				"Total number of sample points to generate on a SphereCollider's surface."
			);
			public static readonly GUIContent boxSamplesLabel = new GUIContent(
				"Box Samples Per Face-Axis",
				"Number of sample points to generate along each axis of a BoxCollider's face (e.g., 8 creates an 8x8 grid)."
			);
			public static readonly GUIContent capsuleSamplesLabel = new GUIContent(
				"Capsule Sample Count",
				"Total number of sample points to generate on a CapsuleCollider's surface."
			);
		}

		private SerializedProperty m_applyFluidDisplacement;
		private SerializedProperty m_displacementProfile;
		private SerializedProperty m_heightInfluence;
		private SerializedProperty m_velocityInfluence;
		private SerializedProperty m_velocityScale;
		private SerializedProperty m_subdivisionAreaThreshold;

		private SerializedProperty m_applyBuoyancy;
		private SerializedProperty m_centerOfMassOffset;
		private SerializedProperty m_interactionProfile;
		private SerializedProperty m_dragCoefficient;
		private SerializedProperty m_liftCoefficient;
		private SerializedProperty m_effectiveAreaWeight;
		private SerializedProperty m_samplingGroupSize;

		private SerializedProperty m_sphereSampleCount;
		private SerializedProperty m_boxFaceSampleCount;
		private SerializedProperty m_capsuleSampleCount;

		protected virtual void OnEnable()
		{
			// Find and cache all the serialized properties.
			m_applyFluidDisplacement = serializedObject.FindProperty("applyFluidDisplacement");
			m_subdivisionAreaThreshold = serializedObject.FindProperty("subdivisionAreaThreshold");
			m_displacementProfile = serializedObject.FindProperty("displacementProfile");
			m_heightInfluence = m_displacementProfile.FindPropertyRelative("heightInfluence");
			m_velocityInfluence = m_displacementProfile.FindPropertyRelative("velocityInfluence");
			m_velocityScale = m_displacementProfile.FindPropertyRelative("velocityScale");

			m_applyBuoyancy = serializedObject.FindProperty("applyFluidForcesToRigibody");
			m_centerOfMassOffset = serializedObject.FindProperty("centerOfMassOffset");
			m_interactionProfile = serializedObject.FindProperty("interactionProfile");
			m_dragCoefficient = m_interactionProfile.FindPropertyRelative("dragCoefficient");
			m_liftCoefficient = m_interactionProfile.FindPropertyRelative("liftCoefficient");
			m_effectiveAreaWeight = m_interactionProfile.FindPropertyRelative("effectiveAreaWeight");
			m_samplingGroupSize = serializedObject.FindProperty("samplingGroupSize");

			m_sphereSampleCount = serializedObject.FindProperty("sphereSampleCount");
			m_boxFaceSampleCount = serializedObject.FindProperty("boxFaceSampleCount");
			m_capsuleSampleCount = serializedObject.FindProperty("capsuleSampleCount");
		}

		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			FluidRigidBody body = target as FluidRigidBody;

			EditorExtensions.DrawComputeUnsupportedWarning();

			EditorGUILayout.BeginHorizontal();
			GUILayout.FlexibleSpace(); // Pushes the toolbar to the right
			body.showVoxelGrid = GUILayout.Toggle(body.showVoxelGrid, Styles.showGridIcon, EditorStyles.miniButtonLeft, GUILayout.Width(50));
			body.showFluidToSolidSamplePoints = GUILayout.Toggle(body.showFluidToSolidSamplePoints, Styles.showFluidToSolidPointsIcon, EditorStyles.miniButtonRight, GUILayout.Width(50));
			body.showSolidToFluidSamplePoints = GUILayout.Toggle(body.showSolidToFluidSamplePoints, Styles.showSolidToFluidPointsIcon, EditorStyles.miniButtonRight, GUILayout.Width(50));
			EditorGUILayout.EndHorizontal();

			// Fluid Displacement
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_applyFluidDisplacement, Styles.applyDisplacementLabel))
			{
				EditorGUILayout.PropertyField(m_heightInfluence, Styles.heightInfluenceLabel);
				EditorGUILayout.PropertyField(m_velocityInfluence, Styles.velocityInfluenceLabel);
				EditorGUILayout.PropertyField(m_velocityScale, Styles.velocityScaleLabel);

				if (body.TryGetComponent<MeshCollider>(out _))
				{
					EditorGUILayout.PropertyField(m_subdivisionAreaThreshold, Styles.subdivisionAreaThresholdLabel);
				}
			}

			EditorGUILayout.Space();

			// Buoyancy and Forces
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_applyBuoyancy, Styles.applyFluidForcesToRigibodyLabel))
			{
				EditorGUILayout.PropertyField(m_centerOfMassOffset, Styles.centerOfMassLabel);
				EditorGUILayout.PropertyField(m_dragCoefficient, Styles.dragCoefficientLabel);
				EditorGUILayout.PropertyField(m_liftCoefficient, Styles.liftCoefficientLabel);
				EditorGUILayout.PropertyField(m_effectiveAreaWeight, Styles.effectiveAreaWeightLabel);
				EditorGUILayout.PropertyField(m_samplingGroupSize, Styles.samplingGroupSizeLabel);

				if (body.TryGetComponent<SphereCollider>(out _))
				{
					EditorGUILayout.PropertyField(m_sphereSampleCount, Styles.sphereSamplesLabel);
				}
				else if (body.TryGetComponent<BoxCollider>(out _))
				{
					EditorGUILayout.PropertyField(m_boxFaceSampleCount, Styles.boxSamplesLabel);
				}
				else if (body.TryGetComponent<CapsuleCollider>(out _))
				{
					EditorGUILayout.PropertyField(m_capsuleSampleCount, Styles.capsuleSamplesLabel);
				}
			}

			EditorGUILayout.Space();

			serializedObject.ApplyModifiedProperties();
		}
	}
}