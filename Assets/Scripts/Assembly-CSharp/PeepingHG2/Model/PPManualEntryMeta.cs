using System;
using System.Collections.Generic;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPManualEntryMeta
	{
		public string Id;

		public string CaptionKey;

		public bool IsUnlockedByDefault;

		public List<PPManualPageMeta> Pages;

		public PPManualEntryMeta(string id, string captionKey, bool isUnlockedByDefault)
		{
			Id = id;
			CaptionKey = captionKey;
			IsUnlockedByDefault = isUnlockedByDefault;
			Pages = new List<PPManualPageMeta>();
		}
	}
}
