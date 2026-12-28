using System.Collections.Generic;
using PeepingHG2.Model;

namespace PeepingHG2.Manager
{
	public class PPMonitorRedDotReason
	{
		public string MonitorId;

		public bool IsInstalled;

		public PPWeekday Weekday;

		public PPTimeOfDay TimeOfDay;

		public string Source;

		public bool IsUnseen;

		public List<string> MissingKeywordIds = new List<string>();
	}
}
