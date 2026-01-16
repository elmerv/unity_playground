using UnityEngine;
using UnityEngine.UI;

namespace FluidFrenzy.Samples
{
	public class UIController : MonoBehaviour
	{
		static string activeTab;
		[SerializeField]
		RectTransform m_TabContainer = null;

		[SerializeField]
		Slider m_BrushSizeSlider = null;

		[SerializeField]
		AppController m_AppController;

		[SerializeField]
		RectTransform m_InfoTabDesktop = null;

		[SerializeField]
		RectTransform m_InfoTabWebGL = null;

#if UNITY_EDITOR
		[SerializeField]
		RectTransform m_DebugTab = null;
#endif

#if FLUIDFRENZY_DEMO
		[SerializeField]
		Button m_assetStoreButton = null;
		private Material m_assetStoreButtonMaterial;
#endif
		// Start is called before the first frame update
		void Awake()
		{
			//if (Application.platform == RuntimePlatform.WebGLPlayer || Application.platform == RuntimePlatform.WindowsPlayer)
			{
				OpenCloseUI();

#if FLUIDFRENZY_DEMO
				if (m_assetStoreButton)
				{
					m_assetStoreButton.gameObject.SetActive(true);
					m_assetStoreButton.onClick.AddListener(delegate { Application.OpenURL("https://assetstore.unity.com/packages/vfx/shaders/fluid-frenzy-273366"); });
					m_assetStoreButton.targetGraphic.material = m_assetStoreButtonMaterial = Instantiate(m_assetStoreButton.targetGraphic.material);
				}
#endif
			}

#if UNITY_EDITOR
			m_DebugTab.gameObject.SetActive(true);
			m_InfoTabDesktop.gameObject.SetActive(true);
			m_InfoTabWebGL.gameObject.SetActive(false);
#else
			m_InfoTabWebGL.gameObject.SetActive(Application.platform == RuntimePlatform.WebGLPlayer);
			m_InfoTabDesktop.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
#endif


			if (string.IsNullOrEmpty(activeTab))
				return;
			Transform tab = m_TabContainer.Find(activeTab);
			if(tab && tab.TryGetComponent(out RectTransform tabRect))
            {
				tabRect.SetAsLastSibling();
			}
		}

		private void OnDestroy()
		{
#if FLUIDFRENZY_DEMO
			Destroy(m_assetStoreButtonMaterial);
#endif
		}

		// Update is called once per frame
		void Update()
		{
			m_BrushSizeSlider.value += (1 + m_BrushSizeSlider.value) * 0.1f * Input.GetAxis("Mouse ScrollWheel");

#if FLUIDFRENZY_DEMO
			if (m_assetStoreButton)
			{
				float t = Mathf.Repeat(Time.realtimeSinceStartup, 1.0f);
				ColorBlock colors = m_assetStoreButton.colors;
				float l1 = Mathf.InverseLerp(0.0f, 0.2f, t);
				float l2 = Mathf.InverseLerp(0.2f, 1.0f, t);
				if(t < 0.2f)
					m_assetStoreButtonMaterial.color = Color.Lerp(Color.white, Color.white * 0.9f, l1);
				else
					m_assetStoreButtonMaterial.color = Color.Lerp(Color.white * 0.9f, Color.white, l2);
			}
#endif
		}


		public void OpenCloseUI()
		{
			if (m_TabContainer.anchoredPosition != Vector2.zero)
				m_TabContainer.anchoredPosition = Vector2.zero;
			else
				m_TabContainer.anchoredPosition = new Vector2(-m_TabContainer.rect.width, 0);
		}

        public void SetActiveTab(RectTransform rect)
        {
			activeTab = rect.name;

		}
    }
}