using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
	public class ObjectSpawner : MonoBehaviour
	{
		[SerializeField]
		GameObject m_ObjectPrefab = null;

		[SerializeField]
		float m_FireRate = 0.25f;

		float m_FireTime = 0;

		// Start is called before the first frame update
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
		}

		public void SpawnObject()
		{
			if ((Time.realtimeSinceStartup - m_FireTime) > m_FireRate)
			{
				Transform camTransform = Camera.main.transform;
				GameObject newGO = Instantiate(m_ObjectPrefab);
				Rigidbody rb = newGO.GetComponent<Rigidbody>();
				newGO.transform.position = camTransform.position;
				rb.AddForce(camTransform.transform.forward * 5000, ForceMode.Acceleration);

				m_FireTime = Time.realtimeSinceStartup;
			}
		}
	}
}