using System;
using UnityEngine;
using UnityEngine.Serialization;
using FluidModifierBlendMode = FluidFrenzy.FluidSimulation.FluidModifierBlendMode;
using FluidModifierSpace = FluidFrenzy.FluidSimulation.FluidModifierSpace;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FluidModifierVolume"/> is a FluidModifier that interacts with any <see cref="FluidSimulation"/>.
	/// There are several modes that can be used to interact with fluid simulations by setting the <see cref="FluidModifierType"/> enum value <see cref="type"/>.
	/// </summary>
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_modifiers/#fluid-modifier-volume")]
	public class FluidModifierVolume : FluidModifier
	{
		[Flags]
		public enum FluidModifierType
		{
			/// <summary>When this flag is enabled on <see cref="FluidModifierVolume.type"/> it will be behaving like a fluid source, adding or removing fluid from the <see cref="FluidSimulation"/>.</summary>
			Source = 1 << 0,
			/// <summary>When this flag is enabled on <see cref="FluidModifierVolume.type"/> it will interacting with the <see cref="FluidSimulation"/> by adding flows/currents to the velocity field.</summary>
			Flow = 1 << 1,
			/// <summary>When this flag is enabled on <see cref="FluidModifierVolume.type"/> it will interacting with the <see cref="FluidSimulation"/> by adding force/waves to the fluid simulation. Warning: This mode has no effect or the same effect as the Flow mode on <see cref="FlowFluidSimulation"/>.</summary>
			Force = 1 << 2,
		}

		/// <summary>
		/// Defines the settings when <see cref="FluidModifierType.Source"/> is enabled on the <see cref="FluidModifierVolume"/>.
		/// </summary>
		[Serializable]
		public class FluidSourceSettings
		{
			public enum FluidSourceMode
			{
				/// <summary>
				/// The modifier inputs the fluid in a circular shape.
				/// </summary>
				Circle,
				/// <summary>
				/// The modifier inputs fluid in a rectangular shape.
				/// </summary>
				Box,
				/// <summary>
				/// The modifier inputs the fluid from a source texture.
				/// </summary>
				Texture
			}

			/// <summary>
			/// Sets the input mode of the modifier. The modifier inputs the fluid in a circular shape, rectangular shape, or from a source texture.
			/// </summary>
			public FluidSourceMode mode = FluidSourceMode.Circle;
			/// <summary>
			/// Enables/Disables if the modifier can be moved. 
			/// When disabled the modifier will write to a static texture at the start of the simulation. 
			/// This is useful if you have many fluid sources and want to improve your performance.
			/// </summary>
			public bool dynamic = true;

			[SerializeField]
			public bool additive = true;
			/// <summary>
			/// Add or set the amount of fluid to the simulation.
			/// </summary>
			public FluidModifierBlendMode blendMode = FluidModifierBlendMode.Additive;

			/// <summary>
			/// The space to which the height source should be set relative to.
			/// </summary>
			public FluidModifierSpace space = FluidModifierSpace.WorldHeight;

			/// <summary>
			/// Adjusts the amount of fluids input by the volume.
			/// </summary>
			public float strength = 5;
			/// <summary>
			/// Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. 
			/// Use this to create large but more focused fluid sources. 
			/// A higher value means the source strength falls off faster.
			/// </summary>
			[FormerlySerializedAs("exponent")]
			public float falloff = 1;
			/// <summary>
			/// The layer the fluid should be added to.
			/// </summary>
			public int layer = 0;
			/// <summary>
			/// Adjusts the size of the volume in world space.
			/// </summary>
			public Vector2 size = new Vector2(10, 10);

			/// <summary>
			/// The texture to use as an input. Only the red channel is used. 
			/// </summary>
			public Texture2D texture = null;
		}

		/// <summary>
		/// Defines the settings when <see cref="FluidModifierType.Flow"/> is enabled on the <see cref="FluidModifierVolume"/>.
		/// </summary>
		[Serializable]
		public class FluidFlowSettings
		{
			public enum FluidFlowMode
			{
				/// <summary>
				/// The modifier inputs the fluid in a circular shape.
				/// </summary>
				Circle,
				/// <summary>
				/// The modifier inputs the flow of a vortex. The flow shape will be circular but has control over the radial flow and the inward flow.
				/// </summary>
				Vortex,
				/// <summary>
				/// The modifier inputs the flow direction from a flow map texture.
				/// </summary>
				Texture
			}

			/// <summary>
			/// Sets the input mode of the modifier. The modifier inputs the fluid in a circular shape, vortex, or from a flow map texture.
			/// </summary>
			public FluidFlowMode mode = FluidFlowMode.Circle;
			/// <summary>
			/// Set the 2D direction that the flow force will be applied in. On a flat surface `direction.x` is in X world space and `direction.y` is Z in world space. 
			/// If the surface is sloped either component will appear to go more in the world space Y since the velocity field is in 2D. 
			/// </summary>
			public Vector2 direction = Vector2.right;

			/// <summary>
			/// The mode used to add or set the velocity to the simulation.
			/// </summary>
			public FluidModifierBlendMode blendMode = FluidModifierBlendMode.Additive;

			/// <summary>
			/// Adjusts the amount of flow applied to the velocity field. For Vortex mode, this is the inward flow to the center.
			/// </summary>
			public float strength = 5;
			/// <summary>
			/// Adjusts the amount of radial flow applied to the velocity field for vortex mode. Higher values make vortices flow faster.
			/// </summary>
			public float radialFlowStrength = 10;
			/// <summary>
			/// Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. 
			/// Use this to create sharper/flatter wave/vortex shapes. 
			/// Higher values mean a faster falloff.
			/// </summary>
			[FormerlySerializedAs("exponent")]
			public float falloff = 5;
			/// <summary>
			/// Adjusts the size of the flow volume in world space.
			/// </summary>
			public Vector2 size = new Vector2(10, 10);
			/// <summary>
			/// A flow map texture that writes its red & green channels into the velocity field. This texture is unpacked from 0 to 1 range to -1 to 1 range, so anything below 0.5 will be left/down and anything above will be right/up.
			/// For more information see: https://catlikecoding.com/unity/tutorials/flow/texture-distortion/
			/// </summary>
			public Texture2D texture = null;
		}

		/// <summary>
		/// Defines the settings when <see cref="FluidModifierType.Force"/> is enabled on the <see cref="FluidModifierVolume"/>.
		/// </summary>
		[Serializable]
		public class FluidForceSettings
		{
			public enum FluidForceMode
			{
				/// <summary>
				/// Creates a force in a direction within a circular shape. This is useful for creating waves and pushing fluids around.
				/// </summary>
				Circle,
				/// <summary>
				/// Create a force that moves fluids down with a distance-based falloff, creating a vortex/whirlpool-like shape.
				/// </summary>
				Vortex,
				/// <summary>
				/// Creates a splash effect on the fluid surface. Pushes fluids in an outward direction from the center so that the simulation can move it back in, causing a splash effect.
				/// </summary>
				Splash,
				/// <summary>
				/// Creates forces from a texture input. The red channel of this texture will be used as a height displacement. This can be used to create multiple fluid effects in one drawcall.
				/// </summary>
				Texture
			}

			/// <summary>
			/// Sets the input mode of the modifier. The mode used to create forces in the fluid, such as circle, vortex, splash, or texture.
			/// </summary>
			public FluidForceMode mode = FluidForceMode.Circle;
			/// <summary>
			/// The mode used to add or dampen the force to the simulation.
			/// </summary>
			public FluidModifierBlendMode blendMode = FluidModifierBlendMode.Additive;
			/// <summary>
			/// Set the direction the applied force causes the waves to move in. `direction.x` is X in world space and `direction.y` is Z in world space.
			/// </summary>
			public Vector2 direction = Vector2.right;
			/// <summary>
			/// The height of the wave/splash, the depth of the vortex, or the strength to apply the supplied texture.
			/// </summary>
			public float strength = 5;
			/// <summary>
			/// Adjusts the curve of the distance-based strength to fall off faster/slower when the distance from the center is greater. 
			/// Use this to create sharper/flatter wave/vortex shapes. 
			/// Higher values mean a faster falloff.
			/// </summary>
			[FormerlySerializedAs("exponent")]
			public float falloff = 1;
			/// <summary>
			/// Adjusts the size of the modifier in world space.
			/// </summary>
			public Vector2 size = new Vector2(10, 10);
			/// <summary>
			/// The texture to use as an input into the outflow texture. Only the red channel is as a height used. 
			/// </summary>
			public Texture2D texture = null;
		}

		/// <summary>
		/// Specifies the type of fluid modifier, defaulting to a source type.
		/// </summary>
		public FluidModifierType type = FluidModifierType.Source;
		/// <summary>
		/// Contains settings specifically for fluid source behavior, allowing customization of how the fluid source operates.
		/// </summary>
		public FluidSourceSettings sourceSettings = new FluidSourceSettings();
		/// <summary>
		/// Holds configurations for fluid flow, which can affect the flow rate, direction, and behavior of the fluid.
		/// </summary>
		public FluidFlowSettings flowSettings = new FluidFlowSettings();
		/// <summary>
		/// Defines various force settings that can be applied to the fluid, such as waves or vortices.
		/// </summary>
		public FluidForceSettings forceSettings = new FluidForceSettings();

		void OnValidate()
		{
			if(version == 1)
			{
				if (sourceSettings.additive)
					sourceSettings.blendMode = FluidModifierBlendMode.Additive;
				else
					sourceSettings.blendMode = FluidModifierBlendMode.Set;
				version = 2;
			}
		}

		public override void Process(FluidSimulation fluidSim, float dt)
		{
			if ((type & FluidModifierType.Source) != 0)
				ProcessFluidSource(fluidSim, dt);
			if ((type & FluidModifierType.Flow) != 0)
				ProcessFlow(fluidSim, dt);
			if ((type & FluidModifierType.Force) != 0)
				ProcessForce(fluidSim, dt);
		}

		public override void PostProcess(FluidSimulation fluidSim, float dt)
		{
			if ((type & FluidModifierType.Source) != 0 && sourceSettings.blendMode != FluidModifierBlendMode.Additive)
				ProcessFluidSource(fluidSim, dt);
		}

		public void ProcessFluidSource(FluidSimulation fluidSim, float dt)
		{
			if (!sourceSettings.dynamic) return;

			switch (sourceSettings.mode)
			{
				case FluidSourceSettings.FluidSourceMode.Circle:
					if (sourceSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.AddFluidCircle(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, dt);
					}
					else if (sourceSettings.blendMode == FluidModifierBlendMode.Set)
					{
						if (sourceSettings.space == FluidModifierSpace.WorldHeight)
						{
							fluidSim.SetFluidHeightCircle(transform.position, sourceSettings.size, transform.position.y, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
						else if (sourceSettings.space == FluidModifierSpace.LocalHeight)
						{
							fluidSim.SetFluidDepthCircle(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
					}
					else if (sourceSettings.blendMode == FluidModifierBlendMode.Minimum)
					{
						if (sourceSettings.space == FluidModifierSpace.WorldHeight)
						{
							fluidSim.SetMinFluidHeightCircle(transform.position, sourceSettings.size, transform.position.y, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
						else if (sourceSettings.space == FluidModifierSpace.LocalHeight)
						{
							fluidSim.SetMinFluidDepthCircle(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
					}					
					else if (sourceSettings.blendMode == FluidModifierBlendMode.Maximum)
					{
						if (sourceSettings.space == FluidModifierSpace.WorldHeight)
						{
							fluidSim.SetMaxFluidHeightCircle(transform.position, sourceSettings.size, transform.position.y, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
						else if (sourceSettings.space == FluidModifierSpace.LocalHeight)
						{
							fluidSim.SetMaxFluidDepthCircle(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
					}
					break;
				case FluidSourceSettings.FluidSourceMode.Box:
					if (sourceSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.AddFluidSquare(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, dt);
					}
					else if (sourceSettings.blendMode == FluidModifierBlendMode.Set)
					{
						if (sourceSettings.space == FluidModifierSpace.WorldHeight)
						{
							fluidSim.SetFluidHeightSquare(transform.position, sourceSettings.size, transform.position.y, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
						else if (sourceSettings.space == FluidModifierSpace.LocalHeight)
						{
							fluidSim.SetFluidDepthSquare(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
					}
					else if (sourceSettings.blendMode == FluidModifierBlendMode.Minimum)
					{
						if (sourceSettings.space == FluidModifierSpace.WorldHeight)
						{
							fluidSim.SetMinFluidHeightSquare(transform.position, sourceSettings.size, transform.position.y, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
						else if (sourceSettings.space == FluidModifierSpace.LocalHeight)
						{
							fluidSim.SetMinFluidDepthSquare(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
					}
					else if (sourceSettings.blendMode == FluidModifierBlendMode.Maximum)
					{
						if (sourceSettings.space == FluidModifierSpace.WorldHeight)
						{
							fluidSim.SetMaxFluidHeightSquare(transform.position, sourceSettings.size, transform.position.y, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
						else if (sourceSettings.space == FluidModifierSpace.LocalHeight)
						{
							fluidSim.SetMaxFluidDepthSquare(transform.position, sourceSettings.size, sourceSettings.strength, sourceSettings.falloff, sourceSettings.layer, sourceSettings.space);
						}
					}
					break;
				case FluidSourceSettings.FluidSourceMode.Texture:
					fluidSim.AddFluid(transform.position, sourceSettings.size, sourceSettings.texture, sourceSettings.strength, sourceSettings.layer, dt);
					break;
			}
		}

		public void ProcessFlow(FluidSimulation fluidSim, float dt)
		{
			switch (flowSettings.mode)
			{
				case FluidFlowSettings.FluidFlowMode.Circle:
					if (flowSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyFlow(transform.position, flowSettings.direction, flowSettings.size, flowSettings.strength, flowSettings.falloff, dt);
					}
					else if (flowSettings.blendMode == FluidModifierBlendMode.Set)
					{
						fluidSim.SetFlow(transform.position, flowSettings.direction, flowSettings.size, flowSettings.strength, flowSettings.falloff);
					}
					else if (flowSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenVelocityCircle(transform.position, flowSettings.size, flowSettings.strength, flowSettings.falloff, dt);
					}
					break;
				case FluidFlowSettings.FluidFlowMode.Vortex:
					if (flowSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyFlowVortex(transform.position, flowSettings.size, flowSettings.radialFlowStrength, flowSettings.strength, dt);
					}
					else if (flowSettings.blendMode == FluidModifierBlendMode.Set)
					{
						fluidSim.SetFlowVortex(transform.position, flowSettings.size, flowSettings.radialFlowStrength, flowSettings.strength);
					}
					else if (flowSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenVelocityCircle(transform.position, flowSettings.size, flowSettings.strength, flowSettings.falloff, dt);
					}
					break;				
				case FluidFlowSettings.FluidFlowMode.Texture:
					if (flowSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyVelocity(transform.position, flowSettings.size, flowSettings.texture, flowSettings.strength, dt);
					}
					else if (flowSettings.blendMode == FluidModifierBlendMode.Set)
					{
						fluidSim.SetVelocity(transform.position, flowSettings.size, flowSettings.texture, flowSettings.strength);
					}
					else if (flowSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenVelocity(transform.position, flowSettings.size, flowSettings.texture, flowSettings.strength, dt);
					}
					break;
			}
		}

		public void ProcessForce(FluidSimulation fluidSim, float dt)
		{
			switch (forceSettings.mode)
			{
				case FluidForceSettings.FluidForceMode.Circle:
					if (forceSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyForce(transform.position, forceSettings.direction, forceSettings.size, forceSettings.strength, forceSettings.falloff, dt, false);
					}
					else if (forceSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenForce(transform.position, forceSettings.size, forceSettings.strength, forceSettings.falloff, dt);
					}
					break;
				case FluidForceSettings.FluidForceMode.Texture:
					if (forceSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyForce(forceSettings.texture, forceSettings.strength, dt);
					}
					else if (forceSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenForce(transform.position, forceSettings.size, forceSettings.texture, forceSettings.strength, dt);
					}
					break;
				case FluidForceSettings.FluidForceMode.Vortex:
					if (forceSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyForceVortex(transform.position, forceSettings.size, forceSettings.strength, forceSettings.falloff, dt);
					}
					else if (forceSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenForce(transform.position, forceSettings.size, forceSettings.strength, forceSettings.falloff, dt);
					}
					break;
				case FluidForceSettings.FluidForceMode.Splash:
					if (forceSettings.blendMode == FluidModifierBlendMode.Additive)
					{
						fluidSim.ApplyForce(transform.position, Vector2.zero, forceSettings.size, forceSettings.strength, forceSettings.falloff, dt, true);
					}
					else if (forceSettings.blendMode == FluidModifierBlendMode.Dampen)
					{
						fluidSim.DampenForce(transform.position, forceSettings.size, forceSettings.strength, forceSettings.falloff, dt);
					}
					break;
			}
		}

		public Vector3 GetSize()
		{
			Vector2 size = new Vector2(0, 0);
			if ((type & FluidModifierType.Source) != 0)
				size = Vector3.Max(size, sourceSettings.size);
			if ((type & FluidModifierType.Flow) != 0)
				size = Vector3.Max(size, Vector2.one * flowSettings.size);
			if ((type & FluidModifierType.Force) != 0)
				size = Vector3.Max(size, Vector2.one * forceSettings.size);

			return new Vector3(size.x, 10, size.y);
		}

		public float GetAbsMaxStrength()
		{
			float strength = 0;
			if ((type & FluidModifierType.Source) != 0)
				strength = Mathf.Max(strength, Mathf.Abs(sourceSettings.strength));
			if ((type & FluidModifierType.Flow) != 0)
				strength = Mathf.Max(strength, Mathf.Abs(flowSettings.strength));
			if ((type & FluidModifierType.Force) != 0)
				strength = Mathf.Max(strength, Mathf.Abs(forceSettings.strength));

			return strength;
		}

		public void Scale(Vector2 scale)
		{
			sourceSettings.size.Scale(scale);
			flowSettings.size.Scale(scale);
			forceSettings.size.Scale(scale);
		}

		private Vector3 SizeToGizmoSize(Vector2 size)
		{
			return new Vector3(size.x, 10, size.y);
		}

		public void OnDrawGizmosSelected()
		{
			if ((type & FluidModifierType.Source) != 0)
			{
				Gizmos.color = Color.blue;
				Gizmos.DrawWireCube(transform.position, SizeToGizmoSize(sourceSettings.size));
			}

			if ((type & FluidModifierType.Flow) != 0)
			{
				Gizmos.color = Color.red;
				Gizmos.DrawWireCube(transform.position, SizeToGizmoSize(flowSettings.size));
			}

			if ((type & FluidModifierType.Force) != 0)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawWireCube(transform.position, SizeToGizmoSize(forceSettings.size));
			}
		}
	}
}