using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPSpeedRangeSetting
	{
		public float RangeStart;

		public float RangeEnd;

		public string AnimationName;

		public float MinSpeed = 0.5f;

		public float MaxSpeed = 1.5f;
	}
}
