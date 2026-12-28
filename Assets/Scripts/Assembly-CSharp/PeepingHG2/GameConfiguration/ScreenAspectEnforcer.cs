using UnityEngine;

namespace PeepingHG2.GameConfiguration
{
	public class ScreenAspectEnforcer : MonoBehaviour
	{
		public const float TargetAspect = 1.7777778f;

		private const float AspectTolerance = 0.01f;

		private const int FramesToWaitAfterApply = 10;

		private static ScreenAspectEnforcer _instance;

		private int _framesToWait;

		public static void Install()
		{
			if (!(_instance != null))
			{
				GameObject gameObject = new GameObject("[ScreenAspectEnforcer]");
				Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.AddComponent<ScreenAspectEnforcer>();
			}
		}

		public static bool IsTargetAspect(int width, int height)
		{
			if (height > 0)
			{
				return Mathf.Abs((float)width / (float)height - 1.7777778f) <= 0.01f;
			}
			return false;
		}

		public static Vector2Int FitTargetAspect(int width, int height)
		{
			int num = Mathf.Min(height, Mathf.RoundToInt((float)width / 1.7777778f));
			return new Vector2Int(Mathf.Min(width, Mathf.RoundToInt((float)num * 1.7777778f)), num);
		}

		private void Update()
		{
			if (_framesToWait > 0)
			{
				_framesToWait--;
			}
			else if (Screen.fullScreen)
			{
				bool flag = Screen.fullScreenMode != FullScreenMode.FullScreenWindow;
				bool flag2 = !IsTargetAspect(Screen.width, Screen.height);
				if (flag || flag2)
				{
					Vector2Int vector2Int = (flag2 ? FitTargetAspect(GetDisplayWidth(), GetDisplayHeight()) : new Vector2Int(Screen.width, Screen.height));
					Screen.SetResolution(vector2Int.x, vector2Int.y, FullScreenMode.FullScreenWindow);
					_framesToWait = 10;
				}
			}
		}

		private static int GetDisplayWidth()
		{
			int width = Screen.mainWindowDisplayInfo.width;
			if (width <= 0)
			{
				return Screen.currentResolution.width;
			}
			return width;
		}

		private static int GetDisplayHeight()
		{
			int height = Screen.mainWindowDisplayInfo.height;
			if (height <= 0)
			{
				return Screen.currentResolution.height;
			}
			return height;
		}
	}
}
