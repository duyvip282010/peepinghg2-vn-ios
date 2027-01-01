using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace PeepingHG2
{
	public static class PPPointerUtil
	{
		private static Vector2 s_LastScreenPosition;

		public static bool HasPointer =>
			Touchscreen.current != null || Mouse.current != null;

		public static bool IsPrimaryPressed
		{
			get
			{
				if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
				{
					return true;
				}
				return Mouse.current != null && Mouse.current.leftButton.isPressed;
			}
		}

		public static Vector3 GetPointerScreenPosition()
		{
			if (Touchscreen.current != null)
			{
				var pt = Touchscreen.current.primaryTouch;
				if (pt.press.isPressed || pt.phase.ReadValue() != UnityEngine.InputSystem.TouchPhase.None)
				{
					Vector2 pos = pt.position.ReadValue();
					if (pos != Vector2.zero)
					{
						s_LastScreenPosition = pos;
						return pos;
					}
				}
			}
			if (Mouse.current != null)
			{
				Vector2 pos = Mouse.current.position.ReadValue();
				s_LastScreenPosition = pos;
				return pos;
			}
			return s_LastScreenPosition;
		}

		public static Vector2 GetEventOrPointerPosition(PointerEventData eventData)
		{
			if (eventData != null)
			{
				s_LastScreenPosition = eventData.position;
				return eventData.position;
			}
			return GetPointerScreenPosition();
		}
	}
}
