using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
	public class CameraChild : MonoBehaviour
	{

		// Use this for initialization
		void Start()
		{
			transform.SetParent(CameraManager.Instance.transform, false);
		}

		// Update is called once per frame
		void Update()
		{

		}
	}
}