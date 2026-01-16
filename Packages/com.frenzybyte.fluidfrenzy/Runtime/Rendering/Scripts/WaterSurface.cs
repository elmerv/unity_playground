using UnityEngine;

namespace FluidFrenzy
{
	/// <summary>
	/// WaterSurface is an extension of the <see cref="FluidRenderer"/> component that specifically deals with rendering water-related elements of the fluid simulation, such as <see cref="FoamLayer">foam</see>. 
	/// It accomplishes this by assigning the currently active rendering layers to its assigned material.
	/// </summary>
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_rendering_components/#water-surface")]
	public class WaterSurface : FluidRenderer
	{
		/// <summary>
		/// A Foam Layer component whose foam mask to apply for foam rendering effects on the water material.
		/// </summary>
		public FoamLayer foamLayer;

		// Start is called before the first frame update
		protected override void Start()
		{
			base.Start();
		}

		// Update is called once per frame
		protected override void Update()
		{
			base.Update();

			// Perform the blit operation
			if (foamLayer)
			{
				m_renderMaterial.EnableKeyword("_FOAMMASK_ON");
				m_renderMaterial.SetTexture(FluidShaderProperties._FluidFoamField, foamLayer.activeLayer);
				m_renderMaterial.SetVector(FluidShaderProperties._FluidFoamField_ST, foamLayer.textureST);	
			}
			else
			{
				m_renderMaterial.DisableKeyword("_FOAMMASK_ON");
			}

			//hdrpWater.customMaterial = m_renderMaterial;

			//Due to a bug in Unity 2023.2 CopyMatchingPropertiesFromMaterial seems to be applying a gamma curve and corrupting the colors.
#if UNITY_2023_2
			//m_renderMaterial.SetColor(FluidShaderProperties._WaterColor, fluidMaterial.GetColor(FluidShaderProperties._WaterColor));
			//m_renderMaterial.SetColor(FluidShaderProperties._ScatterColor, fluidMaterial.GetColor(FluidShaderProperties._ScatterColor));
#endif
		}

#if UNITY_EDITOR
		protected override bool UpdateDebugMaterial()
		{
			if (base.UpdateDebugMaterial() && foamLayer)
			{
				if (m_debugMode == DebugMode.Foam)
					m_debugMaterial.EnableKeyword("WATER_FOAM");
				m_debugMaterial.SetTexture(FluidShaderProperties._FluidFoamField, foamLayer.activeLayer);
				m_debugMaterial.SetVector(FluidShaderProperties._FluidFoamField_ST, foamLayer.textureST);
				return true;
			}
			return false;
		}
#endif
	}
}