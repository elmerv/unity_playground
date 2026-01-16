using UnityEngine;

namespace FluidFrenzy.Samples
{
    public class RockEffectController : SphereEffectController
    {
        public Transform sphere;

        private void Awake()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                ParticleSystem[] particles = GetComponentsInChildren<ParticleSystem>();
                foreach(ParticleSystem ps in particles)
                {
                    ps.gameObject.SetActive(false);
                }
            }

        }

        // Update is called once per frame
        void Update()
        {
            sphere.Rotate(Vector3.one, Time.deltaTime * 30);
        }
    }
}