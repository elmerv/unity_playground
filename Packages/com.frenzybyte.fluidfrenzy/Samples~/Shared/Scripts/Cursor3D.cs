using UnityEngine;

namespace FluidFrenzy.Samples
{
    public class Cursor3D : MonoBehaviour
    {
        [SerializeField]
        float cursorHeight = 15;
        void Awake()
        {
        }

        private void OnDestroy()
        {
            //Mouse3D.Destroy();
        }

        // Update is called once per frame
        void Update()
        {
            if(!UIVirtualInput.dragging)
                transform.position = Mouse3D.position + Vector3.up * cursorHeight;
        }
    }
}