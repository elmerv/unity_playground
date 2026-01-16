using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FlowluidSimulationSettings"/> are <see cref="ScriptableObject"/> assets that are assigned to a <see cref="FluxFluidSimulation"/>. 
	/// It is an asset to make it easier to reuse and modify settings on multiple <see cref="FluxFluidSimulation"/>. 
	/// To create a <see cref="FluxFluidSimulationSettings"/> asset click Assets > Create > Fluid Frenzy > Simulation Settings.
	/// </summary>
	[CreateAssetMenu(fileName = "FluidSimulationSettings", menuName = "FluidSimulation/Flow/Simulation Settings", order = 51)]
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#flow-fluid-simulation-settings")]
	public class FlowFluidSimulationSettings : FluidSimulationSettings
	{
		/// <summary>
		/// Clamps the acceleration of the fluid to a maximum value. Limiting the acceleration helps create different fluid behavior and improves simulation stability by slowing down the fluid.
		/// </summary>
		public float accelerationMax = 10.0f;
		/// <summary>
		/// Clamps the velocity of the fluid to a maximum value. Limiting the velocity helps create different fluid behavior and improves simulation stability by slowing down the fluid.
		/// </summary>
		public float velocityMax = 10.0f;

		/// <summary>
		/// Overshooting reduction is a technique used in simulations to mitigate the amplification of wave edges that occur when waves transition from deeper to shallower fluids, preventing spike artifacts in the results.
		/// </summary>
		public bool overshootingReduction = true;
		/// <summary>
		/// A threshold that determines the sensitivity to changes in wave height when a wave exits deep fluids and enters shallow fluids.
		/// </summary>
		public float overshootingEdge = 1.0f;		
		/// <summary>
		/// A scaling factor that adjusts the magnitude of the correction applied to reduce overshooting at detected edges.
		/// </summary>
		public float overshootingScale = 0.1f;

		/// <summary>
		/// Clamps the acceleration of the second fluid layer to a maximum value. Limiting the acceleration helps create different fluid behavior and improves simulation stability by slowing down the fluid.
		/// </summary>
		public float secondLayerAccelerationMax = 10.0f;
		/// <summary>
		/// Clamps the velocity of the second fluid layer fluid to a maximum value. Limiting the velocity helps create different fluid behavior and improves simulation stability by slowing down the fluid.
		/// </summary>
		public float secondLayerVelocityMax = 10.0f;
	}
}