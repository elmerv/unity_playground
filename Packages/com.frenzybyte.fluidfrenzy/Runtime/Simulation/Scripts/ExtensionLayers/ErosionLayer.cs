using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="ErosionLayer"/> is an extension layer that can be attached to the <see cref="FluidSimulation"/>. 
	/// It makes modifications to the terrain based on the current state of the simulation by applying hydraulic and slippage erosion. 
	/// Erosion strength depends on the settings, fluid height, and fluid velocity.
	/// The modifications made by this layer automatically get applied back to the <see cref="SimpleTerrain"/>/<see cref="TerraformTerrain"/> and <see cref="FluidSimulation"/>.
	/// Note: This component lives on a GameObject but also needs to be added to the Layers list of the Fluid Simulation.
	/// </summary>
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#erosion-layer")]
	public class ErosionLayer : FluidLayer
	{
		/// <summary>
		/// Enables/disables erosion caused by slippage of materials. When enabled the top layer of the terrain smooths over time due to erosion.
		/// </summary>
		public bool slippage = true;
		/// <summary>
		/// Adjusts the angle at which the slippage should happen. Any terrain angle higher than this value will smooth due to slippage.
		/// </summary>
		public float slippageAngle = 15;
		/// <summary>
		/// Adjusts how smooth the terrain becomes, higher values make the terrain smoother.
		/// </summary>
		public float slopeSmoothness = 5;

		/// <summary>
		/// Enables/Disables hydraulic erosion caused by fluids flowing over the top layer of the terrain. Faster-flowing fluids erode the terrain faster.
		/// </summary>
		public bool hydraulicErosion = true;
		/// <summary>
		/// Adjusts the amount of sediment every cell in the sediment map can contain before the erosion stops in this area.
		/// </summary>
		public float maxSediment = 1;
		/// <summary>
		/// Adjusts the rate at which the terrain will erode. Higher values mean faster erosion, as long as there is room in the sediment map.
		/// </summary>
		public float sedimentDissolveRate = 1;
		/// <summary>
		/// Adjusts the rate sediment gets deposited back into the terrain when it settles due to slow velocity or when the maximum amount of sediment in the cell is reached.
		/// </summary>
		public float sedimentDepositRate = 1;
		/// <summary>
		/// Adjusts the rate of hydraulic eroson on slopes. 
		/// Steeper slopes have stronger hydraulic erosion. Changing the **Min Tilt Angle** causes flat surfaces to have erosion at higher rates. <br/>
		/// 0 means no erosion on flatter surfaces<br/>
		/// 1 is full erosion on flatter surfaces.
		/// </summary>
		public float minTiltAngle = 0;
		/// <summary>
		/// Adjusts the advection speed of the sediment in the eroded sediment map. Higher values transport the sediment farther through the world before depositing. 
		/// </summary>
		/// <remarks>*Note: higher values transport sediment further, but this may cause sediment to be lost as the erosion simulation is not mass conserving. 
		/// Sediment may reach areas where there is no fluid, or leave the simulation*</remarks>
		public float sedimentAdvectionSpeed = 0.01f;

		protected MaterialPropertyBlock m_internalPropertyBlock = null;
		protected MaterialPropertyBlock m_externalPropertyBlock = null;

		private Material m_erosionMaterial = null;
		private int m_erosionMaxSlippagePass;
		private int m_erosionErosionOutflowPass;
		private int m_erosionErosionApplyPass;
		private int m_erosionSedimentPass;
		private int m_erosionAdvectSedimentPass;
		private int m_erosionCopyTerrainPass;
		private int m_erosionCombineTerrainPass;
		private int m_addTerrainDynamicPass;

		protected Material m_addTerrainMaterial = null;
		protected int m_addTerrainCirclePass;
		protected int m_addSplatmapCirclePass;
		protected int m_subSplatmapCirclePass;
		protected int m_addTerrainTexturePass;
		protected int m_maxTerrainTexturePass;
		protected int m_maxTerrainTextureNoBlendPass;

		protected CommandBuffer m_commandBuffer;

		protected RenderTexture m_activeTerrainheight = null;
		protected RenderTexture m_nextTerrainheight = null;
		protected RenderTexture m_dynamicInput = null;
		private RenderTexture m_slippage = null;
		private RenderTexture m_outFlow = null;
		private RenderTexture m_sediment0 = null;
		private RenderTexture m_sediment1 = null;
		protected RenderTargetIdentifier[] m_mrt = null;
		private bool m_platformSupportsFloat32Blend = true;
		protected bool m_terrainSupportsTerraform = true;

		public override void Awake()
		{
			m_erosionMaterial = new Material(Shader.Find("Hidden/FluidFrenzy/Erosion"));
			m_erosionMaxSlippagePass = m_erosionMaterial.FindPass("MaxSlippage");
			m_erosionErosionOutflowPass = m_erosionMaterial.FindPass("ErosionOutflow");
			m_erosionErosionApplyPass = m_erosionMaterial.FindPass("ErosionApply");
			m_erosionSedimentPass = m_erosionMaterial.FindPass("Sediment");
			m_erosionAdvectSedimentPass = m_erosionMaterial.FindPass("AdvectSediment");
			m_erosionCopyTerrainPass = m_erosionMaterial.FindPass("CopyTerrain");
			m_erosionCombineTerrainPass = m_erosionMaterial.FindPass("CombineTerrain");
			m_addTerrainMaterial = new Material(Shader.Find("Hidden/FluidFrenzy/AddTerrain"));
			m_addTerrainCirclePass = m_addTerrainMaterial.FindPass("AddTerrainCircle");
			m_addSplatmapCirclePass = m_addTerrainMaterial.FindPass("AddSplatmapCircle");
			m_subSplatmapCirclePass = m_addTerrainMaterial.FindPass("SubSplatmapCircle");
			m_addTerrainTexturePass = m_addTerrainMaterial.FindPass("AddTerrainTexture");
			m_maxTerrainTexturePass = m_addTerrainMaterial.FindPass("MaxTerrainTexture");
			m_maxTerrainTextureNoBlendPass = m_addTerrainMaterial.FindPass("MaxTerrainTextureNoBlend");
			m_addTerrainDynamicPass = m_addTerrainMaterial.FindPass("AddTerrainDynamic");

			m_mrt = new RenderTargetIdentifier[2];

			m_commandBuffer = new CommandBuffer();
			m_commandBuffer.name = "Erosionlayer";
			m_internalPropertyBlock = new MaterialPropertyBlock();
			m_externalPropertyBlock = new MaterialPropertyBlock();
		}

		public override void CopyFrom(FluidLayer source)
		{
			ErosionLayer sourceLayer = source as ErosionLayer;

			slippage = sourceLayer.slippage;
			slippageAngle = sourceLayer.slippageAngle;
			slopeSmoothness = sourceLayer.slopeSmoothness;
			hydraulicErosion = sourceLayer.hydraulicErosion;
			maxSediment = sourceLayer.maxSediment;
			sedimentDissolveRate = sourceLayer.sedimentDissolveRate;
			sedimentDepositRate = sourceLayer.sedimentDepositRate;
			minTiltAngle = sourceLayer.minTiltAngle;
			sedimentAdvectionSpeed = sourceLayer.sedimentAdvectionSpeed;
		}

		public override void Init(FluidSimulation simulation)
		{
			base.Init(simulation);
			m_platformSupportsFloat32Blend = simulation.platformSupportsFloat32Blend;
			m_terrainSupportsTerraform = simulation.terrainType == FluidSimulation.TerrainType.SimpleTerrain;
			Vector2Int numSimulationCells = simulation.numSimulationCells;

			if (m_terrainSupportsTerraform)
			{
				m_activeTerrainheight = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.RGFloat, true, name: "Terrain_1");
				m_nextTerrainheight = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.RGFloat, true, name: "Terrain_2");
				m_outFlow = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.ARGBHalf, name: "ErosionOutflow");
				m_slippage = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.RHalf, name: "ErosionSlippage");
				m_sediment0 = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.RHalf, name: "Sediment0");
				m_sediment1 = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.RHalf, name: "Sediment1");

				if (!m_platformSupportsFloat32Blend)
				{
					m_dynamicInput = GraphicsHelpers.CreateSimulationRT(numSimulationCells.x, numSimulationCells.y, RenderTextureFormat.RGHalf, true, name: "DynamicTerrainInput");
				}
			}
		}

		public override void ResetLayer(FluidSimulation simulation)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			Texture heightmap = null;
			float heightmapScale = 0;

			Vector4 uvScaleOffset = Vector2.one;
			simulation.GetSourceHeightmapData(ref heightmap, ref heightmapScale, ref uvScaleOffset);
			simulation.CopyTerrainToSimulation(heightmap, heightmapScale, uvScaleOffset, false, m_activeTerrainheight);
			simulation.CopyTerrainToSimulation(heightmap, heightmapScale, uvScaleOffset, false, m_nextTerrainheight);

			Vector2 texelOffset = new Vector2(1.0f / m_activeTerrainheight.width, 1.0f / m_activeTerrainheight.height);
			Vector4 blitScale = new Vector4(1 - texelOffset.x * simulation.ghostCells2.x,
											1 - texelOffset.y * simulation.ghostCells2.y,
											texelOffset.x * simulation.ghostCells.x,
											texelOffset.y * simulation.ghostCells.y);

			m_internalPropertyBlock.Clear();
			m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
			m_internalPropertyBlock.SetTexture(FluidShaderProperties._Obstacles, simulation.obstaclesHeight);
			m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, blitScale);
			m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, blitScale);
			FluidSimulation.BlitQuad(m_commandBuffer, null, simulation.terrainHeight, m_erosionMaterial, m_internalPropertyBlock, m_erosionCombineTerrainPass);

			Graphics.ExecuteCommandBuffer(m_commandBuffer);
			m_commandBuffer.Clear();

			RenderTexture.active = m_sediment0;
			GL.Clear(false, true, Color.clear);

			RenderTexture.active = m_sediment1;
			GL.Clear(false, true, Color.clear);

			RenderTexture.active = m_slippage;
			GL.Clear(false, true, Color.clear);

			RenderTexture.active = m_outFlow;
			GL.Clear(false, true, Color.clear);			
			
			if (!m_platformSupportsFloat32Blend)
			{
				RenderTexture.active = m_dynamicInput;
				GL.Clear(false, true, Color.clear);
			}
		}

		public override void OnDestroy()
		{
			GraphicsHelpers.ReleaseSimulationRT(m_activeTerrainheight);
			GraphicsHelpers.ReleaseSimulationRT(m_nextTerrainheight);
			GraphicsHelpers.ReleaseSimulationRT(m_slippage);
			GraphicsHelpers.ReleaseSimulationRT(m_sediment0);
			GraphicsHelpers.ReleaseSimulationRT(m_sediment1);
			GraphicsHelpers.ReleaseSimulationRT(m_outFlow);
			GraphicsHelpers.ReleaseSimulationRT(m_dynamicInput);
			Destroy(m_erosionMaterial);
			Destroy(m_addTerrainMaterial);
		}

		public override void Step(FluidSimulation simulation, float deltaTime, int numSteps)
		{
			Process(simulation, deltaTime);

			if (m_terrainSupportsTerraform)
			{
				using (new ProfilingScope(m_commandBuffer, ProfilingSampler.Get(WaterSimProfileID.CopyTerrain)))
				{
					RenderTexture terrainTarget = simulation.simpleTerrain.renderHeightmap;
					Vector2 texelOffset = new Vector2(1.0f / m_activeTerrainheight.width, 1.0f / m_activeTerrainheight.height);
					Vector4 blitScale = new Vector4(1 - texelOffset.x * simulation.ghostCells2.x,
													1 - texelOffset.y * simulation.ghostCells2.y,
													texelOffset.x * simulation.ghostCells.x,
													texelOffset.y * simulation.ghostCells.y);

					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, blitScale);
					FluidSimulation.BlitQuad(m_commandBuffer, null, terrainTarget, m_erosionMaterial, m_internalPropertyBlock, m_erosionCopyTerrainPass);

					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._Obstacles, simulation.obstaclesHeight);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, blitScale);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, blitScale);
					FluidSimulation.BlitQuad(m_commandBuffer, null, simulation.terrainHeight, m_erosionMaterial, m_internalPropertyBlock, m_erosionCombineTerrainPass);
				}
			}

			Graphics.ExecuteCommandBuffer(m_commandBuffer);
			m_commandBuffer.Clear();
		}

		protected virtual void Process(FluidSimulation simulation, float deltaTime)
		{
			UpdateErosion(simulation, deltaTime);
		}

		private void RefreshTerrain(FluidSimulation simulation)
		{
			float heightmapScale = 1;
			Vector4 uvScaleOffset = Vector2.one;
			Texture heightmap = simulation.simpleTerrain.renderHeightmap;
			simulation.CopyTerrainToSimulation(heightmap, heightmapScale, uvScaleOffset, false, m_activeTerrainheight);
		}

		private void UpdateErosion(FluidSimulation simulation, float deltaTime)
		{

			if (!m_terrainSupportsTerraform)
			{
				return;
			}

			if (simulation.simpleTerrain.reloadedTerrain)
			{
				RefreshTerrain(simulation);
				simulation.simpleTerrain.reloadedTerrain = false;
			}

			UpdateTerrainModifiers(simulation, deltaTime);
			using (new ProfilingScope(m_commandBuffer, ProfilingSampler.Get(WaterSimProfileID.Erosion)))
			{
				if (!m_platformSupportsFloat32Blend)
				{
					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					FluidSimulation.BlitQuad(m_commandBuffer, m_dynamicInput, m_nextTerrainheight, m_addTerrainMaterial, m_internalPropertyBlock, m_addTerrainDynamicPass);
					SwapTerrainRT();
				}

				float cellSizeWS = simulation.dimension.x / m_activeTerrainheight.width;
				float texelWS = simulation.dimension.x / m_activeTerrainheight.width;
				float angle = Mathf.Deg2Rad * slippageAngle;
				float maxHeightDif = Mathf.Tan(angle) * cellSizeWS;
				if (slippage)
				{
					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._MaxHeightDif, maxHeightDif);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._SlopeSmoothness, slopeSmoothness);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					FluidSimulation.BlitQuad(m_commandBuffer, null, m_slippage, m_erosionMaterial, m_internalPropertyBlock, m_erosionMaxSlippagePass);

					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._MaxHeightField, m_slippage);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._ErosionOutflowRate, simulation.settings.acceleration);
					FluidSimulation.BlitQuad(m_commandBuffer, null, m_outFlow, m_erosionMaterial, m_internalPropertyBlock, m_erosionErosionOutflowPass);

					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._OutflowField, m_outFlow);
					FluidSimulation.BlitQuad(m_commandBuffer, null, m_nextTerrainheight, m_erosionMaterial, m_internalPropertyBlock, m_erosionErosionApplyPass);
					SwapTerrainRT();
				}

				if (hydraulicErosion)
				{
					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, m_activeTerrainheight);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, simulation.fluidHeight);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._SedimentField, m_sediment0);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._VelocityField, simulation.velocityTexture);

					m_internalPropertyBlock.SetFloat(FluidShaderProperties._SedimentMax, maxSediment);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._DissolveRate, sedimentDissolveRate * deltaTime);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._DepositRate, sedimentDepositRate * deltaTime);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._MinTiltAngle, minTiltAngle);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._TexelWorldSize, texelWS);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._VelocityBlitScaleBias, simulation.velocityTextureST);

					m_mrt[0] = m_nextTerrainheight;
					m_mrt[1] = m_sediment1;
					FluidSimulation.BlitQuad(m_commandBuffer, null, m_mrt, m_sediment1.depthBuffer, m_erosionMaterial, m_internalPropertyBlock, m_erosionSedimentPass);
					SwapTerrainRT();

					m_internalPropertyBlock.Clear();
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._VelocityField, simulation.velocityTexture);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._SedimentField, m_sediment1);
					m_internalPropertyBlock.SetFloat(FluidShaderProperties._AdvectScale, sedimentAdvectionSpeed / simulation.dimension.x);
					m_internalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, simulation.fluidHeight);
					m_internalPropertyBlock.SetVector(FluidShaderProperties._VelocityBlitScaleBias, simulation.velocityTextureST);
					FluidSimulation.BlitQuad(m_commandBuffer, null, m_sediment0, m_erosionMaterial, m_internalPropertyBlock, m_erosionAdvectSedimentPass);
				}
			}
		}

		private void UpdateTerrainModifiers(FluidSimulation simulation, float dt)
		{
			if (!m_platformSupportsFloat32Blend)
			{
				m_commandBuffer.SetRenderTarget(m_dynamicInput);
				m_commandBuffer.ClearRenderTarget(false, true, Color.clear);
			}
			foreach (TerrainModifier input in TerrainModifier.terrainModifiers)
			{
				if (input.isActiveAndEnabled)
				{
					input.Process(this, dt);
				}
			}
		}

		public void AddTerrain(Vector3 worldPos, Vector2 worldSize, Texture source, float strength, int layer, float dt)
		{
			AddTerrain(m_commandBuffer, worldPos, worldSize, source, m_platformSupportsFloat32Blend ? m_activeTerrainheight : m_dynamicInput, strength, layer, dt);
		}

		public void MaxTerrain(Vector3 worldPos, Vector2 worldSize, Texture source, float strength, int layer, float progress)
		{
			if (m_platformSupportsFloat32Blend)
			{
				MaxTerrain(m_commandBuffer, worldPos, worldSize, source, m_activeTerrainheight, strength, layer, progress);
			}
			else
			{
				MaxTerrainNoBlend(m_commandBuffer, worldPos, worldSize, source, m_activeTerrainheight, m_nextTerrainheight, strength, layer, progress);
				SwapTerrainRT();
			}
		}

		private void AddTerrain(CommandBuffer commandBuffer, Vector3 worldPos, Vector2 worldSize, Texture source, RenderTexture dest, float strength, int layer, float dt)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(WaterSimProfileID.AddWater)))
			{
				Vector2 position = m_parentSimulation.WorldSpaceToUVSpace(worldPos);
				Vector2 uvSize = m_parentSimulation.WorldSizeToUVSize(worldSize);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * dt);
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, layer == 0 ? Vector3.right : Vector3.up);
				FluidSimulation.BlitQuad(commandBuffer, source, dest, m_addTerrainMaterial, m_externalPropertyBlock, m_addTerrainTexturePass);
			}
		}

		private void MaxTerrain(CommandBuffer commandBuffer, Vector3 worldPos, Vector2 worldSize, Texture source, RenderTexture dest, float strength, int layer, float progress)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(WaterSimProfileID.AddWater)))
			{
				Vector2 position = m_parentSimulation.WorldSpaceToUVSpace(worldPos);
				Vector2 uvSize = m_parentSimulation.WorldSizeToUVSize(worldSize);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength);
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, progress);
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, layer == 0 ? Vector3.right : Vector3.up);
				FluidSimulation.BlitQuad(commandBuffer, source, dest, m_addTerrainMaterial, m_externalPropertyBlock, m_maxTerrainTexturePass);
			}
		}

		private void MaxTerrainNoBlend(CommandBuffer commandBuffer, Vector3 worldPos, Vector2 worldSize, Texture source, RenderTexture current, RenderTexture dest, float strength, int layer, float progress)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			using (new ProfilingScope(commandBuffer, ProfilingSampler.Get(WaterSimProfileID.Erosion)))
			{
				Vector2 position = m_parentSimulation.WorldSpaceToUVSpace(worldPos);
				Vector2 uvSize = m_parentSimulation.WorldSizeToUVSize(worldSize);

				m_externalPropertyBlock.Clear();
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength);
				m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, progress);
				m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
				m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, layer == 0 ? Vector3.right : Vector3.up);
				m_externalPropertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, current);
				FluidSimulation.BlitQuad(commandBuffer, source, dest, m_addTerrainMaterial, m_externalPropertyBlock, m_maxTerrainTextureNoBlendPass);
			}
		}

		public virtual void AddTerrain(Vector3 worldPos, Vector2 size, float strength, float exponent, int layer, int splatchannel, float dt)
		{
			if (!m_terrainSupportsTerraform)
			{
				return;
			}
			Vector2 position = m_parentSimulation.WorldSpaceToUVSpace(worldPos);
			Vector2 uvSize = m_parentSimulation.WorldSizeToUVSize(size);

			m_externalPropertyBlock.Clear();
			m_externalPropertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, new Vector4(uvSize.x, uvSize.y, position.x, position.y));
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseStrength, strength * dt);
			m_externalPropertyBlock.SetFloat(FluidShaderProperties._IncreaseExponent, exponent);
			if (layer == 0)
				m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, new Vector4(1, 0, 0, 0));
			else if (layer == 1)
				m_externalPropertyBlock.SetVector(FluidShaderProperties._LayerMask, new Vector4(0, 1, 0, 0));

			if(!m_platformSupportsFloat32Blend)
				m_externalPropertyBlock.SetTexture(FluidShaderProperties._FluidHeightField, m_dynamicInput);
			FluidSimulation.BlitQuad(m_commandBuffer, null, m_platformSupportsFloat32Blend ? m_activeTerrainheight : m_dynamicInput, m_addTerrainMaterial, m_externalPropertyBlock, m_addTerrainCirclePass);
		}

		public void SwapTerrainRT()
		{
			FluidSimulation.Swap(ref m_activeTerrainheight, ref m_nextTerrainheight);
		}

		public override RenderTexture GetDebugBuffer(FluidSimulation.DebugBuffer buffer)
		{
			switch (buffer)
			{
				case FluidSimulation.DebugBuffer.Sediment:
					return m_sediment0;				
				case FluidSimulation.DebugBuffer.Slippage:
					return m_slippage;
			}
			return null;
		}

		public override IEnumerable<FluidSimulation.DebugBuffer> EnumerateBuffers()
		{
			yield return FluidSimulation.DebugBuffer.Sediment;
			yield return FluidSimulation.DebugBuffer.Slippage;
		}
	}
}