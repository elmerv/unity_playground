using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FluidFrenzy;

namespace FluidFrenzy.Samples
{
	public class SpawnFluidSimulation : MonoBehaviour
	{
		public Terrain targetTerrain;
		public Material lavaMaterial;
		public FluxFluidSimulationSettings fluidSettings;
		public FluidFlowMappingSettings flowSettings;

		private GameObject m_simulationParent;
		private GameObject m_fluidRenderer;
		// Start is called before the first frame update
		void Start()
		{
			m_simulationParent = new GameObject("Simulation", typeof(FluxFluidSimulation));
			m_simulationParent.transform.SetParent(targetTerrain.transform);
			if (m_simulationParent.TryGetComponent(out FluxFluidSimulation simulation))
			{
				simulation.dimension = new Vector2(targetTerrain.terrainData.size.x, targetTerrain.terrainData.size.z); ;
				simulation.settings = fluidSettings;
				simulation.initialFluidHeight = 0;
				FluidFlowMapping flowmapping = simulation.AddFluidLayer(typeof(FluidFlowMapping)) as FluidFlowMapping;
				flowmapping.settings = flowSettings;

				m_fluidRenderer = new GameObject("Fluid Renderer", typeof(LavaSurface));
				m_fluidRenderer.transform.SetParent(m_simulationParent.transform, false);
				if (m_fluidRenderer.TryGetComponent(out LavaSurface lavaSurface))
				{
					lavaSurface.simulation = simulation;
					lavaSurface.fluidMaterial = lavaMaterial;
					lavaSurface.flowMapping = flowmapping;
					lavaSurface.generateHeatLut = true;
					lavaSurface.heat = LavaSurface.DefaultHeatLUT();
					lavaSurface.surfaceProperties = new ISurfaceRenderer.RenderProperties(ISurfaceRenderer.RenderMode.MeshRenderer, simulation ? simulation.dimension : Vector2.one, fluidSettings.numberOfCells, Vector2Int.one * 8, Vector2Int.one * 8, 1, new Vector2Int(0, 15), ISurfaceRenderer.RenderProperties.Version);
				}

				simulation.SetTerrain(targetTerrain, true, true);
			}
		}
	}
}