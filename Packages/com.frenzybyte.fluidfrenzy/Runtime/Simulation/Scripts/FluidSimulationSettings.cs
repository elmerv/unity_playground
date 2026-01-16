using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FluidSimulationSettings"/> are <see cref="ScriptableObject"/> assets that are assigned to a <see cref="FluxFluidSimulation"/>. 
	/// It is an asset to make it easier to reuse and modify settings on multiple <see cref="FluxFluidSimulation"/>. 
	/// To create a <see cref="FluidSimulationSettings"/> asset click Assets > Create > Fluid Frenzy > Simulation Settings.
	/// </summary>
	[CreateAssetMenu(fileName = "FluidSimulationSettings", menuName = "FluidSimulation/Simulation Settings", order = 51)]
	public class FluidSimulationSettings : ScriptableObject
	{
		[SerializeField]
		internal int version = 1;
		/// <summary>
		/// Choose between simulating in *Update* or *Fixed Update*. 
		/// It is recommended to run in *Fixed Update* for better stability, as the delta time will not fluctuate and the simulation will be in sync with Unity's physics. 
		/// If your game is using a very high or low 'Time.fixedDeltaTime' value, it is advised to simulate in Update. 
		/// The simulation will always run at a fixed timestep of 60hz to maintain stability, even if your framerate is higher or lower. 
		/// This means that if you have a higher framerate, eventually there will be a frame where the simulation does not have to run. 
		/// Conversely, with a lower framerate, the simulation will need to run multiple times per frame to catch up. This is because 2.5D Fluid simulations tend to become unstable with high timesteps.
		/// </summary>
		public bool runFixedUpdate = true;

		/// <summary>
		/// Controls the resolution of the simulation's grid(2D). It is recommended to use a power of 2 value like 512x512 or 1024x1024. The higher the value the more accurate the simulation is, but increase the cost(frame time and memory) of the simulation. 
		/// </summary>
		public Vector2Int numberOfCells = new Vector2Int(1024, 1024);
		/// <summary>
		/// Adjusts the height when a cell is treated as having now fluid. Any fluid cell's height below this value will be treated as no fluid. This is to help reduce clipping issues due to floating point impression.
		/// </summary>
		public float clipHeight = 0.001f;
		/// <summary>
		/// Adjusts the size of each cell to control how fast the fluid flows, a smaller **Cell Size** means less fluid can exist in the cell resulting in faster flowing fluid.
		/// </summary>
		public float cellSize = 0.0125f;
		/// <summary>
		/// Adjusts how fast the waves in the fluid simulation should dampen down to no waves.
		/// </summary>
		public float waveDamping = 0.1f;
		/// <summary>
		/// Adjusts the speed of the fluid. A higher value means the fluid will move faster.
		/// </summary>
		public float acceleration = 9.8f;

		/// <summary>
		/// Determines whether to allow the fluid to leave the simulation. When disabled the fluid will bounce off the borders of the simulation and accumulate over time. 
		/// </summary>
		public bool openBorders = false;

		/// <summary>
		/// The simulation runs entirely on the GPU but in some cases, interaction with objects that live in the CPU is desired like floating objects. 
		/// When enabled the simulation data for height and velocity will be read back to the CPU asynchronously.
		/// The simulation data is readback asynchronously to prevent stalls and improve performance, this means the CPU data is behind the GPU simulation a few frames.
		/// </summary>
		public bool readBackHeight = true;
		/// <summary>
		/// To improve the performance further time slicing of the *readback* can be enabled. 
		/// The selected value means how many *readbacks* will need to be done to get the full simulation back to the CPU. 
		/// The higher this number, the less expensive the *readback* becomes but the longer it takes before the simulation is fully read back. 
		/// Time slicing happens from top to bottom of the simulation, meaning the 100/N% in the height will be read back. 
		/// Only one *readback* per simulation is performed at the same time so the next timeslice section will not start until the previous one is finished.
		/// </summary>
		public int readBackTimeSliceFrames = 4;

		/// <summary>
		/// The simulation runs entirely on the GPU but in some cases, more information is needed in the C# to interact with the fluid to create other gameplay logic or effects. 
		/// When enabled the simulation will generate a distance field containing the location of the nearest fluid which is readback asynchonusly to the CPU.The algorithm used for the generation is called Jump Flood.
		/// The simulation data is readback asynchronously to prevent stalls and improve performance, this means the CPU data is behind the GPU simulation a few frames.    /// </summary>
		public bool distanceFieldReadback = false;

		/// <summary>
		/// The distance field can be downsampled to increase the performance by reducing generation and transfer/read time of the data back to the CPU. This does reduce the accuracy of the of the field.
		/// </summary>
		public int distanceFieldDownsample = 0;

		/// <summary>
		/// The number of iterations the distance field generation will perform, lowering this number will increase performance but reduce accuracy of the distance field.
		/// The larger the distance field, the more iterations are required.
		/// </summary>
		public int distanceFieldIterations = 12;

		/// <summary>
		/// To improve the performance further time slicing of the *readback* can be enabled. 
		/// The selected value means how many *readbacks* will need to be done to get the full simulation back to the CPU. 
		/// The higher this number, the less expensive the *readback* becomes but the longer it takes before the simulation is fully read back. 
		/// Time slicing happens from top to bottom of the simulation, meaning the 100/N% in the height will be read back. 
		/// Only one *readback* per simulation is performed at the same time so the next timeslice section will not start until the previous one is finished.
		/// </summary>
		public int distanceFieldTimeSliceFrames = 4;

		/// <summary>
		/// A percentage of padding to apply to the borders the velocity flow map. 
		/// This is used for tiled simulations which are currently in <b>beta</b>.
		/// </summary>
		/// <remarks>It is recommended to keep this at 0 if you do not use tiling.</remarks>
		public float paddingScale = 0;


		/// <summary>
		/// The amount of fluid removed from the fluid simulation each second. fluid -= linearEvaporation * dt.
		/// </summary>
		public float linearEvaporation = 0;
		/// <summary>
		/// The amount of fluid removed from the fluid simulation based on the amount currently there. Move fluid means a higher amount will be removed. fluid -= fluid * <see cref="proportionalEvaporation"/> * dt.
		/// </summary>
		public float proportionalEvaporation = 0;

		/// <summary>
		/// Enable or disable the second layer.
		/// </summary>
		/// <remarks>
		/// A fluid second layer can be enabled within the <see cref="FluxFluidSimulation"/> to simulate an extra type of fluid. 
		/// There is a slight decrease in performance and an increase in VRAM usage but it is more performant than adding a separate <see cref="FluxFluidSimulation"/>. 
		/// By default, this is disabled except for the Terraform Simulation option where the second layer is used for lava. The settings for this are overrides for the settings of the main layer.
		/// </remarks>
		public bool secondLayer = false;

		/// <summary>
		/// Second layer: <inheritdoc cref="cellSize" path="/summary"/>
		/// </summary>
		public float secondLayerCellSize = 0.5f;
		/// Second layer: <inheritdoc cref="waveDamping" path="/summary"/>
		public float secondLayerWaveDamping = 0.25f;
		/// Second layer: <inheritdoc cref="acceleration" path="/summary"/>
		public float secondLayerAcceleration = 9.8f;

		/// <summary>
		/// The amount of fluid removed from the fluid simulation each second. fluid -= linearEvaporation * dt.
		/// </summary>
		public float secondLayerLinearEvaporation = 0;
		/// <summary>
		/// The amount of fluid removed from the fluid simulation based on the amount currently there. Move fluid means a higher amount will be removed. fluid -= fluid * <see cref="proportionalEvaporation"/> * dt.
		/// </summary>
		public float secondLayerProportionalEvaporation = 0;
	}
}