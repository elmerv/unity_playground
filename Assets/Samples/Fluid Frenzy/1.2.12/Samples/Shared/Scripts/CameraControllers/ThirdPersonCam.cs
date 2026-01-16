using UnityEngine;
using System.Collections;

namespace FluidFrenzy.Samples
{
	public class ThirdPersonCam : CameraController
	{
		public float m_Distance = 5;
		public float m_Height;

		// Use this for initialization
		void Start()
		{

		}

		// Update is called once per frame
		void Update()
		{
			GameObject target = CameraManager.Instance.target;
			transform.position = target.transform.position - ((target.transform.forward).normalized * m_Distance) + new Vector3(0, m_Height, 0);
			transform.LookAt(target.transform);
		}
	}
}