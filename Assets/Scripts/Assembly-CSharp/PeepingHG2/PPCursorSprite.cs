using System;
using UnityEngine;

namespace PeepingHG2
{
	[Serializable]
	public class PPCursorSprite
	{
		public PPBaseCursorType Type;

		public Vector2 Hotspot;

		public CursorMode Mode;

		public Texture2D StaticTexture;

		public Texture2D[] Frames;

		public float Fps = 12f;

		public bool IsAnimated
		{
			get
			{
				if (Frames != null)
				{
					return Frames.Length > 1;
				}
				return false;
			}
		}

		public PPCursorSprite()
		{
			Type = PPBaseCursorType.Normal;
			Hotspot = new Vector2(0.5f, 0.5f);
			Mode = CursorMode.Auto;
			StaticTexture = null;
			Frames = null;
			Fps = 12f;
		}
	}
}
