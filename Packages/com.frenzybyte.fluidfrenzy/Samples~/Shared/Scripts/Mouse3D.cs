using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.Rendering;

#if FLUIDFRENZY_SAMPLES_URP_SUPPORT
using UnityEngine.Rendering.Universal;
#endif

namespace FluidFrenzy.Samples
{
	public class Mouse3D
	{
		public static Vector3 position { get; private set; }
		public static Vector3 delta { get; private set; }

		private static Vector3? lastPosition;
		private static ComputeShader depthToWorldCS;
		private static ComputeBuffer buffer;
		private static NativeArray<Vector4> readbackArray;
		private static int depthToWorldKernelHandle = 0;

		private static Material depthToWorldMaterial;
		private static RenderTexture depthReadRT;
		private static Action<AsyncGPUReadbackRequest> onReadbackComplete = AsyncReadBackComplete;

#if FLUIDFRENZY_SAMPLES_URP_SUPPORT && UNITY_6000_0_OR_NEWER
		private static Mouse3DPassURP mouse3DPass;
#endif
		// Start is called before the first frame update

		[RuntimeInitializeOnLoadMethod]
		public static void Init()
		{
			if (SystemInfo.supportsComputeShaders)
			{
				depthToWorldCS = Resources.Load("DepthToWorld") as ComputeShader;
				buffer = new ComputeBuffer(1, 16);
				depthToWorldKernelHandle = depthToWorldCS.FindKernel("CSMain");
			}
			else
			{
				depthToWorldMaterial = new Material(Shader.Find("Hidden/FluidFrenzy/DepthToWorldRaster"));
				depthReadRT = new RenderTexture(1, 1, 0, RenderTextureFormat.ARGBFloat);
				depthReadRT.Create();
				Debug.LogWarning("Mouse3D: Compute shader not supported, falling back to rasterize readback");
			}

			readbackArray = new NativeArray<Vector4>(1, Allocator.Persistent, NativeArrayOptions.ClearMemory);

#if FLUIDFRENZY_SAMPLES_URP_SUPPORT && UNITY_6000_0_OR_NEWER
			mouse3DPass = new Mouse3DPassURP();
			RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
#endif
			StartLoop();
		}

		public static void Destroy()
		{
#if FLUIDFRENZY_SAMPLES_URP_SUPPORT && UNITY_6000_0_OR_NEWER
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			mouse3DPass.Dispose();
#endif
			StopLoop();

			buffer.Dispose();
			readbackArray.Dispose();
		}


		static void AsyncReadBackComplete(AsyncGPUReadbackRequest request)
		{
			if (request.hasError || !readbackArray.IsCreated) 
				return;

			lastPosition = position;

			NativeArray<Vector4> result = request.GetData<Vector4>(0);
			result.CopyTo(readbackArray);
			Vector2 mousePos = new Vector2(readbackArray[0].x, readbackArray[0].y);

			Vector2 normalizedMousePos = mousePos / new Vector2(Screen.width, Screen.height);
			Vector2 ndcMousePos = normalizedMousePos * 2.0f - Vector2.one;
			Vector4 ndcPos = new Vector4(ndcMousePos.x, ndcMousePos.y, readbackArray[0].z, 1);
			Matrix4x4 VP = GL.GetGPUProjectionMatrix(Camera.main.projectionMatrix, false) * Camera.main.worldToCameraMatrix;
			VP = VP.inverse;

			Vector4 wsPos = VP * ndcPos;
			wsPos /= wsPos.w;

			position = wsPos;
			delta = position - lastPosition.GetValueOrDefault(position);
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

#if !(FLUIDFRENZY_SAMPLES_URP_SUPPORT && UNITY_6000_0_OR_NEWER)
			Vector2 mousePos = Input.mousePosition;
			if(Input.touchCount > 0)
            {
				mousePos = Input.touches[0].position;
            }

			if (Shader.GetGlobalTexture("_CameraDepthTexture") != null)
			{
				if (SystemInfo.supportsComputeShaders)
				{
					depthToWorldCS.SetBuffer(depthToWorldKernelHandle, "_Buffer", buffer);
					depthToWorldCS.SetVector("_ScreenPos", mousePos);
					depthToWorldCS.Dispatch(depthToWorldKernelHandle, 1, 1, 1);
					AsyncGPUReadback.Request(buffer, 16, 0, onReadbackComplete);
				}
				else
				{
					depthToWorldMaterial.SetVector("_ScreenPos", mousePos);
					Graphics.Blit(null, depthReadRT, depthToWorldMaterial);
					AsyncGPUReadback.Request(depthReadRT, 0, onReadbackComplete);
				}
			}
#endif
		}

#if FLUIDFRENZY_SAMPLES_URP_SUPPORT && UNITY_6000_0_OR_NEWER
		private static void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			if (camera != Camera.main)
				return;

			camera.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(mouse3DPass);
		}
#endif

		internal static void ComputeMousePos(CommandBuffer commandBuffer)
		{
			Vector2 mousePos = Input.mousePosition;
			if (Input.touchCount > 0)
			{
				mousePos = Input.touches[0].position;
			}

			if (SystemInfo.supportsComputeShaders)
			{
			commandBuffer.SetComputeBufferParam(depthToWorldCS, depthToWorldKernelHandle, "_Buffer", buffer);
			commandBuffer.SetComputeVectorParam(depthToWorldCS, "_ScreenPos", mousePos);
			commandBuffer.DispatchCompute(depthToWorldCS, depthToWorldKernelHandle, 1, 1, 1);
			commandBuffer.RequestAsyncReadback(buffer, 16, 0, onReadbackComplete);
}
else
{
commandBuffer.SetGlobalVector("_ScreenPos",mousePos);
commandBuffer.Blit(null,depthReadRT,depthToWorldMaterial);
commandBuffer.RequestAsyncReadback(depthReadRT,0,onReadbackComplete);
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
	}
}