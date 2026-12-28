using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.UI
{
	public static class RectTransformExtensions
	{
		public static List<Vector3> GetRoundedRectPoints(this RectTransform rectTransform, bool local, float inset, float cornerRadius, int cornerSegments = 10)
		{
			List<Vector3> list = new List<Vector3>();
			float x;
			float x2;
			float y;
			float y2;
			if (local)
			{
				Rect rect = rectTransform.rect;
				x = rect.xMin + inset + cornerRadius;
				x2 = rect.xMax - inset - cornerRadius;
				y = rect.yMin + inset + cornerRadius;
				y2 = rect.yMax - inset - cornerRadius;
			}
			else
			{
				Vector3[] array = new Vector3[4];
				rectTransform.GetWorldCorners(new Vector3[4]);
				x = array[0].x + inset + cornerRadius;
				x2 = array[2].x - inset - cornerRadius;
				y = array[0].y + inset + cornerRadius;
				y2 = array[2].y - inset - cornerRadius;
			}
			Vector3[] array2 = new Vector3[4]
			{
				new Vector3(x, y2, 0f),
				new Vector3(x2, y2, 0f),
				new Vector3(x2, y, 0f),
				new Vector3(x, y, 0f)
			};
			float[] array3 = new float[4] { 180f, 90f, 0f, 270f };
			for (int i = 0; i < 4; i++)
			{
				Vector3 vector = array2[i];
				float num = array3[i];
				float num2 = 90f / (float)cornerSegments;
				for (int j = 0; j <= cornerSegments; j++)
				{
					float num3 = num - (float)j * num2;
					float f = MathF.PI / 180f * num3;
					Vector3 item = vector + new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f) * cornerRadius;
					list.Add(item);
				}
			}
			return list;
		}

		public static Vector3 TransformWorldToScreenToLocalUIPoint(this RectTransform rectTransform, Camera screenCamera, RenderMode canvasRenderMode, Vector3 worldPoint)
		{
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(screenCamera, worldPoint);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, vector, (canvasRenderMode == RenderMode.ScreenSpaceOverlay) ? null : screenCamera, out var localPoint);
			return localPoint;
		}
	}
}
