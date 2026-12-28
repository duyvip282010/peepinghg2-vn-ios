using UnityEngine;
using UnityEngine.InputSystem;

namespace PeepingHG2
{
	public static class PPPointerUtil
	{
		public static Vector3 GetPointerScreenPosition()
		{
			if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
			{
				return Touchscreen.current.primaryTouch.position.ReadValue();
			}
			if (Mouse.current != null)
			{
				return Mouse.current.position.ReadValue();
			}
			return Vector3.zero;
		}
	}
}
