using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace FluidFrenzy
{
	public static class SimulationIO
	{
		public enum FileFormat
		{
			PNG,
			EXR
		}

		public static void SaveTexture(RenderTexture source, string path, FileFormat format)
		{
			Texture2D texture = new Texture2D(source.width, source.height, source.format == RenderTextureFormat.ARGB32 ? TextureFormat.RGBA32 : TextureFormat.RGBAHalf, false, true);
			RenderTexture.active = source;
			texture.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);

			byte[] data = null;
			switch(format)
			{
				case FileFormat.EXR:
					data = texture.EncodeToEXR(Texture2D.EXRFlags.None);
					break;
				case FileFormat.PNG:
					data = texture.EncodeToPNG();
					break;
			}
			string directory = Path.GetDirectoryName(path);

			try
			{
				if (!Directory.Exists(directory))
					Directory.CreateDirectory(directory);
				File.WriteAllBytes(path, data);
			}
			catch(Exception e)
			{
				Debug.LogException(e);
			}

			if(Application.isPlaying)
				GameObject.Destroy(texture);
		}

		public static Texture2D LoadTexture(string path, FileFormat format)
		{
			try
			{
				Texture2D texture = new Texture2D(2, 2, format == FileFormat.PNG ? TextureFormat.ARGB32 : TextureFormat.RGBAFloat, false, true);
				byte[] data = File.ReadAllBytes(path);
				texture.LoadImage(data, false);
				texture.Apply(false, false);
				return texture;
			}
			catch (Exception e)
			{
				Debug.LogException(e);
			}

			return null;
		}
	}

}