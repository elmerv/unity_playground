using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
    public class FluidCursor : MonoBehaviour
    {
		public float cursorHeight = 15;
		private FluidModifierVolume m_fluidModifier;
		private TerrainModifier m_terrainModifier;
		private SphereEffectController m_effect;


		private float m_strength;
		private float m_size;
		private float m_falloff;
		private Vector3 m_mouseDelta3D = Vector3.zero;

		public void SetParameters(float strenght, float size, float falloff)
		{
			m_strength = strenght;
			m_size = size;
			m_falloff = falloff;
		}

		// Start is called before the first frame update
		void Start()
        {
			if(TryGetComponent(out m_fluidModifier))
			{
				m_fluidModifier.enabled = false;
			}

			if (TryGetComponent(out m_terrainModifier))
			{
				m_terrainModifier.enabled = false;
			}
			
			if (TryGetComponent(out m_effect))
			{
				m_effect.enabled = false;
			}
		}

		private void OnEnable()
		{
            transform.position = Mouse3D.position + Vector3.up * cursorHeight;
		}

		// Update is called once per frame
		void Update()
        {
            transform.position = Mouse3D.position + Vector3.up * cursorHeight;

			bool applyModifier = Input.GetMouseButton(1);

			if (Mouse3D.delta != Vector3.zero)
				m_mouseDelta3D = Mouse3D.delta;

			if (m_fluidModifier)
			{
				m_fluidModifier.enabled = applyModifier;
				m_fluidModifier.sourceSettings.strength = m_strength;
				m_fluidModifier.sourceSettings.falloff = m_falloff;
				m_fluidModifier.sourceSettings.size = Vector2.one * m_size;


				if (m_mouseDelta3D != Vector3.zero)
				{
					m_fluidModifier.forceSettings.direction = new Vector2(m_mouseDelta3D.x, m_mouseDelta3D.z).normalized;
					m_fluidModifier.forceSettings.size = Vector2.one * m_size;
					m_fluidModifier.forceSettings.strength = m_strength * 50;
					m_fluidModifier.forceSettings.falloff = m_falloff;


					m_fluidModifier.flowSettings.direction = new Vector2(m_mouseDelta3D.x, m_mouseDelta3D.z).normalized;
					m_fluidModifier.flowSettings.size = Vector2.one * m_size;
					m_fluidModifier.flowSettings.strength = m_strength * 10;
					m_fluidModifier.flowSettings.falloff = m_falloff;
				}
			}

			if (m_terrainModifier)
			{
				m_terrainModifier.enabled = applyModifier;

				m_terrainModifier.settings.strength = m_strength;
				m_terrainModifier.settings.exponent = m_falloff;
				m_terrainModifier.settings.size = Vector2.one * m_size;
			}
			
			if (m_effect)
			{
				m_effect.enabled = applyModifier;
				m_effect.EnableEmitter(applyModifier);
			}
		}
	}
}
