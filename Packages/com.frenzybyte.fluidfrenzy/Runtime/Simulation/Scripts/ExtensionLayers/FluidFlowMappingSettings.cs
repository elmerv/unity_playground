using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FluidFlowMappingSettings"/> are <see cref="ScriptableObject"/> assets that are assigned to a <see cref="FluidFlowMapping"/>. 
	/// It is an asset to make it easier to reuse and modify settings on multiple Fluid Flow Mappings. 
	/// To create a <see cref="FluidFlowMappingSettings"/> asset click Assets > Create > Fluid Frenzy > Flow Mapping Settings.
	/// </summary>
	[CreateAssetMenu(fileName = "Flow Mapping Settings", menuName = "FluidSimulation/Flow Mapping Settings", order = 51)]
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#fluid-flow-mapping-settings")]
	public class FluidFlowMappingSettings : ScriptableObject
	{
		[SerializeField]
		internal int version = 1;
		/// <summary>
		/// choose the method for flow mapping.
		///	Options:
		///*Off* - no flow mapping applied.
		///*Static* - flow mapping is performed directly in the shader by offsetting UV coordinates based on the velocity field.
		///*Dynamic* - flow mapping utilizes a separate buffer to calculate UV offsets. The UVs are advected in a manner similar to the velocity field and foam mask. In this mode, the offset is used to determine the velocity at the advected UV position, allowing for more intricate swirling effects. However, this can result in increased distortion over time.
		/// </summary>
		public FluidFlowMapping.FlowMappingMode flowMappingMode = FluidFlowMapping.FlowMappingMode.Static;

		/// <summary>
		/// Adjusts the speed of the flow mapping, higher values mean faster flow, but also more distortion of the UV.
		/// </summary>
		public float flowSpeed = 1;

		/// <summary>
		/// Adjusts the rate at which UVs reset to their original position (0). Increasing this value reduces the distortion caused by fast-flowing fluids. 
		/// To hide texture popping on reset the texture gets sampled multiple times and weighted depending on the cycle/phase of the flow mapping.
		/// </summary>
		public float flowPhaseSpeed = 0.5f;
	}
}