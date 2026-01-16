using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
	public class SphereEffectController : MonoBehaviour
	{
		public ParticleSystem emitter;
		ParticleSystem.EmissionModule emission;
		// Start is called before the first frame update
		public virtual void Start()
		{
			if (emitter)
			{
				ParticleSystem.EmissionModule emission = emitter.emission;
				emission.enabled = false;
			}
		}

		// Update is called once per frame
		public void EnableEmitter(bool enabled)
		{
			if (emitter)
			{
				ParticleSystem.EmissionModule emission = emitter.emission;
				emission.enabled = enabled;
			}
		}
	}
}