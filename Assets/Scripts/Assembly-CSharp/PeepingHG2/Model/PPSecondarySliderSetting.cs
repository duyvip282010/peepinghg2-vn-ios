using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPSecondarySliderSetting
	{
		public bool Enabled;

		public float SliderMax = 100f;

		public List<int> TargetTracks = new List<int>();

		public float MinSpeed = 0.5f;

		public float MaxSpeed = 1.5f;
	}
}
