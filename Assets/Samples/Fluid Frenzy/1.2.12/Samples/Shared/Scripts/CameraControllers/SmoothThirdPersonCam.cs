using UnityEngine;
using System.Collections;

namespace FluidFrenzy.Samples
{
	public class SmoothThirdPersonCam : CameraController
	{
		// The distance in the x-z plane to the target
		public float distance = 7.0f;

		// the height we want the camera to be above the target
		public float height = 3.0f;

		public float angularSmoothLag = 0.3f;
		public float angularMaxSpeed = 120.0f;

		public float heightSmoothLag = 0.3f;

		private float heightVelocity = 0.0f;
		private float angleVelocity = 0.0f;
		private float targetHeight = 100000.0f;
		private bool snap = false;

		void Awake()
		{
		}

		void OnEnable()
		{
			snap = true;
			Apply(0.001f);
		}

		float AngleDistance(float a, float b)
		{
			a = Mathf.Repeat(a, 360);
			b = Mathf.Repeat(b, 360);
			return Mathf.Abs(b - a);
		}

		void Apply(float heightSmooth)
		{
			Vector3 targetCenter = CameraManager.Instance.target.transform.position;

			// Calculate the current  target rotation angles
			float originalTargetAngle = CameraManager.Instance.target.transform.eulerAngles.y;
			float currentAngle = transform.eulerAngles.y;

			// Adjust real target angle when camera is locked
			float targetAngle = originalTargetAngle;

			if (snap)
			{
				// We are close to the target, so we can stop snapping now!
				if (AngleDistance(currentAngle, originalTargetAngle) < 3.0)
					snap = false;

				currentAngle = targetAngle;
			}
			else
			{
				// Lock the camera when moving backwards!
				// * It is really confusing to do 180 degree spins when turning around.
				//if (AngleDistance(currentAngle, targetAngle) > 160  )
				//        targetAngle += 180;

				currentAngle = Mathf.SmoothDampAngle(currentAngle, targetAngle, ref angleVelocity, angularSmoothLag, angularMaxSpeed);
			}

			targetHeight = targetCenter.y + height;

			// Damp the height
			float currentHeight = transform.position.y;
			currentHeight = Mathf.SmoothDamp(currentHeight, targetHeight, ref heightVelocity, heightSmooth);

			// Convert the angle into a rotation, by which we then reposition the camera
			Quaternion currentRotation = Quaternion.Euler(0, currentAngle, 0);

			// Set the position of the camera on the x-z plane to:
			// distance meters behind the target
			transform.position = targetCenter;
			transform.position += currentRotation * Vector3.back * distance;

			// Set the height of the camera
			transform.position = new Vector3(transform.position.x, currentHeight, transform.position.z);

			// Always look at the target   
			SetUpRotation(targetCenter);
		}

		void LateUpdate()
		{
			Apply(heightSmoothLag);
		}

		void SetUpRotation(Vector3 centerPos)
		{
			var cameraPos = transform.position;
			var offsetToCenter = centerPos - cameraPos;

			// Generate base rotation only around y-axis
			Quaternion yRotation = Quaternion.LookRotation(new Vector3(offsetToCenter.x, 0, offsetToCenter.z));

			Vector3 relativeOffset = Vector3.forward * distance + Vector3.down * height;
			transform.rotation = yRotation * Quaternion.LookRotation(relativeOffset);
		}
	}

}