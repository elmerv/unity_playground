using UnityEngine;
using UnityEngine.EventSystems;

namespace FluidFrenzy.Samples
{
    public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public GameObject tooltipElement;
        public string tooltipText;
        Camera m_mainCam;
        RectTransform m_tooltipRect;
        UnityEngine.UI.InputField m_inputField;

        void Start()
        {
            m_mainCam = Camera.main;
            m_tooltipRect = tooltipElement.GetComponent<RectTransform>();
            m_inputField = tooltipElement.GetComponentInChildren<UnityEngine.UI.InputField>();

            // I added this in case I forgot to set the tooltip object
            if (tooltipElement != null)
            {
                tooltipElement.SetActive(false);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Same here
            if (tooltipElement != null)
            {
                tooltipElement.SetActive(true);
                m_inputField.text = tooltipText;
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // and same here
            if (tooltipElement != null)
            {
                tooltipElement.SetActive(false);
            }
        }

        public void Update()
        {
            if (tooltipElement.activeInHierarchy)
            {
                Vector3 min = new Vector3(0, 0, 0);
                Vector3 max = new Vector3(Screen.width, Screen.height, 0);
                //get the tooltip position with offset
                Vector3 position = new Vector3(Input.mousePosition.x + m_tooltipRect.rect.width, Input.mousePosition.y - (m_tooltipRect.rect.height / 2), 0f);
                //clamp it to the screen size so it doesn't go outside
                m_tooltipRect.transform.position = new Vector3(Mathf.Clamp(position.x, min.x + m_tooltipRect.rect.width / 2, max.x - m_tooltipRect.rect.width / 2), Mathf.Clamp(position.y, min.y + m_tooltipRect.rect.height / 2, max.y - m_tooltipRect.rect.height / 2), transform.position.z);
            }
        }
    }
}