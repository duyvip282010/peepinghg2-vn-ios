using UnityEngine;

namespace LuXuan.UI
{
	public static class CanvasExtensions
	{
		public static Vector2 WorldToCanvasPosition(this Canvas canvas, Camera camera, Vector3 worldPosition)
		{
			RectTransform component = canvas.GetComponent<RectTransform>();
			Vector2 result = camera.WorldToViewportPoint(worldPosition);
			result.x *= component.sizeDelta.x;
			result.y *= component.sizeDelta.y;
			result.x -= component.sizeDelta.x * component.pivot.x;
			result.y -= component.sizeDelta.y * component.pivot.y;
			return result;
		}
	}
}
