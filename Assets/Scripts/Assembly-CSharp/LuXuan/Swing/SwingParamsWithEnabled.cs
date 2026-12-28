using System;

namespace LuXuan.Swing
{
	[Serializable]
	public struct SwingParamsWithEnabled
	{
		public bool Enabled;

		public SwingParams Params;

		public SwingParamsWithEnabled(bool enabled, SwingParams swingParams)
		{
			Enabled = enabled;
			Params = swingParams;
		}
	}
}
