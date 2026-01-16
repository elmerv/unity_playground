using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FluxFluidSimulationSettings"/> are <see cref="ScriptableObject"/> assets that are assigned to a <see cref="FluxFluidSimulation"/>. 
	/// It is an asset to make it easier to reuse and modify settings on multiple <see cref="FluxFluidSimulation"/>. 
	/// To create a <see cref="FluxFluidSimulationSettings"/> asset click Assets > Create > Fluid Frenzy > Simulation Settings.
	/// </summary>
	[CreateAssetMenu(fileName = "FluidSimulationSettings", menuName = "FluidSimulation/Flux/Simulation Settings", order = 51)]
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#flux-fluid-simulation-settings")]
	public class FluxFluidSimulationSettings : FluidSimulationSettings
	{
		/// <summary>
		/// Controls if the current calculated velocity should be added(<b>enabled</b>) to the previous velocity or overwritten(<b>disabled</b>).<br/>
		///	<b>Enabled:</b> Accumulates the velocity from the current frame onto the previous frame's velocity. This causes effects like swirls and pressure buildup to create foam.<br/>
		/// <b>Disable:</b> the velocity field will contain the velocity calculate based on on the fluid's movement on that frame.
		/// </summary>
		public bool additiveVelocity = true;

		/// <summary>
		/// Controls the resolution of the Velocity Field
		/// </summary>
		public Vector2Int velocityTextureSize = new Vector2Int(512, 512);


		/// <summary>
		/// Scales the distance the velocity <see href="https://en.wikipedia.org/wiki/Advection">advects</see>/moves itself and other maps like the <see cref="FoamLayer"/>. 
		/// The larger this value is the further parts of the fluid simulation like foam, dynamic flow mapping and the velocity itself moves.
		/// </summary>
		public float advectionScale = 1;
		/// <summary>
		/// Determines the number of jacobian iterations to apply for solving the pressure field.
		/// </summary>
		/// <remarks>Recommended to keep the default value: 5</remarks>
		public int advectionIterations = 5;
		/// <summary>
		/// Scales down the velocity of each frame to slow down the velocity when no velocity gets added anymore. Higher values dampen the velocity faster.
		/// </summary>
		public float velocityDamping = 0.1f;
		/// <summary>
		/// The amount of the <see cref="FluxFluidSimulation"/> velocity should be written to the velocity map texture. 
		/// Higher values mean faster appearing acceleration and flowing fluids. 
		/// The fluid simulation generated an outflow map for every frame. This outflow turned into a 2D velocity field. 
		/// The <see cref="velocityScale"/> controls how much of this velocity is applied to the final velocity field texture.
		/// </summary>
		public float velocityScale = 1.0f;
		/// <summary>
		/// Clamps the velocity field to a maximum amount.
		/// </summary>
		public float velocityMax = 10.0f;
		/// <summary>
		/// Scales the compressibility of the fluid's velocity. This means it influences/pushes out to neighboring cells more the higher you set this value. 
		/// Tweaking this value increases/decreases the size of swirls as well as the size of the pressure field when fluid flows into obstacles.
		/// </summary>
		public float pressure = 0.9f;

		/// Second layer: <inheritdoc cref="additiveVelocity" path="/summary"/>
		public bool secondLayerAdditiveVelocity = false;
		/// Second layer: <inheritdoc cref="velocityScale" path="/summary"/>
		public float secondLayerVelocityScale = 0.125f;

		/// <summary>
		/// Enables/Disables a custom viscosity control for the second layer to allow the fluid to flow slower on slopes as well as stack up to a height before flowing.
		/// </summary>
		public bool secondLayerCustomViscosity = true;
		/// <summary>
		/// Scales the speed of the second layer's fluid flow, the velocity generated in the velocity field will be the same, but the fluid will leave the cells at a slower rate. 
		/// The higher the value the more viscous the fluid gets resulting in a slower flow.
		/// </summary>
		public float secondLayerViscosity = 0.75f;
		/// <summary>
		/// Indicates at which height the fluid second layer should start flowing on flatter surfaces. 
		/// Fluids like lava have a height thickness to them as they flow, setting this value to a higher value will simulate that effect. 
		/// There will always be some flow eventually if there is no more fluid left to stack up.
		/// </summary>
		public float secondLayerFlowHeight = 0.1f;
	}
}