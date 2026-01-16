using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace FluidFrenzy
{
	public partial class FluidSimulation : MonoBehaviour
	{
		public enum FluidModifierBlendMode
		{
			Set,
			Additive,
			Minimum,
			Maximum,
			Dampen
		}

		public enum FluidModifierSpace
		{
			/// <summary>
			/// Apply the fluidmodifier height in local space relative to the height of the terrain, starting from the terrain. This can be seen as a fluid Depth. 
			/// </summary>
			LocalHeight,

			/// <summary>
			/// Apply the fluidmodifier height in world space relative to the height in the world, starting 0. This can be seen as a total height of the fluid (Terrain Height + Fluid Depth/Amount). 
			/// </summary>
			WorldHeight,
		}
		public Vector2 WorldSpaceToUVSpace(Vector3 worldPos)
		{
			return WorldSpaceToUVSpace(worldPos, bounds, dimension);
		}

		public static Vector2 WorldSpaceToUVSpace(Vector3 worldPos, Bounds bounds, Vector2 dimension)
		{
			float u = (worldPos.x - bounds.center.x) / dimension.x + 0.5f;
			float v = (worldPos.z - bounds.center.z) / dimension.y + 0.5f;

			return new Vector2(u, v);
		}

		private float WorldRadiusToUVRadius(float radius)
		{
			return radius / dimension.x;
		}

		public Vector2 WorldSizeToUVSize(Vector2 size)
		{
			return size / dimension;
		}


		public void BlitQuadExternal(Texture src, RenderTexture dst, Material mat, MaterialPropertyBlock properties, int pass = 0)
		{
			if (src != null)
				properties.SetTexture(FluidShaderProperties._MainTex, src);
			m_dynamicCommandBuffer.SetRenderTarget(dst);
			m_dynamicCommandBuffer.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Quads, 4, 1, properties);
		}

		public void BlitQuadExternal(Texture src, RenderTargetIdentifier dst, Material mat, MaterialPropertyBlock properties, int pass = 0)
		{
			if (src != null)
				properties.SetTexture(FluidShaderProperties._MainTex, src);
			m_dynamicCommandBuffer.SetRenderTarget(dst);
			m_dynamicCommandBuffer.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Quads, 4, 1, properties);
		}

		/// <summary>
		/// Applies a velocity to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the flow is applied.</param>
		/// <param name="direction">The direction of the flow.</param>
		/// <param name="size">The size of the flow area.</param>
		/// <param name="strength">The strength of the flow effect.</param>
		/// <param name="falloff">The falloff used to control the gradient of the flow effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>

		public void ApplyFlow(Vector3 worldPos, Vector2 direction, Vector2 size, float strength, float falloff, float timestep)
		{
			ApplyFlow(worldPos, direction, size, strength, falloff, timestep, m_applyVelocityDirection);
		}

		/// <summary>
		/// Set a velocity to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the flow is applied.</param>
		/// <param name="direction">The direction of the flow.</param>
		/// <param name="size">The size of the flow area.</param>
		/// <param name="strength">The strength of the flow effect.</param>
		/// <param name="falloff">The falloff used to control the gradient of the flow effect.</param>

		public void SetFlow(Vector3 worldPos, Vector2 direction, Vector2 size, float strength, float falloff)
		{
			ApplyFlow(worldPos, direction, size, strength, falloff, 1, m_setVelocityDirection);
		}

		protected virtual void BindSolidToFluidShared(int kernel, Matrix4x4 localToWorld, Matrix4x4 prevLocalToWorld, FluidRigidBody.FluidDisplacementProfile displacementProfile)
		{
			m_dynamicCommandBuffer.SetComputeTextureParam(m_solidToFluidCS, kernel, FluidShaderProperties._TerrainHeightField, m_terrainHeight);
			m_dynamicCommandBuffer.SetComputeTextureParam(m_solidToFluidCS, kernel, FluidShaderProperties._FluidHeightField, m_activeWaterHeight);

			m_dynamicCommandBuffer.SetComputeTextureParam(m_solidToFluidCS, kernel, FluidShaderProperties._HeightAccumulator, m_solidToFluidHeightDelta);
			m_dynamicCommandBuffer.SetComputeTextureParam(m_solidToFluidCS, kernel, FluidShaderProperties._VelocityAccumulator, m_solidToFluidVelocityDelta);

			m_dynamicCommandBuffer.SetComputeMatrixParam(m_solidToFluidCS, FluidShaderProperties._LocalToWorld, transform.worldToLocalMatrix * localToWorld);
			m_dynamicCommandBuffer.SetComputeMatrixParam(m_solidToFluidCS, FluidShaderProperties._PrevLocalToWorld, transform.worldToLocalMatrix * prevLocalToWorld);

			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._HeightInfluence, displacementProfile.heightInfluence);
			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._VelocityInfluence, displacementProfile.velocityInfluence);
			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._SolidToFluidScale, displacementProfile.velocityScale);
		}

		protected virtual void UpdateSolidToFluid() { }

		internal virtual void ApplySolidToFluid_Mesh(GraphicsBuffer vertexBuffer, Matrix4x4 localToWorld, Matrix4x4 prevLocalToWorld, FluidRigidBody.FluidDisplacementProfile displacementProfile)
		{
			if (localToWorld == prevLocalToWorld)
			{
				return;
			}
			BindSolidToFluidShared(m_solidToFluidMeshKernel, localToWorld, prevLocalToWorld, displacementProfile);

			int count = vertexBuffer.count / 3;
			m_dynamicCommandBuffer.SetComputeBufferParam(m_solidToFluidCS, m_solidToFluidMeshKernel, FluidShaderProperties._Vertices, vertexBuffer);
			m_dynamicCommandBuffer.SetComputeIntParam(m_solidToFluidCS, FluidShaderProperties._NumTriangles, count);

			m_solidToFluidCS.GetKernelThreadGroupSizes(m_solidToFluidMeshKernel, out uint x, out _, out _);
			m_dynamicCommandBuffer.DispatchCompute(m_solidToFluidCS, m_solidToFluidMeshKernel, GraphicsHelpers.DCS(count, x), 1, 1);
		}


		internal virtual void ApplySolidToFluid_Sphere(float radius, float area, int numberOfPoints, Matrix4x4 localToWorld, Matrix4x4 prevLocalToWorld, FluidRigidBody.FluidDisplacementProfile displacementProfile)
		{
			if (localToWorld == prevLocalToWorld)
			{
				return;
			}

			BindSolidToFluidShared(m_solidToFluidSphereKernel, localToWorld, prevLocalToWorld, displacementProfile);

			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._SphereRadius, radius);
			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._PrimitiveArea, area);
			m_dynamicCommandBuffer.SetComputeIntParam(m_solidToFluidCS, FluidShaderProperties._PointCount, numberOfPoints);

			m_solidToFluidCS.GetKernelThreadGroupSizes(m_solidToFluidSphereKernel, out uint x, out _, out _);
			m_dynamicCommandBuffer.DispatchCompute(m_solidToFluidCS, m_solidToFluidSphereKernel, GraphicsHelpers.DCS(numberOfPoints, x), 1, 1);
		}

		internal virtual void ApplySolidToFluid_Box(Vector3 size, int numberOfPoints, Matrix4x4 localToWorld, Matrix4x4 prevLocalToWorld, FluidRigidBody.FluidDisplacementProfile displacementProfile)
		{
			if (localToWorld == prevLocalToWorld)
			{
				return;
			}
			BindSolidToFluidShared(m_solidToFluidBoxKernel, localToWorld, prevLocalToWorld, displacementProfile);

			int samplesPerAxis = Mathf.RoundToInt(Mathf.Sqrt(numberOfPoints / 6.0f));
			Vector3 scaledSize = Vector3.Scale(size, localToWorld.lossyScale);
			Vector3 boxFaceArea = new Vector3(scaledSize.y * scaledSize.z, scaledSize.x * scaledSize.z, scaledSize.x * scaledSize.y);

			m_dynamicCommandBuffer.SetComputeVectorParam(m_solidToFluidCS, FluidShaderProperties._BoxSize, size);
			m_dynamicCommandBuffer.SetComputeVectorParam(m_solidToFluidCS, FluidShaderProperties._BoxArea, boxFaceArea);
			m_dynamicCommandBuffer.SetComputeIntParam(m_solidToFluidCS, FluidShaderProperties._PointCount, numberOfPoints);
			m_dynamicCommandBuffer.SetComputeIntParam(m_solidToFluidCS, FluidShaderProperties._BoxSamplesPerAxis, samplesPerAxis);

			m_solidToFluidCS.GetKernelThreadGroupSizes(m_solidToFluidBoxKernel, out uint x, out _, out _);
			m_dynamicCommandBuffer.DispatchCompute(m_solidToFluidCS, m_solidToFluidBoxKernel, GraphicsHelpers.DCS(numberOfPoints, x), 1, 1);
		}

		internal virtual void ApplySolidToFluid_Capsule(float radius, float height, int direction, float area, int numberOfPoints, Matrix4x4 localToWorld, Matrix4x4 prevLocalToWorld, FluidRigidBody.FluidDisplacementProfile displacementProfile)
		{
			if (localToWorld == prevLocalToWorld)
			{
				return;
			}
			BindSolidToFluidShared(m_solidToFluidCapsuleKernel, localToWorld, prevLocalToWorld, displacementProfile);

			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._PrimitiveArea, area);
			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._CapsuleRadius, radius);
			m_dynamicCommandBuffer.SetComputeFloatParam(m_solidToFluidCS, FluidShaderProperties._CapsuleHeight, height);
			m_dynamicCommandBuffer.SetComputeIntParam(m_solidToFluidCS, FluidShaderProperties._CapsuleDirection, direction);
			m_dynamicCommandBuffer.SetComputeIntParam(m_solidToFluidCS, FluidShaderProperties._PointCount, numberOfPoints);

			m_solidToFluidCS.GetKernelThreadGroupSizes(m_solidToFluidCapsuleKernel, out uint x, out _, out _);
			m_dynamicCommandBuffer.DispatchCompute(m_solidToFluidCS, m_solidToFluidCapsuleKernel, GraphicsHelpers.DCS(numberOfPoints, x), 1, 1);
		}

		private void ApplyFlow(Vector3 worldPos, Vector2 direction, Vector2 size, float strength, float falloff, float timestep, int pass)
		{
			//We do normalize in the shader so we dont want / 0 
			if (direction.sqrMagnitude < Mathf.Epsilon || falloff < Mathf.Epsilon)
				return;
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.Velocity)))
			{
				Vector2 position = WorldSpaceToUVSpace(worldPos);
				float offset = velocityGhostCells / (float)m_activeVelocity.width;
				float scale = velocityGhostCells2 / (float)m_activeVelocity.width;
				position = position * (Vector2.one - Vector2.one * scale) + Vector2.one * offset;
				Vector2 uvSize = WorldSizeToUVSize(size);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetVector(FluidShaderProperties._VelocityDir, direction);
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * timestep);
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, falloff);
				BlitQuad(m_dynamicCommandBuffer, null, m_activeVelocity, m_applyVelocityMaterial, m_externalPropertyBlock, pass);
			}
		}

		/// <summary>
		/// Applies a vortex flow effect to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the vortex is centered.</param>
		/// <param name="size">The size of the vortex area.</param>
		/// <param name="radialFlowStrength">The strength of the flow at the center of the vortex.</param>
		/// <param name="inwardFlowStrength">The strength of the flow at the outer edge of the vortex.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public void ApplyFlowVortex(Vector3 worldPos, Vector2 size, float radialFlowStrength, float inwardFlowStrength, float timestep)
		{
			ApplyFlowVortex(worldPos, size, radialFlowStrength, inwardFlowStrength, timestep, m_applyVelocityVortexAdditive);

		}
		/// <summary>
		/// Applies a vortex flow effect to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the vortex is centered.</param>
		/// <param name="size">The size of the vortex area.</param>
		/// <param name="radialFlowStrength">The strength of the flow at the center of the vortex.</param>
		/// <param name="inwardFlowStrength">The strength of the flow at the outer edge of the vortex.</param>
		public void SetFlowVortex(Vector3 worldPos, Vector2 size, float radialFlowStrength, float inwardFlowStrength)
		{
			ApplyFlowVortex(worldPos, size, radialFlowStrength, inwardFlowStrength, 1, m_setVelocityVortexBlend);
		}
		/// <summary>
		/// Applies a vortex flow effect to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the vortex is centered.</param>
		/// <param name="size">The size of the vortex area.</param>
		/// <param name="radialFlowStrength">The strength of the flow at the center of the vortex.</param>
		/// <param name="inwardFlowStrength">The strength of the flow at the outer edge of the vortex.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		private void ApplyFlowVortex(Vector3 worldPos, Vector2 size, float radialFlowStrength, float inwardFlowStrength, float timestep, int pass)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.Velocity)))
			{
				Vector2 position = WorldSpaceToUVSpace(worldPos);
				float offset = velocityGhostCells / (float)m_activeVelocity.width;
				float scale = velocityGhostCells2 / (float)m_activeVelocity.width;
				position = position * (Vector2.one - Vector2.one * scale) + Vector2.one * offset;
				Vector2 uvSize = WorldSizeToUVSize(size);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, radialFlowStrength * timestep);
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrengthOuter, inwardFlowStrength * timestep);

				BlitQuad(m_dynamicCommandBuffer, null, m_activeVelocity, m_applyVelocityMaterial, m_externalPropertyBlock, pass);
			}
		}


		/// <summary>
		/// Applies a flow/velocity effect based on a texture to the <see cref="FluidSimulation"/>. The texture will be remapped from 0 to 1 o -1 to 1.
		/// </summary>
		/// <param name="worldPos">The world position where the velocity is applied.</param>
		/// <param name="size">The size of the area affected by the velocity.</param>
		/// <param name="texture">The texture that defines the velocity effect.</param>
		/// <param name="strength">The strength of the velocity effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void ApplyVelocity(Vector3 worldPos, Vector2 size, Texture texture, float strength, float timestep)
		{
			ApplyVelocity(worldPos, size, texture, strength, timestep, m_applyVelocityTextureRemapped);
		}

		/// <summary>
		/// Applies a flow/velocity effect based on a texture to the <see cref="FluidSimulation"/>. The texture will be remapped from 0 to 1 o -1 to 1.
		/// </summary>
		/// <param name="worldPos">The world position where the velocity is applied.</param>
		/// <param name="size">The size of the area affected by the velocity.</param>
		/// <param name="texture">The texture that defines the velocity effect.</param>
		/// <param name="strength">The strength of the velocity effect.</param>
		public virtual void SetVelocity(Vector3 worldPos, Vector2 size, Texture texture, float strength) 
		{
			ApplyVelocity(worldPos, size, texture, strength, 1, m_setVelocityTextureRemapped);
		}

		/// <summary>
		/// Dampens a flow/velocity effect based on a texture to the <see cref="FluidSimulation"/>.
		/// </summary>
		/// <param name="worldPos">The world position where the velocity damping is applied.</param>
		/// <param name="size">The size of the area affected by the velocity.</param>
		/// <param name="texture">The texture that defines the velocity effect.</param>
		/// <param name="strength">The strength of the velocity effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public void DampenVelocity(Vector3 worldPos, Vector2 size, Texture texture, float strength, float timestep)
		{
			ApplyVelocity(worldPos, size, texture, strength, timestep, m_dampenVelocityTexture);
		}

		/// <summary>
		/// Applies a flow/velocity effect based on a texture to the <see cref="FluidSimulation"/>. The texture will be remapped from 0 to 1 o -1 to 1.
		/// </summary>
		/// <param name="worldPos">The world position where the velocity is applied.</param>
		/// <param name="size">The size of the area affected by the velocity.</param>
		/// <param name="texture">The texture that defines the velocity effect.</param>
		/// <param name="strength">The strength of the velocity effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		private void ApplyVelocity(Vector3 worldPos, Vector2 size, Texture texture, float strength, float timestep, int pass) 
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalForceTexture)))
			{
				Vector2 position = WorldSpaceToUVSpace(worldPos);
				float offset = velocityGhostCells / (float)m_activeVelocity.width;
				float scale = velocityGhostCells2 / (float)m_activeVelocity.width;
				position = position * (Vector2.one - Vector2.one * scale) + Vector2.one * offset;
				Vector2 uvSize = WorldSizeToUVSize(size);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * timestep);
				m_externalPropertyBlock.SetVector(FluidShaderProperties._VelocityDir, new Vector2(2, -1));
				BlitQuad(m_dynamicCommandBuffer, texture, m_activeVelocity, m_applyVelocityMaterial, m_externalPropertyBlock, pass);
			}
		}

		public void DampenVelocityCircle(Vector3 worldPos, Vector2 size, float strength, float falloff, float timestep)
		{
			DampenVelocity(worldPos, size, strength, falloff, timestep, m_dampenVelocityCircle);
		}

		private void DampenVelocity(Vector3 worldPos, Vector2 size, float strength, float falloff, float timestep, int pass)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalForceTexture)))
			{
				Vector2 position = WorldSpaceToUVSpace(worldPos);
				float offset = velocityGhostCells / (float)m_activeVelocity.width;
				float scale = velocityGhostCells2 / (float)m_activeVelocity.width;
				position = position * (Vector2.one - Vector2.one * scale) + Vector2.one * offset;
				Vector2 uvSize = WorldSizeToUVSize(size);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, (strength * timestep));
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, falloff);
				BlitQuad(m_dynamicCommandBuffer, null, m_activeVelocity, m_applyVelocityMaterial, m_externalPropertyBlock, pass);
			}
		}



		/// <summary>
		/// Applies a force to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the force is applied.</param>
		/// <param name="direction">The direction of the force.</param>
		/// <param name="size">The size of the area affected by the force.</param>
		/// <param name="strength">The strength of the force effect.</param>
		/// <param name="falloff">The falloff used to control the gradient of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		/// <param name="splash">If true, applies the force as a splash(outward) effect; otherwise, applies as a directional force.</param>
		public virtual void ApplyForce(Vector3 worldPos, Vector2 direction, Vector2 size, float strength, float falloff, float timestep, bool splash) {}

		/// <summary>
		/// Applies a force effect based on a texture to the <see cref="FluidSimulation"/>.
		/// </summary>
		/// <param name="texture">The texture that defines the force effect.</param>
		/// <param name="strength">The strength of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void ApplyForce(Texture texture, float strength, float timestep) {}

		/// <summary>
		/// Applies a force effect based on a texture to the <see cref="FluidSimulation"/>.
		/// </summary>
		/// <param name="texture">The texture that defines the force effect.</param>
		/// <param name="strength">The strength of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void ApplyForce(int texture, float strength, float timestep) { }


		/// <summary>
		/// Applies a force effect based on a texture to the <see cref="FluidSimulation"/>.
		/// </summary>
		/// <param name="texture">The texture that defines the force effect.</param>
		/// <param name="strength">The strength of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void ApplyForce(Vector3 worldPos, Vector2 size, Texture texture, float strength, float timestep) { }

		/// <summary>
		/// Applies a vortex force to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the vortex force is centered.</param>
		/// <param name="size">The size of the vortex area.</param>
		/// <param name="strength">The strength of the vortex effect.</param>
		/// <param name="falloff">The falloff used to control the gradient of the vortex effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void ApplyForceVortex(Vector3 worldPos, Vector2 size, float strength, float falloff, float timestep) {}


		/// <summary>
		/// Applies a force to the <see cref="FluidSimulation"/> at a specified world position.
		/// </summary>
		/// <param name="worldPos">The world position where the force is applied.</param>
		/// <param name="size">The size of the area affected by the force.</param>
		/// <param name="strength">The strength of the force effect.</param>
		/// <param name="falloff">The falloff used to control the gradient of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void DampenForce(Vector3 worldPos, Vector2 size, float strength, float falloff, float timestep) { }

		/// <summary>
		/// Applies a force effect based on a texture to the <see cref="FluidSimulation"/>.
		/// </summary>
		/// <param name="texture">The texture that defines the force effect.</param>
		/// <param name="strength">The strength of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public virtual void DampenForce(Vector3 worldPos, Vector2 size, Texture texture, float strength, float timestep) { }


		/// <summary>
		/// Adds fluid to the <see cref="FluidSimulation"/> at a specified world position in a circular shape.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="amount">The strength of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public void AddFluidCircle(Vector3 worldPos, Vector2 size, float amount, float falloff, int layer, float timestep)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				AddFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, amount, falloff, layer, timestep, m_addFluidCirclePass);
			}
		}

		/// <summary>
		/// Adds fluid to the <see cref="FluidSimulation"/> at a specified world position in a square shape.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="amount">The strength of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public void AddFluidSquare(Vector3 worldPos, Vector2 size, float amount, float falloff, int layer, float timestep)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				AddFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, amount, falloff, layer, timestep, m_addFluidSquarePass);
			}
		}

		protected void AddFluid(CommandBuffer commandBuffer, RenderTexture dest, Vector3 worldPos, Vector2 size, float strength, float exponent, int layer, float dt, int pass)
		{
			Vector2 position = WorldSpaceToUVSpace(worldPos);
			float offset = ghostCells.x / (float)m_activeVelocity.width;
			float scale = ghostCells.y / (float)m_activeVelocity.width;
			position = position * (Vector2.one - Vector2.one * scale) + Vector2.one * offset;
			Vector2 uvSize = WorldSizeToUVSize(size);

			m_externalPropertyBlock.Clear();
			m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
			m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, layer == 0 ? Vector3.right : Vector3.up);
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * dt);
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, exponent);
			m_externalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, dest);
			BlitQuad(commandBuffer, null, dest, m_addFluidMaterial, m_externalPropertyBlock, pass);
		}

		/// <summary>
		/// Set fluid the <see cref="FluidSimulation"/> to a height at a specified world position in a circular shape.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetFluidHeightCircle(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_setFluidHeightCirclePass + layer);
			}
		}

		/// <summary>
		/// Set fluid the <see cref="FluidSimulation"/> to a height at a specified world position in a square shape.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetFluidHeightSquare(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_setFluidHeightSquarePass + layer);
			}
		}

		/// <summary>
		/// Set fluid the <see cref="FluidSimulation"/> to a depth at a specified world position in a circular shape.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetFluidDepthCircle(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_setFluidDepthCirclePass + layer);
			}
		}

		/// <summary>
		/// Set fluid the <see cref="FluidSimulation"/> to a height at a specified world position in a square shape.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetFluidDepthSquare(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_setFluidDepthSquarePass + layer);
			}
		}

		/// <summary>
		/// Stop fluid from going higher than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMinFluidHeightCircle(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_minHeightFluidCirclePass + layer);
			}
		}

		/// <summary>
		/// Stop fluid from going higher than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMinFluidHeightSquare(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_minHeightFluidSquarePass + layer);
			}
		}
		/// <summary>
		/// Stop fluid from going lower than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMaxFluidHeightCircle(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_maxHeightFluidCirclePass + layer);
			}
		}

		/// <summary>
		/// Stop fluid from going lower than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMaxFluidHeightSquare(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_maxHeightFluidSquarePass + layer);
			}
		}

		/// <summary>
		/// Stop fluid from going higher than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMinFluidDepthCircle(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_minDepthFluidCirclePass + layer);
			}
		}

		/// <summary>
		/// Stop fluid from going higher than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMinFluidDepthSquare(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_minDepthFluidSquarePass + layer);
			}
		}
		/// <summary>
		/// Stop fluid from going lower than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMaxFluidDepthCircle(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_maxDepthFluidCirclePass + layer);
			}
		}

		/// <summary>
		/// Stop fluid from going lower than a the set amount in world space.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="size">The size of the fluid area.</param>
		/// <param name="height">The height of the added fluid.</param>
		/// <param name="falloff">The falloff used to control the gradient/shape of the added fluid.</param>
		/// <param name="layer">The layer in which the fluid will be added.</param>
		public void SetMaxFluidDepthSquare(Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space)
		{
			using (new ProfilingScope(m_dynamicCommandBuffer, ProfilingSampler.Get(WaterSimProfileID.ExternalWater)))
			{
				SetFluid(m_dynamicCommandBuffer, platformSupportsFloat32Blend ? m_activeWaterHeight : m_dynamicInput, worldPos, size, height, falloff, layer, space, m_maxDepthFluidSquarePass + layer);
			}
		}

		private void SetFluid(CommandBuffer commandBuffer, RenderTexture dest, Vector3 worldPos, Vector2 size, float height, float falloff, int layer, FluidModifierSpace space, int pass)
		{
			Vector2 position = WorldSpaceToUVSpace(worldPos);
			float offset = ghostCells.x / (float)m_activeVelocity.width;
			float scale = ghostCells.y / (float)m_activeVelocity.width;
			position = position * (Vector2.one - Vector2.one * scale) + Vector2.one * offset;
			Vector2 uvSize = WorldSizeToUVSize(size);

			float yOffset = space == FluidModifierSpace.WorldHeight ? transform.position.y : 0;
			float amount = height;
			m_externalPropertyBlock.Clear();
			m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
			m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, layer == 0 ? Vector3.right : Vector3.up);
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, amount - yOffset);
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, falloff);
			m_externalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, dest);
			m_externalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_terrainHeight);
			BlitQuad(commandBuffer, null, dest, m_addFluidMaterial, m_externalPropertyBlock, pass);
		}

		protected void AddFluidStatic(CommandBuffer commandBuffer, Texture source, Texture current, RenderTexture dest)
		{
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(WaterSimProfileID.AddWater)))
			{
				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(1.0f, 1.0f, 0.5f, 0.5f)); //Focus around the center of the volume. So we need to offset same for global static texture
				m_externalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, current); //Focus around the center of the volume. So we need to offset same for global static texture
				BlitQuad(commandBuffer, source, dest, m_addFluidMaterial, m_externalPropertyBlock, m_addFluidTextureStaticPass);
			}
		}

		protected void AddFluidDynamic(CommandBuffer commandBuffer, Texture source, Texture current, RenderTexture dest)
		{
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(WaterSimProfileID.AddWater)))
			{
				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(1.0f, 1.0f, 0.5f, 0.5f)); //Focus around the center of the volume. So we need to offset same for global static texture
				m_externalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, current); //Focus around the center of the volume. So we need to offset same for global static texture
				BlitQuad(commandBuffer, source, dest, m_addFluidMaterial, m_externalPropertyBlock, m_addFluidTextureDynamicPass);
			}
		}

		/// <summary>
		/// Applies a force effect based on a texture to the <see cref="FluidSimulation"/>.
		/// </summary>
		/// <param name="worldPos">The world position where the fluid is added.</param>
		/// <param name="worldSize">The size of the fluid area.</param> 
		/// <param name="source">The texture that defines the force effect.</param>
		/// <param name="amount">The strength of the force effect.</param>
		/// <param name="timestep">The time delta since the last update.</param>
		public void AddFluid(Vector3 worldPos, Vector2 worldSize, Texture source, float amount, int layer, float timestep)
		{
			AddFluid(m_dynamicCommandBuffer, worldPos, worldSize, source, m_activeWaterHeight, amount, layer, timestep);
		}

		private void AddFluid(CommandBuffer commandBuffer, Vector3 worldPos, Vector2 worldSize, Texture source, RenderTexture dest, float strength, int layer, float dt)
		{
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(WaterSimProfileID.AddWater)))
			{
				Vector2 position = WorldSpaceToUVSpace(worldPos);
				Vector2 uvSize = WorldSizeToUVSize(worldSize);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * dt);
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, layer == 0 ? Vector3.right : Vector3.up);
				BlitQuad(commandBuffer, source, dest, m_addFluidMaterial, m_externalPropertyBlock, m_addFluidTexturePass);
			}
		}

		internal void AddObstacle(CommandBuffer commandBuffer, Vector3 worldPos, Vector3 worldSize, Quaternion rotation, FluidSimulationObstacle.ObstacleShape shape)
		{
			Vector3 rotatedSize = Matrix4x4.Rotate(rotation).MultiplyVector(worldSize);
			Vector2 position = WorldSpaceToUVSpace(worldPos);
			Vector2 uvSize = WorldSizeToUVSize(Vector2.one * rotatedSize.magnitude);

			Matrix4x4 localToWorld = shape == FluidSimulationObstacle.ObstacleShape.Cylinder ? Matrix4x4.Rotate(rotation) : Matrix4x4.Rotate(rotation).inverse;

			m_externalPropertyBlock.Clear();
			m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
			m_externalPropertyBlock.SetMatrix(FluidShaderProperties._Transform, localToWorld);
			m_externalPropertyBlock.SetVector(FluidShaderProperties._Center, worldPos - transform.position);
			m_externalPropertyBlock.SetVector(FluidShaderProperties._Size, worldSize * 0.5f);
			m_externalPropertyBlock.SetVector(FluidShaderProperties._Dimensions, dimension * 0.5f);
			m_externalPropertyBlock.SetVector(FluidShaderProperties._TexelSize, new Vector2(1.0f / m_obstacleHeight.width, 1.0f / m_obstacleHeight.height));
			commandBuffer.DrawProcedural(Matrix4x4.identity, m_obstacleProceduralMaterial, (int)(shape), MeshTopology.Quads, 4, 1, m_externalPropertyBlock);
		}

		internal void GetTemporaryRT(int id, int width, int height, GraphicsFormat format)
		{
			m_dynamicCommandBuffer.GetTemporaryRT(id, width, height, 0, FilterMode.Bilinear, format);
		}

		internal void ReleaseTemporaryRT(int id)
		{
			m_dynamicCommandBuffer.ReleaseTemporaryRT(id);
		}



		/// <summary>
		/// A helper function to easily blit a quad with the specified source material data to a <see cref="RenderTexture"/>.
		/// </summary>
		/// <param name="commandBuffer">The <see cref="CommandBuffer"/> to which the drawing commands will be added.</param>
		/// <param name="src">The source texture to be used on the quad's surface. This can be null, 
		/// in which case the shader will not use a texture.</param>
		/// <param name="dst">The <see cref="RenderTexture"/> where the quad will be drawn. This is the target for the blit operation.</param>
		/// <param name="mat">The <see cref="Material"/> used for rendering the quad. It defines how the quad will be shaded.</param>
		/// <param name="properties">A <see cref="MaterialPropertyBlock"/> containing properties to be sent to the shader.
		/// This allows for setting additional shader properties without modifying the original Material.</param>
		/// <param name="pass">An optional integer specifying which pass to use on the Material. 
		/// Default is 0, which refers to the first pass defined in the shader.</param>
		/// </summary>
		public static void BlitQuad(CommandBuffer commandBuffer, Texture src, RenderTexture dst, Material mat, MaterialPropertyBlock properties, int pass = 0)
		{
			if (src != null)
				properties.SetTexture(FluidShaderProperties._MainTex, src);
			commandBuffer.SetRenderTarget(dst);
			commandBuffer.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Quads, 4, 1, properties);
		}

		private static void BlitQuad(CommandBuffer commandBuffer, RenderTargetIdentifier dst, Material mat, MaterialPropertyBlock properties, int pass = 0)
		{
			commandBuffer.SetRenderTarget(dst);
			commandBuffer.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Quads, 4, 1, properties);
		}

		/// <summary>
		/// A helper function to easily blit a quad with the specified source material data to a <see cref="RenderTexture"/>.
		/// </summary>
		/// <param name="commandBuffer">The <see cref="CommandBuffer"/> to which the drawing commands will be added.</param>
		/// <param name="src">The source texture to be used on the quad's surface. This can be null, 
		/// in which case the shader will not use a texture.</param>
		/// <param name="dst">The <see cref="RenderTexture"/> where the quad will be drawn. This is the target for the blit operation.</param>
		/// <param name="mat">The <see cref="Material"/> used for rendering the quad. It defines how the quad will be shaded.</param>
		/// <param name="properties">A <see cref="MaterialPropertyBlock"/> containing properties to be sent to the shader.
		/// This allows for setting additional shader properties without modifying the original Material.</param>
		/// <param name="pass">An optional integer specifying which pass to use on the Material. 
		/// Default is 0, which refers to the first pass defined in the shader.</param>
		/// </summary>
		public static void BlitQuad(CommandBuffer commandBuffer, int src, RenderTexture dst, Material mat, MaterialPropertyBlock properties, int pass = 0)
		{
			commandBuffer.SetGlobalTexture(FluidShaderProperties._MainTex, src);
			commandBuffer.SetRenderTarget(dst);
			commandBuffer.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Quads, 4, 1, properties);
		}

		/// <summary>
		/// A helper function to easily blit a quad with the specified source material data to multiple <see cref="RenderTexture">RenderTextures</see>.
		/// </summary>
		/// <param name="commandBuffer">The <see cref="CommandBuffer"/> to which the drawing commands will be added.</param>
		/// <param name="src">The source texture to be used on the quad's surface. This can be null, 
		/// in which case the shader will not use a texture.</param>
		/// <param name="dst">The <see cref="RenderTargetIdentifier">RenderTextures</see> where the quad will be drawn. These are the targets for the blit operation.</param>
		/// <param name="depth">The <see cref="RenderTargetIdentifier">depth texture</see> where the quad will be drawn. 
		/// This can be <see cref="RenderTexture.depthBuffer"/> of a <see cref="RenderTexture"/> that has been created without a depth.</param>
		/// <param name="mat">The <see cref="Material"/> used for rendering the quad. It defines how the quad will be shaded.</param>
		/// <param name="properties">A <see cref="MaterialPropertyBlock"/> containing properties to be sent to the shader.
		/// This allows for setting additional shader properties without modifying the original Material.</param>
		/// <param name="pass">An optional integer specifying which pass to use on the Material. 
		/// Default is 0, which refers to the first pass defined in the shader.</param>
		public static void BlitQuad(CommandBuffer commandBuffer, Texture src, RenderTargetIdentifier[] dst, RenderTargetIdentifier depth, Material mat, MaterialPropertyBlock properties, int pass = 0)
		{
			if (src != null)
				properties.SetTexture(FluidShaderProperties._MainTex, src);
			commandBuffer.SetRenderTarget(dst, depth);
			commandBuffer.DrawProcedural(Matrix4x4.identity, mat, pass, MeshTopology.Quads, 4, 1, properties);
		}

	}
}