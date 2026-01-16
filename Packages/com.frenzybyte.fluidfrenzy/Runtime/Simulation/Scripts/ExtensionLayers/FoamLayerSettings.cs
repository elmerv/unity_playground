using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FoamLayerSettings"/> is a <see cref="ScriptableObject"/> asset that is assigned to a <see cref="FoamLayer"/>. 
	/// It is an asset to make it easier to reuse and modify settings on multiple Foam Layers. 
	/// To create a FoamLayerSettings asset click Assets > Create > Fluid Frenzy > Foam Layer Settings.
	/// </summary>
	[CreateAssetMenu(fileName = "Foam Settings", menuName = "FluidSimulation/Foam Settings", order = 51)]
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#foam-layer-settings")]
	public class FoamLayerSettings : ScriptableObject, ISerializationCallbackReceiver
	{
		[SerializeField]
		internal int version = 1;
		/// <summary>
		/// The resolution of the foam mask.
		/// </summary>
		public Vector2Int textureSize = new Vector2Int(512, 512);

		/// <summary>
		/// Toggles the use of the <see cref="FluxFluidSimulation.pressureTexture"/> field as the input for generating foam.
		/// </summary>
		public bool applyPressureFoam = true;

		/// <summary>
		/// Defines the minimum and maximum pressure values required for foam generation. 
		/// Pressures below the minimum threshold will not contribute to the foam mask, while pressures exceeding the maximum threshold will add foam at the maximum level. 
		/// Intermediate values are interpolated using <see href="https://en.wikipedia.org/wiki/Smoothstep">smoothstep</see>.
		/// </summary>
		public Vector2 pressureRange = new Vector2(0.4208788f, 0.6301731f);
		/// <summary>
		/// Adjusts the amount of foam added in each frame when the pressure exceeds the minimum threshold for contributing to the foam mask.
		/// </summary>
		public float pressureIncreaseAmount = 0.5f;

		/// <summary>
		/// Adjusts the rate at which foam decays exponentially in each frame; higher foam levels result in faster decay.
		/// </summary>
		[FormerlySerializedAs("pressureExponentialDecayRate")]
		public float exponentialDecayRate = 0.1f;
		/// <summary>
		/// Adjusts the amount of foam to be subtracted from the wave foam mask in each frame.
		/// </summary>
		[FormerlySerializedAs("pressureLinearDecayRate")]
		public float linearDecayRate = 0;


		/// <summary>
		/// Toggles the use of the <see cref="FluidSimulation"/> wave height and angle as the input for generating foam.
		/// </summary>
		public bool applyWaveFoam = true;
		/// <summary>
		/// Defines the minimum and maximum wave angles required for contribution to the foam mask. 
		/// Angles below the minimum do not add foam, while angles above the maximum contribute the maximum foam value. 
		/// Intermediate values are interpolated using <see href="https://en.wikipedia.org/wiki/Smoothstep">smoothstep</see>.
		/// </summary>
		public Vector2 waveAngleRange = new Vector2(0, 0.2461978f);
		/// <summary>
		/// Adjusts the amount of foam added to the foam mask in each frame when the wave angle exceeds the minimum threshold for contribution.
		/// </summary>
		public float waveAngleIncreaseAmount = 0.25f;
		/// <summary>
		/// Adjusts the amount of foam added to the foam mask based on the vertical (Y) velocity of the wave.
		/// </summary>
		public float waveHeightIncreaseAmount = 0.5f;
		/// <summary>
		/// Adjusts the rate at which foam decays exponentially in each frame; higher foam levels result in faster decay.
		/// </summary>
		[SerializeField]
		private float waveExponentialDecayRate = 0.132f;
		/// <summary>
		/// Adjusts the amount of foam to be subtracted from the wave foam mask in each frame.
		/// </summary>
		[SerializeField]
		private float waveLinearDecayRate = 0.05f;

		/// <summary>
		/// Toggles the option to apply foam based on the velocity/speed in specified shallow locations.
		/// </summary>
		public bool applyShallowFoam = false;
		/// <summary>
		/// Adjusts the amount of foam added to the foam mask in each frame when the velocity is within the velocity range and fluid depth.
		/// </summary>
		public float shallowFoamAmount = 1;
		/// <summary>
		/// Adjusts the range when there is enough velocity to apply foam and when to apply the maximum amount of foam.
		/// Velocity below the minimum threshold will not contribute to the foam mask, while veocity exceeding the maximum threshold will add foam at the maximum amount. 
		/// Intermediate values are interpolated using <see href="https://en.wikipedia.org/wiki/Smoothstep">smoothstep</see>.		
		/// </summary>
		public Vector2 shallowVelocityRange = new Vector2(0, 10);
		/// <summary>
		/// Adjusts the depth of the fluid in which foam will be added, any fluid higher than this value will not add any foam.
		/// </summary>
		public float shallowDepth;

		/// <summary>
		/// Toggles the foam based on the velocity difference at a location.
		/// </summary>
		public bool applyTurbulenceFoam = false;
		/// <summary>
		/// Adjusts the amount of foam to apply based on the difference/turbulence in the velocity field. 
		/// </summary>
		public float turbulenceFoamAmount = 1;		
		/// <summary>
		/// Adjusts the amount of turbulence required based on the difference/turbulence before applying foam. 
		/// </summary>
		public float turbulenceFoamThreshold = 0.1f;

		public void OnAfterDeserialize()
		{
			exponentialDecayRate = Mathf.Max(waveExponentialDecayRate, exponentialDecayRate);
			linearDecayRate = Mathf.Max(waveLinearDecayRate, linearDecayRate);

			waveExponentialDecayRate = 0;
			waveLinearDecayRate = 0;
		}

		public void OnBeforeSerialize()
		{

		}
	}
}