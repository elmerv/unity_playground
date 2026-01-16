using UnityEngine;
using UnityEngine.Events;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FluidEventTrigger"/> is a component that can be used to see if and when a object is in a region with fluid The most dominant/highest fluid will be reported. 
	/// </summary>
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#fluid-simulation-obstacle")]
	public class FluidEventTrigger : MonoBehaviour
	{
		/// <summary>
		/// The event that will be triggered when fluid enters the trigger.
		/// </summary>
		public UnityEvent<FluidEventTrigger> onFluidEnter = new UnityEvent<FluidEventTrigger>();
		/// <summary>
		/// The event that will be triggered when fluid has left the trigger.
		/// </summary>
		public UnityEvent<FluidEventTrigger> onFluidExit = new UnityEvent<FluidEventTrigger>();

		/// <summary>
		/// The current fluid layer at the location of this trigger.
		/// </summary>
		public int fluidLayer { get; private set; } = 0;
		/// <summary>
		/// The height of the fluid at the location of this trigger.
		/// </summary>
		public float fluidHeight { get; private set; } = 0;

		/// <summary>
		/// The depth of the fluid at the location of this trigger.
		/// </summary>
		public float fluidDepth { get; private set; } = 0;
		/// <summary>
		/// Is the trigger in fluid or not.
		/// </summary>
		public bool isInFluid { get; private set; } = false;


		// Update is called once per frame
		void Update()
		{
			bool wasInFluid = isInFluid;
			if (FluidSimulationManager.GetHeightLayer(transform.position, out Vector2 sampledHeight, out int sampledLayer))
			{
				if (transform.position.y < sampledHeight.x && sampledHeight.y > 0)
				{
					isInFluid = true;
					fluidHeight = sampledHeight.x;
					fluidDepth = sampledHeight.y;
					fluidLayer = sampledLayer;
					if (!wasInFluid)
						onFluidEnter.Invoke(this);
				}
				else
				{
					isInFluid = false;
					if (wasInFluid)
						onFluidExit.Invoke(this);
					fluidDepth = 0;
					fluidLayer = 0;
					fluidHeight = 0;
				}
			}
			else
			{
				isInFluid = false;
				fluidDepth = 0;
				fluidLayer = 0;
				fluidHeight = 0; 
				if (wasInFluid)
					onFluidExit.Invoke(this);
			}
		}
	}
}