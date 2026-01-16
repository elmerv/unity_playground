using UnityEngine;

namespace FluidFrenzy.Samples
{
    public class GrassSphereController : SphereEffectController
    {
        public Material material;

        private Vector3 lastPosition;
        private Vector3 velocity;

        public override void Start()
        {
            base.Start();
            lastPosition = transform.position;
        }

        void Update()
        {
            Vector3 currentPosition = transform.position;
            Vector3 worldSpaceChange = currentPosition - lastPosition;
            velocity = velocity * Mathf.Max(0, (1.0f - (10 * Time.deltaTime)));
            velocity += worldSpaceChange;

            material.SetVector("_WorldSpaceChange", velocity);

            lastPosition = currentPosition;
        }
    }
}