using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

namespace FluidFrenzy.Samples
{
	public class RTSCam : CameraController
	{
		private Vector3 m_Rotation = new Vector3(0, 0, 0);
		public float m_Speed = 1;
		public float m_RotationSpeed = 50;
		private Vector3 translateVelocity = Vector3.zero;
		private Vector3 rotationVelocity = Vector3.zero;

		// Use this for initialization
		void Start()
		{

		}

		void OnEnable()
		{
			m_Rotation = transform.transform.localEulerAngles;
		}

		// Update is called once per frame
		void Update()
		{
			UpdateRotation();
			UpdatePosition();
		}

		private void UpdatePosition()
		{
			float speedBoost = 1;
			if (Input.GetKey(KeyCode.LeftShift))
				speedBoost = 10;

			Vector3 velocity = Vector3.zero;
			if (Input.GetKey(KeyCode.W))
				velocity += Vector3.ProjectOnPlane(transform.forward, Vector3.up);

			if (Input.GetKey(KeyCode.S))
				velocity -= Vector3.ProjectOnPlane(transform.forward, Vector3.up);

			if (Input.GetKey(KeyCode.D))
				velocity += Vector3.ProjectOnPlane(transform.right, Vector3.up);
			
			if (Input.GetKey(KeyCode.A))
				velocity -= Vector3.ProjectOnPlane(transform.right, Vector3.up);

			if (Input.GetKey(KeyCode.E))
				velocity += Vector3.up;

			if (Input.GetKey(KeyCode.Q))
				velocity -= Vector3.up;

			velocity += Vector3.ProjectOnPlane(transform.right, Vector3.up) * UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).x;
			velocity += Vector3.ProjectOnPlane(transform.forward, Vector3.up) * UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).y;

			translateVelocity += velocity.normalized * speedBoost * m_Speed * Time.deltaTime;
			translateVelocity *= Mathf.Pow(0.025f, Time.deltaTime);

			transform.position += translateVelocity * Time.deltaTime;
		}

		private void UpdateRotation()
		{
			if (!EventSystem.current.IsPointerOverGameObject() && !UIVirtualInput.virtualInput)
			{
				if (Input.GetMouseButton(0))
				{
					float inputX = Input.GetAxis("Mouse X");
					float inputY = Input.GetAxis("Mouse Y");

					m_Rotation.y += inputX * 50 * Time.deltaTime;
					m_Rotation.x -= inputY * 50 * Time.deltaTime;
				}
			}

			if (Input.GetKey(KeyCode.LeftArrow))
				rotationVelocity.y -= m_RotationSpeed * Time.deltaTime;

			if (Input.GetKey(KeyCode.RightArrow))
				rotationVelocity.y += m_RotationSpeed * Time.deltaTime;

			if (Input.GetKey(KeyCode.UpArrow))
				rotationVelocity.x += m_RotationSpeed * Time.deltaTime;

			if (Input.GetKey(KeyCode.DownArrow))
				rotationVelocity.x -= m_RotationSpeed * Time.deltaTime;

			rotationVelocity.x += -UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Right).y * m_RotationSpeed * Time.deltaTime;
			rotationVelocity.y += UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Right).x * m_RotationSpeed * Time.deltaTime;

			m_Rotation += rotationVelocity * Time.deltaTime;

			rotationVelocity *= Mathf.Pow(0.01f, Time.deltaTime);

			if (rotationVelocity.x > -Vector3.kEpsilon && rotationVelocity.x < Vector3.kEpsilon)
				rotationVelocity.x = 0;

			if (rotationVelocity.y > -Vector3.kEpsilon && rotationVelocity.y < Vector3.kEpsilon)
				rotationVelocity.y = 0;

			m_Rotation.x = Mathf.Clamp(m_Rotation.x, -90, 90);
			transform.localRotation = Quaternion.Euler(m_Rotation);
		}
	}
}