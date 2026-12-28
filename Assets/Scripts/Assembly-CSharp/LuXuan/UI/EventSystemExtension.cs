using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LuXuan.UI
{
	public static class EventSystemExtension
	{
		public static bool IsPointerOverUIObject(this EventSystem eventSystem, Canvas canvas)
		{
			PointerEventData eventData = new PointerEventData(EventSystem.current)
			{
				position = new Vector2(Input.mousePosition.x, Input.mousePosition.y)
			};
			GraphicRaycaster component = canvas.gameObject.GetComponent<GraphicRaycaster>();
			List<RaycastResult> list = new List<RaycastResult>();
			component.Raycast(eventData, list);
			return list.Count > 0;
		}
	}
}
