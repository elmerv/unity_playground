using UnityEngine;
using System.Collections;

namespace FluidFrenzy.Samples
{
	public class OrbitCamera : CameraController
	{
		public float distance = 5.0f;
		public float xSpeed = 120.0f;
		public float ySpeed = 120.0f;

		public float yMinLimit = -20f;
		public float yMaxLimit = 80f;

		public float distanceMin = .5f;
		public float distanceMax = 15f;

		float x = 0.0f;
		float y = 0.0f;

		// Use this for initialization
		void OnEnable()
		{
			Vector3 angles = transform.eulerAngles;
			x = angles.y;
			y = angles.x;
			float mag = (transform.transform.position).magnitude;
			if (mag != 0)
			{
				distance = (transform.transform.position).magnitude;
			}
		}

		void Update()
		{
			if (Input.GetMouseButton(0) && !UIVirtualInput.virtualInput)
			{
				x += Input.GetAxis("Mouse X") * xSpeed * Time.deltaTime;
				y -= Input.GetAxis("Mouse Y") * ySpeed * Time.deltaTime;

				y = ClampAngle(y, yMinLimit, yMaxLimit);
			}

			x -= UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).x * xSpeed * Time.deltaTime;
			y += UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).y * ySpeed * Time.deltaTime;

			distance = Mathf.Clamp(distance - Input.GetAxis("Mouse ScrollWheel") * 50 * Time.deltaTime * 100, distanceMin, distanceMax);
			distance = Mathf.Clamp(distance - UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Right).y * Time.deltaTime * 100, distanceMin, distanceMax);

			Quaternion rotation = Quaternion.Euler(y, x, 0);

			Vector3 negDistance = new Vector3(0.0f, 0.0f, -distance);
			Vector3 position = rotation * negDistance;

			transform.rotation = rotation;
			transform.position = position;
		}

		public static float ClampAngle(float angle, float min, float max)
		{
			if (angle < -360F)
				angle += 360F;
			if (angle > 360F)
				angle -= 360F;
			return Mathf.Clamp(angle, min, max);
		}
	}
}