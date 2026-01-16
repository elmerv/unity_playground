using System;
using System.Collections.Generic;
using UnityEditor;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FluidFrenzy.Samples
{
	public class AppController : MonoBehaviour
	{
		public enum AppInputMode
		{
			Fluid,
			FluidForce,
			FluidFlow,
			TerrainBase,
			TerrainErosion,
			FluidRigidBody,
			FluidSource,
		}

		[Serializable]
		public struct InputDesc
		{
			public AppInputMode mode;
			public string name;
			public int layer;
			public SphereEffectController sphere;
			public Button toolbarButton;
			public GameObject prefab;
		}

		private FluidRenderer[] m_FluidRenderers = null;

		public float BrushRadius { get; set; } = 10;
		public float BrushStrength { get; set; } = 1;
		public float BrushExponent { get; set; } = 5;

		private AppInputMode m_InputMode = AppInputMode.Fluid;
		private int m_inputLayer = 0;
		private InputDesc m_activeInputDesc;

		private FluidModifierVolume m_FluidModifier;
		private TerrainModifier m_TerrainModifier;

		public SphereEffectController waterSphere;
		public SphereEffectController lavaSphere;
		public SphereEffectController sandSphere;
		public SphereEffectController rockSphere;
		public SphereEffectController grassSphere;

		public ObjectSpawner objectSpawner;
		public Canvas mobileController;

		private SphereEffectController m_activeSphere;
		private Vector3 mouseDelta3D = Vector3.zero;
		private int draggingDelay = 0;

		private bool enableMobileController = false;

		private int touchDelay = 7;
		private int touchTime = 0;
		private bool touching = false;
		private void Awake()
		{
			Application.targetFrameRate = 60;
			m_FluidModifier = gameObject.AddComponent<FluidModifierVolume>();
			m_FluidModifier.sourceSettings.dynamic = true;
			m_TerrainModifier = gameObject.AddComponent<TerrainModifier>();
			SceneManager.sceneLoaded += OnSceneLoaded;

			enableMobileController = Application.isMobilePlatform;
			if (Application.platform == RuntimePlatform.WebGLPlayer)
			{
				string os = SystemInfo.operatingSystem.ToLower();
				enableMobileController = os.Contains("iphone") || os.Contains("ipad") || os.Contains("android");
#if FLUIDFRENZY_DEMO_MOBILE
				enableMobileController |= os.Contains("macos");
#endif
				Application.targetFrameRate = enableMobileController ? 30 : 60;
			}
			if (mobileController && enableMobileController)
			{
				mobileController.gameObject.SetActive(true);
				UIVirtualInput.Init();
			}
		}

		private void OnDestroy()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			m_FluidRenderers = null;
			foreach (GameObject go in scene.GetRootGameObjects())
			{
				if (m_FluidRenderers == null || m_FluidRenderers.Length == 0)
					m_FluidRenderers = go.GetComponentsInChildren<FluidRenderer>();
			}
		}

		public void LoadScene(string scene)
		{
#if UNITY_EDITOR
			string[] scenesGUIDS = AssetDatabase.FindAssets("t:SceneAsset " + scene, new string[] { "Assets" });
			string sceneAssetPath = AssetDatabase.GUIDToAssetPath(scenesGUIDS[0]);
			foreach(string guid in scenesGUIDS)
			{
				string path = AssetDatabase.GUIDToAssetPath(guid);
				string[] splitPath = path.Split('/');
				string sceneName = splitPath[splitPath.Length - 1].Split('.')[0];
				if (sceneName == scene)
				{
					sceneAssetPath = path;
				}
			}
			EditorSceneManager.LoadSceneAsyncInPlayMode(sceneAssetPath, new LoadSceneParameters(LoadSceneMode.Single));
#else
			SceneManager.LoadScene(scene, LoadSceneMode.Single);
#endif
		}

		public void ApplyDebugShader(string mode)
		{
#if UNITY_EDITOR
			foreach (var surface in m_FluidRenderers)
			{
				surface.SetDebugMode((FluidRenderer.DebugMode)Enum.Parse(typeof(FluidRenderer.DebugMode), mode));
			}
#endif
		}

		// Start is called before the first frame update
		void Start()
		{
			Camera.main.depthTextureMode |= DepthTextureMode.Depth;
		}

		private bool IsPointerOverUIObject(Vector2 touchPosition)
		{
			var eventData = new PointerEventData(EventSystem.current) { position = touchPosition };
			var results = new List<RaycastResult>();
			EventSystem.current.RaycastAll(eventData, results);
			return results.Count > 0;
		}

		// Update is called once per frame
		void Update()
		{
			if (Input.GetKey(KeyCode.R))
			{
				foreach (FluidSimulation simulation in FluidSimulationManager.simulations)
					simulation.ResetSimulation();
			}

			if (Mouse3D.delta != Vector3.zero)
				mouseDelta3D = Mouse3D.delta;

			bool applyFluidModifier = false;
			bool isPointerOverGameObject = false;
			bool screenTapped = false;
			if (enableMobileController)
			{
				if (Input.touchCount > 0)
				{
					applyFluidModifier = true;
					isPointerOverGameObject = EventSystem.current.IsPointerOverGameObject(Input.touches[0].fingerId);
					screenTapped = Input.touches[0].phase == TouchPhase.Ended;
					touchTime = Mathf.Max(--touchTime, 0);
					touching = touchTime == 0;
				}
				else
                {
					touching = false;
					touchTime = touchDelay;
				}
			}
			else
			{
				touching = true;
				applyFluidModifier = Input.GetMouseButton(1);
				screenTapped = Input.GetMouseButtonUp(1);
				isPointerOverGameObject = EventSystem.current.IsPointerOverGameObject();
			}

			if (draggingDelay > 0)
				draggingDelay--;
			if(UIVirtualInput.dragging)
            {
				draggingDelay = 5;
            }

			if ((applyFluidModifier || screenTapped) && !isPointerOverGameObject && draggingDelay == 0 && touching)
			{
				if (screenTapped)
				{
					if (m_InputMode == AppInputMode.FluidSource)
					{
						RaycastHit hit;
						Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
						if (Physics.Raycast(ray, out hit, 10000.0f) && hit.transform.GetComponent<FluidModifierVolume>())
						{
							Destroy(hit.transform.gameObject);
						}
						else
						{
							GameObject newSource = Instantiate(m_activeInputDesc.prefab);
							newSource.transform.position = Mouse3D.position + Vector3.up * 15;
							if (newSource.TryGetComponent(out FluidModifierVolume volume))
							{
								volume.sourceSettings.size = Vector2.one * BrushRadius;
								volume.sourceSettings.strength = BrushStrength;
								volume.sourceSettings.falloff = 1;
								volume.sourceSettings.layer = m_inputLayer;
							}
						}
					}
				}
				else
				{

					m_FluidModifier.transform.position = Mouse3D.position;
					if (m_InputMode == AppInputMode.FluidForce)
					{
						if (mouseDelta3D != Vector3.zero)
						{
							m_FluidModifier.type = FluidModifierVolume.FluidModifierType.Force;
							m_FluidModifier.enabled = true;
							m_FluidModifier.forceSettings.mode = FluidModifierVolume.FluidForceSettings.FluidForceMode.Circle;
							m_FluidModifier.forceSettings.direction = new Vector2(mouseDelta3D.x, mouseDelta3D.z).normalized;
							m_FluidModifier.forceSettings.size = Vector2.one * BrushRadius;
							m_FluidModifier.forceSettings.strength = BrushStrength * 50;
							m_FluidModifier.forceSettings.falloff = BrushExponent;
						}
						else
						{
							m_FluidModifier.enabled = false;
						}
					}
					else if (m_InputMode == AppInputMode.FluidFlow)
					{
						if (mouseDelta3D != Vector3.zero)
						{
							m_FluidModifier.type = FluidModifierVolume.FluidModifierType.Flow;
							m_FluidModifier.enabled = true;
							m_FluidModifier.flowSettings.mode = FluidModifierVolume.FluidFlowSettings.FluidFlowMode.Circle;
							m_FluidModifier.flowSettings.direction = new Vector2(mouseDelta3D.x, mouseDelta3D.z).normalized;
							m_FluidModifier.flowSettings.size = Vector2.one * BrushRadius;
							m_FluidModifier.flowSettings.strength = BrushStrength * 10;
							m_FluidModifier.flowSettings.falloff = BrushExponent;
						}
						else
						{
							m_FluidModifier.enabled = false;
						}
					}
					else if (m_InputMode == AppInputMode.Fluid)
					{
						m_FluidModifier.type = FluidModifierVolume.FluidModifierType.Source;
						m_FluidModifier.enabled = true;
						m_FluidModifier.sourceSettings.mode = FluidModifierVolume.FluidSourceSettings.FluidSourceMode.Circle;
						m_FluidModifier.sourceSettings.size = Vector2.one * BrushRadius;
						m_FluidModifier.sourceSettings.strength = BrushStrength;
						m_FluidModifier.sourceSettings.falloff = BrushExponent;
						m_FluidModifier.sourceSettings.layer = m_inputLayer;

						m_activeSphere?.EnableEmitter(true);
					}
					else if (m_InputMode == AppInputMode.TerrainBase)
					{
						m_TerrainModifier.enabled = true;
						m_TerrainModifier.settings.size = Vector2.one * BrushRadius;
						m_TerrainModifier.settings.strength = BrushStrength;
						m_TerrainModifier.settings.exponent = BrushExponent;
						m_TerrainModifier.settings.layer = 0;
						m_TerrainModifier.settings.splat = m_inputLayer;
						m_activeSphere?.EnableEmitter(true);
					}
					else if (m_InputMode == AppInputMode.TerrainErosion)
					{
						m_TerrainModifier.enabled = true;
						m_TerrainModifier.settings.size = Vector2.one * BrushRadius;
						m_TerrainModifier.settings.strength = BrushStrength;
						m_TerrainModifier.settings.exponent = BrushExponent;
						m_TerrainModifier.settings.layer = 1;
						m_TerrainModifier.settings.splat = 0;
						m_activeSphere?.EnableEmitter(true);
					}
					else if (m_InputMode == AppInputMode.FluidRigidBody)
					{
						objectSpawner.SpawnObject();
					}
				}
			}
			else
			{
				m_FluidModifier.enabled = false;
				m_TerrainModifier.enabled = false;
				m_activeSphere?.EnableEmitter(false);
			}
		}

		public void SetInputMode(InputDesc desc)
		{
			m_InputMode = desc.mode;
			m_inputLayer = desc.layer;
			SetActiveSphere(desc.sphere);
			m_activeInputDesc = desc;
		}

		private void SetActiveSphere(SphereEffectController sphere)
		{
			m_activeSphere = sphere;

			waterSphere.gameObject.SetActive(m_activeSphere == waterSphere);
			lavaSphere.gameObject.SetActive(m_activeSphere == lavaSphere);
			sandSphere.gameObject.SetActive(m_activeSphere == sandSphere);
			rockSphere.gameObject.SetActive(m_activeSphere == rockSphere);
			grassSphere.gameObject.SetActive(m_activeSphere == grassSphere);
		}

		public void DriveBoat()
		{
			CameraManager.Instance.EnableSmoothThirdPersonCamera();
		}

		public void FlyCam()
		{
			CameraManager.Instance.EnableFlyCam();
		}
	}
}