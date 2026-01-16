using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using System.Threading;
using System.Collections.Generic;
using System.IO;

namespace FluidFrenzy
{
	using static FluidFrenzy.SimulationIO;
	using static FluidFrenzy.SurfaceCollider;
	using SurfaceRenderMode = ISurfaceRenderer.RenderMode;

	/// <summary>
	/// <see cref="SimpleTerrain"/> is a terrain rendering component for a <see cref="FluidSimulation"/> that makes use of the <see cref="ErosionLayer"/>. 
	/// When the <see cref="ErosionLayer"/> makes modifications to the terrain height it is applied directly to the <see cref="SimpleTerrain"/> in realtime.
	/// </summary>
	[ExecuteInEditMode]
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/terrain/#simple-terrain")]
	public class SimpleTerrain : MonoBehaviour
	{
		public RenderTexture renderHeightmap { get; private set; } = null;

		/// <summary> The material to be used for rendering the terrain. </summary>
		public Material terrainMaterial = null;

		/// <summary> Properties that determine the mesh quality and rendering mode of the terrain. </summary>
		public ISurfaceRenderer.RenderProperties surfaceProperties = ISurfaceRenderer.RenderProperties.Default;
		[Obsolete("dimension property has been deprecated use surfaceProperties.dimension"), SerializeField]
		public Vector2 dimension = Vector2.one;
		[Obsolete("meshResolution property has been deprecated use surfaceProperties.meshResolution"), SerializeField]
		public Vector2Int meshResolution = new Vector2Int(512, 512);

		/// <summary>
		/// The source heightmap that will be applied to the terrain and that will be used for the terraform simulation.<br/>
		/// It is recommended to use a 16bpp texture.<br/>
		///	Each channel in the texture represents a layer; the red channel is used for the height of Layer1 and Layer2 and the green channel is used for the Top/Erosion Layer.
		/// </summary>
		public Texture2D sourceHeightmap = null;
		/// <summary> A multiply scale that will be applied to the Terrain Heightmap to control the height of the terrain. </summary>
		public float heightScale = 1.0f;

		/// <summary> The light used to cast directional shadows onto the terrain. </summary>
		public Light shadowLight = null;

		public ColliderProperties colliderProperties = ColliderProperties.DefaultTerrain;

		internal bool reloadedTerrain = false;

		private MaterialPropertyBlock m_propertyBlock;
		private Material m_initSimulationMaterial = null;
		private int m_initSimulationCopyHeightmapPass = 0;
		private int m_initSimulationSaveHeightmapPass = 0;
		private ISurfaceRenderer m_surfaceRenderer = null;
		private CommandBuffer m_shadowRenderCommands;
		private bool m_addedCommandBuffers = false;

		SurfaceCollider m_collider;


		void OnValidate()
		{
			if(surfaceProperties.version == 0)
			{
#pragma warning disable CS0618 // Rethrow to preserve stack details
#if UNITY_EDITOR
				UnityEditor.Undo.RecordObject(this, "Update SimpleTerrain");
#endif
				surfaceProperties = new ISurfaceRenderer.RenderProperties(SurfaceRenderMode.MeshRenderer, dimension, meshResolution, Vector2Int.one * 8, Vector2Int.one * 8, 1, new Vector2Int(0,15), ISurfaceRenderer.RenderProperties.Version);
#pragma warning restore CS0618 // Rethrow to preserve stack details
			}
		}

		// Start is called before the first frame update
		public virtual void Start()
		{
			m_shadowRenderCommands ??= new CommandBuffer();
			m_shadowRenderCommands.name = "DirectionalShadowCulling";

			if (surfaceProperties.renderMode == SurfaceRenderMode.GPULOD)
				renderHeightmap = new RenderTexture(sourceHeightmap.width + 1, sourceHeightmap.height + 1, 0, RenderTextureFormat.RGHalf);
			else
				renderHeightmap = new RenderTexture(surfaceProperties.meshResolution.x + 1, surfaceProperties.meshResolution.y + 1, 0, RenderTextureFormat.RGHalf);
			renderHeightmap.filterMode = FilterMode.Bilinear;
			renderHeightmap.wrapMode = TextureWrapMode.Clamp;
			renderHeightmap.name = GraphicsHelpers.AutoRenderTextureName("TerrainTexture");
			renderHeightmap.Create();

			m_initSimulationMaterial = new Material(Shader.Find("Hidden/FluidFrenzy/InitSimulation"));
			m_initSimulationCopyHeightmapPass = m_initSimulationMaterial.FindPass("CopyHeightmap");
			m_initSimulationSaveHeightmapPass = m_initSimulationMaterial.FindPass("SaveHeightmap");
			InitializeTerrain(sourceHeightmap);
			UpdateColliderFull();
		}

		private void InitializeTerrain(Texture source, bool applyOffset = true)
		{
			CommandBuffer commandBuffer = new CommandBuffer();
			if (source)
			{
				Vector2 offset = applyOffset ? new Vector2(1.0f / source.width, 1.0f / source.height) : Vector2.one;

				Vector4 blitScale = new Vector4(1 + offset.x * 2,
												1 + offset.y * 2,
												-offset.x,
												-offset.y);

				MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
				propertyBlock.Clear();
				propertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, source);
				propertyBlock.SetFloat(FluidShaderProperties._HeightScale, heightScale);
				propertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, applyOffset ? blitScale : new Vector4(1,1,0,0));
				propertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
				propertyBlock.SetFloat(FluidShaderProperties._OffsetUVScale, 1);
				FluidSimulation.BlitQuad(commandBuffer, null, renderHeightmap, m_initSimulationMaterial, propertyBlock, applyOffset ? m_initSimulationCopyHeightmapPass : m_initSimulationSaveHeightmapPass);
				Graphics.ExecuteCommandBuffer(commandBuffer);
			}
		}


		private void CreateResources()
		{
			m_propertyBlock ??= new MaterialPropertyBlock();
			m_shadowRenderCommands ??= new CommandBuffer();
			m_shadowRenderCommands.name = "SimpleTerrainShadows";
			CreateTerrain();
			CreateCollision();
		}

		private void OnEnable()
        {
#if UNITY_EDITOR
			AssemblyReloadEvents.beforeAssemblyReload += RemoveShadowCommands;
			AssemblyReloadEvents.beforeAssemblyReload += RemoveCameraCallbacks;
#endif
			Setup();
			m_surfaceRenderer.OnEnable();
		}

		private void OnDisable()
        {
#if UNITY_EDITOR
			AssemblyReloadEvents.beforeAssemblyReload -= RemoveShadowCommands;
			AssemblyReloadEvents.beforeAssemblyReload -= RemoveCameraCallbacks;
#endif
			RemoveShadowCommands();
			RemoveCameraCallbacks();
			m_surfaceRenderer.OnDisable();
		}

        public virtual void OnDestroy()
        {
#if UNITY_EDITOR
			AssemblyReloadEvents.beforeAssemblyReload -= RemoveShadowCommands;
			AssemblyReloadEvents.beforeAssemblyReload -= RemoveCameraCallbacks;
#endif
			RemoveCameraCallbacks();
			RemoveShadowCommands();
			GraphicsHelpers.ReleaseSimulationRT(renderHeightmap);
			GraphicsHelpers.SafeDestroy(m_initSimulationMaterial);
			m_surfaceRenderer.Dispose();
		}

		private void AddCameraCallbacks()
        {
			if (!m_addedCommandBuffers)
			{
				Camera.onPreCull += PreCull;
				Camera.onPostRender += PostRender;
				RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
				m_addedCommandBuffers = true;
			}
		}

        private void RemoveCameraCallbacks()
        {
			if (m_addedCommandBuffers)
			{
				Camera.onPreCull -= PreCull;
				Camera.onPostRender -= PostRender;
				RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
				m_addedCommandBuffers = false;
			}
		}

		private void AddShadowCommands()
        {
#if !FLUIDFRENZY_RUNTIME_URP_SUPPORT
			if (shadowLight)
			{
				shadowLight.AddCommandBuffer(LightEvent.BeforeShadowMap, m_shadowRenderCommands, ShadowMapPass.Directional);
			}
#endif
		}

		private void RemoveShadowCommands()
		{
#if !FLUIDFRENZY_RUNTIME_URP_SUPPORT
			if (shadowLight)
			{
				shadowLight.RemoveCommandBuffer(LightEvent.BeforeShadowMap, m_shadowRenderCommands);
			}
#endif
		}

		private void PreCull(Camera camera)
		{
			if (camera.cameraType == CameraType.Preview)
				return;
			Texture heightmap = (renderHeightmap != null) ? renderHeightmap as Texture : sourceHeightmap;
			m_surfaceRenderer.PreRenderCamera(transform, camera, heightmap, surfaceProperties.traverseIterations);
			m_surfaceRenderer.AddCommandBuffers(camera);

			m_shadowRenderCommands.Clear();
			m_surfaceRenderer.CullShadowLight(m_shadowRenderCommands, transform, camera, shadowLight);
		}

		private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			if (camera.cameraType == CameraType.Preview)
				return;

			Texture heightmap = renderHeightmap ? renderHeightmap : sourceHeightmap as Texture;
			m_surfaceRenderer.PreRender(context, transform, camera, heightmap, surfaceProperties.traverseIterations, true);
		}

		private void PostRender(Camera camera)
		{
			if (camera.cameraType == CameraType.Preview)
				return;
			m_surfaceRenderer.RemoveCommandBuffers(camera);
		}

		private void Setup()
        {
			CameraEventCommandBuffer.CleanupUnused();
			CreateResources();
		}

		public void OnRenderModeChanged()
		{
			Setup();
			m_surfaceRenderer.OnEnable();
		}

		public void OnColliderChanged()
		{
			CreateCollision();
			UpdateColliderFull();
		}

		public void OnTerrainChanged()
		{
			InitializeTerrain(sourceHeightmap);
			UpdateColliderFull();
			ISurfaceRenderer.SurfaceDescriptor desc = new ISurfaceRenderer.SurfaceDescriptor()
			{
				dimension = surfaceProperties.dimension,
				heightScale = 1,
				maxHeight = heightScale * 2,
				meshResolution = surfaceProperties.meshResolution,
				heightmapMask = new Vector4(1, 1, 0, 0),
				lodMinMax = surfaceProperties.lodMinMax
			};

			m_surfaceRenderer.UpdateSurfaceDescriptor(desc);
		}

		public virtual void SaveTerrain(string directory, string filename, FileFormat format)
		{
			RenderTextureDescriptor desc = renderHeightmap.descriptor;
			desc.colorFormat = format == FileFormat.PNG ? RenderTextureFormat.ARGB32 : RenderTextureFormat.ARGBHalf;
			desc.sRGB = false;
			RenderTexture tempRT = RenderTexture.GetTemporary(desc);
			CommandBuffer commandBuffer = new CommandBuffer();
			MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
			propertyBlock.Clear();
			propertyBlock.SetTexture(FluidShaderProperties._TerrainHeightField, renderHeightmap);
			propertyBlock.SetFloat(FluidShaderProperties._HeightScale, 1.0f / heightScale);
			propertyBlock.SetVector(FluidShaderProperties._BlitScaleBias, Vector2.one);
			propertyBlock.SetVector(FluidShaderProperties._BlitScaleBiasRt, Vector2.one);
			propertyBlock.SetFloat(FluidShaderProperties._OffsetUVScale, 1);
			FluidSimulation.BlitQuad(commandBuffer, null, tempRT, m_initSimulationMaterial, propertyBlock, m_initSimulationSaveHeightmapPass);
			Graphics.ExecuteCommandBuffer(commandBuffer);

#if UNITY_2021_1_OR_NEWER
			SimulationIO.SaveTexture(tempRT, Path.Join(directory, filename), format);
#else
			SimulationIO.SaveTexture(tempRT, (directory + "/" + filename), format);
#endif

			RenderTexture.ReleaseTemporary(tempRT);
		}

		public virtual void LoadTerrain(string directory, string filename, FileFormat format)
		{
#if UNITY_2021_1_OR_NEWER
			Texture2D texture = SimulationIO.LoadTexture(Path.Join(directory, filename), format);
#else
			Texture2D texture = SimulationIO.LoadTexture((directory + "/" + filename), format);
#endif
			InitializeTerrain(texture, false);
			reloadedTerrain = true;
		}

		private void CreateTerrain()
		{
			ISurfaceRenderer.Extensions.IsRenderModeSupported(surfaceProperties.renderMode, out surfaceProperties.renderMode);
			ISurfaceRenderer.SurfaceDescriptor desc = new ISurfaceRenderer.SurfaceDescriptor()
			{
				dimension = surfaceProperties.dimension,
				heightScale = 1,
				maxHeight = heightScale * 2,
				meshResolution = surfaceProperties.meshResolution,
				heightmapMask = new Vector4(1, 1, 0, 0),
				lodMinMax = surfaceProperties.lodMinMax
			};
			if (surfaceProperties.renderMode == SurfaceRenderMode.MeshRenderer)
			{
				m_surfaceRenderer?.Dispose();
				m_surfaceRenderer = new MeshRendererSurface(gameObject, desc, surfaceProperties.meshBlocks);
			}
			else if (surfaceProperties.renderMode == SurfaceRenderMode.DrawMesh)
			{
				m_surfaceRenderer?.Dispose();
				m_surfaceRenderer = new MeshSurface(desc, surfaceProperties.meshBlocks);
			}
			else if (surfaceProperties.renderMode == SurfaceRenderMode.GPULOD)
			{
				desc.meshResolution = surfaceProperties.lodResolution;
				m_surfaceRenderer?.Dispose();
				m_surfaceRenderer = new GPULODSurface(desc);
			}
			m_surfaceRenderer.SetupMaterial(terrainMaterial);

			if (m_surfaceRenderer.customRender)
			{
				AddCameraCallbacks();
				RemoveShadowCommands();
				AddShadowCommands();
			}
			else
			{
				RemoveCameraCallbacks();
				RemoveShadowCommands();
			}
		}

		private void CreateCollision()
		{
			if (!Application.isPlaying || !colliderProperties.createCollider)
				return;

			ColliderDescriptor desc = new ColliderDescriptor()
			{
				resolution = colliderProperties.resolution,
				updateFrequency = colliderProperties.updateFrequency,
				timeslicing = colliderProperties.timeslicing,
				realtime = colliderProperties.realtime,
				dimension = surfaceProperties.dimension,
				heightmapMask = new Vector4(1, 1, 0, 0),
				maxHeight = heightScale * 2
			};

			m_collider?.Dispose();
			m_collider = new SurfaceCollider(gameObject, desc);
		}

		private void UpdateColliderFull()
		{
			if (!Application.isPlaying || m_collider == null)
				return;

			m_collider.UpdateFull(renderHeightmap, surfaceProperties.dimension, heightScale * 2);
		}

		private void UpdateCollider()
		{
			if (!Application.isPlaying || m_collider == null)
				return;

			m_collider.Update(renderHeightmap, heightScale * 2);
		}

		protected virtual void Update()
		{
			UpdateCollider();
		}

		protected virtual void LateUpdate()
		{
			CameraEventCommandBuffer.CleanupUnused();

			if (terrainMaterial)
			{
				Texture heightmap = renderHeightmap ? renderHeightmap : sourceHeightmap as Texture;
				Vector2 heightmapRcp = (Vector2.one / new Vector2(heightmap.width + 1, heightmap.height + 1)) * new Vector2(heightmap.width, heightmap.height);
				float wsTexelSizeX = surfaceProperties.dimension.x / heightmap.width;
				float wsTexelSizeY = surfaceProperties.dimension.y / heightmap.height;
				terrainMaterial.SetVector(FluidShaderProperties._TexelWorldSize, new Vector4(wsTexelSizeX, wsTexelSizeY, 1.0f / wsTexelSizeX, 1.0f / wsTexelSizeY));
				terrainMaterial.SetTexture(FluidShaderProperties._HeightField, heightmap);				

				terrainMaterial.SetFloat(FluidShaderProperties._HeightScale, 1);
				m_propertyBlock.SetVector(FluidShaderProperties._HeightmapRcpScale, heightmapRcp);
				m_propertyBlock.SetMatrix(FluidShaderProperties._ObjectToWorld, transform.localToWorldMatrix);
			}

			m_surfaceRenderer.Render(transform, terrainMaterial, m_propertyBlock);
		}
	}
}