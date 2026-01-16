using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FluidFrenzy.Samples
{
    public class FluidCursorController : MonoBehaviour
    {
		public float strength = 10;
		public float size = 10;
		public float falloff = 1;

		public FluidCursor waterCursor;
		public FluidCursor lavaCursor;
		public FluidCursor rockCursor;
		public FluidCursor grassCursor;
		public FluidCursor sandCursor;
		public FluidCursor flowCursor;
		public FluidCursor waveCursor;

		private List<FluidCursor> m_cursors = new List<FluidCursor>();

		// Start is called before the first frame update
		void Start()
        {
			m_cursors.Add(waterCursor);
			m_cursors.Add(lavaCursor);
			m_cursors.Add(rockCursor);
			m_cursors.Add(grassCursor);
			m_cursors.Add(sandCursor);
			m_cursors.Add(flowCursor);
			m_cursors.Add(waveCursor);
		}

		// Update is called once per frame
		void Update()
		{
			foreach (FluidCursor cursor in m_cursors)
			{
				cursor.SetParameters(strength, size, falloff);
			}

			//if (Mouse3D.delta != Vector3.zero)
			//	m_mouseDelta3D = Mouse3D.delta;
			if (Input.GetKey(KeyCode.Alpha1))
			{
				EnableWaterCursor();
			}
			else if (Input.GetKey(KeyCode.Alpha2))
			{
				EnableLavaCursor();
			}
			else if (Input.GetKey(KeyCode.Alpha3))
			{
				EnableRockCursor();
			}
			else if (Input.GetKey(KeyCode.Alpha4))
			{
				EnableGrassCursor();
			}
			else if (Input.GetKey(KeyCode.Alpha5))
			{
				EnableSandCursor();
			}
		}

		public void SetStrength(float strength)
		{
			this.strength = strength;
		}

		public void SetSize(float size)
		{
			this.size = size;
		}

		public void EnableFlowCursor()
		{
			DisableCursors();
			flowCursor.gameObject.SetActive(true);
		}		
		
		public void EnableWaveCursor()
		{
			DisableCursors();
			waveCursor.gameObject.SetActive(true);
		}		
		
		public void EnableSandCursor()
		{
			DisableCursors();
			sandCursor.gameObject.SetActive(true);
		}

		public void EnableGrassCursor()
		{
			DisableCursors();
			grassCursor.gameObject.SetActive(true);
		}

		public void EnableRockCursor()
		{
			DisableCursors();
			rockCursor.gameObject.SetActive(true);
		}

		public void EnableLavaCursor()
		{
			DisableCursors();
			lavaCursor.gameObject.SetActive(true);
		}

		public void EnableWaterCursor()
		{
			DisableCursors();
			waterCursor.gameObject.SetActive(true);
		}

		private void DisableCursors()
		{
			foreach(FluidCursor cursor in m_cursors)
			{
				cursor.gameObject.SetActive(false);
			}
		}
    }
}
