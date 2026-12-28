using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPEventStoryMeta
	{
		public string EventId;

		public List<PPStoryMeta> Stories;

		public PPEventStoryMeta(string eventId)
		{
			EventId = eventId;
			Stories = new List<PPStoryMeta>();
		}
	}
}
