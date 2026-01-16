using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	using SurfaceRenderMode = ISurfaceRenderer.RenderMode;

	[CustomEditor(typeof(SimpleTerrain), editorForChildClasses:true)]
	public class TerraformTerrainEditor : UnityEditor.Editor
	{


		class Styles
		{
			public static GUIContent meshRenderingText = new GUIContent("Terrain Settings", "Terrain settings the visual look of the terrain.");
			public static GUIContent shadowLightText = new GUIContent("Shadow Light", "The light used to cast directional shadows onto the terrain.");
			public static GUIContent terrainMaterialText = new GUIContent("Terrain Material", "The material that will be used to render this terrain. This material requires a TerraformTerrain shader.");
			public static GUIContent sourceHeightmapText = new GUIContent("Terrain Heightmap", "The source heightmap that will be applied to the terrain and that will be used for the terraform simulation. " +
																					"It is recommended to use a 16bpp texture.\n" +
																					"Each channel in the texture represents a layer. The red channel is used for the height of Layer1 and Layer2 and the green channel is used for the Top/Erosion Layer.");
			public static GUIContent heightScaleText = new GUIContent("Height Scale", "A multiply scale that will be applied to the Terrain Heightmap to control the height of the terrain.");
			
		
			public static GUIContent splatmapText = new GUIContent("Splatmap", "The initial state of the splatmap of the terrain. A splatmap controls which layer from the Terrain Material should be used in what area. Layer1(R), Layer2(G)");
		}

		SerializedProperty m_terrainMaterialProperty;
		SerializedProperty m_sourceHeightmapProperty;
		SerializedProperty m_heightScaleProperty;
		SerializedProperty m_splatmapProperty;
		SerializedProperty m_shadowLightProperty;
		SerializedProperty m_surfaceProperties;

		SerializedProperty m_colliderProperties;


		void OnEnable()
		{
			m_terrainMaterialProperty = serializedObject.FindProperty("terrainMaterial");
			m_sourceHeightmapProperty = serializedObject.FindProperty("sourceHeightmap");
			m_heightScaleProperty = serializedObject.FindProperty("heightScale");
			m_splatmapProperty = serializedObject.FindProperty("splatmap");
			m_shadowLightProperty = serializedObject.FindProperty("shadowLight");
			m_surfaceProperties = serializedObject.FindProperty("surfaceProperties");
			m_colliderProperties = serializedObject.FindProperty("colliderProperties");
		}

		public override void OnInspectorGUI()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				if (GUILayout.Button("Save"))
				{
					(target as SimpleTerrain).SaveTerrain(Application.dataPath, target.name + ".png", SimulationIO.FileFormat.PNG);
				}
				if(GUILayout.Button("Load"))
				{
					(target as SimpleTerrain).LoadTerrain(Application.dataPath, target.name + ".png", SimulationIO.FileFormat.PNG);
				}
			}

			EditorGUI.BeginChangeCheck();
			EditorGUILayout.PropertyField(m_surfaceProperties);
			bool changedRenderMode = EditorGUI.EndChangeCheck();

			bool terrainChanged = false;
			if (EditorExtensions.DrawFoldoutHeader(m_terrainMaterialProperty, new GUIContent("Terrain Settings")))
			{
				EditorGUI.BeginChangeCheck();
				EditorGUILayout.PropertyField(m_terrainMaterialProperty, Styles.terrainMaterialText);
				EditorGUILayout.PropertyField(m_heightScaleProperty, Styles.heightScaleText);
				EditorGUILayout.PropertyField(m_sourceHeightmapProperty, Styles.sourceHeightmapText);
				terrainChanged = EditorGUI.EndChangeCheck();

				if (m_splatmapProperty != null)
					EditorGUILayout.PropertyField(m_splatmapProperty, Styles.splatmapText);
				EditorGUILayout.PropertyField(m_shadowLightProperty, Styles.shadowLightText);
			}

			GUILayout.Space(2);

			EditorGUI.BeginChangeCheck();
			EditorGUILayout.PropertyField(m_colliderProperties);
			bool colliderChanged = EditorGUI.EndChangeCheck();

			serializedObject.ApplyModifiedProperties();

			if (changedRenderMode)
			{
				(target as SimpleTerrain).OnRenderModeChanged();
			}			
			if (terrainChanged)
			{
				(target as SimpleTerrain).OnTerrainChanged();
			}			
			
			if (colliderChanged)
			{
				(target as SimpleTerrain).OnColliderChanged();
			}
		}

		public void OnSceneGUI()
		{
			SimpleTerrain targetTerrain = target as SimpleTerrain;
			Handles.color = new Color(0.7990195f, 0.8313726f, 0.0843138f, 1).linear;
			Vector3 cubeSize = new Vector3(targetTerrain.surfaceProperties.dimension.x, targetTerrain.heightScale, targetTerrain.surfaceProperties.dimension.y);
			Handles.DrawWireCube(targetTerrain.transform.position + Vector3.up * cubeSize.y * 0.5f, cubeSize);
		}
	}
}
#endif