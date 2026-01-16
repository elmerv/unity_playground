using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if FLUIDFRENZY_SAMPLES_URP_SUPPORT
using UnityEngine.Rendering.Universal;
#endif

namespace FluidFrenzy.Samples
{
	public class SceneSetup : MonoBehaviour
	{
		[Serializable]
		class CameraDesc
        {
			public string name;
			public Type type;
        }
		public enum CameraType
		{
			Fly,
			SmoothThirdPerson,
			RTS,
		}

		public CameraType startCamera = CameraType.Fly;

#if FLUIDFRENZY_POSTPROCESSING
		public GameObject postVolume = null;
#endif
#if FLUIDFRENZY_SAMPLES_URP_SUPPORT || FLUIDFRENZY_DEVELOPMENT
		public GameObject urpPostVolume = null;
#endif

		[SerializeField]
		private List<AppController.InputDesc> m_simulationInputs;

		[SerializeField]
		private Dropdown m_inputModeDropdown;

		[SerializeField]
		private AppController m_appController;

		[SerializeField]
		private Button m_driveBoatButton;

		[SerializeField]
		private Bounds m_sceneBounds;

		[SerializeField]
		private Dropdown m_cameraDropdown;

		[SerializeField]
		private Dropdown m_sceneDropdown;

		[SerializeField]
		private Button m_toolbarDriveBoatButton;

		[SerializeField]
		private Button m_toolbarResetBoatButton;

		[SerializeField]
		private PlayerBoatLite m_playerBoatLite;
		[SerializeField]
		private PlayerBoat m_playerBoat;

		private void Awake()
		{
			if (m_playerBoatLite)
			{
				m_playerBoatLite.gameObject.SetActive(!SystemInfo.supportsComputeShaders);
			}
			if (m_playerBoat)
			{
				m_playerBoat.gameObject.SetActive(SystemInfo.supportsComputeShaders);
			}
		}

		// Start is called before the first frame update
		void Start()
		{
			if (!CameraManager.Instance) return;

			CameraManager.Instance.SetBounds(m_sceneBounds);
			CameraManager.Instance.transform.position = transform.position;
			CameraManager.Instance.transform.rotation = transform.rotation;

			if (startCamera == CameraType.Fly)
				CameraManager.Instance.EnableFlyCam();
			else if (startCamera == CameraType.SmoothThirdPerson)
				CameraManager.Instance.EnableSmoothThirdPersonCamera();
			else if (startCamera == CameraType.RTS)
				CameraManager.Instance.EnableRTSCam();

#if FLUIDFRENZY_POSTPROCESSING
			if (postVolume)
			{
				Instantiate(postVolume, transform).name = postVolume.name;
			}
#endif
			
#if FLUIDFRENZY_SAMPLES_URP_SUPPORT
			if (urpPostVolume)
			{
				CameraManager.Instance.GetComponent<Camera>().GetUniversalAdditionalCameraData().renderPostProcessing = true;
				Instantiate(urpPostVolume, transform).name = urpPostVolume.name;
			}
#endif
			if (m_sceneDropdown)
			{
				m_sceneDropdown.ClearOptions();
				for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
				{
					string pathToScene = SceneUtility.GetScenePathByBuildIndex(i);
					string sceneName = System.IO.Path.GetFileNameWithoutExtension(pathToScene);
					m_sceneDropdown.options.Add(new Dropdown.OptionData(sceneName));
				}
				m_sceneDropdown.onValueChanged.AddListener(delegate {
					OnSceneChanged(m_sceneDropdown);
				});

				int dropdownIndex = SceneUtility.GetBuildIndexByScenePath(SceneManager.GetActiveScene().path);
				m_sceneDropdown.SetValueWithoutNotify(dropdownIndex);
				m_sceneDropdown.RefreshShownValue();
			}

			if (m_inputModeDropdown)
            {
				m_inputModeDropdown.ClearOptions();
				for (int i = 0; i < m_simulationInputs.Count; i++)
				{
					m_inputModeDropdown.options.Add(new Dropdown.OptionData(m_simulationInputs[i].name));
					if (m_simulationInputs[i].toolbarButton)
					{
						m_simulationInputs[i].toolbarButton.interactable = true;

						AppController.InputDesc desc = m_simulationInputs[i];
						m_simulationInputs[i].toolbarButton.onClick.AddListener(delegate {
							m_appController.SetInputMode(desc);
						});
					}
				}

				m_inputModeDropdown.RefreshShownValue();
				m_inputModeDropdown.onValueChanged.AddListener(OnInputModeChanged);
				OnInputModeChanged(0);
			}

			if(m_cameraDropdown)
            {
				m_cameraDropdown.ClearOptions();

				Type[] cameras = CameraManager.Instance.GetCameraCycle();
				for (int i = 0; i < cameras.Length; i++)
				{
					string name = cameras[i].ToString().Replace("Camera", "").Replace("Cam", "").Split('.')[2];
					m_cameraDropdown.options.Add(new Dropdown.OptionData(name));
				}

				m_cameraDropdown.SetValueWithoutNotify(CameraManager.Instance.currentCameraId);
				m_cameraDropdown.RefreshShownValue();
				m_cameraDropdown.onValueChanged.AddListener(OnCameraModeChanged);
			}

			if(m_driveBoatButton)
            {
				m_driveBoatButton.gameObject.SetActive(true);
			}

			if (m_toolbarDriveBoatButton)
            {
				m_toolbarDriveBoatButton.interactable = m_playerBoatLite != null || m_playerBoat != null;
			}

			if (m_toolbarResetBoatButton)
			{
				m_toolbarResetBoatButton.interactable = m_playerBoatLite != null || m_playerBoat != null;
				m_toolbarResetBoatButton.onClick.AddListener(delegate {
					m_playerBoatLite?.ResetBoat();
					m_playerBoat?.ResetBoat();
				});
			}
		}


		// Update is called once per frame
		void Update()
		{
			int inputModeCount = Math.Max(m_inputModeDropdown.options.Count, 8);
			for (int i = 0; i < inputModeCount; i++)
			{
				if (Input.GetKey(KeyCode.Alpha1 + i))
				{
					m_inputModeDropdown.value = i;
				}
			}
		}

		void OnInputModeChanged(int index)
        {
			m_appController.SetInputMode(m_simulationInputs[index]);
		}

		void OnSceneChanged(Dropdown dropdown)
		{
			m_appController.LoadScene(dropdown.options[dropdown.value].text);
		}

		void OnCameraModeChanged(int index)
		{
			Type[] cameras = CameraManager.Instance.GetCameraCycle();
			CameraManager.Instance.EnableCamera(cameras[index]);
		}
	}

}