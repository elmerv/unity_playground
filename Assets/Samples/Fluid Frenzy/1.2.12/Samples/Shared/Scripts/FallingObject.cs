using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
	/// <summary>
	/// A simple script that resets a object after a time when passing below a certain height;
	/// </summary>
    public class FallingObject : MonoBehaviour
    {
		Vector3 m_startPosition;
		float m_resetTimer = 0;
        void Start()
        {
			m_startPosition = transform.position;
			m_resetTimer = 3;
		}

        // Update is called once per frame
        void Update()
        {
			if(transform.position.y < 3)
			{
				m_resetTimer -= Time.deltaTime;
				if (m_resetTimer <= 0)
				{
					transform.position = m_startPosition;
					m_resetTimer = 3;
				}
			}
        }
    }
}
