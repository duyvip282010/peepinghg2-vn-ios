using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPFreeHAccessorySetting
	{
		public int TrackIndex;

		public List<PPFreeHAccessoryState> States = new List<PPFreeHAccessoryState>();

		public int DefaultState;
	}
}
