using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHTrackSpeedSetting
	{
		public int TrackIndex;

		public List<PPSpeedRangeSetting> SpeedStages = new List<PPSpeedRangeSetting>();
	}
}
