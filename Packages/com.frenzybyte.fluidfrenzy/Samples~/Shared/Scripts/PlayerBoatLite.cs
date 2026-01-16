using UnityEngine;
using UnityEngine.SceneManagement;

namespace FluidFrenzy.Samples
{
	public class PlayerBoatLite : FluidRigidBodyLite
	{
		[Header("Controls")]
		public float acceleration = 1.0f;
		public float rotationAcceleration = 1.0f;

		[Header("Engine Flow Effects")]
		public float velocityRadius = 1;
		public float velocityForce = 1;
		public float velocityExponent = 1;

		[SerializeField]
		private ParticleSystem m_wakeParticleSystemLeft = null;
		[SerializeField]
		private ParticleSystem m_wakeParticleSystemRight = null;

		[SerializeField]
		private FluidModifierVolume m_engineFlow = null;

		[Header("Engine Foam Effects")]
		public float foamRadius = 1;
		public float foamForce = 1;
		public float foamExponent = 1;

		[SerializeField]
		private ParticleSystem m_foamParticleSystem = null;

		[SerializeField]
		private FoamModifier m_engineFoam = null;

		private float m_engineThrottle = 0;

        protected override void Awake()
        {
			SceneManager.sceneLoaded += OnSceneLoaded;
			base.Awake();
		}

		// Start is called before the first frame update
		protected override void Start()
		{
			base.Start();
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

			if (m_isInWater)
			{
				m_rigidBody.AddForce(transform.forward * acceleration * m_engineThrottle * forward, ForceMode.Acceleration);
				float rotation = Input.GetAxis("Horizontal") + UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).x;

				m_rigidBody.AddTorque(transform.up * rotation * rotationAcceleration, ForceMode.Acceleration);

				Vector3 s = Vector3.Scale(m_localSpaceBounds.size, transform.lossyScale);
				float offsetForce = s.z * 0.5f;
				bool addEngineInput = m_engineThrottle > 0.0f;
				if (m_engineFlow)
				{
					m_engineFlow.enabled = addEngineInput;
					m_engineFlow.transform.position = transform.position - transform.forward.normalized * offsetForce;
					m_engineFlow.flowSettings.direction = -new Vector2(transform.forward.normalized.x, transform.forward.normalized.z);
					m_engineFlow.flowSettings.size = Vector2.one * velocityRadius;
					m_engineFlow.flowSettings.strength = velocityForce * m_engineThrottle;
					m_engineFlow.flowSettings.falloff = velocityExponent;
				}
				if (m_engineFoam)
				{
					m_engineFoam.enabled = addEngineInput;
					m_engineFoam.foamSettings.size = Vector2.one * foamRadius;
					m_engineFoam.foamSettings.strength = foamForce * m_engineThrottle;
					m_engineFoam.foamSettings.exponent = foamExponent;
				}
			}
			else
			{
				if (m_engineFlow)
					m_engineFlow.enabled = false;
				if (m_engineFoam)
					m_engineFoam.enabled = false;
			}
		}

		private void Update()
		{
			if (m_foamParticleSystem)
			{
				ParticleSystem.EmissionModule emission = m_foamParticleSystem.emission;
				emission.rateOverTimeMultiplier = 50 * m_engineThrottle;
			}

			float emissionRate = 0;
#if UNITY_6000_0_OR_NEWER
			Vector3 rigidBodyVelocity = m_rigidBody.linearVelocity;
#else
			Vector3 rigidBodyVelocity = m_rigidBody.velocity;
#endif
			if (m_isInWater)
			{
				emissionRate = Mathf.Pow(rigidBodyVelocity.magnitude, 2);
			}

			float cosTheta = Mathf.Abs(Vector3.Dot(rigidBodyVelocity.normalized, transform.forward));
			float offsetForce = Mathf.Lerp(1, 4.0f, cosTheta);
			Vector3 direction = new Vector3(rigidBodyVelocity.x, 0, rigidBodyVelocity.z);
			Vector3 offset = direction.normalized * offsetForce;

			if (m_wakeParticleSystemLeft)
			{
				ParticleSystem.EmissionModule emission = m_wakeParticleSystemLeft.emission;
				float y = m_wakeParticleSystemLeft.transform.localPosition.y;
				Vector3 pos = transform.worldToLocalMatrix.MultiplyVector(offset);
				pos.y = y;
				m_wakeParticleSystemLeft.transform.localPosition = pos;
				emission.rateOverTimeMultiplier = emissionRate;
			}

			if (m_wakeParticleSystemRight)
			{
				ParticleSystem.EmissionModule emission = m_wakeParticleSystemRight.emission;
				float y = m_wakeParticleSystemLeft.transform.localPosition.y;
				Vector3 pos = transform.worldToLocalMatrix.MultiplyVector(offset);
				pos.y = y;
				m_wakeParticleSystemRight.transform.localPosition = pos;
				emission.rateOverTimeMultiplier = emissionRate;
			}

		}
	}
}