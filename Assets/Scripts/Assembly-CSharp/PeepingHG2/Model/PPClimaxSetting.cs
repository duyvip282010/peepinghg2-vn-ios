using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPClimaxSetting
	{
		public float MixDuration = -1f;

		public List<PPClimaxRule> Rules = new List<PPClimaxRule>();

		public PPClimaxEntry Default = new PPClimaxEntry();
	}
}
