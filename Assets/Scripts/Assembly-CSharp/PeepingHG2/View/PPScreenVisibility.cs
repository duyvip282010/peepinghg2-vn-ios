using Common.Utilities;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public static class PPScreenVisibility
	{
		public static bool IsOnScreen(Transform anchor, float margin)
		{
			if (anchor == null)
			{
				return true;
			}
			if (anchor.GetComponentInParent<Canvas>(includeInactive: true) != null)
			{
				return true;
			}
			if (IsCoveredByCG())
			{
				return false;
			}
			UnityEngine.Camera main = UnityEngine.Camera.main;
			if (main == null || !main.orthographic)
			{
				return true;
			}
			float num = main.orthographicSize + margin;
			float num2 = main.orthographicSize * main.aspect + margin;
			Vector3 vector = anchor.position - main.transform.position;
			if (Mathf.Abs(vector.x) <= num2)
			{
				return Mathf.Abs(vector.y) <= num;
			}
			return false;
		}

		private static bool IsCoveredByCG()
		{
			if (Singleton<PPCharacterCGView>.Instance != null && Singleton<PPCharacterCGView>.Instance.IsShowing)
			{
				return true;
			}
			if (Singleton<PPDualCharacterCGView>.Instance != null && Singleton<PPDualCharacterCGView>.Instance.IsShowing)
			{
				return true;
			}
			return false;
		}

		public static bool IsWorldVisible()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || instance.InteractableManager == null)
			{
				return true;
			}
			if (instance.InteractableManager.IsComputerPageOpen && !instance.IsMonitorActive)
			{
				return false;
			}
			return true;
		}
	}
}
