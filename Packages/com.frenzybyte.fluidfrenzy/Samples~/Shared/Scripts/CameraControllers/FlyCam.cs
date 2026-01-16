using UnityEngine;

namespace FluidFrenzy.Samples
{
	public class FlyCam : CameraController
	{

		/*
		Writen by Windexglow 11-13-10.  Use it, edit it, steal it I don't care.  
		Converted to C# 27-02-13 - no credit wanted.
		Simple flycam I made, since I couldn't find any others made public.  
		Made simple to use (drag and drop, done) for regular keyboard layout  
		wasd : basic movement
		shift : Makes camera accelerate
		space : Moves camera on X and Z axis only.  So camera doesn't gain any height*/


		public float mainSpeed = 100.0f; //regular speed
		public float shiftAdd = 250.0f; //multiplied by how long shift is held.  Basically running
		public float maxShift = 1000.0f; //Maximum speed when holdin gshift
		public float camSens = 0.25f; //How sensitive it with mouse
		public bool rotateOnlyIfMousedown = true;
		public bool movementStaysFlat = true;

		private Vector3 lastMouse = new Vector3(255, 255, 255); //kind of in the middle of the screen, rather than at the top (play)
		private float totalRun = 1.0f;

		private Vector3 rotationAngles;

		private void OnEnable()
		{
			rotationAngles = transform.eulerAngles;
		}

		void Update()
		{
			if (!UIVirtualInput.virtualInput)
			{
				if (Input.GetMouseButtonDown(0))
				{
					lastMouse = Input.mousePosition; // $CTK reset when we begin
				}

				if (!rotateOnlyIfMousedown ||
					(rotateOnlyIfMousedown && Input.GetMouseButton(0)))
				{
					lastMouse = Input.mousePosition - lastMouse;
					lastMouse = new Vector3(-lastMouse.y * camSens, lastMouse.x * camSens, 0);
					lastMouse = new Vector3(rotationAngles.x + lastMouse.x, rotationAngles.y + lastMouse.y, 0);
					rotationAngles = lastMouse;
					lastMouse = Input.mousePosition;
					//Mouse  camera angle done.  
				}
			}

			Vector3 r = GetBaseRotation() * Time.deltaTime * 100;
			rotationAngles = new Vector3(rotationAngles.x + r.x, rotationAngles.y + r.y, 0);
			rotationAngles.x = Mathf.Clamp(rotationAngles.x, -90, 90);
			transform.rotation = Quaternion.Euler(rotationAngles);

			//Keyboard commands
			Vector3 p = GetBaseInput();
			if (Input.GetKey(KeyCode.LeftShift))
			{
				totalRun += Time.deltaTime;
				p = p * totalRun * shiftAdd;
				p.x = Mathf.Clamp(p.x, -maxShift, maxShift);
				p.y = Mathf.Clamp(p.y, -maxShift, maxShift);
				p.z = Mathf.Clamp(p.z, -maxShift, maxShift);
			}
			else
			{
				totalRun = Mathf.Clamp(totalRun * 0.5f, 1f, 1000f);
				p = p * mainSpeed;
			}

			p = p * Time.deltaTime;
			Vector3 newPosition = transform.position;
			if (Input.GetKey(KeyCode.Space)
				|| (movementStaysFlat && !(rotateOnlyIfMousedown && Input.GetMouseButton(0))))
			{ //If player wants to move on X and Z axis only
				transform.Translate(p);
				newPosition.x = transform.position.x;
				newPosition.y = transform.position.y;
				newPosition.z = transform.position.z;
				transform.position = newPosition;
			}
			else
			{
				transform.Translate(p);
			}

		}

		private Vector3 GetBaseInput()
		{ //returns the basic values, if it's 0 than it's not active.
			Vector3 p_Velocity = new Vector3();
			if (Input.GetKey(KeyCode.W))
			{
				p_Velocity += new Vector3(0, 0, 1);
			}
			if (Input.GetKey(KeyCode.S))
			{
				p_Velocity += new Vector3(0, 0, -1);
			}
			if (Input.GetKey(KeyCode.A))
			{
				p_Velocity += new Vector3(-1, 0, 0);
			}
			if (Input.GetKey(KeyCode.D))
			{
				p_Velocity += new Vector3(1, 0, 0);
			}
			if (Input.GetKey(KeyCode.Q))
			{
				p_Velocity += new Vector3(0, -1, 0);
			}
			if (Input.GetKey(KeyCode.E))
			{
				p_Velocity += new Vector3(0, 1, 0);
			}

			p_Velocity += Vector3.right * UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).x;
			p_Velocity += Vector3.forward * UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Left).y;

			return p_Velocity;
		}

		private Vector3 GetBaseRotation()
		{ //returns the basic values, if it's 0 than it's not active.
			Vector3 r_Velocity = new Vector3();
			if (Input.GetKey(KeyCode.UpArrow))
			{
				r_Velocity += new Vector3(1, 0, 0);
			}
			if (Input.GetKey(KeyCode.DownArrow))
			{
				r_Velocity += new Vector3(-1, 0, 0);
			}
			if (Input.GetKey(KeyCode.LeftArrow))
			{
				r_Velocity += new Vector3(0, -1, 0);
			}
			if (Input.GetKey(KeyCode.RightArrow))
			{
				r_Velocity += new Vector3(0, 1, 0);
			}

			r_Velocity.x += -UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Right).y;
			r_Velocity.y += UIVirtualInput.GetJoystickAxis(UIVirtualJoystick.JoystickId.Right).x;

			return r_Velocity;
		}
	}
}