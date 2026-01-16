using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;

namespace FluidFrenzy.Samples
{
    public class UIVirtualInput
    {
        static List<UIVirtualJoystick> s_Joysticks = new List<UIVirtualJoystick>();
		public static bool virtualInput { get; private set; } = false;
		public static bool dragging { get; set; } = false;
		public static void Init()
		{
			StartLoop();
			virtualInput = true;
			dragging = false;
		}

		public static void Destroy()
		{
			StopLoop();
		}

		public static void AddJoystick(UIVirtualJoystick element)
        {
            s_Joysticks.Add(element);
        }

		public static void RemoveJoystick(UIVirtualJoystick element)
		{
			s_Joysticks.Remove(element);
		}

		static void StartLoop()
		{
			PlayerLoopSystem playerLoop = PlayerLoop.GetCurrentPlayerLoop();
			InsertCustomLoopBeforeUpdate(playerLoop.subSystemList);
			PlayerLoop.SetPlayerLoop(playerLoop);
		}


		static void StopLoop()
		{
			PlayerLoopSystem playerLoop = PlayerLoop.GetCurrentPlayerLoop();
			RemoveCustomLoop(playerLoop.subSystemList);
			PlayerLoop.SetPlayerLoop(playerLoop);
		}

		static void CustomUpdateFunction()
		{
			if (!Application.isPlaying)
			{
				Destroy();
				return;
			}
		}

		static void InsertCustomLoopBeforeUpdate(PlayerLoopSystem[] loopList)
		{
			for (int i = 0; i < loopList.Length; i++)
			{
				if (loopList[i].type == typeof(UnityEngine.PlayerLoop.Update))
				{
					loopList[i].updateDelegate += CustomUpdateFunction;
				}
			}
		}


		static void RemoveCustomLoop(PlayerLoopSystem[] loopList)
		{
			for (int i = 0; i < loopList.Length; i++)
			{
				if (loopList[i].type == typeof(UnityEngine.PlayerLoop.Update))
				{
					loopList[i].updateDelegate -= CustomUpdateFunction;
				}
			}
		}

        public static Vector2 GetJoystickAxis(UIVirtualJoystick.JoystickId id)
        {
			foreach (UIVirtualJoystick joystick in s_Joysticks)
			{
				if (joystick.id == id)
				{
					return joystick.inputAxis;
				}
			}
            return Vector2.zero;
        }
    }
}