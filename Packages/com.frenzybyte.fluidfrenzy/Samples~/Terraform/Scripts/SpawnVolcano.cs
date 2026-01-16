using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
	public class SpawnVolcano : MonoBehaviour
	{
		// Start is called before the first frame update
		[SerializeField]
		Texture2D volcano;
		[SerializeField]
		ErosionLayer erosionSim;
		[SerializeField]
		ParticleSystem smoke;

		[SerializeField]
		FluidModifierVolume lavaSource;

		public float volcanoHeight = 75;
		public float volcanoSize = 150;
		public float spawnSpeed = 0.1f;

		float m_progress;
		bool m_finished = false;

		// Update is called once per frame
		void FixedUpdate()
		{ 
			erosionSim.MaxTerrain(transform.position, Vector2.one * volcanoSize, volcano, volcanoHeight, 0, Mathf.Clamp01(m_progress));
			m_progress += Time.fixedDeltaTime * spawnSpeed;
			m_finished = m_progress > 1;

			lavaSource.enabled = m_finished;
			smoke.gameObject.SetActive(m_finished);

		}
	}
}