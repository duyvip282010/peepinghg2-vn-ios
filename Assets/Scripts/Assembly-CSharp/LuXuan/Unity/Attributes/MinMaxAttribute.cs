using System;

namespace LuXuan.Unity.Attributes
{
	[Serializable]
	public struct MinMaxAttribute
	{
		public float Min;

		public float Max;

		public MinMaxAttribute(float min, float max)
		{
			Min = min;
			Max = max;
		}
	}
}
