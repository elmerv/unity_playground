using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

#if FLUIDFRENZY_POSTPROCESSING
using UnityEngine.Rendering.PostProcessing;
#endif

namespace FluidFrenzy.Samples
{
	public class CameraManager : MonoBehaviour
	{
		static Type[] s_cameraCycle = { typeof(FlyCam), typeof(OffsetCam),typeof(ThirdPersonCam),typeof(SmoothThirdPersonCam), typeof(OrbitCamera), typeof(RTSCam)};
		static Type[] s_cameraNoTargetCycle = { typeof(FlyCam), typeof(OrbitCamera), typeof(RTSCam)};

		public Type[] GetCameraCycle() { return m_target ? s_cameraCycle : s_cameraNoTargetCycle; }

		public GameObject target { get {return m_target;} private set { } }

		public int currentCameraId { get { return m_cameraCycleId; } }

		private Camera m_mainCamera = null;
		private GameObject m_cameraContactPoint;
		private GameObject m_target = null;

		private Component m_currentCamera;
		private PlanarReflection m_planarReflections = null;

#if FLUIDFRENZY_POSTPROCESSING
		[SerializeField]
		private PostProcessResources m_postProcessResources;
#endif
		private int m_cameraCycleId = 0;
		private Bounds m_bounds = new Bounds(new Vector3(0, 0, 0), new Vector3(1000, 200, 1000));
		public static CameraManager Instance
		{
			get
			{
				if (m_Instance == null)
				{
#if UNITY_2023_2_OR_NEWER
					m_Instance = FindAnyObjectByType<CameraManager>();
#else
					m_Instance = FindObjectOfType<CameraManager>();
#endif
				}
					return m_Instance;
			}
			private set { }
		}

		private static CameraManager m_Instance;

		// Use this for initialization
		void Awake()
		{
			m_mainCamera = gameObject.GetComponent<Camera>();
#if FLUIDFRENZY_CINEMACHINE
			gameObject.AddComponent<Cinemachine.CinemachineBrain>();
#endif
#if FLUIDFRENZY_POSTPROCESSING
			PostProcessLayer postLayer = gameObject.AddComponent<PostProcessLayer>();
			postLayer.Init(m_postProcessResources);
			postLayer.volumeTrigger = transform;
			postLayer.volumeLayer = LayerMask.GetMask(new string[] { "Default" });
			postLayer.antialiasingMode = PostProcessLayer.Antialiasing.FastApproximateAntialiasing;
#endif
			m_cameraContactPoint = new GameObject("Contact Point");
			m_cameraContactPoint.transform.SetParent(transform, false);

			SceneManager.sceneLoaded += OnSceneLoaded;
		}

        private void OnDestroy()
        {
			SceneManager.sceneLoaded -= OnSceneLoaded;
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			foreach (GameObject go in scene.GetRootGameObjects())
			{
				m_planarReflections = go.GetComponentInChildren<PlanarReflection>();

				if(go.TryGetComponent(out PlayerBoatLite playerBoatLite))
                {
					if (playerBoatLite.isActiveAndEnabled)
						m_target = playerBoatLite.gameObject;
                }

				if(go.TryGetComponent(out PlayerBoat playerBoat))
                {
					if(playerBoat.isActiveAndEnabled)
						m_target = playerBoat.gameObject;
                }
			}

			if (m_planarReflections)
			{
				if (m_currentCamera is FlyCam || m_currentCamera is OrbitCamera  || m_currentCamera is RTSCam
#if FLUIDFRENZY_CINEMACHINE
				|| m_currentCamera is Cinemachine.CinemachineBrain
#endif
				)
					m_planarReflections.heightSampleTransform = m_cameraContactPoint;
				else
					m_planarReflections.heightSampleTransform = m_target;

			}
		}


		// Update is called once per frame
		void Update()
		{
			transform.position = Vector3.Min(m_bounds.max, Vector3.Max(m_bounds.min, transform.position));
			if (FluidSimulationManager.GetHeight(transform.position, out Vector2 height))
			{
				Vector3 pos = transform.position;
				pos.y = height.x;
				m_cameraContactPoint.transform.position = pos;
			}

			if (Input.GetKeyDown(KeyCode.LeftBracket))
            {
				m_cameraCycleId = ((m_cameraCycleId - 1) + GetCameraCycle().Length) % GetCameraCycle().Length;
				DisableControllers();
				EnableController(GetCameraCycle()[m_cameraCycleId]);
			}
			else if (Input.GetKeyUp(KeyCode.RightBracket))
			{
				m_cameraCycleId = (m_cameraCycleId + 1) % GetCameraCycle().Length;
				DisableControllers();
				EnableController(GetCameraCycle()[m_cameraCycleId]);
			}


			if (Input.GetKeyDown(KeyCode.F1))
			{
				DisableControllers();
				EnableController(typeof(FlyCam));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_cameraContactPoint;
			}
			else if (Input.GetKeyDown(KeyCode.F2) && m_target)
			{
				DisableControllers();
				EnableController(typeof(OffsetCam));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_target;
			}
			else if (Input.GetKeyDown(KeyCode.F3) && m_target)
			{
				DisableControllers();
				EnableController(typeof(ThirdPersonCam));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_target;
			}
			else if (Input.GetKeyDown(KeyCode.F4) && m_target)
			{
				DisableControllers();
				EnableController(typeof(SmoothThirdPersonCam));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_target;
			}

			else if (Input.GetKeyDown(KeyCode.F5))
			{
				DisableControllers();
				EnableController(typeof(OrbitCamera));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_cameraContactPoint;
			}
			else if (Input.GetKeyDown(KeyCode.F6))
			{
				DisableControllers();
				EnableController(typeof(RTSCam));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_cameraContactPoint;
			}
#if FLUIDFRENZY_CINEMACHINE
			else if (Input.GetKey(KeyCode.F7))
			{
				DisableControllers();
				EnableController(typeof(Cinemachine.CinemachineBrain));
				if (m_planarReflections)
					m_planarReflections.heightSampleTransform = m_cameraContactPoint;
			}
#endif
		}

		public void SetBounds(Bounds bounds)
        {
			m_bounds = bounds;
        }

		public Vector2 ScreenSpaceBoundsSize(Bounds bounds)
		{
			Vector3 min = m_mainCamera.WorldToViewportPoint(bounds.min);
			Vector3 max = m_mainCamera.WorldToViewportPoint(bounds.max);

			Vector2 size = new Vector2(max.x - min.x, max.y - min.y);

			return size;
		}



		public void EnableFlyCam()
		{
			DisableControllers();
			EnableController(typeof(FlyCam));
		}

		public void EnableRTSCam()
		{
			DisableControllers();
			EnableController(typeof(RTSCam));
			if (m_planarReflections)
				m_planarReflections.heightSampleTransform = m_cameraContactPoint;
		}

		public void EnableOrbitCamera()
		{
			DisableControllers();
			EnableController(typeof(OrbitCamera));
		}

		public void EnableOffsetCamera()
		{
			DisableControllers();
			EnableController(typeof(OffsetCam));
		}

		public void EnableThirdPersonCamera()
		{
			DisableControllers();
			EnableController(typeof(ThirdPersonCam));
		}		
		
		public void EnableSmoothThirdPersonCamera()
		{
			DisableControllers();
			EnableController(typeof(SmoothThirdPersonCam));
		}

		public void EnableCamera(Type type)
		{
			DisableControllers();
			EnableController(type);
		}

		void EnableController(Type type)
		{
			MonoBehaviour component = GetComponent(type) as MonoBehaviour;
			component.enabled = true;
			m_currentCamera = component;
			m_cameraCycleId = Array.IndexOf(GetCameraCycle(), type);
		}

		void DisableControllers()
		{
			CameraController[] controllers = GetComponents<CameraController>();
			for (int i = 0; i < controllers.Length; i++)
			{
				if (controllers[i] != this)
					controllers[i].enabled = false;
			}
		}

		void OnDrawGizmos()
		{
			// Gizmo Frustum
			if (m_mainCamera)
			{
				Gizmos.matrix = transform.localToWorldMatrix;           // For the rotation bug
				Gizmos.DrawFrustum(transform.position, m_mainCamera.fieldOfView, m_mainCamera.nearClipPlane, m_mainCamera.farClipPlane, m_mainCamera.aspect);
			}
		}
	}
}