using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FluidFrenzy.Editor
{

	[CustomPropertyDrawer(typeof(SurfaceCollider.ColliderProperties))]
	public class SurfaceColliderPropertyDrawer : PropertyDrawer
	{
		class Styles
		{
			public static GUIContent createColliderText = new GUIContent("Create Collider", "Toggles the generation of a TerrainCollider to use for physics.");
			public static GUIContent colliderResolutionText = new GUIContent("Resolution", "The quality of the TerrainCollider grid. Higher resolutions means more accurate physics, increases the generation cost. Internally the resolution is resolution+1");
			public static GUIContent updateColliderRealtimeText = new GUIContent("Update Realtime", "Update the collider in real time every Nth frame to match the collider with the rendered data. Updating the collider requires the GPU terrain data to be read back to the CPU and applied to the TerrainData this can be expensive.");
			public static GUIContent colliderUpdateFrequencyText = new GUIContent("Frequency", "Update the collider in real time every Nth frame to match the collider with the rendered data. Updating the collider requires the GPU terrain data to be read back to the CPU and applied to the TerrainData, which can be resource-intensive.");
			public static GUIContent colliderUpdateTimesliceText = new GUIContent("Timeslice", "Splits the update of the heightmap in several segments. Each segment will be rendered on a different frame. A full collider update takes this many frames.");
		}

		public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
		{
			// Calculate the height based on how many properties are drawn
			SerializedProperty createColliderProperty = property.FindPropertyRelative("createCollider");
			SerializedProperty resolutionProperty = property.FindPropertyRelative("resolution");
			SerializedProperty realtimeProperty = property.FindPropertyRelative("realtime");
			SerializedProperty updateFrequencyProperty = property.FindPropertyRelative("updateFrequency");
			SerializedProperty timeslicingProperty = property.FindPropertyRelative("timeslicing");

			float height = 0; //label
			
			height += (EditorGUI.GetPropertyHeight(createColliderProperty) + EditorGUIUtility.standardVerticalSpacing);
			if (createColliderProperty.isExpanded)
			{
				height += (EditorGUI.GetPropertyHeight(resolutionProperty) + EditorGUIUtility.standardVerticalSpacing);
				height += (EditorGUI.GetPropertyHeight(realtimeProperty) + EditorGUIUtility.standardVerticalSpacing);
				height += (EditorGUI.GetPropertyHeight(updateFrequencyProperty) + EditorGUIUtility.standardVerticalSpacing);
				height += (EditorGUI.GetPropertyHeight(timeslicingProperty) + EditorGUIUtility.standardVerticalSpacing);
			}
			return height;
		}

		public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
		{
			EditorGUI.BeginProperty(position, label, property);

			// Getting the properties you want to draw
			SerializedProperty createColliderProperty = property.FindPropertyRelative("createCollider");
			SerializedProperty resolutionProperty = property.FindPropertyRelative("resolution");
			SerializedProperty realtimeProperty = property.FindPropertyRelative("realtime");
			SerializedProperty updateFrequencyProperty = property.FindPropertyRelative("updateFrequency");
			SerializedProperty timesilcingProperty = property.FindPropertyRelative("timeslicing");

			float lineHeight = EditorGUIUtility.singleLineHeight;
			float spacing = EditorGUIUtility.standardVerticalSpacing;

			// Draw each field manually
			Rect currentRect = position;
			currentRect.width = position.width;
			currentRect.height = lineHeight;

			if (EditorExtensions.DrawFoldoutHeaderToggle(createColliderProperty, Styles.createColliderText, ref currentRect))
			{
				using (new EditorGUI.DisabledGroupScope(!createColliderProperty.boolValue))
				{
					SurfaceColliderGUI.DrawResolutionField(resolutionProperty, Styles.colliderResolutionText,  ref currentRect);
					EditorGUI.PropertyField(currentRect, realtimeProperty, Styles.updateColliderRealtimeText);
					currentRect.y += lineHeight + spacing;
					using (new EditorGUI.DisabledGroupScope(!realtimeProperty.boolValue))
					{
						EditorGUI.PropertyField(currentRect, updateFrequencyProperty, Styles.colliderUpdateFrequencyText);
						currentRect.y += lineHeight + spacing;
						SurfaceColliderGUI.DrawReadbackOptionsField(timesilcingProperty, Styles.colliderUpdateTimesliceText, ref currentRect);
					}
				}
			}


			EditorGUI.EndProperty();
		}
	}

	public static class SurfaceColliderGUI
	{
		private static readonly int[] meshResolutions = { 64, 128, 256, 512, 1024, 2048, 4096 };
		private static GUIContent[] meshResolutionName => meshResolutions.Select(x => new GUIContent(x.ToString())).ToArray();

		public static GUIContent[] readBackOptions => readBackValues.Select(x => new GUIContent(x.ToString())).ToArray();
		static int[] readBackValues = { 1, 2, 4, 8, 16, 32, 64 };

		public static void DrawResolutionField(SerializedProperty property, GUIContent label, ref Rect currentRect)
		{
			currentRect.height = EditorGUIUtility.singleLineHeight;
			property.intValue = EditorGUI.IntPopup(currentRect, label, property.intValue, meshResolutionName, meshResolutions);
			currentRect.y += currentRect.height + EditorGUIUtility.standardVerticalSpacing;
		}

		public static void DrawReadbackOptionsField(SerializedProperty property, GUIContent label, ref Rect currentRect)
		{
			currentRect.height = EditorGUIUtility.singleLineHeight;
			property.intValue = EditorGUI.IntPopup(currentRect, label, property.intValue, readBackOptions, readBackValues);
			currentRect.y += currentRect.height + EditorGUIUtility.standardVerticalSpacing;
		}
	}
}