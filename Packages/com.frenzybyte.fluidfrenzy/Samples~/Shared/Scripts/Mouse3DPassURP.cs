#if FLUIDFRENZY_SAMPLES_URP_SUPPORT
#if UNITY_6000_0_OR_NEWER
using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

using UnityEngine.Rendering.RenderGraphModule;

namespace FluidFrenzy.Samples
{
	public class Mouse3DPassURP : ScriptableRenderPass
    {
		class PassData
		{
		}

		public Mouse3DPassURP()
		{
			renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
		}

		[Obsolete]
		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			//Get a CommandBuffer from pool.
			CommandBuffer cmd = CommandBufferPool.Get();

			Mouse3D.ComputeMousePos(cmd);

			//Execute the command buffer and release it back to the pool.
			context.ExecuteCommandBuffer(cmd);
			CommandBufferPool.Release(cmd);
		}

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
		{
			using (var builder = renderGraph.AddUnsafePass<PassData>("Mouse3D", out PassData passData))
			{
				builder.AllowPassCulling(false);
				builder.SetRenderFunc((PassData data, UnsafeGraphContext ctx) =>
                {
					Mouse3D.ComputeMousePos(CommandBufferHelpers.GetNativeCommandBuffer(ctx.cmd));
				});
			}
		}

		public void Dispose()
		{

		}
  
    }
}
#endif
#endif
