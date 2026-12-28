using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPWorkStateMapEvent
	{
		public PPWorkState WorkState;

		public List<string> EventIds;
	}
}
