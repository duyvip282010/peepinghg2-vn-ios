using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHSetting
	{
		public bool EnableFreeH;

		public float SliderMax = 100f;

		public float SliderStartPercent = 80f;

		public float MixDuration = 0.12f;

		public PPSecondarySliderSetting SecondarySlider = new PPSecondarySliderSetting();

		public List<string> AvailableSkins = new List<string>();

		public List<PPFreeHPositionSetting> Positions = new List<PPFreeHPositionSetting>();

		public List<PPFreeHAccessorySetting> Accessories = new List<PPFreeHAccessorySetting>();
	}
}
