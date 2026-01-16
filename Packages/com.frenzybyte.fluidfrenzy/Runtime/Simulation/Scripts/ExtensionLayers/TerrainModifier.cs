using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

namespace FluidFrenzy
{
	public class TerrainModifier : MonoBehaviour
	{
		[Serializable]
		public class TerrainModifierSettings
		{
			public float strength = 5;
			public float exponent = 1;
			public Vector2 size = new Vector2(10, 10);
			public int layer = 0;
			public int splat = 0;
		}
		static HashSet<TerrainModifier> unqiueTerrainModifiers = new HashSet<TerrainModifier>();
		public static TerrainModifier[] terrainModifiers { get; private set; } = new TerrainModifier[0];

		public TerrainModifierSettings settings = new TerrainModifierSettings();

		static void RegisterTerrainModifier(TerrainModifier obj)
		{
			unqiueTerrainModifiers.Add(obj);
			if (unqiueTerrainModifiers.Count == 0)
			{
				terrainModifiers = new TerrainModifier[0];
				return;
			}
			terrainModifiers = unqiueTerrainModifiers.ToArray();
		}

		static void DeregisterTerrainModifier(TerrainModifier obj)
		{
			unqiueTerrainModifiers.Remove(obj);
			if (unqiueTerrainModifiers.Count == 0)
			{
				terrainModifiers = new TerrainModifier[0];
				return;
			}
			terrainModifiers = unqiueTerrainModifiers.ToArray();
		}

		void Awake()
		{
			RegisterTerrainModifier(this);
		}

		private void OnDestroy()
		{
			DeregisterTerrainModifier(this);
		}

		public void Process(ErosionLayer terrainLayer, float dt)
		{
			terrainLayer.AddTerrain(transform.position, settings.size, settings.strength, settings.exponent, settings.layer, settings.splat, dt);
		}


		public Vector3 GetSize()
		{
			Vector2 size = new Vector2(0, 0);
			size = Vector3.Max(size, Vector2.one * settings.size);

			return new Vector3(size.x, 10, size.y);
		}

		public void Scale(Vector2 scale)
		{
			settings.size.Scale(scale);
		}

		private Vector3 SizeToGizmoSize(Vector2 size)
		{
			return new Vector3(size.x, 10, size.y);
		}

		public void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireCube(transform.position, SizeToGizmoSize(settings.size));
		}
	}
}