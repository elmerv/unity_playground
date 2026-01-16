using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

#if UNITY_EDITOR
using UnityEditor.Rendering;
#endif
#if FLUIDFRENZY_SAMPLES_URP_SUPPORT && UNITY_EDITOR
using UnityEditor.Rendering.Universal;
#endif

namespace FluidFrenzy.Samples
{
	/// <summary>
	/// Automatically upgrades the scene's assets to the active RenderPipelineAsset.
	/// </summary>
	[ExecuteInEditMode]
	public class RenderPipelineAutoUpgrader : MonoBehaviour
	{
#if UNITY_EDITOR
		class HDRPMaterialUpgrader : MaterialUpgrader
		{
			public HDRPMaterialUpgrader(string sourceShaderName, string destShaderName, MaterialFinalizer finalizer = null)
			{
				RenameShader(sourceShaderName, destShaderName, finalizer);
			}
		}

		private void DownGradeToLegacyMaterials()
		{
#if !UNITY_2021_1_OR_NEWER
			GameObject[] sceneRoots = gameObject.scene.GetRootGameObjects();
			foreach (GameObject sceneObject in sceneRoots)
			{
				FluidRenderer[] renderers = sceneObject.GetComponentsInChildren<FluidRenderer>(true);
				// Find all renderers in the scene
				foreach (var renderer in renderers)
				{
					// Check the materials of the renderer
					Material material = renderer.fluidMaterial;
					if (material != null && !material.shader.isSupported && renderer is WaterSurface)
					{
						material.shader = Shader.Find("FluidFrenzy/Legacy/2020/Water");
						material.SetInt("_PlanarReflections", 1);
						material.EnableKeyword("_PLANAR_REFLECTION_ON");

						material.SetInt("_ScreenSpaceRefraction", 1);
						material.EnableKeyword("_SCREENSPACE_REFRACTION_ON");						
						
						material.SetInt("_ShadowMap", 1);
						material.EnableKeyword("_SHADOWMAP_HARD");

						material.EnableKeyword("_NORMALMAP");
						material.EnableKeyword("_FOAM_NORMALMAP");
						material.EnableKeyword("_FOAMMAP");
						material.renderQueue = 2511;
					}
					else if (material != null && !material.shader.isSupported && renderer is LavaSurface)
					{
						material.shader = Shader.Find("FluidFrenzy/Legacy/2020/Lava");
						material.renderQueue = 2510;
					}
				}
			}
#endif
		}

		void Start()
		{
			if (Application.isPlaying)
				return;
			// Check if URP is active

#if UNITY_6000_0_OR_NEWER
			RenderPipelineAsset asset = GraphicsSettings.defaultRenderPipeline;
#else
			RenderPipelineAsset asset = GraphicsSettings.renderPipelineAsset;
#endif

			if (asset)
			{
#if FLUIDFRENZY_SAMPLES_URP_SUPPORT
				if (asset is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)
#elif FLUIDFRENZY_SAMPLES_HDRP_SUPPORT
				if (asset is UnityEngine.Rendering.HighDefinition.HDRenderPipelineAsset)
#endif
				{
					Debug.LogFormat("Fluid Frenzy samples: active renderpipeline is {0}. Upgrading scene {1}.", asset.name, gameObject.scene.name);
					UpgradeMaterialsInScene();
				}
			}
#if !UNITY_2021_1_OR_NEWER
			DownGradeToLegacyMaterials();
#endif
		}

		private void UpgradeMaterialsInScene()
		{
			List<MaterialUpgrader> upgraders = new List<MaterialUpgrader>();

#if FLUIDFRENZY_SAMPLES_URP_SUPPORT
			upgraders.Add(new StandardUpgrader("Standard"));
			upgraders.Add(new StandardUpgrader("Standard (Specular setup)"));
#elif FLUIDFRENZY_SAMPLES_HDRP_SUPPORT
			upgraders.Add(new HDRPMaterialUpgrader("Standard", "HDRP/Lit"));
			upgraders.Add(new HDRPMaterialUpgrader("Nature/Terrain/Standard", "HDRP/TerrainLit"));
			upgraders.Add(new HDRPMaterialUpgrader("FluidFrenzy/Water", "FluidFrenzy/Water"));
			upgraders.Add(new HDRPMaterialUpgrader("FluidFrenzy/Lava", "FluidFrenzy/HDRP/Lava"));
			upgraders.Add(new HDRPMaterialUpgrader("FluidFrenzy/TerraformTerrain", "FluidFrenzy/HDRP/TerraformTerrain"));
			upgraders.Add(new HDRPMaterialUpgrader("FluidFrenzy/ProceduralParticle", "FluidFrenzy/HDRP/ProceduralParticle"));
			upgraders.Add(new HDRPMaterialUpgrader("FluidFrenzy/ProceduralParticleUnlit", "FluidFrenzy/HDRP/ProceduralParticleUnlit"));
#endif

			GameObject[] sceneRoots = gameObject.scene.GetRootGameObjects();
			foreach (GameObject sceneObject in sceneRoots)
			{
				Renderer[] renderers = sceneObject.GetComponentsInChildren<Renderer>(true);
				// Find all renderers in the scene
				foreach (var renderer in renderers)
				{
					// Check the materials of the renderer
					foreach (var material in renderer.sharedMaterials)
					{
						if (material != null && material.shader.name == "Standard")
						{
							string message = string.Empty;
#if UNITY_2021_1_OR_NEWER
							if (!MaterialUpgrader.Upgrade(material, upgraders, MaterialUpgrader.UpgradeFlags.LogMessageWhenNoUpgraderFound, ref message))
							{
								Debug.LogError(message);
							}
#else
							MaterialUpgrader.Upgrade(material, upgraders, MaterialUpgrader.UpgradeFlags.LogMessageWhenNoUpgraderFound);
#endif
						}
					}
				}

#if FLUIDFRENZY_SAMPLES_HDRP_SUPPORT
				FluidRenderer[] fluidRenderer = sceneObject.GetComponentsInChildren<FluidRenderer>(true);
				foreach (var renderer in fluidRenderer)
				{
					if (renderer.fluidMaterial != null)
					{
						string message = string.Empty;
						if (!MaterialUpgrader.Upgrade(renderer.fluidMaterial, upgraders, MaterialUpgrader.UpgradeFlags.None, ref message))
						{
							Debug.LogError(message);
						}
					}
				}

				TerraformTerrain[] terrainRenderer = sceneObject.GetComponentsInChildren<TerraformTerrain>(true);
				foreach (var renderer in terrainRenderer)
				{
					if (renderer.terrainMaterial != null)
					{
						string message = string.Empty;
						if (!MaterialUpgrader.Upgrade(renderer.terrainMaterial, upgraders, MaterialUpgrader.UpgradeFlags.None, ref message))
						{
							Debug.LogError(message);
						}
					}
				}

				FluidParticleGenerator[] particleRenderer = sceneObject.GetComponentsInChildren<FluidParticleGenerator>(true);
				foreach (var renderer in particleRenderer)
				{
					Material material = renderer.splashParticleSystem.material;
					if (material != null)
					{
						string message = string.Empty;
						if (!MaterialUpgrader.Upgrade(material, upgraders, MaterialUpgrader.UpgradeFlags.None, ref message))
						{
							Debug.LogError(message);
						}
					}					
					
					material = renderer.surfaceParticlesSystem.material;
					if (material != null)
					{
						string message = string.Empty;
						if (!MaterialUpgrader.Upgrade(material, upgraders, MaterialUpgrader.UpgradeFlags.None, ref message))
						{
							Debug.LogError(message);
						}
					}
			}
#endif
		}
		}
#endif
	}
}