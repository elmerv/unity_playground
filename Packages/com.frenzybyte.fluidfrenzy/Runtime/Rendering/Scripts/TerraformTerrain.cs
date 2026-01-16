using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy
{
	/// <summary>
	/// The <see cref="TerraformTerrain"/> component is an extension of the <see cref="SimpleTerrain"/> component. It adds an extra splat map that the <see cref="TerraformLayer"/> makes modifications to. 
	/// This splat map is used to represent different terrain layers on the base layer of the terrain. 
	/// It is rendered by the FluidFrenzy/TerraformTerrain shader.
	/// </summary>
	[ExecuteInEditMode]
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/terrain/#terraform-terrain")]
	public class TerraformTerrain : SimpleTerrain
	{
		/// <summary>
		/// The initial state of the splatmap of the terrain. A splatmap controls which layer from the Terrain Material should be used in what area. Layer1(R), Layer2(G).
		/// </summary>
		public Texture2D splatmap;
		[HideInInspector]
		public RenderTexture renderSplatmap = null;

		public override void Start()
		{
			base.Start();

			renderSplatmap = new RenderTexture(surfaceProperties.meshResolution.x + 1, surfaceProperties.meshResolution.y + 1, 0, RenderTextureFormat.ARGB32);
			renderSplatmap.filterMode = FilterMode.Bilinear;
			renderSplatmap.wrapMode = TextureWrapMode.Clamp;
			renderSplatmap.name = GraphicsHelpers.AutoRenderTextureName("TerrainTexture");
			renderSplatmap.Create();

			RenderTexture.active = renderSplatmap;
			GL.Clear(false, true, new Color(1, 0, 0, 0));

			Graphics.Blit(splatmap, renderSplatmap);
		}

		public override void OnDestroy()
        {
			GraphicsHelpers.ReleaseSimulationRT(renderSplatmap);
			base.OnDestroy();
		}

		protected override void LateUpdate()
		{
			base.LateUpdate();
			if (terrainMaterial)
			{
				terrainMaterial.SetTexture(FluidShaderProperties._Splatmap, renderSplatmap);
			}
		}
	}
}