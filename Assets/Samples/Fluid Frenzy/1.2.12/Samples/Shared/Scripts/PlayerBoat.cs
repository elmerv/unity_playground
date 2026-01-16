using UnityEngine;
using UnityEngine.SceneManagement;

namespace FluidFrenzy.Samples
{
	public class PlayerBoat : FluidRigidBody
	{
		[Header("Controls")]
		public float linearAcceleration = 1.0f;
		public float angularAcceleration = 1.0f;

		private float m_engineThrottle = 0;

        protected override void Awake()
        {
			SceneManager.sceneLoaded += OnSceneLoaded;
			base.Awake();
		}


		protected override void OnDestroy()
		{
			SceneManager.sceneLoaded -= OnSceneLoaded;
			base.OnDestroy();
		}

		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			ResetRigidBody();
		}

		public void ResetRigidBody()
		{
			if (m_rigidBody)
			{
#if UNITY_6000_0_OR_NEWER
				m_rigidBody.linearVelocity = Vector3.zero;
#else
				m_rigidBody.velocity = Vector3.zero;
#endif
				m_rigidBody.angularVelocity = Vector3.zero;
			}
		}

		public void ResetBoat()
        {
			Quaternion currentRotation = transform.rotation;
			Quaternion newRotation = Quaternion.Euler(new Vector3(0, currentRotation.eulerAngles.y, 0));
			transform.rotation = newRotation;
			ResetRigidBody();
		}

		protected override void FixedUpdate()
		{
			base.FixedUpdate();
			float forward = Input.GetAxis("Vertical") + UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).y;
			m_engineThrottle = Mathf.Clamp01(m_engineThrottle + 5 * Mathf.Abs(forward) * Time.fixedDeltaTime);
			m_engineThrottle = Mathf.Clamp01(m_engineThrottle - 1 * Time.fixedDeltaTime);

			if (isSubmerged)
			{
				m_rigidBody.AddForce(transform.forward * linearAcceleration * m_engineThrottle * forward, ForceMode.Acceleration);
				float rotation = Input.GetAxis("Horizontal") + UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).x;

				m_rigidBody.AddTorque(transform.up * rotation * angularAcceleration, ForceMode.Acceleration);
			}
		}
	}
}