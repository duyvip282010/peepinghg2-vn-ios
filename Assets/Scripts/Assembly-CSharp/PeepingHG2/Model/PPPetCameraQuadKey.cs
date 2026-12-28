using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public struct PPPetCameraQuadKey
	{
		[Tooltip("影片格號（從 0 起算）。")]
		public int Frame;

		[Tooltip("勾掉＝從這格起隱藏（出畫面、被擋住），直到下一個可見的關鍵格。")]
		public bool Visible;

		[Tooltip("左下角（影片比例座標 0~1，原點左下）。")]
		public Vector2 BottomLeft;

		[Tooltip("左上角。")]
		public Vector2 TopLeft;

		[Tooltip("右上角。")]
		public Vector2 TopRight;

		[Tooltip("右下角。")]
		public Vector2 BottomRight;

		public Vector2 Center => (BottomLeft + TopLeft + TopRight + BottomRight) * 0.25f;

		public static PPPetCameraQuadKey Lerp(PPPetCameraQuadKey a, PPPetCameraQuadKey b, float t)
		{
			return new PPPetCameraQuadKey
			{
				Frame = a.Frame,
				Visible = true,
				BottomLeft = Vector2.LerpUnclamped(a.BottomLeft, b.BottomLeft, t),
				TopLeft = Vector2.LerpUnclamped(a.TopLeft, b.TopLeft, t),
				TopRight = Vector2.LerpUnclamped(a.TopRight, b.TopRight, t),
				BottomRight = Vector2.LerpUnclamped(a.BottomRight, b.BottomRight, t)
			};
		}
	}
}
