using UnityEngine;
using System.Collections;

namespace FluidFrenzy.Samples
{
	public class OffsetCam : CameraController
	{
		public Vector3 m_Offset = Vector3.zero;
		public Vector3 m_FixedPosition = new Vector3(0, 0, 0);

		public Vector3 m_PositionLock = new Vector3(0, 0, 0);

		// Use this for initialization
		void Start()
		{
			UpdateTransform();
		}

		// Update is called once per frame
		void Update()
		{
			UpdateTransform();
		}

		public void UpdateTransform()
		{
			GameObject target = CameraManager.Instance.target;
			Vector3 targetPos = Vector3.zero;
			targetPos.x = Mathf.Lerp(target.transform.position.x, m_FixedPosition.x, m_PositionLock.x);
			targetPos.y = Mathf.Lerp(target.transform.position.y, m_FixedPosition.y, m_PositionLock.y);
			targetPos.z = Mathf.Lerp(target.transform.position.z, m_FixedPosition.z, m_PositionLock.z);

			transform.position = targetPos + m_Offset;
			transform.LookAt(targetPos);
		}
	}
}