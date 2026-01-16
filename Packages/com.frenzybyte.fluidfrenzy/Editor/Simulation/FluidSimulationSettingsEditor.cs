using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FluidFrenzy.Editor
{
#if UNITY_EDITOR
	public class FluidSimulationSettingsEditor : UnityEditor.Editor
	{
		protected class Styles
		{
			public static GUIContent waveSimulationSettings = new GUIContent("Wave Simulation Settings", "Settings that control the quality and behaviour of the waves in the fluid simulation.");
			public static GUIContent updateMode = new GUIContent("Update Mode", "Settings that control how the simulation should be updated,");
			public static GUIContent renderingSettings = new GUIContent("Rendering Settings", "Settings that control anything related to rendering,");
			public static GUIContent velocityMapSettings = new GUIContent("Velocity Map Settings", "Settings that control the generation of a velocity field.");
			public static GUIContent evaporationSettings = new GUIContent("Evaporation Settings", "Settings that control the evaporation of the fluid.");

			public static GUIContent runInFixedUpdate = new GUIContent("Run in FixedUpdate", @"Choose between simulating in *Update* or *Fixed Update*. 
It is recommended to run in *Fixed Update* for better stability, as the delta time will not fluctuate and the simulation will be in sync with Unity's physics. 
If your game is using a very high or low 'Time.fixedDeltaTime' value, it is advised to simulate in Update. 
The simulation will always run at a fixed timestep of 60hz to maintain stability, even if your framerate is higher or lower. 
This means that if you have a higher framerate, eventually there will be a frame where the simulation does not have to run. 
Conversely, with a lower framerate, the simulation will need to run multiple times per frame to catch up. This is because 2.5D Fluid simulations tend to become unstable with high timesteps.");

			public static GUIContent numberOfCells = new GUIContent("Number of Cells", "Controls the resolution of the simulation's grid(2D). It is recommended to use a power of 2 value like 512x512 or 1024x1024. The higher the value the more accurate the simulation is, but increase the cost(frame time and memory) of the simulation. ");
			public static GUIContent cellSize = new GUIContent("Cell Size Scale", "Scale the size of each cell to control how fast the fluid flows, a smaller Cell Size means less fluid can exist in the cell resulting in faster flowing fluid.");
			public static GUIContent waveDamping = new GUIContent("Wave Damping", "Adjusts how fast the waves in the fluid simulation should dampen down to no waves.");
			public static GUIContent acceleration = new GUIContent("Acceleration", "Adjusts the speed of the fluid. A higher value means the fluid will move faster.");
			public static GUIContent openBorders = new GUIContent("Open Borders", "Determines whether to allow the fluid to leave the simulation. When disabled the fluid will bounce off the borders of the simulation and accumulate over time.");
			public static GUIContent clipHeight = new GUIContent("Clip Height", "Adjusts the height when a cell is treated as having now fluid. Any fluid cell's height below this value will be treated as no fluid. This is to help reduce clipping issues due to floating point impression.");

			public static GUIContent linearEvaporation = new GUIContent("Linear Evaporation", @"The amount of fluid removed from the fluid simulation each second. fluid -= linearEvaporation * dt.");
			public static GUIContent proportionalEvaporation = new GUIContent("Proportional Evaporation", @"The amount of fluid removed from the fluid simulation based on the amount currently there. Move fluid means a higher amount will be removed. fluid -= fluid * proportionalEvaporation * dt.");


			public static GUIContent readBackHeight = new GUIContent("Readback Height & Velocity", @"The simulation runs entirely on the GPU but in some cases, interaction with objects that live in the CPU is desired like floating objects. 

When enabled the simulation data for height and velocity will be read back to the CPU asynchronously. 

The simulation data is readback asynchronously to prevent stalls and improve performance, this means the CPU data is behind the GPU simulation a few frames.");
			public static GUIContent readBackTimeSliceFrames = new GUIContent("Timeslicing", @"To improve the performance further time slicing of the *readback* can be enabled. 
The selected value means how many *readbacks* will need to be done to get the full simulation back to the CPU. 

The higher this number, the less expensive the *readback* becomes but the longer it takes before the simulation is fully read back. 

Time slicing happens from top to bottom of the simulation, meaning the 100/N% in the height will be read back. 
Only one *readback* per simulation is performed at the same time so the next timeslice section will not start until the previous one is finished.");

			public static GUIContent distanceFieldReadback = new GUIContent("Readback Distance Field", @"The simulation runs entirely on the GPU but in some cases, more information is needed in the C# to interact with the fluid to create other gameplay logic or effects. 
When enabled the simulation will generate a distance field containing the location of the nearest fluid which is readback asynchonusly to the CPU. The algorithm used for the generation is called Jump Flood.

The simulation data is readback asynchronously to prevent stalls and improve performance, this means the CPU data is behind the GPU simulation a few frames.");

			public static GUIContent distanceFieldDownsample = new GUIContent("Downsample", @"The distance field can be downsampled to increase the performance by reducing generation and transfer/read time of the data back to the CPU. This does reduce the accuracy of the of the field.");
			public static GUIContent distanceFieldIterations = new GUIContent("Iterations", @"The number of iterations the distance field generation will perform, lowering this number will increase performance but reduce accuracy of the distance field.
The larger the distance field, the more iterations required.");

			public static GUIContent accelerationMax = new GUIContent("Max Acceleration", "Clamps the acceleration of the fluid to a maximum value. Limiting the acceleration helps create different fluid behavior and improves simulation stability by slowing down the fluid.");
			public static GUIContent velocityMax = new GUIContent("Max Velocity", "Clamps the velocity of the fluid to a maximum value. Limiting the velocity helps create different fluid behavior and improves simulation stability by slowing down the fluid.");


			public static GUIContent velocityTextureSize = new GUIContent("Velocity Texture Size", "Controls the resolution of the Velocity Field");
			public static GUIContent paddingScale = new GUIContent("Padding Percentage", @"A percentage of padding to apply to the borders the velocity flow map. 
This is used for tiled simulations which are currently in beta.");

			public static GUIContent velocityScale = new GUIContent("Velocity Scale", @"The amount of the FluxFluidSimulation velocity should be written to the velocity map texture.
Higher values mean faster appearing acceleration and flowing fluids. 
The fluid simulation generated an outflow map for every frame. This outflow turned into a 2D velocity field. 
The velocityScale controls how much of this velocity is applied to the final velocity field texture.");
			public static GUIContent advectionScale = new GUIContent("Advection Scale", @"Scales the distance the velocity advects/moves itself and other maps like the FoamLayer. 
The larger this value is the further parts of the fluid simulation like foam, dynamic flow mapping and the velocity itself moves.");
			public static GUIContent additiveVelocity = new GUIContent("Additive Velocity", @"Controls if the current calculated velocity should be added(enabled) to the previous velocity or overwritten(disabled).

Enabled: Accumulates the velocity from the current frame onto the previous frame's velocity. This causes effects like swirls and pressure buildup to create foam.
Disable: the velocity field will contain the velocity calculate based on on the fluid's movement on that frame.");
			public static GUIContent velocityDamping = new GUIContent("Velocity Damping", "Scales down the velocity of each frame to slow down the velocity when no velocity gets added anymore. Higher values dampen the velocity faster.");
			public static GUIContent pressure = new GUIContent("Pressure", @"Scales the compressibility of the fluid's velocity. This means it influences/pushes out to neighboring cells more the higher you set this value. 
Tweaking this value increases/decreases the size of swirls as well as the size of the pressure field when fluid flows into obstacles.");

			public static GUIContent overshootingReduction = new GUIContent("Overshooting Reduction", "Overshooting reduction is a technique used in simulations to mitigate the amplification of wave edges that occur when waves transition from deeper to shallower fluids, preventing spike artifacts in the results.");
			public static GUIContent overshootingEdge = new GUIContent("Overshooting Edge", "A threshold that determines the sensitivity to changes in wave height when a wave exits deep fluids and enters shallow fluids.");
			public static GUIContent overshootingScale = new GUIContent("Overshooting Scale", "A scaling factor that adjusts the magnitude of the correction applied to reduce overshooting at detected edges.");

			public static GUIContent secondLayer = new GUIContent("Second Layer", @"A fluid second layer can be enabled within the FluidSimulation to simulate an extra type of fluid. 
There is a slight decrease in performance and an increase in VRAM usage but it is more performant than adding a separate FluidSimulation. 
By default, this is disabled except for the Terraform Simulation option where the second layer is used for lava. The settings for this are overrides for the settings of the main layer.");
			public static GUIContent secondLayerCellSize = new GUIContent("Cell size", "Adjusts the second layer's size of each cell to control how fast the fluid flows, a smaller **Cell Size** means less fluid can exist in the cell resulting in faster flowing fluid.");
			public static GUIContent secondLayerWaveDamping = new GUIContent("Wave Damping", "Adjusts how fast the second layer's waves in the fluid simulation should dampen down to no waves.");
			public static GUIContent secondLayerAcceleration = new GUIContent("Acceleration", "Adjusts the speed of the fluid's second layer. A higher value means the fluid will move faster.");
			public static GUIContent secondLayerAccelerationMax = new GUIContent("Max Acceleration", "Clamps the acceleration of the second fluid layer to a maximum value. Limiting the acceleration helps create different fluid behavior and improves simulation stability by slowing down the fluid.");
			public static GUIContent secondLayerVelocityMax = new GUIContent("Max Velocity", "Clamps the velocity of the second fluid layer fluid to a maximum value. Limiting the velocity helps create different fluid behavior and improves simulation stability by slowing down the fluid.");

			public static GUIContent secondLayerVelocityScale = new GUIContent("Velocity Scale", @"The amount velocity of the FluxFluidSimulation's second layer should be written to the velocity map texture.
Higher values mean faster appearing acceleration and flowing fluids. 
The fluid simulation generated an outflow map for every frame. This outflow turned into a 2D velocity field. 
The velocityScale controls how much of this velocity is applied to the final velocity field texture.");
			public static GUIContent secondLayerAdditiveVelocity = new GUIContent("Additive Velocity", @"Controls if the second layer's current calculated velocity should be added(enabled) to the previous velocity or overwritten(disabled).

Enabled: Accumulates the velocity from the current frame onto the previous frame's velocity. This causes effects like swirls and pressure buildup to create foam.
Disable: the velocity field will contain the velocity calculate based on on the fluid's movement on that frame.");
			public static GUIContent secondLayerCustomViscosity = new GUIContent("Use Custom Viscosity", "Enables/Disables a custom viscosity control for the second layer to allow the fluid to flow slower on slopes as well as stack up to a height before flowing.");
			public static GUIContent secondLayerViscosity = new GUIContent("Viscosity", @"Scales the speed of the for the second layer's fluid flow, the velocity generated in the velocity field will be the same, but the fluid will leave the cells at a slower rate. 
The higher the value the more viscous the fluid gets resulting in a slower flow.");
			public static GUIContent secondLayerFlowHeight = new GUIContent("Flow Height", @"Indicates at which height the second layer's fluid should start flowing on flatter surfaces. 
Fluids like lava have a height thickness to them as they flow, setting this value to a higher value will simulate that effect. 
There will always be some flow eventually if there is no more fluid left to stack up.");

			public static GUIContent secondLayerLinearEvaporation = new GUIContent("Linear Evaporation", @"Second Layer's linear evaporation, the amount of fluid removed from the fluid simulation each second. fluid -= linearEvaporation * dt.");
			public static GUIContent secondLayerProportionalEvaporation = new GUIContent("Proportional Evaporation", @"Second Layer's proporational evaporation, the amount of fluid removed from the fluid simulation based on the amount currently there. Move fluid means a higher amount will be removed. fluid -= fluid * proportionalEvaporation * dt.");
		}

		private readonly float kMinClipHeight = 0.000001f;
		static GUIContent[] readBackOptions = new GUIContent[] { new GUIContent("1"), new GUIContent("2"), new GUIContent("4"), new GUIContent("8") };
		static int[] readBackValues = { 1, 2, 4, 8 };
		public static readonly int[] simulationCellCounts = { 32, 64, 128, 256, 512, 1024, 2048, 4096 };
		public static GUIContent[] simulationCellCountsName => simulationCellCounts.Select(x => new GUIContent(x.ToString())).ToArray();

		protected SerializedProperty m_runInFixedUpdateProperty;

		protected SerializedProperty m_numberOfCellsProperty;
		protected SerializedProperty m_cellSizeProperty;
		protected SerializedProperty m_waveDampingProperty;
		protected SerializedProperty m_accelerationProperty;
		protected SerializedProperty m_openBordersProperty;

		protected SerializedProperty m_linearEvaporationProperty;
		protected SerializedProperty m_proportionalEvaporationProperty;

		protected SerializedProperty m_clipHeightProperty;

		protected SerializedProperty m_readBackHeightProperty;
		protected SerializedProperty m_readBackTimeSliceFramesProperty;

		protected SerializedProperty m_distanceFieldReadback;
		protected SerializedProperty m_distanceFieldDownsample;
		protected SerializedProperty m_distanceFieldIterations;
		protected SerializedProperty m_distanceFieldTimeSliceFrames;

		protected SerializedProperty m_secondLayerProperty;
		protected SerializedProperty m_secondLayerCellSizeProperty;
		protected SerializedProperty m_secondLayerWaveDampingProperty;
		protected SerializedProperty m_secondLayerAccelerationProperty;

		protected SerializedProperty m_secondLayerLinearEvaporationProperty;
		protected SerializedProperty m_secondLayerProportionalEvaporationProperty;

		protected virtual void OnEnable()
		{
			Undo.undoRedoPerformed += OnUndo;

			//m_runInFixedUpdateProperty						= serializedObject.FindProperty("runFixedUpdate");
			m_numberOfCellsProperty							= serializedObject.FindProperty("numberOfCells");
			m_cellSizeProperty								= serializedObject.FindProperty("cellSize");
			m_waveDampingProperty							= serializedObject.FindProperty("waveDamping");
			m_accelerationProperty							= serializedObject.FindProperty("acceleration");
			m_openBordersProperty							= serializedObject.FindProperty("openBorders");
			m_clipHeightProperty							= serializedObject.FindProperty("clipHeight");
			m_linearEvaporationProperty						= serializedObject.FindProperty("linearEvaporation");
			m_proportionalEvaporationProperty				= serializedObject.FindProperty("proportionalEvaporation");

			m_readBackHeightProperty						= serializedObject.FindProperty("readBackHeight");
			m_readBackTimeSliceFramesProperty				= serializedObject.FindProperty("readBackTimeSliceFrames");

			m_distanceFieldReadback							= serializedObject.FindProperty("distanceFieldReadback");
			m_distanceFieldDownsample						= serializedObject.FindProperty("distanceFieldDownsample");
			m_distanceFieldIterations						= serializedObject.FindProperty("distanceFieldIterations");
			m_distanceFieldTimeSliceFrames					= serializedObject.FindProperty("distanceFieldTimeSliceFrames");

			m_secondLayerProperty							= serializedObject.FindProperty("secondLayer");
			m_secondLayerCellSizeProperty					= serializedObject.FindProperty("secondLayerCellSize");
			m_secondLayerWaveDampingProperty				= serializedObject.FindProperty("secondLayerWaveDamping");
			m_secondLayerAccelerationProperty				= serializedObject.FindProperty("secondLayerAcceleration");
			m_secondLayerLinearEvaporationProperty			= serializedObject.FindProperty("secondLayerLinearEvaporation");
			m_secondLayerProportionalEvaporationProperty	= serializedObject.FindProperty("secondLayerProportionalEvaporation");
		}

		private void OnDisable()
		{
			Undo.undoRedoPerformed -= OnUndo;
		}

		void OnUndo()
		{
			FluidSimulationManager.MarkSettingsChanged(true);
		}

		protected virtual void DrawUpdateMode(FluidSimulationSettings settings)
		{
			/*if (EditorExtensions.DrawFoldoutHeader(m_runInFixedUpdateProperty, Styles.updateMode))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.PropertyField(m_runInFixedUpdateProperty, Styles.runInFixedUpdate);
				}
			}*/
		}

		protected virtual void DrawWaveSimulation(FluidSimulationSettings settings)
		{
			if (EditorExtensions.DrawFoldoutHeader(m_numberOfCellsProperty, Styles.waveSimulationSettings))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.PropertyField(m_numberOfCellsProperty, Styles.numberOfCells);
					m_numberOfCellsProperty.vector2IntValue = Vector2Int.Max(FluidSimulation.kMinBufferSize, m_numberOfCellsProperty.vector2IntValue);
					m_numberOfCellsProperty.vector2IntValue = Vector2Int.Min(FluidSimulation.kMaxBufferSize, m_numberOfCellsProperty.vector2IntValue);
					m_cellSizeProperty.floatValue *= 10;
					EditorGUILayout.Slider(m_cellSizeProperty, 0.1f, 5, Styles.cellSize);
					m_cellSizeProperty.floatValue /= 10;
					EditorGUILayout.Slider(m_waveDampingProperty, 0, 5, Styles.waveDamping);
					EditorGUILayout.Slider(m_accelerationProperty, 0, 30, Styles.acceleration);
					EditorGUILayout.PropertyField(m_openBordersProperty, Styles.openBorders);
				}
			}
		}

		protected virtual void DrawEvaporation(FluidSimulationSettings settings)
		{
			if (EditorExtensions.DrawFoldoutHeader(m_linearEvaporationProperty, Styles.evaporationSettings))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.Slider(m_linearEvaporationProperty, 0, 1, Styles.linearEvaporation);
					EditorGUILayout.Slider(m_proportionalEvaporationProperty, 0, 1, Styles.proportionalEvaporation);
				}
			}
		}

		protected virtual void DrawRendering(FluidSimulationSettings settings)
		{
			if (EditorExtensions.DrawFoldoutHeader(m_clipHeightProperty, Styles.renderingSettings))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.Slider(m_clipHeightProperty, kMinClipHeight, 0.01f, Styles.clipHeight);
				}
			}
		}
		protected virtual void DrawReadback(FluidSimulationSettings settings)
		{
			if (EditorExtensions.DrawFoldoutHeaderToggle(m_readBackHeightProperty, Styles.readBackHeight))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					EditorGUILayout.IntPopup(m_readBackTimeSliceFramesProperty, readBackOptions, readBackValues, Styles.readBackTimeSliceFrames);
				}
			}


			if (EditorExtensions.DrawFoldoutHeaderToggle(m_distanceFieldReadback, Styles.distanceFieldReadback))
			{
				using (new EditorGUI.IndentLevelScope())
				{
					int downsamples = m_distanceFieldDownsample.intValue + 1;
					int maxCells = Mathf.Max(settings.numberOfCells.x / downsamples, settings.numberOfCells.y / downsamples);
					int maxIterations = Mathf.CeilToInt(Mathf.Log(maxCells + 1, 2.0f));
					m_distanceFieldIterations.intValue = Mathf.Min(m_distanceFieldIterations.intValue, maxIterations);
					EditorGUILayout.IntSlider(m_distanceFieldDownsample, 0, 4, Styles.distanceFieldDownsample);
					EditorGUILayout.IntSlider(m_distanceFieldIterations, 1, maxIterations, Styles.distanceFieldIterations);
					EditorGUILayout.IntPopup(m_distanceFieldTimeSliceFrames, readBackOptions, readBackValues, Styles.readBackTimeSliceFrames);
				}
			}
		}

		public delegate void initializeCallback<T>(T settings);

		public static T CreateFluidSimulationSettings<T>(Scene scene, string targetName, initializeCallback<T> init = null) where T : ScriptableObject
		{
			var path = FluidSimulationMenu.GetAssetPath(scene, "_FluidSimulationSettings");
			path += targetName + "_settings.asset";
			path = AssetDatabase.GenerateUniqueAssetPath(path);

			T settings = ScriptableObject.CreateInstance<T>();
			init?.Invoke(settings);
			AssetDatabase.CreateAsset(settings, path);
			AssetDatabase.SaveAssets();
			AssetDatabase.Refresh();
			return settings;
		}
	}
#endif
}