using UnityEngine;
using UnityEngine.Rendering;

namespace FluidFrenzy
{
	/// <summary>
	/// The <see cref="TerraformLayer"/> is an extension of the <see cref="ErosionLayer"/> which allows ‘god game-like’ features to mix fluids into terrain rock, emit particles when fluids mix, and change terrain types using the <see cref="TerrainModifier"/> by modifying the terrain heightmap and splatmap. 
	/// The current support of this layer is the mixing of water and lava to create terrain, adding different terrain types by writing to the terrain heightmap and splatmap, and based on user input and the spawning of particles when fluids mix.
	/// Note: This component lives on a GameObject but also needs to be added to the Layers list of the Fluid Simulation.
	/// </summary>
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#terraform-layer")]
	public class TerraformLayer : ErosionLayer
	{
		/// <summary>
		/// enables/disables fluid mixing of multi-layered fluid simulations. 
		/// When enabled two fluids occupying the same cell will start mixing together. 
		/// In the case of this simulation mixing of water and lava occurs by turning the fluids into rocky terrain.
		/// </summary>
		public bool fluidMixing = true;

		/// <summary>
		/// Adjusts the rate at which the fluids mix. Higher values mean faster mixing.
		/// </summary>
		public float fluidMixRate = 1;

		/// <summary>
		/// adjusts the amount of terrain to be added when two fluids mix. You can use this value if you want to have more or less terrain added when fluids mix. **Mix Scale** 1 means for every unit of fluid being mixed, the same amount is added to the terrain. 
		/// Any <see cref="fluidMixScale">mix scale</see> below 1 causes fewer units of terrain to be added, any <see cref="fluidMixScale">mix scale</see> higher than 1 causes more units of terrain to be added.
		/// </summary>
		public float fluidMixScale = 1;

		/// <summary>
		/// Adjusts the rate at which terrain height from mixed fluids is added to the terrain heightmap.
		/// </summary>
		public float depositRate = 3.0f;

		/// <summary>
		/// Defines the behavior and visual control of the particles that spawn when fluids mix. 
		/// This can be used to spawn steam particles when lava and water touch. You can tweak the color, lifetime, and movement in these settings.
		/// </summary>
		public FluidParticleSystem fluidParticles;

		/// <summary>
		/// Sets the spawn delay when the next particles spawn when fluids mix in seconds. A lower emission rate means more particles will be spawned.
		/// </summary>
		public float emissionRate = 1;

		protected Material m_terraformMaterial = null;
		private int m_terraformFluidMixPass;

		private RenderTexture m_modifyLayer0 = null;
		private RenderTexture m_modifyLayer1 = null;

		private RenderTexture m_splatmap0 = null;
		private RenderTexture m_splatmap1 = null;

		protected RenderTargetIdentifier[] m_modifyMRT = null;

		private bool m_supportsParticles = true;
		public override void Awake()
		{
			base.Awake();
			m_terraformMaterial = new Material(Shader.Find("Hidden/FluidFrenzy/TerraForm"));
			m_terraformFluidMixPass = m_terraformMaterial.FindPass("FluidMix");
			m_modifyMRT = new RenderTargetIdentifier[3];
			m_supportsParticles = Application.platform != RuntimePlatform.WebGLPlayer && SystemInfo.supportedRandomWriteTargetCount > 2;
		}

		public override void ResetLayer(FluidSimulation simulation)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			simulation.BlitRenderDataToSimulation(m_commandBuffer, (m_parentSimulation.simpleTerrain as TerraformTerrain).renderSplatmap, m_splatmap0);
			base.ResetLayer(simulation);
		}

		public override void OnDestroy()
		{
			GraphicsHelpers.ReleaseSimulationRT(m_modifyLayer0);
			GraphicsHelpers.ReleaseSimulationRT(m_modifyLayer1);
			GraphicsHelpers.ReleaseSimulationRT(m_splatmap0);
			GraphicsHelpers.ReleaseSimulationRT(m_splatmap1);

			Destroy(m_terraformMaterial);

			if (m_supportsParticles)
			{ 
				fluidParticles.Destroy();
			}
			base.OnDestroy();
		}

		public override void CopyFrom(FluidLayer source)
		{
			base.CopyFrom(source);

			TerraformLayer sourceLayer = source as TerraformLayer;
			fluidMixing = sourceLayer.fluidMixing;
			fluidMixRate = sourceLayer.fluidMixRate;
			fluidMixScale = sourceLayer.fluidMixRate;
			depositRate = sourceLayer.depositRate;
			fluidParticles = sourceLayer.fluidParticles;
			emissionRate = sourceLayer.emissionRate;
		}
		public override void Init(FluidSimulation simulation)
		{
			base.Init(simulation);

			Vector2Int numSimulationCells = simulation.numSimulationCells;

			m_modifyLayer0 = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.ARGBHalf, true, name: "LayerModify_0");
			m_modifyLayer1 = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.ARGBHalf, true, name: "LayerModify_1");

			if (m_terrainSupportsTerraform)
			{
				m_splatmap0 = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.ARGB32, true, name: "Splatmap_0");
				m_splatmap1 = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.ARGB32, true, name: "Splatmap_1");
			}
			else
			{
				m_terraformMaterial.EnableKeyword("_FLUID_UNITY_TERRAIN");
			}

			if (m_supportsParticles)
			{
				fluidParticles.Init(FluidParticleSystem.UpdateMode.Generic, simulation);
			}
		}

		public void LateUpdate()
		{
			if (m_supportsParticles)
			{
				fluidParticles.Render();
			}
		}

		protected override void Process(FluidSimulation simulation, float deltaTime)
		{
			base.Process(simulation, deltaTime);
			UpdateTerraforming(simulation, deltaTime);
		}

		private void UpdateTerraforming(FluidSimulation simulation, float deltaTime)
		{
			using (new ProfilingScope(m_commandBuffer, ProfilingSampler.Get(WaterSimProfileID.Terraforming)))
			{
				if (simulation.multiLayeredFluid && fluidMixing)
				{
					if (m_supportsParticles)
					{
						using (new ProfilingScope(m_commandBuffer, ProfilingSampler.Get(WaterSimProfileID.Terraforming_Particles)))
						{
							fluidParticles.Process(m_commandBuffer, deltaTime);
						}
					}
					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, simulation.fluidHeight);

					m_internalPropertyBlock.SetTexture(FluidShaderProperties._LayerModify, m_modifyLayer0);
					if (m_terrainSupportsTerraform)
					{
						m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
						m_internalPropertyBlock.SetTexture(FluidShaderProperties._Splatmap, m_splatmap0);
					}
					else
					{
						m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, simulation.terrainHeight);
					}

					m_internalPropertyBlock.SetFloat(FluidShaderProperties._MixRate, fluidMixRate * deltaTime);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._MixScale, fluidMixScale);

					if (m_supportsParticles)
					{
						m_internalPropertyBlock.SetConstantBuffer("ParticleEmitter0", fluidParticles.emitterDescBuffer, 0, fluidParticles.emitterDescBuffer.stride);
						m_internalPropertyBlock.SetFloat(FluidShaderProperties._ParticleEmissionRate, emissionRate);
						m_commandBuffer.SetRandomWriteTarget(3, fluidParticles.freeParticleIndices);
						m_commandBuffer.SetRandomWriteTarget(4, fluidParticles.particleBuffer);
					}
					if (m_terrainSupportsTerraform)
					{
						m_modifyMRT[0] = simulation.nextFluidHeight;
						m_modifyMRT[1] = m_modifyLayer1;
						m_modifyMRT[2] = m_splatmap1;
						FluidSimulation.BlitQuad(m_commandBuffer, null, m_modifyMRT, m_modifyLayer1.depthBuffer, m_terraformMaterial, m_internalPropertyBlock, m_terraformFluidMixPass);
					}
					else
					{
						m_mrt[0] = simulation.nextFluidHeight;
						m_mrt[1] = m_modifyLayer1;
						FluidSimulation.BlitQuad(m_commandBuffer, null, m_mrt, m_modifyLayer1.depthBuffer, m_terraformMaterial, m_internalPropertyBlock, m_terraformFluidMixPass);
					}
					m_commandBuffer.ClearRandomWriteTargets();
					simulation.SwapFluidRT();

					FluidSimulation.Swap(ref m_modifyLayer0, ref m_modifyLayer1);

					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._LayerModify, m_modifyLayer0);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._MixDepositRate, depositRate * deltaTime);
					if (m_terrainSupportsTerraform)
					{
						m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);

						m_mrt[0] = m_modifyLayer1;
						m_mrt[1] = m_nextTerrainheight;
						FluidSimulation.BlitQuad(m_commandBuffer, null, m_mrt, m_modifyLayer1.depthBuffer, m_terraformMaterial, m_internalPropertyBlock, 1);
					}
					else
					{
						m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, simulation.terrainHeight);
						FluidSimulation.BlitQuad(m_commandBuffer, null, m_modifyLayer1, m_terraformMaterial, m_internalPropertyBlock, 1);
					}

					FluidSimulation.Swap(ref m_modifyLayer0, ref m_modifyLayer1);

					if (m_terrainSupportsTerraform)
					{
						SwapTerrainRT();
						FluidSimulation.Swap(ref m_splatmap0, ref m_splatmap1);
						simulation.BlitSimulationToRenderData(m_commandBuffer, m_splatmap0, (m_parentSimulation.simpleTerrain as TerraformTerrain).renderSplatmap);
					}
				}
			}
		}

		public override void AddTerrain(Vector3 worldPos, Vector2 size, float strength, float exponent, int layer, int splatchannel, float dt)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			base.AddTerrain(worldPos, size, strength, exponent, layer, splatchannel, dt);

			if (layer > 0) return;
			Vector2 position = m_parentSimulation.WorldSpaceToUVSpace(worldPos);
			Vector2 uvSize = m_parentSimulation.WorldSizeToUVSize(size);

			m_externalPropertyBlock.Clear();
			m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * dt);
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, exponent);

			Vector4 mask = Vector4.zero;
			mask[splatchannel] = 1;
			m_externalPropertyBlock.SetVector(FluidShaderProperties._SplatmapMask, mask);

			m_externalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, m_activeTerrainheight);
			FluidSimulation.BlitQuad(m_commandBuffer, null, m_splatmap0, m_addTerrainMaterial, m_externalPropertyBlock, m_addSplatmapCirclePass);
			FluidSimulation.BlitQuad(m_commandBuffer, null, m_splatmap0, m_addTerrainMaterial, m_externalPropertyBlock, m_subSplatmapCirclePass);
		}

	}
}