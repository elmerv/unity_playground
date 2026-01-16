using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
	using static FluidModifierVolume.FluidSourceSettings;
	using static FluidModifierVolume.FluidForceSettings;
	using static FluidModifierVolume.FluidFlowSettings;

#if UNITY_EDITOR
	[CustomEditor(typeof(FluidModifierVolume)), CanEditMultipleObjects]
	public class FluidModifierVolumeEditor : UnityEditor.Editor
	{

		public static class Styles
		{
			public static readonly GUIContent type = new GUIContent("Type", "Specifies the type of fluid modifier, defaulting to a source type.");

			public static readonly GUIContent sourceSettings = new GUIContent("Source Settings", "Contains settings specifically for fluid source behavior, allowing customization of how the fluid source operates.");

			public static readonly GUIContent flowSettings = new GUIContent("Flow Settings", "Holds configurations for fluid flow, which can affect the flow rate, direction, and behavior of the fluid.");

			public static readonly GUIContent forceSettings = new GUIContent("Force Settings", "Defines various force settings that can be applied to the fluid, such as waves or vortices.");


			// FluidSourceSettings properties
			public static readonly GUIContent sourceMode = new GUIContent("Source Mode", "Sets the input mode of the modifier. The modifier inputs the fluid in a circular shape, rectangular shape, or from a source texture.");
			public static readonly GUIContent sourceDynamic = new GUIContent("Dynamic", "Enables/Disables if the modifier can be moved. When disabled, the modifier writes to a static texture at the start of the simulation.");
			public static readonly GUIContent additive = new GUIContent("Additive", @"Add or set the amount of fluid to the simulation.");
			public static readonly GUIContent sourceBlendMode = new GUIContent("Blend Mode", @"Set the blend mode of the fluid modifier.
Options:
- *Set:* replaces the current fluid height.
- *Additive:* adds or removes fluid height.   
- *Minimum*: prevents the fluid from exceeding this height
- *Maximum*: prevents the fluid from going below this height"
);
			public static readonly GUIContent sourceSpace = new GUIContent("Space", "The space to which the height source should be set relative to.");
			public static readonly GUIContent sourceStrength = new GUIContent("Strength", "Adjusts the amount of fluids input by the volume.");
			public static readonly GUIContent sourceFalloff = new GUIContent("Falloff", "Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater.");
			public static readonly GUIContent sourceLayer = new GUIContent("Layer", "The layer the fluid should be added to.");
			public static readonly GUIContent sourceSize = new GUIContent("Size", "Adjusts the size of the volume in world space.");
			public static readonly GUIContent sourceTexture = new GUIContent("Texture", "The texture to use as an input. Only the red channel is used.");


			// FluidFlowSettings properties
			public static readonly GUIContent flowMode = new GUIContent("Flow Mode", "Sets the input mode of the modifier. The modifier inputs the fluid in a circular shape, vortex, or from a flow map texture.");
			public static readonly GUIContent flowDirection = new GUIContent("Direction", "is the 2D direction that the flow force will be applied in simulation space.");
			public static readonly GUIContent flowBlendMode = new GUIContent("Blend Mode", @"Set the mode used to blend in the velocity to the simulation.
Options:
- *Set:* replaces the current velocity of the velocity field.
- *Additive:* adds the flow to the current velocity in the velocity field.
- *Damping:* reduces the velocity in the velocity field."
);
			public static readonly GUIContent flowStrength = new GUIContent("Strength", "Adjusts the amount of flow applied to the velocity field. For Vortex mode, this is the inward flow to the center.");
			public static readonly GUIContent radialFlowStrength = new GUIContent("Radial Flow Strength", "Adjusts the amount of radial flow for vortex mode.");
			public static readonly GUIContent flowFalloff = new GUIContent("Falloff", "Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. Use this to create sharper/flatter wave/vortex shapes. Higher values mean a faster falloff.");
			public static readonly GUIContent flowSize = new GUIContent("Size", "Adjusts the size of the flow volume in world space.");
			public static readonly GUIContent flowTexture = new GUIContent("Texture", @"A flow map texture that writes its red & green channels into the velocity field. 

This texture is unpacked from 0 to 1 range to -1 to 1 range, so anything below 0.5 will be left/down and anything above will be right/up.

For more information see: https://catlikecoding.com/unity/tutorials/flow/texture-distortion/");
			// FluidForceSettings properties
			public static readonly GUIContent forceMode = new GUIContent("Force Mode", "Sets the input mode of the modifier. The mode used to create forces in the fluid, such as circle, vortex, splash, or texture.");
			public static readonly GUIContent forceDirection = new GUIContent("Direction", "Set the direction the applied force causes the waves to move in.");
			public static readonly GUIContent forceStrength = new GUIContent("Strength", "The height of the wave/splash, the depth of the vortex, or the strength to apply the supplied texture.");
			public static readonly GUIContent forceFalloff = new GUIContent("Falloff", "Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater.");
			public static readonly GUIContent forceSize = new GUIContent("Size", "Adjusts the size of the modifier in world space.");
			public static readonly GUIContent forceTexture = new GUIContent("Texture", "The texture to use as an input into the outflow texture.");

			public static readonly GUIContent forceBlendMode = new GUIContent("Blend Mode", @"Set the mode used to blend in the force to the simulation.
Options:
- *Additive:* adds or removes forces from the outflow field.
- *Damping:* reduces the force in the outflow field.");

		}

		SerializedProperty m_typeProperty;

		SerializedProperty m_sourceSettingsProperty;
		SerializedProperty m_sourceModeProperty;
		SerializedProperty m_sourceBlendModeProperty;
		SerializedProperty m_sourceSpaceProperty;
		SerializedProperty m_sourceDynamicProperty;
		SerializedProperty m_sourceStrengthProperty;
		SerializedProperty m_sourceFalloffProperty;
		SerializedProperty m_sourceSizeProperty;
		SerializedProperty m_sourceTextureProperty;
		SerializedProperty m_sourceLayerProperty;

		SerializedProperty m_flowSettingsProperty;
		SerializedProperty m_flowModeProperty;
		SerializedProperty m_flowDirectionProperty;
		SerializedProperty m_flowBlendModeProperty;
		SerializedProperty m_flowStrengthProperty;
		SerializedProperty m_flowStrengthOuterProperty;
		SerializedProperty m_flowFalloffProperty;
		SerializedProperty m_flowSizeProperty;
		SerializedProperty m_flowTextureProperty;

		SerializedProperty m_forceSettingsProperty;
		SerializedProperty m_forceModeProperty;
		SerializedProperty m_forceDirectionProperty;
		SerializedProperty m_forceBlendModeProperty;
		SerializedProperty m_forceStrengthProperty;
		SerializedProperty m_forceFalloffProperty;
		SerializedProperty m_forceSizeProperty;
		SerializedProperty m_forceTextureProperty;

		Material m_sceneViewGrid;
		FluidSimulation[] m_fluidSimulations;

		void OnEnable()
		{
			m_typeProperty = serializedObject.FindProperty("type");
			m_sourceSettingsProperty = serializedObject.FindProperty("sourceSettings");
			m_sourceModeProperty = m_sourceSettingsProperty.FindPropertyRelative("mode");
			m_sourceSpaceProperty = m_sourceSettingsProperty.FindPropertyRelative("space");
			m_sourceBlendModeProperty = m_sourceSettingsProperty.FindPropertyRelative("blendMode");
			m_sourceDynamicProperty = m_sourceSettingsProperty.FindPropertyRelative("dynamic");
			m_sourceStrengthProperty = m_sourceSettingsProperty.FindPropertyRelative("strength");
			m_sourceFalloffProperty = m_sourceSettingsProperty.FindPropertyRelative("falloff");
			m_sourceSizeProperty = m_sourceSettingsProperty.FindPropertyRelative("size");
			m_sourceTextureProperty = m_sourceSettingsProperty.FindPropertyRelative("texture");
			m_sourceLayerProperty = m_sourceSettingsProperty.FindPropertyRelative("layer");

			m_flowSettingsProperty = serializedObject.FindProperty("flowSettings");
			m_flowModeProperty = m_flowSettingsProperty.FindPropertyRelative("mode");
			m_flowDirectionProperty = m_flowSettingsProperty.FindPropertyRelative("direction");
			m_flowBlendModeProperty = m_flowSettingsProperty.FindPropertyRelative("blendMode");
			m_flowStrengthProperty = m_flowSettingsProperty.FindPropertyRelative("strength");
			m_flowStrengthOuterProperty = m_flowSettingsProperty.FindPropertyRelative("radialFlowStrength");
			m_flowFalloffProperty = m_flowSettingsProperty.FindPropertyRelative("falloff");
			m_flowSizeProperty = m_flowSettingsProperty.FindPropertyRelative("size");
			m_flowTextureProperty = m_flowSettingsProperty.FindPropertyRelative("texture");

			m_forceSettingsProperty = serializedObject.FindProperty("forceSettings");
			m_forceModeProperty = m_forceSettingsProperty.FindPropertyRelative("mode");
			m_forceDirectionProperty = m_forceSettingsProperty.FindPropertyRelative("direction");
			m_forceBlendModeProperty = m_forceSettingsProperty.FindPropertyRelative("blendMode");
			m_forceStrengthProperty = m_forceSettingsProperty.FindPropertyRelative("strength");
			m_forceFalloffProperty = m_forceSettingsProperty.FindPropertyRelative("falloff");
			m_forceSizeProperty = m_forceSettingsProperty.FindPropertyRelative("size");
			m_forceTextureProperty = m_forceSettingsProperty.FindPropertyRelative("texture");

			m_sceneViewGrid = new Material(Shader.Find("Hidden/FluidFrenzy/FluidVolumeGrid"));

#if UNITY_2023_1_OR_NEWER
			m_fluidSimulations = FindObjectsByType<FluidSimulation>(FindObjectsSortMode.None);
#else
			m_fluidSimulations = FindObjectsOfType<FluidSimulation>();
#endif
		}

		private void OnDisable()
		{
			m_fluidSimulations = null;
		}


		public override void OnInspectorGUI()
		{
			EditorGUI.BeginChangeCheck();
#if UNITY_2021_1_OR_NEWER
			FluidModifierVolume.FluidModifierType editorType = (FluidModifierVolume.FluidModifierType)m_typeProperty.enumValueFlag;
#else
			FluidModifierVolume.FluidModifierType editorType = (FluidModifierVolume.FluidModifierType)m_typeProperty.intValue;
#endif

			EditorGUILayout.PropertyField(m_typeProperty, Styles.type);

			if ((editorType & FluidModifierVolume.FluidModifierType.Source) != 0)
			{
				if (m_sourceSettingsProperty.isExpanded = EditorExtensions.DrawFoldoutHeader(m_sourceSettingsProperty, Styles.sourceSettings))
				{
					using (new EditorGUI.IndentLevelScope())
					{
						EditorGUILayout.PropertyField(m_sourceModeProperty, Styles.sourceMode);
#if UNITY_2021_1_OR_NEWER
						FluidSourceMode sourceMode = (FluidSourceMode)m_sourceModeProperty.enumValueFlag;
#else
						FluidSourceMode sourceMode = (FluidSourceMode)m_sourceModeProperty.intValue;
#endif
						EditorGUILayout.PropertyField(m_sourceDynamicProperty, Styles.sourceDynamic);
						if (m_sourceDynamicProperty.boolValue)
						{
							EditorGUILayout.PropertyField(m_sourceBlendModeProperty, Styles.sourceBlendMode);
							if (m_sourceBlendModeProperty.enumValueIndex != (int)FluidSimulation.FluidModifierBlendMode.Additive)
							{
								EditorGUILayout.PropertyField(m_sourceSpaceProperty, Styles.sourceSpace);
							}
						}
						EditorGUILayout.PropertyField(m_sourceSizeProperty, Styles.sourceSize);

						bool isModeAdditive = m_sourceBlendModeProperty.enumValueIndex == (int)FluidSimulation.FluidModifierBlendMode.Additive;
						bool isModeLocalSpace = m_sourceSpaceProperty.enumValueIndex == (int)FluidSimulation.FluidModifierSpace.LocalHeight;
						if (isModeAdditive ||
							(!isModeAdditive && isModeLocalSpace))
						{
							EditorGUILayout.PropertyField(m_sourceStrengthProperty, Styles.sourceStrength);
							if (sourceMode == FluidSourceMode.Circle)
							{
								EditorGUILayout.PropertyField(m_sourceFalloffProperty, Styles.sourceFalloff);
							}
							else if (sourceMode == FluidSourceMode.Texture)
							{
								EditorGUILayout.PropertyField(m_sourceTextureProperty, Styles.sourceTexture);
							}
						}
						EditorGUILayout.PropertyField(m_sourceLayerProperty, Styles.sourceLayer);
					}
				}
				EditorGUILayout.EndFoldoutHeaderGroup();
			}

			if ((editorType & FluidModifierVolume.FluidModifierType.Flow) != 0)
			{
				if (m_flowSettingsProperty.isExpanded = EditorExtensions.DrawFoldoutHeader(m_flowSettingsProperty, Styles.flowSettings))
				{
					using (new EditorGUI.IndentLevelScope())
					{
						EditorGUILayout.PropertyField(m_flowModeProperty, Styles.flowMode);
#if UNITY_2021_1_OR_NEWER
						FluidFlowMode flowMode = (FluidFlowMode)m_flowModeProperty.enumValueFlag;
#else
						FluidFlowMode flowMode = (FluidFlowMode)m_flowModeProperty.intValue;
#endif
						EditorGUILayout.PropertyField(m_flowBlendModeProperty, Styles.flowBlendMode);

						if (flowMode == FluidFlowMode.Circle)
						{
							EditorExtensions.DrawVector2AsDegrees(m_flowDirectionProperty, Styles.flowDirection);
						}

						EditorGUILayout.PropertyField(m_flowStrengthProperty, Styles.flowStrength);
						EditorGUILayout.PropertyField(m_flowSizeProperty, Styles.flowSize);
						if (flowMode == FluidFlowMode.Circle || flowMode == FluidFlowMode.Vortex)
						{
							if (flowMode == FluidFlowMode.Vortex)
							{
								EditorGUILayout.PropertyField(m_flowStrengthOuterProperty, Styles.radialFlowStrength);
							}
							else
							{
								EditorGUILayout.PropertyField(m_flowFalloffProperty, Styles.flowFalloff);
							}
						}
						else if (flowMode == FluidFlowMode.Texture)
						{
							EditorGUILayout.PropertyField(m_flowTextureProperty, Styles.flowTexture);
						}
					}
				}
				EditorGUILayout.EndFoldoutHeaderGroup();
			}
			if ((editorType & FluidModifierVolume.FluidModifierType.Force) != 0)
			{
				if (m_forceSettingsProperty.isExpanded = EditorExtensions.DrawFoldoutHeader(m_forceSettingsProperty, Styles.forceSettings))
				{
					using (new EditorGUI.IndentLevelScope())
					{
						EditorGUILayout.PropertyField(m_forceModeProperty, Styles.forceMode);

						EditorGUILayout.PropertyField(m_forceBlendModeProperty, Styles.forceBlendMode);

#if UNITY_2021_1_OR_NEWER
						FluidForceMode forceMode = (FluidForceMode)m_forceModeProperty.enumValueFlag;
#else
						FluidForceMode forceMode = (FluidForceMode)m_forceModeProperty.intValue;
#endif

						if (forceMode == FluidForceMode.Circle)
						{
							EditorExtensions.DrawVector2AsDegrees(m_forceDirectionProperty, Styles.forceDirection);
						}

						EditorGUILayout.PropertyField(m_forceSizeProperty, Styles.forceSize);
						EditorGUILayout.PropertyField(m_forceStrengthProperty, Styles.forceStrength);
						if (forceMode == FluidForceMode.Circle || forceMode == FluidForceMode.Splash || forceMode == FluidForceMode.Vortex)
						{
							EditorGUILayout.PropertyField(m_forceFalloffProperty, Styles.forceFalloff);
						}
						else if (forceMode == FluidForceMode.Texture)
						{
							EditorGUILayout.PropertyField(m_forceTextureProperty, Styles.forceTexture);
						}
					}
				}
				EditorGUILayout.EndFoldoutHeaderGroup();
			}

			serializedObject.ApplyModifiedProperties();
		}

		private void OnSceneGUI()
		{
			if (Camera.current.cameraType != CameraType.SceneView)
				return;

			FluidModifierVolume t = (target as FluidModifierVolume);
			Vector3 worldSize = t.GetSize();
			Vector2 boxSize = new Vector2(worldSize.x, worldSize.z);
			Bounds bounds = new Bounds(t.transform.position, new Vector3(worldSize.x, 0, worldSize.z));

			EditorGUI.BeginChangeCheck();
			Vector3 scaledSize = Handles.DoScaleHandle(worldSize, t.transform.position, t.transform.rotation, 5);
			if (EditorGUI.EndChangeCheck())
			{
				Undo.RecordObject(target, "Scaled FluidModifier");
				Vector2 scale = new Vector2(scaledSize.x, scaledSize.z) / boxSize;
				t.Scale(scale);
			}

			FluidSimulation containedSimulation = null;
			if (m_fluidSimulations != null)
			{
				foreach (FluidSimulation sim in m_fluidSimulations)
				{
					Bounds simBounds = sim.CalculateBounds();
					if (simBounds.Intersects(bounds))
						containedSimulation = sim;
				}
			}

			Vector2 dimension = Vector2.one;
			Vector2Int cells = Vector2Int.one;
			Vector3 terrainScale = Vector3.one;
			Vector3 simulationPosition = Vector3.zero;
			Texture heightmap = null;
			if (containedSimulation && containedSimulation.settings)
			{
				cells = containedSimulation.settings.numberOfCells;
				dimension = containedSimulation.dimension;


				if (containedSimulation.unityTerrain && containedSimulation.terrainType == FluidSimulation.TerrainType.UnityTerrain)
				{
					simulationPosition = containedSimulation.unityTerrain.transform.position;
					terrainScale = containedSimulation.unityTerrain.terrainData.size;
					terrainScale.y *= (65535.0f / 32766);
					heightmap = containedSimulation.unityTerrain.terrainData.heightmapTexture;
					m_sceneViewGrid.EnableKeyword("_FLUID_UNITY_TERRAIN");
				}
				else if (containedSimulation.simpleTerrain && containedSimulation.terrainType == FluidSimulation.TerrainType.SimpleTerrain)
				{
					simulationPosition = containedSimulation.simpleTerrain.transform.position;

					Vector2 terrainDimension = containedSimulation.simpleTerrain.surfaceProperties.dimension;
					if (Application.isPlaying)
					{
						terrainScale = new Vector3(terrainDimension.x, 1, terrainDimension.y);
						heightmap = containedSimulation.simpleTerrain.renderHeightmap;

					}
					else
					{
						terrainScale = new Vector3(terrainDimension.x, containedSimulation.simpleTerrain.heightScale, terrainDimension.y);
						heightmap = containedSimulation.simpleTerrain.sourceHeightmap;
					}
				}
				else if (containedSimulation.terrainType == FluxFluidSimulation.TerrainType.Heightmap)
				{
					simulationPosition = containedSimulation.transform.position;
					terrainScale = new Vector3(containedSimulation.dimension.x, containedSimulation.heightmapScale, containedSimulation.dimension.y);
					heightmap = containedSimulation.textureHeightmap;
				}
				else if (containedSimulation.terrainType == FluxFluidSimulation.TerrainType.Layers)
				{
					simulationPosition = containedSimulation.transform.position;
				}
			}

			m_sceneViewGrid.SetVector("_TerrainPosition", simulationPosition);
			m_sceneViewGrid.SetVector("_Position", t.transform.position);

			m_sceneViewGrid.SetVector("_TerrainScale", terrainScale);
			m_sceneViewGrid.SetTexture("_Heightmap", heightmap);

			if ((t.type & FluidModifierVolume.FluidModifierType.Source) != 0)
			{
				boxSize = t.sourceSettings.size;
				float mode = (float)t.sourceSettings.mode;
				int blendMode = (int)t.sourceSettings.blendMode;
				int space = (int)t.sourceSettings.space;

				if (t.sourceSettings.blendMode == FluidSimulation.FluidModifierBlendMode.Additive)
					space = 0;

				RenderGrid(t, boxSize, dimension, cells, mode, blendMode, space);
			}

			Vector2 direction = Vector2.one;
			if ((t.type & FluidModifierVolume.FluidModifierType.Force) != 0)
			{
				boxSize = Vector2.one * t.forceSettings.size;
				direction = t.forceSettings.direction;
				float amount = t.forceSettings.strength;
				Texture2D texture = t.forceSettings.texture;
				float mode = (float)t.forceSettings.mode;
				RenderDirectionArrows(boxSize, dimension, cells, amount, mode, texture, direction);
			}

			if ((t.type & FluidModifierVolume.FluidModifierType.Flow) != 0)
			{
				boxSize = t.flowSettings.size;
				direction = t.flowSettings.direction;
				float amount = t.flowSettings.strength;
				Texture2D texture = t.flowSettings.texture;
				float mode = (float)t.flowSettings.mode;

				RenderDirectionArrows(boxSize, dimension, cells, amount, mode, texture, direction);
			}

		}

		private void RenderDirectionArrows(Vector2 boxSize, Vector2 dimension, Vector2Int cells, float amount, float mode, Texture2D texture, Vector2 direction)
		{
			m_sceneViewGrid.mainTexture = texture;

			Vector2 percentSize = boxSize / dimension;
			Vector2 gridSize = cells * percentSize;
			gridSize.x = Mathf.Ceil(gridSize.x);
			gridSize.y = Mathf.Ceil(gridSize.y);

			int numCells = (int)(gridSize.x * gridSize.y);

			m_sceneViewGrid.SetVector("_Direction", direction);
			m_sceneViewGrid.SetVector("_GridSize", gridSize);
			m_sceneViewGrid.SetVector("_GridDim", boxSize);
			m_sceneViewGrid.SetFloat("_Shape", mode);

			m_sceneViewGrid.SetFloat("_Amount", amount);

			m_sceneViewGrid.SetFloat("_GradientScale", Mathf.Log(amount, 3));
			m_sceneViewGrid.SetPass(1);

			//For some reason in unity 2021 the active targetTexture needs to be set or DirectX12 crashes when closing a editor window (e.g Fluid Frenzy About) with the mouse above the scene view.
			RenderTexture.active = Camera.current.targetTexture;
			Graphics.DrawProceduralNow(MeshTopology.Quads, numCells * 4, 1);
		}

		private void RenderGrid(FluidModifierVolume t, Vector2 boxSize, Vector2 dimension, Vector2Int cells, float mode, int blendMode, int space)
		{
			Vector2 percentSize = boxSize / dimension;
			Vector2 gridSize = cells * percentSize;
			gridSize.x = Mathf.Ceil(gridSize.x);
			gridSize.y = Mathf.Ceil(gridSize.y);

			int numCells = (int)(gridSize.x * gridSize.y);
			m_sceneViewGrid.SetFloat("_Shape", mode);
			m_sceneViewGrid.SetFloat("_BlendMode", blendMode);
			m_sceneViewGrid.SetFloat("_Space", space);
			m_sceneViewGrid.SetVector("_GridSize", gridSize);
			m_sceneViewGrid.SetVector("_GridDim", boxSize);

			float amount = t.sourceSettings.strength;
			if (t.sourceSettings.space == FluidSimulation.FluidModifierSpace.WorldHeight)
				amount = t.transform.position.y;

			m_sceneViewGrid.SetFloat("_Amount", amount);
			m_sceneViewGrid.SetFloat("_GradientScale", Mathf.Log(amount, 3));
			m_sceneViewGrid.SetPass(0);

			//For some reason in unity 2021 the active targetTexture needs to be set or DirectX12 crashes when closing a editor window (e.g Fluid Frenzy About) with the mouse above the scene view.
			RenderTexture.active = Camera.current.targetTexture;
			Graphics.DrawProceduralNow(MeshTopology.Quads, numCells * 4, 1);
		}
	}
}
#endif