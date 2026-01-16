using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace FluidFrenzy
{
	/// <summary>
	/// <see cref="FluidSimulationObstacle"/> is a component that can be added to any object with a <see cref="Renderer"/> component attached. 
	/// When this component is attached it will be written into the <see cref="FluidSimulation">fluid simulation’s</see> heightmap so that the fluid can interact with it. 
	/// The fluid will flow around or over this obstacle but cannot flow under it so it is advised to use this on those that are mainly round and do not create a convex shape with the terrain.
	/// </summary>
	[HelpURL("https://frenzybyte.github.io/fluidfrenzy/docs/fluid_simulation_components/#fluid-simulation-obstacle")]
	public class FluidSimulationObstacle : MonoBehaviour
	{
		[SerializeField]
		internal int version = 1;
		public enum ObstacleMode
		{
			Renderer,
			Shape
		}

		public enum ObstacleShape
		{
			Sphere,
			Box,
			Cylinder
		}

		static HashSet<FluidSimulationObstacle> unqiueWaterObstacles = new HashSet<FluidSimulationObstacle>();
		public static FluidSimulationObstacle[] waterObstacles { get; private set; } = new FluidSimulationObstacle[0];

		public ObstacleMode mode = ObstacleMode.Renderer;
		public ObstacleShape shape = ObstacleShape.Sphere;
		public Vector3 size = Vector3.one;
		public Renderer obstacleRenderer { get; private set; }

		private bool m_changed = false;

		// Start is called before the first frame update
		static void RegisterWaterInputObject(FluidSimulationObstacle obj)
		{
			unqiueWaterObstacles.Add(obj);
			if (unqiueWaterObstacles.Count == 0)
			{
				waterObstacles = new FluidSimulationObstacle[0];
				return;
			}
			waterObstacles = unqiueWaterObstacles.ToArray();
		}

		static void DeregisterWaterInputObject(FluidSimulationObstacle obj)
		{
			unqiueWaterObstacles.Remove(obj);
			if (unqiueWaterObstacles.Count == 0)
			{
				waterObstacles = new FluidSimulationObstacle[0];
				return;
			}
			waterObstacles = unqiueWaterObstacles.ToArray();
		}

		void Awake()
		{
			RegisterWaterInputObject(this);
			obstacleRenderer = GetComponent<Renderer>();
		}

		private void OnDestroy()
		{
			DeregisterWaterInputObject(this);
		}

		private void OnEnable()
		{
			FluidSimulationManager.RequestObstacleUpdate(true);
		}

		private void OnDisable()
		{
			FluidSimulationManager.RequestObstacleUpdate(true);
		}

		// Update is called once per frame
		void Update()
		{
			if (transform.hasChanged || m_changed)
			{
				m_changed = false;
				transform.hasChanged = false;
				FluidSimulationManager.RequestObstacleUpdate(true);
			}
		}
		public void OnChanged()
		{
			m_changed = true;
		}

		internal void Process(FluidSimulation sim, CommandBuffer cmd, Material obstacleMaterial)
		{
			if (mode == ObstacleMode.Renderer && obstacleRenderer && obstacleRenderer.enabled)
			{
				cmd.DrawRenderer(obstacleRenderer, obstacleMaterial);
			}
			else
			{
				Vector3 s = size;
				if (shape == ObstacleShape.Sphere)
				{
					s.Set(s.x, s.x, s.x);
				}
				sim.AddObstacle(cmd, transform.position, s, transform.rotation, shape);
			}
		}

		void OnDrawGizmos()
		{
			if (mode != ObstacleMode.Shape)
				return;

			Gizmos.color = Color.yellow;
			Vector3 s = size;
			switch (shape)
			{
				case ObstacleShape.Sphere:
					Gizmos.matrix = transform.localToWorldMatrix;
					Gizmos.DrawWireSphere(Vector3.zero, size.x * 0.5f);
					break;
				case ObstacleShape.Box:
					Gizmos.matrix = transform.localToWorldMatrix;
					Gizmos.DrawWireCube(Vector3.zero, s);
					break;				
				case ObstacleShape.Cylinder:
					Gizmos.matrix = transform.localToWorldMatrix * Matrix4x4.Rotate(Quaternion.Euler(90, 0, 0));
					DrawCylinder(Vector3.zero, Quaternion.identity, size.y, size.x * 0.5f);
					break;
			}
		}

		public static void DrawCylinder(Vector3 position, Quaternion orientation, float height, float radius, bool drawFromBase = false)
		{
			Vector3 localUp = orientation * Vector3.up;
			Vector3 localRight = orientation * Vector3.right;
			Vector3 localForward = orientation * Vector3.forward;

			Vector3 basePositionOffset = drawFromBase ? Vector3.zero : (localUp * height * 0.5f);
			Vector3 basePosition = position - basePositionOffset;
			Vector3 topPosition = basePosition + localUp * height;

			Quaternion circleOrientation = orientation * Quaternion.Euler(90, 0, 0);

			Vector3 pointA = basePosition + localRight * radius;
			Vector3 pointB = basePosition + localForward * radius;
			Vector3 pointC = basePosition - localRight * radius;
			Vector3 pointD = basePosition - localForward * radius;

			Gizmos.DrawLine(pointA, pointA + localUp * height);
			Gizmos.DrawLine(pointB, pointB + localUp * height);
			Gizmos.DrawLine(pointC, pointC + localUp * height);
			Gizmos.DrawLine(pointD, pointD + localUp * height);

			DrawCircle(basePosition, radius, 16);
			DrawCircle(topPosition, radius, 16);
		}

		public static void DrawCircle(Vector3 position, float radius, int segments)
		{
			// Calculate the points on the circle
			Vector3 previousPoint = Vector3.zero;
			float angleStep = 360f / segments;

			for (int i = 0; i <= segments; i++)
			{
				// Calculate the angle in radians
				float angle = i * angleStep * Mathf.Deg2Rad;

				// Calculate the x and y coordinates of the circle point
				float x = Mathf.Cos(angle) * radius;
				float z = Mathf.Sin(angle) * radius;

				// Create a new point
				Vector3 newPoint = new Vector3(x, 0, z) + position;

				if (i > 0)
				{
					// Draw a line from the previous point to the new point
					Gizmos.DrawLine(previousPoint, newPoint);
				}

				// Store the new point as the previous point for the next iteration
				previousPoint = newPoint;
			}
		}
	}
}