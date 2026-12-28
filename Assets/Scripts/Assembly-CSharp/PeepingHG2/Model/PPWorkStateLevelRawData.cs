using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPWorkStateLevelRawData
	{
		public int workstate;

		public int performance_req;

		public string next_condition_ids;

		public string build_scope;
	}
}
